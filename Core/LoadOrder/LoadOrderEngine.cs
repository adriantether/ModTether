using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace ModTether.Core.LoadOrder
{
    /// <summary>Reads and writes the game's own list, plugins.txt, and keeps a copy of it before each save.</summary>
    internal class LoadOrderEngine : ILoadOrder
    {
        private const int MostCopies = 20;
        private static readonly Encoding CopyEncoding = Encoding.GetEncoding(28591); // Keeps every byte as it was.

        private readonly string _data;
        private readonly IPluginFile _file;
        private readonly string _history;
        private readonly string _choicesPath;
        private readonly string _checkedPath;
        private SortChoices _choices;
        private List<string> _lines = new List<string>(); // As the file was at the last Load or Save.

        public LoadOrderEngine(string dataFolder, IPluginFile file, string ownFolder)
        {
            _data = dataFolder;
            _file = file;
            _history = ownFolder;
            _choicesPath = Path.Combine(ownFolder, "choices.json");
            _checkedPath = Path.Combine(ownFolder, "checked.json");
        }

        public List<PluginEntry> Load()
        {
            _lines = _file.ReadLines();
            Overlaps = null; // The plugins may be different now. Those that aren't are remembered by PluginContents.
            return Read(_lines);
        }

        private List<PluginEntry> Read(List<string> lines)
        {
            var there = new HashSet<string>(PluginsInGame(), StringComparer.OrdinalIgnoreCase);
            var found = new List<PluginEntry>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in lines)
            {
                string name = PluginSorter.NameIn(line);
                if (name != "" && !PluginReader.IsOfficial(name) && PluginReader.IsPlugin(name) && seen.Add(name))
                    found.Add(Describe(name, line.Trim().StartsWith("*"), there.Contains(name), true));
            }
            // Plugins that were copied in by hand and never switched on aren't in the file.
            foreach (string name in there.Where(n => !PluginReader.IsOfficial(n)).OrderBy(n => n, StringComparer.OrdinalIgnoreCase))
            {
                if (seen.Add(name))
                    found.Add(Describe(name, false, true, false));
            }
            return PluginSorter.Group(found);
        }

        private PluginEntry Describe(string name, bool isOn, bool isThere, bool isListed)
        {
            return new PluginEntry { Name = name, IsOn = isOn, IsThere = isThere, IsListed = isListed, Header = PluginReader.Read(Path.Combine(_data, name)) };
        }

        private IEnumerable<string> PluginsInGame()
        {
            return Directory.Exists(_data)
                ? Directory.GetFiles(_data, "*.es?").Select(Path.GetFileName).Where(PluginReader.IsPlugin)
                : Enumerable.Empty<string>();
        }

        public List<PluginEntry> Arrange(IEnumerable<PluginEntry> plugins)
        {
            return PluginSorter.Group(plugins);
        }

        public PluginCount Count(IEnumerable<PluginEntry> plugins)
        {
            List<bool> light = plugins.Where(p => p.IsOn && p.IsThere).Select(p => p.Header.IsLight)
                .Concat(PluginsInGame().Where(PluginReader.IsOfficial).Select(n => PluginReader.Read(Path.Combine(_data, n)).IsLight)).ToList();
            return new PluginCount { Full = light.Count(l => !l), Light = light.Count(l => l) };
        }

        public List<PluginProblem> FindProblems(PluginEntry plugin, IList<PluginEntry> order)
        {
            return PluginSorter.FindProblems(plugin, order, name => PluginReader.IsOfficial(name) && File.Exists(Path.Combine(_data, name)));
        }

        // ---------------------------------------------------------------- sorting

        public PluginOverlaps Overlaps { get; private set; }

        public OrderPlan Plan(IList<PluginEntry> plugins, Func<string, string> categoryOf, IProgress<int> progress, CancellationToken stop)
        {
            if (Choices.ByChanges && Overlaps == null)
                Overlaps = FindOverlaps(plugins, progress, stop);
            Func<PluginEntry, PluginKind> kindOf = null;
            if (Choices.ByKind)
            {
                Dictionary<PluginEntry, PluginKind> kinds = plugins.ToDictionary(p => p, p => PluginKinds.Find(p.Name, categoryOf(p.Name)));
                kindOf = p => kinds[p];
            }
            return new OrderPlanner(plugins, Choices, Choices.ByChanges ? Overlaps : null, kindOf).Plan();
        }

        private PluginOverlaps FindOverlaps(IList<PluginEntry> plugins, IProgress<int> progress, CancellationToken stop)
        {
            var changes = new List<KeyValuePair<string, HashSet<long>>>();
            foreach (PluginEntry plugin in plugins.Where(p => p.IsThere)) // Off ones too, as they may be switched on later.
            {
                stop.ThrowIfCancellationRequested();
                changes.Add(new KeyValuePair<string, HashSet<long>>(plugin.Name, PluginContents.ReadChanges(Path.Combine(_data, plugin.Name), plugin.Header.Masters, stop)));
                progress?.Report(changes.Count);
            }
            return new PluginOverlaps(changes);
        }

        public SortChoices Choices
        {
            get
            {
                if (_choices == null)
                {
                    _choices = LoadJson<SortChoices>(_choicesPath) ?? new SortChoices();
                    _choices.Locked = (_choices.Locked ?? new List<string>()).Where(l => l != null).ToList();
                    _choices.After = (_choices.After ?? new List<AfterRule>()).Where(r => r?.Plugin != null && r.After != null).ToList();
                }
                return _choices;
            }
        }

        public void SaveChoices()
        {
            SaveJson(_choicesPath, Choices);
        }

        // ---------------------------------------------------------------- what the user has seen

        public List<string> FindNew()
        {
            List<string> there = OwnPluginsInGame();
            List<string> seen = LoadJson<List<string>>(_checkedPath);
            // The first time there is nothing to compare with. And one that was taken out is forgotten, so that it's new again if it comes back.
            List<string> known = seen == null ? there : seen.Intersect(there, StringComparer.OrdinalIgnoreCase).ToList();
            if (seen == null || known.Count != seen.Count)
                SaveJson(_checkedPath, known);
            return there.Except(known, StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void MarkChecked()
        {
            SaveJson(_checkedPath, OwnPluginsInGame());
        }

        private List<string> OwnPluginsInGame()
        {
            return PluginsInGame().Where(n => !PluginReader.IsOfficial(n)).ToList();
        }

        // ---------------------------------------------------------------- its own files

        private static T LoadJson<T>(string path) where T : class
        {
            if (!File.Exists(path))
                return null;
            string text = File.ReadAllText(path, Encoding.UTF8);
            try
            {
                return JsonSerializer.Deserialize<T>(text);
            }
            catch (Exception)
            {
                File.Copy(path, path + ".unreadable", true); // A slip while editing it by hand, most likely. Keep it to put right.
                return null;
            }
        }

        private static void SaveJson<T>(string path, T value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(value), Encoding.UTF8); // A side file first, so that a crash can't leave half of one.
            File.Copy(path + ".tmp", path, true);
            File.Delete(path + ".tmp");
        }

        // ---------------------------------------------------------------- saving

        public void Save(IList<PluginEntry> plugins)
        {
            if (IsChangedOutside())
                throw new LoadOrderException("Another program changed the load order in the meantime, so nothing was saved. Your changes are still here. "
                    + "Press Discard to see the order as it is now.");
            // Comments, and the game's own plugins if another program listed them, keep their place at the top.
            List<string> lines = _lines.Where(l => PluginSorter.NameIn(l) == "" || !PluginReader.IsPlugin(PluginSorter.NameIn(l)) || PluginReader.IsOfficial(PluginSorter.NameIn(l))).ToList();
            lines.AddRange(PluginSorter.Group(plugins).Where(p => p.IsOn || p.IsListed).Select(p => (p.IsOn ? "*" : "") + p.Name));
            KeepCopy();
            Write(lines);
        }

        private void Write(List<string> lines)
        {
            _file.WriteLines(lines);
            _lines = lines;
        }

        public bool IsChangedOutside()
        {
            return !_file.ReadLines().SequenceEqual(_lines);
        }

        // ---------------------------------------------------------------- going back

        public bool CanUndo
        {
            get { return Copies().Count > 0; }
        }

        public void Undo()
        {
            string copy = Copies().LastOrDefault();
            if (copy == null)
                return;
            List<string> now = _file.ReadLines();
            List<string> old = File.ReadAllLines(copy, CopyEncoding).ToList();
            // Only what is in the list now can go back to its place. Whatever came since stays behind the one it follows now.
            var wanted = new List<string>();
            var isNow = new HashSet<string>(now.Select(PluginSorter.NameIn).Where(n => n != ""), StringComparer.OrdinalIgnoreCase);
            wanted.AddRange(old.Where(l => PluginSorter.NameIn(l) == "" || isNow.Contains(PluginSorter.NameIn(l))));
            for (int i = 0; i < now.Count; i++)
            {
                string name = PluginSorter.NameIn(now[i]);
                if (name == "" || Find(wanted, name) >= 0)
                    continue;
                int after = i == 0 ? -1 : Find(wanted, PluginSorter.NameIn(now[i - 1]));
                wanted.Insert(after < 0 && i > 0 ? wanted.Count : after + 1, now[i]);
            }
            Write(wanted);
            File.Delete(copy);
        }

        private static int Find(List<string> lines, string name)
        {
            return name == "" ? -1 : lines.FindIndex(l => PluginSorter.NameIn(l).Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private void KeepCopy()
        {
            Directory.CreateDirectory(_history);
            string name = DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss.fff", CultureInfo.InvariantCulture);
            File.WriteAllLines(Path.Combine(_history, name + ".txt"), _lines, CopyEncoding);
            List<string> copies = Copies();
            foreach (string old in copies.Take(Math.Max(0, copies.Count - MostCopies)))
                File.Delete(old);
        }

        private List<string> Copies()
        {
            return Directory.Exists(_history)
                ? Directory.GetFiles(_history, "*.txt").OrderBy(f => f, StringComparer.Ordinal).ToList()
                : new List<string>();
        }
    }
}
