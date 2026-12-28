using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core
{
    public class PackChangeStep
    {
        public ModEntry Mod;
        /// <summary>Another version that is installed and has to make way, or null.</summary>
        public ModEntry Replaces;
    }

    /// <summary>
    /// What has to happen to the mods when the game goes from one modpack to another. Only works it out; nothing is changed here.
    /// </summary>
    public class PackChange
    {
        public Modpack Leave { get; private set; }
        public Modpack Join { get; private set; }
        /// <summary>In the order to do it: last in, first out, as that disturbs the fewest files.</summary>
        public List<ModEntry> ToRemove { get; private set; }
        public List<PackChangeStep> ToInstall { get; private set; } = new List<PackChangeStep>();
        /// <summary>Mods in the new pack that can't be installed, and why.</summary>
        public List<string> Skipped { get; private set; } = new List<string>();
        /// <summary>What the game will have once it's done.</summary>
        public GameState After { get; private set; }
        /// <summary>What the new mods will still be missing.</summary>
        public List<string> Missing { get; private set; }
        /// <summary>Installed mods outside both packs that need one of those being taken out.</summary>
        public List<string> Broken { get; private set; }

        public bool IsEmpty
        {
            get { return ToRemove.Count == 0 && ToInstall.Count == 0; }
        }

        /// <param name="leave">The pack whose mods come out, or null.</param>
        /// <param name="join">The pack whose mods go in, or null. Mods in both packs stay where they are.</param>
        public static PackChange Plan(ModEngine engine, Modpack leave, Modpack join, Func<ModEntry, bool> hasArchive)
        {
            var change = new PackChange { Leave = leave, Join = join };
            change.ToRemove = leave == null ? new List<ModEntry>()
                : engine.ModsIn(leave).Where(m => m.IsInstalled() && (join == null || !join.Contains(m)))
                    .ToList();

            foreach (ModEntry mod in join == null ? new List<ModEntry>() : engine.ModsIn(join).Where(m => !m.IsInstalled()).ToList())
            {
                // A different version from the old pack is taken out like the rest of it. Replacing it instead would change the
                // old pack to the new version for good, and it should be as it was when the user switches back.
                ModEntry other = engine.Mods.FirstOrDefault(m => m.IsInstalled() && ModEngine.IsSameMod(m, mod) && !change.ToRemove.Contains(m));
                if (!hasArchive(mod))
                    change.Skipped.Add(mod.Name + ": not in your mod folder");
                else if (other != null && ModNaming.CompareVersions(other.Version, mod.Version) > 0)
                    change.Skipped.Add(mod.Name + ": you have a newer version, " + other.Version);
                else
                {
                    if (other != null && engine.Packs.Any(p => p.Contains(other)))
                    {
                        // The same goes for one that belongs to any other pack.
                        change.ToRemove.Add(other);
                        other = null;
                    }
                    change.ToInstall.Add(new PackChangeStep { Mod = mod, Replaces = other });
                }
            }
            change.ToRemove = change.ToRemove.OrderByDescending(m => m.InstallOrder).ToList();

            GameState now = engine.ReadGameState(null);
            change.After = engine.ReadGameStateWithout(change.ToRemove);
            change.After.Include(change.ToInstall.Select(s => s.Mod));
            change.Missing = change.ToInstall
                .SelectMany(s => Requirements.FindMissing(s.Mod.Needs, change.After).Select(m => s.Mod.Name + ": " + m)).ToList();
            change.Broken = change.ToRemove.Count == 0 ? new List<string>()
                : engine.Mods.Where(m => m.IsInstalled() && !change.ToRemove.Contains(m) && !change.ToInstall.Any(s => s.Replaces == m)
                    && Requirements.FindMissing(m.Needs, change.After).Count > Requirements.FindMissing(m.Needs, now).Count)
                    .Select(m => m.Name).ToList();
            return change;
        }
    }
}
