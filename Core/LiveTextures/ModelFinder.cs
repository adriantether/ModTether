using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ModTether.Core.LiveTextures
{
    /// <summary>
    /// Goes from a texture back to the models it's on. The game's files only point the other way: a model names its materials, and a material its textures.
    /// So this looks for the texture's name in the materials, and then for theirs in the models. The game keeps things that belong together in folders with
    /// the same name, so it starts there, and stops once it has some.
    /// </summary>
    internal class ModelFinder
    {
        private const string Textures = "textures", Materials = "materials", Meshes = "meshes", Material = ".bgsm", Model = ".nif";
        private const int MostModels = 24, MostToRead = 1500;
        private const int LongestName = 260;

        // Things that are less useful to look at: what lies on the ground, what you see of your own arms, and heads.
        private static readonly string[] Lesser = { "1stperson", "facebones", "/go_", "go.nif", "_1.nif", "skeleton", "facegen" };

        private readonly ILiveSource _source;
        private List<string> _materials, _models; // All of the game's, once they were needed.

        public ModelFinder(ILiveSource source)
        {
            _source = source;
        }

        public List<LiveModel> Find(string texture, IProgress<int> percent, CancellationToken stop)
        {
            string name = Below(Textures, texture);
            _materials = _materials ?? ListAll(Materials, Material);
            List<string> materials = FindMaterials(name, percent, stop);
            if (materials.Count == 0)
                return new List<LiveModel>();
            _models = _models ?? ListAll(Meshes, Model);
            return FindModels(name, materials, percent, stop);
        }

        private List<string> ListAll(string folder, string ending)
        {
            return _source.List(folder, ending).Select(n => Below(folder, n)).Distinct().ToList();
        }

        /// <summary>The name below a folder such as materials, in small letters, with forward slashes. They're written in all sorts of ways.</summary>
        private static string Below(string folder, string name)
        {
            name = name.Trim().Replace('\\', '/').ToLowerInvariant();
            int at = ("/" + name).LastIndexOf("/" + folder + "/", StringComparison.Ordinal);
            return (at < 0 ? name : name.Substring(at + folder.Length + 1)).TrimStart('/');
        }

        private static string[] FoldersOf(string name)
        {
            string[] parts = name.Split('/');
            return parts.Take(parts.Length - 1).ToArray();
        }

        private static int Shared(string[] a, string[] b)
        {
            int count = 0;
            while (count < a.Length && count < b.Length && a[count] == b[count])
                count++;
            return count;
        }

        private List<string> FindMaterials(string texture, IProgress<int> percent, CancellationToken stop)
        {
            string[] folders = FoldersOf(texture);
            // Those in the same main folder first, such as armor or weapons.
            foreach (IGrouping<bool, string> group in _materials.GroupBy(m => Shared(FoldersOf(m), folders) > 0).OrderByDescending(g => g.Key))
            {
                List<string> names = group.ToList(), found = new List<string>();
                for (int i = 0; i < names.Count; i++)
                {
                    stop.ThrowIfCancellationRequested();
                    if (i % 50 == 0)
                        percent?.Report(i * 50 / names.Count);
                    if (NamesIn(_source.Read(Materials + "/" + names[i]), ".dds").Any(n => Below(Textures, n) == texture))
                        found.Add(names[i]);
                }
                if (found.Count > 0)
                    return found;
            }
            return new List<string>();
        }

        private List<LiveModel> FindModels(string texture, List<string> materials, IProgress<int> percent, CancellationToken stop)
        {
            List<string[]> near = materials.Concat(new[] { texture }).Select(FoldersOf).ToList();
            var wanted = new HashSet<string>(materials);
            var found = new List<LiveModel>();
            var alike = new List<KeyValuePair<int, LiveModel>>();
            int nearest = 0, read = 0;
            foreach (var model in _models.Select(m => new { Name = m, Near = near.Max(f => Shared(f, FoldersOf(m))) }).Where(m => m.Near > 0).OrderByDescending(m => m.Near).ThenBy(m => IsLesser(m.Name)).Take(MostToRead))
            {
                stop.ThrowIfCancellationRequested();
                if (found.Count >= MostModels || (found.Count > 0 && model.Near < nearest))
                    break; // Anything further away is something else that happens to share it.
                if (read++ % 10 == 0)
                    percent?.Report(50 + Math.Min(49, read * 50 / MostToRead));
                List<string> own = NamesIn(_source.Read(Meshes + "/" + model.Name), Material).Select(n => Below(Materials, n)).Distinct().ToList();
                if (own.Any(wanted.Contains))
                {
                    found.Add(new LiveModel { Name = model.Name });
                    nearest = model.Near;
                }
                else if (found.Count == 0)
                    alike.AddRange(own.SelectMany(o => materials.Select(m => new KeyValuePair<int, LiveModel>(Alike(o, m), new LiveModel { Name = model.Name, SwapFrom = o, SwapTo = m }))).Where(a => a.Key > 0));
            }
            if (found.Count == 0 && alike.Count > 0)
            {
                // It's only on the model with some paint or upgrade, so go by which material it's a version of.
                int best = alike.Max(a => a.Key);
                found.AddRange(alike.Where(a => a.Key == best).Select(a => a.Value).GroupBy(m => m.Name).Select(g => g.First()).Take(MostModels));
            }
            return found.OrderBy(m => IsLesser(m.Name)).ThenBy(m => m.Name.Length).ToList();
        }

        private static bool IsLesser(string model)
        {
            return Lesser.Any(model.Contains);
        }

        /// <summary>How many letters the names of two materials in the same folder start with together, or 0 if that's not enough to be versions of one thing.</summary>
        private static int Alike(string a, string b)
        {
            const int least = 5;
            if (!FoldersOf(a).SequenceEqual(FoldersOf(b)))
                return 0;
            int same = a.Zip(b, (x, y) => x == y).TakeWhile(s => s).Count() - (a.LastIndexOf('/') + 1), shortest = Math.Min(a.Length, b.Length) - Material.Length - (a.LastIndexOf('/') + 1);
            return same >= least && same * 3 >= shortest * 2 ? same : 0;
        }

        /// <summary>All the names in a file that end in this. They're plain letters in there, so the rest of the file doesn't matter.</summary>
        private static IEnumerable<string> NamesIn(byte[] data, string ending)
        {
            for (int at = 0; data != null && at <= data.Length - ending.Length; at++)
            {
                if (data[at] != '.' || !IsAt(data, at, ending))
                    continue;
                int start = at;
                while (start > 0 && at - start < LongestName && data[start - 1] >= ' ' && data[start - 1] < 127)
                    start--;
                var name = new char[at - start + ending.Length];
                for (int i = 0; i < name.Length; i++)
                    name[i] = (char)data[start + i];
                yield return new string(name);
            }
        }

        private static bool IsAt(byte[] data, int at, string ending)
        {
            for (int i = 1; i < ending.Length; i++)
                if ((data[at + i] | 0x20) != ending[i])
                    return false;
            return true;
        }
    }
}
