using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>Follows the trail from an item's models to their materials, and from those to the textures. The game's own files are only read.</summary>
    internal class LooksEngine : ILooks
    {
        private const string Folder = "ModTether"; // All that this makes is in a folder with this name.
        private const int SceneTexture = 1024; // As much as can be seen on a screen.
        private const int SplitSize = 128; // Large enough to see a belt, and small enough not to see every scratch.
        private const string Materials = "materials", Textures = "textures", Meshes = "meshes";

        // The wearer's own skin and hair. Some clothes show a bit of those.
        private const string Wearer = "actors/character/";
        // Plain black and such, for holes and gaps. Lots of things use the same ones.
        private const string Shared = "shared/";
        // What you see when a creature is blown apart. Until then it's hidden inside.
        private const string Gore = "gore/";

        private readonly ILookSource _game;
        private readonly string _folder;
        private readonly Dictionary<string, TextureFile> _textures = new Dictionary<string, TextureFile>();
        private readonly Dictionary<LookPart, KeyValuePair<string, LookPicture>> _originals = new Dictionary<LookPart, KeyValuePair<string, LookPicture>>();
        private readonly Dictionary<LookPart, KeyValuePair<string, LookPicture>> _shown = new Dictionary<LookPart, KeyValuePair<string, LookPicture>>();

        public LooksEngine(ILookSource game, string folder)
        {
            _game = game;
            _folder = folder;
        }

        // ---------------------------------------------------------------- finding

        public ItemLook Find(IEnumerable<LookModel> models)
        {
            Refresh(); // They're large, and the user has moved on to another item.
            var look = new ItemLook();
            foreach (LookModel model in models)
            {
                model.Files = new[] { model.Name }.Concat(model.Attached).Select(n => FindFile(GameNames.Below(Meshes, n), model.IsCloseUp)).Where(f => f != null).ToList();
                if (model.Files.Count == 0 || (model.IsCloseUp && !model.Files.Any(IsClose)))
                    continue; // Some of the game's own items name models that were never finished.
                look.Models.Add(model);
                var swaps = new Dictionary<string, LookMaterial>();
                foreach (KeyValuePair<string, LookMaterial> swap in model.Swaps)
                    swaps[GameNames.Below(Materials, swap.Key)] = swap.Value;
                foreach (string name in model.Files.SelectMany(f => OpenModel(f).Materials).Select(m => GameNames.Below(Materials, m)))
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
            bool isMissing = look.Parts.All(p => p.Colour == PartColour.None);
            look.Problem = isMissing && (problem != null || look.Parts.Count == 0) ? problem ?? "No textures were found for this one." : null;
            if (isMissing && look.Problem == null)
                look.Parts[0].Colour = PartColour.Main; // The badge is all there is.
            return look;
        }

        /// <summary>The name of a model that is there, or null.</summary>
        private string FindFile(string name, bool isCloseUp)
        {
            const string close = "_1.nif", ending = ".nif";
            string closer = name.EndsWith(close) || !name.EndsWith(ending) ? null : name.Substring(0, name.Length - ending.Length) + close;
            return isCloseUp && closer != null && _game.Read(Meshes + "/" + closer) != null ? closer : _game.Read(Meshes + "/" + name) != null ? name : null;
        }

        private static bool IsClose(string file)
        {
            return file.EndsWith("_1.nif");
        }

        private ModelReader OpenModel(string file)
        {
            return new ModelReader(_game.Read(Meshes + "/" + file));
        }

        private void AddPart(ItemLook look, LookMaterial material)
        {
            string name = GameNames.Below(Materials, material.Name);
            if (name.StartsWith(Wearer) || name.StartsWith(Shared) || name.StartsWith(Gore))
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
                // If it can't be used, this is where that comes out.
                TextureFile picture = OpenTexture(texture);
                var split = new ColourSplit(picture.Picture(SplitSize, new Dye(strip == null ? null : OpenTexture(strip), shade).Show));
                look.Parts.Add(part = new LookPart
                {
                    Name = Describe(texture),
                    Texture = texture,
                    Strip = strip,
                    Shade = shade,
                    Split = split.IsClear ? split : null,
                    CanSplit = split.IsClear,
                    IsRough = split.IsClear && split.IsRough,
                    IsBadge = true
                });
            }
            // It's only a badge if nothing uses it for anything else.
            part.IsBadge &= file.IsBadge;
            part.Colour = part.IsBadge ? PartColour.None : part.CanSplit ? PartColour.Both : PartColour.Main;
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

        public LookPicture Show(LookPart part, LookColours colours, int size)
        {
            TextureFile texture = OpenTexture(part.Texture);
            if (colours != null && colours.Changes(part))
            {
                Dye dye = DyeFor(part, colours);
                return texture.Picture(size, dye.Paint, dye.Find);
            }
            return texture.Picture(size, part.Strip == null ? null : (TextureFile.Painter)new Dye(OpenTexture(part.Strip), part.Shade).Show);
        }

        private Dye DyeFor(LookPart part, LookColours colours)
        {
            bool isSplit = part.Colour == PartColour.Both && part.Split != null;
            bool isNone = part.Colour == PartColour.None; // Then only its pieces can have one.
            return new Dye(OpenTexture(part.Texture), part.Strip == null ? null : OpenTexture(part.Strip), part.Shade,
                isNone ? null : part.Colour == PartColour.Second ? colours.Second : colours.Main, isNone ? null : colours.Second, isSplit ? part.Split : null, part.Map, part.Pieces);
        }

        // ---------------------------------------------------------------- in 3D

        public List<string> ListScenes(ItemLook look)
        {
            List<LookModel> models = Shown(look);
            // Such as the light, medium and heavy version of the same chest piece.
            return models.Select(m => models.Count(o => o.Use == m.Use) == 1 ? m.Use : m.Use + ": " + Path.GetFileNameWithoutExtension(GameNames.Below(Meshes, m.Name))).ToList();
        }

        private static List<LookModel> Shown(ItemLook look)
        {
            return look.Models.Where(m => m.Use != null).GroupBy(m => m.Use + "|" + GameNames.Below(Meshes, m.Name)).Select(g => g.First()).ToList();
        }

        public LookScene OpenScene(ItemLook look, int number)
        {
            if (look.Scenes == null)
            {
                // All at once, as the pieces of one can be in the texture of another.
                foreach (LookPart part in look.Parts)
                    part.Map = new PieceMap();
                look.Scenes = Shown(look).Select(m => BuildScene(look, m)).ToList();
                foreach (LookPart part in look.Parts)
                    part.Map.Finish();
            }
            return look.Scenes[number];
        }

        private LookScene BuildScene(ItemLook look, LookModel model)
        {
            var scene = new LookScene();
            List<ModelReader> readers = model.Files.Select(OpenModel).ToList();
            List<Pose> poses = PartFitter.Fit(model.Files, readers, out Dictionary<string, Pose> places);
            // Its front is where it points, and that goes to the right.
            var side = new Pose { Turn = model.IsSideOn ? new float[] { 0, -1, 0, 1, 0, 0, 0, 0, 1 } : new Pose().Turn };
            places = places.ToDictionary(p => p.Key, p => p.Value.Under(side), StringComparer.OrdinalIgnoreCase);
            foreach (ModelShape shape in readers.SelectMany((r, i) => r.ReadShapes(poses[i].Under(side), places)))
            {
                string material = GameNames.Below(Materials, shape.Material);
                LookPart part = !look.Materials.TryGetValue(material, out LookMaterial now) ? null
                    : look.Parts.Find(p => p.Materials.Contains(GameNames.Below(Materials, now.Name)) && (p.Strip == null || now.Shade == null || now.Shade == p.Shade));
                // Badges are see-through for the most part, and that isn't shown here. Of what else can't have a colour, only skin and gaps are worth showing.
                if (part == null ? !material.StartsWith(Wearer) && !material.StartsWith(Shared) : part.IsBadge)
                    continue;
                int[] pieces = part?.Map.Add(shape);
                if (part != null)
                    AddPlaces(look, GameNames.Below(Materials, now.Name), shape);
                for (int i = 0; i < shape.Corners.Length / 3; i++)
                {
                    var triangle = new LookScene.Triangle { Piece = -1 };
                    for (int k = 0; k < 3; k++)
                    {
                        int point = shape.Corners[i * 3 + k];
                        Array.Copy(shape.Places, point * 3, triangle.Places, k * 3, 3);
                        Array.Copy(shape.Facing, point * 3, triangle.Facing, k * 3, 3);
                        Array.Copy(shape.InTexture, point * 2, triangle.InTexture, k * 2, 2);
                    }
                    if (part != null)
                    {
                        var piece = new LookPiece { Part = part, Number = pieces[i] };
                        triangle.Piece = scene.Pieces.FindIndex(p => p.IsSame(piece));
                        if (triangle.Piece < 0)
                        {
                            triangle.Piece = scene.Pieces.Count;
                            scene.Pieces.Add(piece);
                        }
                    }
                    scene.Triangles.Add(triangle);
                }
            }
            return scene;
        }

        public void Refresh()
        {
            _shown.Clear();
            _originals.Clear();
            _textures.Clear();
        }

        public LookPiece FindPatch(LookPiece piece)
        {
            piece.Number = piece.Part.Map.FindPatch(piece.Cell, PictureFor(piece.Part, null));
            return piece;
        }

        private static void AddPlaces(ItemLook look, string material, ModelShape shape)
        {
            if (!look.Places.TryGetValue(material, out List<float[]> places))
                look.Places[material] = places = new List<float[]>();
            for (int i = 0; i < shape.Corners.Length; i += 3)
            {
                float[] x = Enumerable.Range(0, 3).Select(k => shape.InTexture[shape.Corners[i + k] * 2]).ToArray(), y = Enumerable.Range(0, 3).Select(k => shape.InTexture[shape.Corners[i + k] * 2 + 1]).ToArray();
                float across = x.Average(), down = y.Average();
                places.Add(new[] { across - (float)Math.Floor(across), down - (float)Math.Floor(down), Math.Abs((x[1] - x[0]) * (y[2] - y[0]) - (x[2] - x[0]) * (y[1] - y[0])) });
            }
        }

        public LookDrawing Draw(LookScene scene, LookColours colours, LookAngle angle, int width, int height, LookPiece? lit)
        {
            Dictionary<LookPart, LookPicture> textures = scene.Pieces.Select(p => p.Part).Distinct().ToDictionary(p => p, p => PictureFor(p, colours));
            return scene.Draw(textures, angle, width, height, lit);
        }

        /// <summary>Turning something around draws it many times in the same colours, so the last picture of each part is kept.</summary>
        private LookPicture PictureFor(LookPart part, LookColours colours)
        {
            string wanted = colours == null ? "" : colours.Main + "|" + colours.Second + "|" + part.Colour + "|" + string.Join(",", part.Pieces.Select(p => p.Key + "=" + p.Value));
            Dictionary<LookPart, KeyValuePair<string, LookPicture>> kept = colours == null ? _originals : _shown;
            if (!kept.TryGetValue(part, out KeyValuePair<string, LookPicture> shown) || shown.Key != wanted)
                kept[part] = shown = new KeyValuePair<string, LookPicture>(wanted, Show(part, colours, SceneTexture));
            return shown.Value;
        }

        // ---------------------------------------------------------------- making

        private static string FolderFor(string name)
        {
            if (string.IsNullOrEmpty(name) || !name.All(c => c < 128 && (char.IsLetterOrDigit(c) || c == '_')))
                throw new LooksException("That name can't be used for a folder.");
            return Folder + "/" + name;
        }

        public Dictionary<string, LookMaterial> Make(ItemLook look, LookColours colours, string name)
        {
            string folder = FolderFor(name);
            List<LookPart> changed = look.Parts.Where(colours.Changes).ToList();
            if (changed.Count == 0)
                throw new LooksException("None of its textures get a colour, so there's nothing to change.");
            Delete(name);
            Dictionary<string, bool> isColoured = new Dictionary<string, bool>();
            try
            {
                FindPlaces(look);
                var made = new Dictionary<string, string>();
                var used = new HashSet<string>();
                foreach (LookPart part in changed)
                {
                    Dye dye = DyeFor(part, colours);
                    string texture = folder + "/" + Unused(used, GameNames.Stem(part.Name)) + "_d.dds";
                    Write(Textures + "/" + texture, OpenTexture(part.Texture).Recolour(dye.Paint, dye.Find));
                    foreach (string material in part.Materials)
                    {
                        string copy = folder + "/" + Unused(used, GameNames.Stem(material)) + ".bgsm";
                        var file = new MaterialFile(_game.Read(Materials + "/" + material));
                        // Such as the trim on a vault suit, which would shine gold through any paint. What isn't painted keeps that.
                        Write(Materials + "/" + copy, file.With(texture, file.Reflection != null && IsPainted(look, material, dye) && IsColoured(file.Reflection, isColoured)));
                        // The same material can be in two parts, with other shades from its strip.
                        made[material + "|" + part.Shade] = copy;
                    }
                }
                var materials = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, LookMaterial> material in look.Materials)
                {
                    string now = GameNames.Below(Materials, material.Value.Name);
                    LookPart part = changed.Find(p => p.Materials.Contains(now) && (p.Strip == null || material.Value.Shade == null || material.Value.Shade == p.Shade));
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

        /// <summary>The places come with the scenes. Without any, all of a texture counts.</summary>
        private void FindPlaces(ItemLook look)
        {
            try
            {
                if (look.Scenes == null && Shown(look).Count > 0)
                    OpenScene(look, 0);
            }
            catch (LooksException)
            {
                // It only makes a difference for how some things shine.
            }
        }

        /// <summary>True if most of what a material is used for gets a new colour.</summary>
        private static bool IsPainted(ItemLook look, string material, Dye dye)
        {
            if (!look.Places.TryGetValue(material, out List<float[]> places) || places.Count == 0)
                return true;
            return places.Where(p => dye.IsPainted(p[0], p[1])).Sum(p => p[2]) > places.Sum(p => p[2]) / 2;
        }

        /// <summary>True if a reflection has a clear colour of its own, such as bronze or gold.</summary>
        private bool IsColoured(string reflection, Dictionary<string, bool> known)
        {
            const float clear = 0.3f;
            string name = GameNames.Below(Textures, reflection);
            if (!known.TryGetValue(name, out bool isColoured))
            {
                try
                {
                    byte[] data = _game.Read(Textures + "/" + name);
                    // It has a picture for each of six sides, and the first will do.
                    float[][] pixels = data == null ? new float[0][] : new TextureFile(data).Picture(32, null).Pixels.Select(Dye.Split).ToArray();
                    float[] average = Enumerable.Range(0, 3).Select(i => pixels.Length == 0 ? 0 : pixels.Average(p => p[i])).ToArray();
                    isColoured = average.Max() > 0 && (average.Max() - average.Min()) / average.Max() > clear;
                }
                catch (LooksException)
                {
                    isColoured = false;
                }
                known[name] = isColoured;
            }
            return isColoured;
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
