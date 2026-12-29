using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>Follows the trail from an item's models to their materials, and from those to the textures. The game's own files are only read.</summary>
    internal class LooksEngine : ILooks
    {
        private const string Folder = "ModTether"; // All that this makes is in a folder with this name.
        private const string Materials = "materials", Textures = "textures", Meshes = "meshes";

        // The wearer's own skin and hair. Some clothes show a bit of those.
        private const string Wearer = "actors/character/";
        // Plain black and such, for holes and gaps. Lots of things use the same ones.
        private const string Shared = "shared/";

        private readonly ILookSource _game;
        private readonly string _folder;
        private readonly Dictionary<string, TextureFile> _textures = new Dictionary<string, TextureFile>();

        public LooksEngine(ILookSource game, string folder)
        {
            _game = game;
            _folder = folder;
        }

        // ---------------------------------------------------------------- finding

        public ItemLook Find(IEnumerable<LookModel> models)
        {
            _textures.Clear(); // They're large, and the user has moved on to another item.
            var look = new ItemLook();
            foreach (LookModel model in models)
            {
                byte[] file = _game.Read(Meshes + "/" + GameNames.Below(Meshes, model.Name));
                if (file == null)
                    continue; // Some of the game's own items name models that were never finished.
                var swaps = new Dictionary<string, LookMaterial>();
                foreach (KeyValuePair<string, LookMaterial> swap in model.Swaps)
                    swaps[GameNames.Below(Materials, swap.Key)] = swap.Value;
                foreach (string name in ModelReader.Materials(file).Select(m => GameNames.Below(Materials, m)))
                {
                    if (!look.Materials.ContainsKey(name))
                        look.Materials[name] = swaps.TryGetValue(name, out LookMaterial swap) ? swap : new LookMaterial { Name = name };
                }
            }
            string problem = null;
            foreach (LookMaterial material in look.Materials.Values)
            {
                try
                {
                    AddPart(look, material);
                }
                catch (LooksException ex)
                {
                    problem = ex.Message;
                    look.Missed++;
                }
            }
            bool isMissing = !look.Parts.Any(p => p.IsChosen);
            look.Problem = isMissing && (problem != null || look.Parts.Count == 0) ? problem ?? "No textures were found for this one." : null;
            if (isMissing && look.Problem == null)
                look.Parts[0].IsChosen = true; // The badge is all there is.
            return look;
        }

        private void AddPart(ItemLook look, LookMaterial material)
        {
            string name = GameNames.Below(Materials, material.Name);
            if (name.StartsWith(Wearer) || name.StartsWith(Shared))
                return;
            byte[] data = _game.Read(Materials + "/" + name);
            if (data == null)
                return;
            var file = new MaterialFile(data);
            if (file.Texture == "")
                return; // Such as the one that makes things look wet.
            string texture = GameNames.Below(Textures, file.Texture);
            if (texture.StartsWith(Wearer) || texture.StartsWith(Shared))
                return;
            string strip = file.Strip == null ? null : GameNames.Below(Textures, file.Strip);
            float shade = strip == null ? 0 : material.Shade ?? file.Shade;
            LookPart part = look.Parts.Find(p => p.Texture == texture && p.Strip == strip && p.Shade == shade);
            if (part == null)
            {
                OpenTexture(texture); // To find out now if it can't be used.
                if (strip != null)
                    OpenTexture(strip);
                look.Parts.Add(part = new LookPart { Name = Describe(texture), Texture = texture, Strip = strip, Shade = shade, IsBadge = true });
            }
            // It's only a badge if nothing uses it for anything else.
            part.IsBadge &= file.IsBadge;
            part.IsChosen = !part.IsBadge;
            if (!part.Materials.Contains(name))
                part.Materials.Add(name);
        }

        private static string Describe(string texture)
        {
            string name = Path.GetFileNameWithoutExtension(texture);
            return name.EndsWith("_d") ? name.Substring(0, name.Length - 2) : name;
        }

        private TextureFile OpenTexture(string name)
        {
            if (!_textures.TryGetValue(name, out TextureFile file))
            {
                byte[] data = _game.Read(Textures + "/" + name) ?? throw new LooksException("One of its textures isn't in the game's folder.");
                _textures[name] = file = new TextureFile(data);
            }
            return file;
        }

        public LookPicture Show(LookPart part, Color? colour, int size)
        {
            TextureFile texture = OpenTexture(part.Texture);
            if (colour == null && part.Strip == null)
                return texture.Picture(size, null);
            Dye dye = DyeFor(part, colour ?? Color.Gray);
            return texture.Picture(size, colour == null ? dye.Show : (TextureFile.Painter)dye.Paint);
        }

        private Dye DyeFor(LookPart part, Color colour)
        {
            return new Dye(OpenTexture(part.Texture), part.Strip == null ? null : OpenTexture(part.Strip), part.Shade, colour);
        }

        // ---------------------------------------------------------------- making

        private static string FolderFor(string name)
        {
            if (string.IsNullOrEmpty(name) || !name.All(c => c < 128 && (char.IsLetterOrDigit(c) || c == '_')))
                throw new LooksException("That name can't be used for a folder.");
            return Folder + "/" + name;
        }

        public Dictionary<string, LookMaterial> Make(ItemLook look, Color colour, string name)
        {
            string folder = FolderFor(name);
            if (!look.Parts.Any(p => p.IsChosen))
                throw new LooksException("None of its parts are chosen, so there's nothing to give a colour.");
            Delete(name);
            try
            {
                var made = new Dictionary<string, string>();
                var used = new HashSet<string>();
                foreach (LookPart part in look.Parts.Where(p => p.IsChosen))
                {
                    string texture = folder + "/" + Unused(used, GameNames.Stem(part.Name)) + "_d.dds";
                    Write(Textures + "/" + texture, OpenTexture(part.Texture).Recolour(DyeFor(part, colour).Paint));
                    foreach (string material in part.Materials)
                    {
                        string changed = folder + "/" + Unused(used, GameNames.Stem(material)) + ".bgsm";
                        Write(Materials + "/" + changed, new MaterialFile(_game.Read(Materials + "/" + material)).With(texture));
                        // The same material can be in two parts, with other shades from its strip.
                        made[material + "|" + part.Shade] = changed;
                    }
                }
                var materials = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, LookMaterial> material in look.Materials)
                {
                    string now = GameNames.Below(Materials, material.Value.Name);
                    LookPart part = look.Parts.Find(p => p.IsChosen && p.Materials.Contains(now) && (p.Strip == null || material.Value.Shade == null || material.Value.Shade == p.Shade));
                    if (part != null)
                        materials[material.Key] = new LookMaterial { Name = made[now + "|" + part.Shade] };
                    else if (now != material.Key)
                        materials[material.Key] = material.Value; // Not recoloured, but the item had another one here already.
                }
                return materials;
            }
            catch
            {
                Delete(name);
                throw;
            }
        }

        private static string Unused(HashSet<string> used, string name)
        {
            string unused = name;
            for (int i = 2; !used.Add(unused); i++)
                unused = name + "_" + i;
            return unused;
        }

        private void Write(string name, byte[] data)
        {
            string path = Path.Combine(_folder, name.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, data);
        }

        public void Delete(string name)
        {
            string folder = FolderFor(name);
            foreach (string kind in new[] { Materials, Textures })
            {
                string path = Path.Combine(_folder, kind, folder.Replace('/', Path.DirectorySeparatorChar));
                if (Directory.Exists(path))
                    Directory.Delete(path, true);
                // And the ones around it, if that was all they were for.
                foreach (string around in new[] { Path.GetDirectoryName(path), Path.Combine(_folder, kind) })
                {
                    if (Directory.Exists(around) && !Directory.EnumerateFileSystemEntries(around).Any())
                        Directory.Delete(around);
                }
            }
        }
    }
}
