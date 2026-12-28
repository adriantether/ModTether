using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core
{
    /// <summary>A named group of mods. Saved as one JSON file per pack in &lt;game&gt;\FO4ModManager\Modpacks.</summary>
    public class Modpack
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Version { get; set; } = "1.0";
        public string Description { get; set; }
        /// <summary>The Id of each mod, in install order. Where two mods share a file, the later one wins.</summary>
        public List<string> Mods { get; set; } = new List<string>();
        /// <summary>What changed in each version, newest first.</summary>
        public List<string> History { get; set; } = new List<string>();

        public bool Contains(ModEntry mod)
        {
            return Mods.Contains(mod.Id);
        }

        /// <summary>Adds the mods that aren't in the pack yet. Returns the ones it added.</summary>
        public List<ModEntry> Add(IEnumerable<ModEntry> mods)
        {
            var added = new List<ModEntry>();
            foreach (ModEntry mod in mods)
            {
                if (Contains(mod))
                    continue;
                Mods.Add(mod.Id);
                added.Add(mod);
            }
            return added;
        }

        /// <summary>Removes the mods that are in the pack. Returns the ones it removed.</summary>
        public List<ModEntry> Remove(IEnumerable<ModEntry> mods)
        {
            return mods.Where(m => Mods.Remove(m.Id)).ToList();
        }

        /// <summary>Puts one mod in another's place. Never leaves the pack with the same mod twice.</summary>
        public void Swap(ModEntry old, ModEntry replacement)
        {
            int at = Mods.IndexOf(old.Id);
            if (at < 0)
                return;
            if (Contains(replacement))
                Mods.RemoveAt(at);
            else
                Mods[at] = replacement.Id;
        }

        /// <summary>Moves on to the next version (1.0, 1.1 ... 1.9, 1.10) and notes what changed.</summary>
        public void Changed(IEnumerable<string> changes)
        {
            string version = string.IsNullOrWhiteSpace(Version) ? "1.0" : Version.Trim();
            Match last = Regex.Match(version, @"\d{1,9}(?=\D*$)");
            if (!last.Success)
                Version = version + " 1.1";
            else if (version.IndexOf('.') < 0)
                Version = version + ".1";
            else
                Version = version.Substring(0, last.Index) + (long.Parse(last.Value) + 1) + version.Substring(last.Index + last.Length);
            Note(changes);
        }

        public void Note(IEnumerable<string> changes)
        {
            History.Insert(0, Version + "  (" + DateTime.Now.ToString("d MMM yyyy, HH:mm") + ")  " + string.Join("; ", changes));
        }
    }
}
