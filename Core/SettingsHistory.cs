using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ModTether.Core
{
    /// <summary>What made a change: the user on one of Tinker's pages, a whole set of settings at once, or going back.</summary>
    public enum ChangeSource { You, Quality, Rig, Undo }

    /// <summary>One setting going from one value to another. The values are as they are in the ini files, one for each of the setting's keys.</summary>
    public class HistoryChange
    {
        /// <summary>The setting's first key, such as Display/iShadowMapResolution, as its title may be reworded one day.</summary>
        public string Setting { get; set; }
        public string[] From { get; set; }
        public string[] To { get; set; }

        /// <summary>The setting in Tinker's list, or null if it isn't there any more.</summary>
        public GameSetting Find()
        {
            GameSetting setting = GameSettings.All.FirstOrDefault(s => SettingsHistory.IdOf(s) == Setting);
            return setting != null && From?.Length == setting.Keys.Length && To?.Length == setting.Keys.Length ? setting : null;
        }
    }

    /// <summary>Everything that one save changed.</summary>
    public class HistoryEntry
    {
        public DateTime When { get; set; }
        public ChangeSource Source { get; set; }
        /// <summary>The name of the rig or quality set.</summary>
        public string Name { get; set; }
        public List<HistoryChange> Changes { get; set; }

        public string SourceText()
        {
            return Source == ChangeSource.You ? "You" : Source == ChangeSource.Undo ? "Undo" : Source + ": " + Name;
        }
    }

    /// <summary>How often the user changed one setting by hand.</summary>
    public class SettingUse
    {
        public GameSetting Setting;
        public int Times;
        /// <summary>How many of those didn't last: the next change, or an undo, went back to the value from before.</summary>
        public int PutBack;
        public HistoryChange Last;
        public DateTime LastWhen;
        public bool UndoneSince;

        public string LastText()
        {
            return Setting.Describe(Last.From) + " to " + Setting.Describe(Last.To);
        }

        /// <summary>The line under the setting in Tinker.</summary>
        public string Note()
        {
            string last = LastText() + ", " + SettingsHistory.DateText(LastWhen) + (UndoneSince ? ", undone since" : "") + ".";
            return Times == 1 ? "You've changed this once: " + last : "You've changed this " + (Times == 2 ? "twice" : Times + " times") + ". Last: " + last;
        }
    }

    /// <summary>
    /// Remembers what changed at each save, in a file next to the backups of the game's ini files. It never leaves this PC.
    /// </summary>
    public class SettingsHistory
    {
        private const int EntriesToKeep = 500;
        private readonly string _path;

        public SettingsHistory(GameConfig config)
        {
            _path = Path.Combine(config.BackupFolder, "history.json");
        }

        internal static string IdOf(GameSetting setting)
        {
            return setting.Keys[0].Id;
        }

        /// <summary>The value of every setting, as it is in the files. Take this before saving, for Record to compare with.</summary>
        public static Dictionary<GameSetting, string[]> Snapshot(GameConfig config)
        {
            return GameSettings.All.ToDictionary(s => s, s => s.Keys.Select(config.GetSaved).ToArray());
        }

        public static bool AreSame(string[] a, string[] b)
        {
            return a.Length == b.Length && !a.Where((v, i) => !GameConfig.SameValue(v, b[i])).Any();
        }

        /// <summary>Records what is different in the files since the snapshot.</summary>
        public void Record(Dictionary<GameSetting, string[]> before, GameConfig config, ChangeSource source, string name = null)
        {
            Record(before, config, s => (source, name));
        }

        /// <summary>
        /// Records what is different in the files since the snapshot, with an entry for each source if there is more than one.
        /// The game's settings have been saved by now, so a problem with the history is never a reason to stop.
        /// </summary>
        public void Record(Dictionary<GameSetting, string[]> before, GameConfig config, Func<GameSetting, (ChangeSource Source, string Name)> who)
        {
            Dictionary<GameSetting, string[]> now = Snapshot(config);
            List<GameSetting> changed = GameSettings.All.Where(s => !AreSame(before[s], now[s])).ToList();
            if (changed.Count == 0)
                return;
            try
            {
                List<HistoryEntry> entries = Read();
                DateTime when = DateTime.Now;
                foreach (IGrouping<(ChangeSource Source, string Name), GameSetting> group in changed.GroupBy(who).OrderByDescending(g => g.Key.Source))
                {
                    entries.Add(new HistoryEntry
                    {
                        When = when, Source = group.Key.Source, Name = group.Key.Name,
                        Changes = group.Select(s => new HistoryChange { Setting = IdOf(s), From = before[s], To = now[s] }).ToList()
                    });
                }
                JsonStore.Save(_path, entries.Skip(entries.Count - EntriesToKeep).ToList());
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
            }
        }

        /// <summary>Oldest first. Empty if there is no history yet, or it can't be read at the moment.</summary>
        public List<HistoryEntry> Load()
        {
            try
            {
                return Read();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return new List<HistoryEntry>();
            }
        }

        private List<HistoryEntry> Read()
        {
            if (!File.Exists(_path))
                return new List<HistoryEntry>();
            List<HistoryEntry> entries;
            try
            {
                entries = JsonStore.Load<List<HistoryEntry>>(_path) ?? new List<HistoryEntry>();
            }
            catch (JsonException)
            {
                // Damaged. Start again, but keep it in case it can be put right by hand.
                File.Copy(_path, Path.ChangeExtension(_path, ".unreadable.json"), true);
                File.Delete(_path);
                return new List<HistoryEntry>();
            }
            // Settings that a later version no longer has are left out.
            foreach (HistoryEntry entry in entries.Where(e => e?.Changes != null))
                entry.Changes.RemoveAll(c => c?.Find() == null);
            return entries.Where(e => e?.Changes != null && e.Changes.Count > 0).ToList();
        }

        public void Clear()
        {
            File.Delete(_path);
        }

        /// <summary>The settings that were changed by hand, the most changed first. Switching rigs and quality sets doesn't count.</summary>
        public static List<SettingUse> Count(IEnumerable<HistoryEntry> entries)
        {
            var uses = new Dictionary<GameSetting, SettingUse>();
            var open = new Dictionary<GameSetting, HistoryChange>(); // The last change by hand, until something else changes it.
            foreach (HistoryEntry entry in entries)
            {
                foreach (HistoryChange change in entry.Changes)
                {
                    GameSetting setting = change.Find();
                    bool goesBack = open.TryGetValue(setting, out HistoryChange last) && AreSame(change.To, last.From);
                    open.Remove(setting);
                    if (goesBack && (entry.Source == ChangeSource.You || entry.Source == ChangeSource.Undo))
                    {
                        uses[setting].PutBack++;
                        uses[setting].UndoneSince = entry.Source == ChangeSource.Undo;
                    }
                    if (entry.Source != ChangeSource.You)
                        continue;
                    if (!uses.TryGetValue(setting, out SettingUse use))
                        uses[setting] = use = new SettingUse { Setting = setting };
                    use.Times++;
                    use.Last = change;
                    use.LastWhen = entry.When;
                    use.UndoneSince = false;
                    if (!goesBack)
                        open[setting] = change;
                }
            }
            return uses.Values.OrderByDescending(u => u.Times).ThenByDescending(u => u.LastWhen).ToList();
        }

        /// <summary>Such as "today", "12 Dec" or "12 Dec 2025".</summary>
        public static string DateText(DateTime date)
        {
            DateTime today = DateTime.Today;
            return date.Date == today ? "today" : date.Date == today.AddDays(-1) ? "yesterday" : date.ToString(date.Year == today.Year ? "d MMM" : "d MMM yyyy");
        }
    }
}
