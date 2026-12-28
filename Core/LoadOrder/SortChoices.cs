using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.LoadOrder
{
    /// <summary>One of the user's own rules.</summary>
    public class AfterRule
    {
        public string Plugin { get; set; }
        /// <summary>The one it always has to come after.</summary>
        public string After { get; set; }
    }

    /// <summary>What the user has decided about sorting. Kept by name, so it holds when a mod is taken out and comes back.</summary>
    public class SortChoices
    {
        /// <summary>Whether sorting looks at what plugins change, and at what kind of mod they are.</summary>
        public bool ByChanges { get; set; } = true;
        public bool ByKind { get; set; } = true;

        /// <summary>Plugins that sorting leaves at their number.</summary>
        public List<string> Locked { get; set; } = new List<string>();
        public List<AfterRule> After { get; set; } = new List<AfterRule>();

        public bool IsLocked(string plugin)
        {
            return Locked.Contains(plugin, StringComparer.OrdinalIgnoreCase);
        }

        public void SetLocked(string plugin, bool on)
        {
            Locked.RemoveAll(l => Same(l, plugin));
            if (on)
                Locked.Add(plugin);
        }

        /// <summary>What the user wants this plugin to come after.</summary>
        public List<string> For(string plugin)
        {
            return After.Where(r => Same(r.Plugin, plugin)).Select(r => r.After).ToList();
        }

        public void Remove(string plugin, string after)
        {
            After.RemoveAll(r => Same(r.Plugin, plugin) && Same(r.After, after));
        }

        /// <summary>Adds a rule. Returns what is wrong with it, or null if it was added.</summary>
        public string Add(PluginEntry plugin, PluginEntry after, IEnumerable<PluginEntry> plugins)
        {
            if (Same(plugin.Name, after.Name))
                return "A plugin can't come after itself.";
            if (plugin.Header.IsMaster && !after.Header.IsMaster)
                return plugin.Name + " is a master, and the game always loads those before ordinary plugins such as " + after.Name + ".";
            if (For(plugin.Name).Contains(after.Name, StringComparer.OrdinalIgnoreCase))
                return "You have that rule already.";
            if (Follows(after.Name, plugin.Name, plugins.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase), new HashSet<string>(StringComparer.OrdinalIgnoreCase)))
                return after.Name + " already has to come after " + plugin.Name + ", because it needs it or because of your other rules.";
            After.Add(new AfterRule { Plugin = plugin.Name, After = after.Name });
            return null;
        }

        private bool Follows(string plugin, string other, Dictionary<string, PluginEntry> all, HashSet<string> seen)
        {
            if (!seen.Add(plugin))
                return false;
            IEnumerable<string> before = For(plugin).Concat(all.TryGetValue(plugin, out PluginEntry entry) ? entry.Header.Masters : new List<string>());
            return before.Any(b => Same(b, other) || Follows(b, other, all, seen));
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}
