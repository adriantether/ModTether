using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core
{
    /// <summary>One run through a mod's installer menu: what has been picked and what that installs.</summary>
    public class FomodSession
    {
        private readonly HashSet<FomodOption> _picked = new HashSet<FomodOption>();
        private readonly HashSet<FomodStep> _visited = new HashSet<FomodStep>();
        private readonly Func<string, string> _fileState;

        public FomodSession(FomodConfig config, Func<string, string> fileState)
        {
            Config = config;
            _fileState = fileState;
        }

        public FomodConfig Config { get; private set; }

        /// <summary>
        /// Presents a plain archive with several version folders as a one-page menu, so the same window
        /// can ask which to install.
        /// </summary>
        public static FomodConfig FromFolders(IList<string> files, IEnumerable<string> folders)
        {
            var group = new FomodGroup { Name = "Folders in this archive", Type = FomodGroupType.SelectAtLeastOne };
            foreach (string folder in folders)
            {
                string name = folder.TrimEnd('/');
                var option = new FomodOption { Name = name.Substring(name.LastIndexOf('/') + 1) };
                option.Description = "Installs the files in \"" + option.Name + "\". The mod's page or readme should say which you need.";
                ArchiveLayout inner = ArchiveLayout.Analyse(files, folder, option.Name);
                if (inner.Choices.Count > 0)
                {
                    throw new ModException("This archive has several versions nested inside each other, so it isn't clear what to install. "
                        + "Unpack it yourself and zip up just the version you want.");
                }
                foreach (KeyValuePair<string, string> pair in inner.Map)
                {
                    option.Items.Add(new FomodItem { Source = pair.Key, Destination = "../" + pair.Value });
                }
                group.Options.Add(option);
            }
            var step = new FomodStep { Name = "Choose what to install" };
            step.Groups.Add(group);
            var config = new FomodConfig();
            config.Steps.Add(step);
            return config;
        }

        /// <summary>The choices made in the visible steps before this one.</summary>
        public FomodState StateBefore(int stepIndex)
        {
            var state = new FomodState { FileState = _fileState };
            for (int i = 0; i < stepIndex; i++)
            {
                FomodStep step = Config.Steps[i];
                if (!step.Visible.IsMet(state))
                    continue;
                foreach (FomodOption option in step.Groups.SelectMany(g => g.Options).Where(_picked.Contains))
                {
                    foreach (KeyValuePair<string, string> flag in option.Flags)
                        state.Flags[flag.Key] = flag.Value;
                }
            }
            return state;
        }

        /// <summary>Next step to show after this one (-1 to begin), or -1 when there are no more.</summary>
        public int NextStep(int current)
        {
            for (int i = current + 1; i < Config.Steps.Count; i++)
            {
                if (IsShown(i))
                    return i;
            }
            return -1;
        }

        public int PreviousStep(int current)
        {
            for (int i = current - 1; i >= 0; i--)
            {
                if (IsShown(i))
                    return i;
            }
            return -1;
        }

        private bool IsShown(int index)
        {
            return Config.Steps[index].Groups.Count > 0 && Config.Steps[index].Visible.IsMet(StateBefore(index));
        }

        /// <summary>Ticks the author's suggested options. Later visits keep what the user chose.</summary>
        public void EnterStep(int index)
        {
            FomodStep step = Config.Steps[index];
            FomodState state = StateBefore(index);
            bool first = _visited.Add(step);
            foreach (FomodGroup group in step.Groups)
            {
                bool single = group.Type == FomodGroupType.SelectExactlyOne || group.Type == FomodGroupType.SelectAtMostOne;
                foreach (FomodOption option in group.Options)
                {
                    FomodOptionType type = option.TypeFor(state);
                    if (type == FomodOptionType.NotUsable)
                        _picked.Remove(option);
                    else if (group.Type == FomodGroupType.SelectAll || type == FomodOptionType.Required)
                        _picked.Add(option);
                    else if (first && type == FomodOptionType.Recommended && !(single && group.Options.Any(_picked.Contains)))
                        _picked.Add(option);
                }

                bool needsOne = group.Type == FomodGroupType.SelectExactlyOne || group.Type == FomodGroupType.SelectAtLeastOne;
                if (needsOne && !group.Options.Any(_picked.Contains))
                {
                    FomodOption fallback = group.Options.FirstOrDefault(o => o.TypeFor(state) != FomodOptionType.NotUsable);
                    if (fallback != null)
                        _picked.Add(fallback);
                }
            }
        }

        public bool IsPicked(FomodOption option)
        {
            return _picked.Contains(option);
        }

        public void SetPicked(FomodOption option, bool picked)
        {
            if (picked)
                _picked.Add(option);
            else
                _picked.Remove(option);
        }

        /// <summary>The first group on this step that still needs a choice, or null.</summary>
        public FomodGroup FindUnanswered(int index)
        {
            FomodState state = StateBefore(index);
            return Config.Steps[index].Groups.FirstOrDefault(g =>
                (g.Type == FomodGroupType.SelectExactlyOne || g.Type == FomodGroupType.SelectAtLeastOne)
                && g.Options.Any(o => o.TypeFor(state) != FomodOptionType.NotUsable)
                && !g.Options.Any(_picked.Contains));
        }

        public List<string> PickedNames()
        {
            return VisibleOptions().Where(_picked.Contains).Select(o => o.Name).ToList();
        }

        private List<FomodOption> VisibleOptions()
        {
            return Enumerable.Range(0, Config.Steps.Count)
                .Where(IsShown)
                .SelectMany(i => Config.Steps[i].Groups)
                .SelectMany(g => g.Options)
                .ToList();
        }

        /// <summary>Unpacked path to path in the game folder, for everything that was picked.</summary>
        public Dictionary<string, string> BuildMap(IList<string> files)
        {
            var items = new List<FomodItem>(Config.RequiredItems);
            List<FomodOption> visible = VisibleOptions();
            foreach (FomodOption option in Config.Steps.SelectMany(s => s.Groups).SelectMany(g => g.Options))
            {
                bool chosen = _picked.Contains(option) && visible.Contains(option);
                items.AddRange(option.Items.Where(i => chosen || i.AlwaysInstall));
            }
            FomodState final = StateBefore(Config.Steps.Count);
            foreach (KeyValuePair<FomodCondition, List<FomodItem>> conditional in Config.ConditionalItems)
            {
                if (conditional.Key.IsMet(final))
                    items.AddRange(conditional.Value);
            }
            return Expand(items, Config.Base, files);
        }

        /// <summary>
        /// Turns file and folder instructions into single files. Where two aim at the same place, the higher
        /// priority wins, and the later one on a tie. The result is keyed by target.
        /// </summary>
        public static Dictionary<string, string> Expand(IEnumerable<FomodItem> items, string basePrefix, IList<string> files)
        {
            var byTarget = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var lookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
                lookup[file] = file;

            foreach (FomodItem item in items.OrderBy(i => i.Priority))
            {
                string source = basePrefix + item.Source;
                string actual;
                if (!item.IsFolder)
                {
                    if (lookup.TryGetValue(source, out actual))
                        byTarget[ToGamePath(item.Destination)] = actual;
                    continue;
                }
                string folder = item.Source == "" ? basePrefix : source + "/";
                foreach (string file in files.Where(f => f.StartsWith(folder, StringComparison.OrdinalIgnoreCase)))
                {
                    string rest = file.Substring(folder.Length);
                    byTarget[ToGamePath(item.Destination == "" ? rest : item.Destination + "/" + rest)] = file;
                }
            }
            return byTarget;
        }

        // Installer menus give paths inside Data. "../" is only ever produced by FromFolders above; any
        // other attempt to climb out is refused when the engine checks the plan.
        private static string ToGamePath(string destination)
        {
            if (destination.StartsWith("../", StringComparison.Ordinal))
                return destination.Substring(3);
            if (destination.StartsWith("Data/", StringComparison.OrdinalIgnoreCase))
                return destination;
            return "Data/" + destination;
        }
    }
}
