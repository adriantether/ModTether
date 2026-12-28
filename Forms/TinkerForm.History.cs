using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    // The History page: what was changed at each save, and which settings are changed the most.
    public partial class TinkerForm
    {
        private const int MostToList = 300;
        private const int ListedOneByOne = 3; // A rig or quality set that changed more than this gets a single line.

        private readonly SettingsHistory _history;
        // What a rig or quality set filled in, so that saving it isn't counted as the user's own changes.
        private readonly Dictionary<GameSetting, (ChangeSource Source, string Name, string[] Values)> _filledIn
            = new Dictionary<GameSetting, (ChangeSource Source, string Name, string[] Values)>();
        private int _mostTimes = 1;

        /// <summary>Changes many settings at once, and remembers where they came from until they're saved.</summary>
        private void FillIn(ChangeSource source, string name, Action change)
        {
            Dictionary<GameSetting, string[]> before = GameSettings.All.ToDictionary(s => s, ValuesNow);
            change();
            foreach (GameSetting setting in GameSettings.All.Where(s => !SettingsHistory.AreSame(before[s], ValuesNow(s))))
                _filledIn[setting] = (source, name, ValuesNow(setting));
        }

        private string[] ValuesNow(GameSetting setting)
        {
            return setting.Keys.Select(_config.Get).ToArray();
        }

        private (ChangeSource Source, string Name) SourceOf(GameSetting setting)
        {
            // If it's different by now, the user changed it again before saving.
            return _filledIn.TryGetValue(setting, out var filled) && SettingsHistory.AreSame(filled.Values, ValuesNow(setting))
                ? (filled.Source, filled.Name) : (ChangeSource.You, null);
        }

        /// <summary>Does something that writes to the files, and records what it changed.</summary>
        private void Remember(ChangeSource source, string name, Action write)
        {
            Dictionary<GameSetting, string[]> before = SettingsHistory.Snapshot(_config);
            write();
            _history.Record(before, _config, source, name);
            _filledIn.Clear();
        }

        // ---------------------------------------------------------------- showing

        private void ShowHistory()
        {
            List<HistoryEntry> entries = _history.Load();
            List<SettingUse> uses = SettingsHistory.Count(entries);
            foreach (SettingRows page in Pages().Values)
                page.ShowNotes(s => uses.FirstOrDefault(u => u.Setting == s)?.Note() ?? "");

            _mostTimes = Math.Max(1, uses.Count == 0 ? 1 : uses[0].Times);
            listMost.BeginUpdate();
            listMost.Items.Clear();
            foreach (SettingUse use in uses)
            {
                listMost.Items.Add(new ListViewItem(new[]
                {
                    use.Setting.Title, use.Times.ToString(), use.PutBack == 0 ? "" : use.PutBack == 1 ? "Once" : use.PutBack == 2 ? "Twice" : use.PutBack + " times",
                    use.LastText() + ", " + SettingsHistory.DateText(use.LastWhen)
                }) { Tag = use, ForeColor = _theme.Text, ToolTipText = use.Setting.Page + " page, under " + use.Setting.Group });
            }
            listMost.EndUpdate();

            listRecent.BeginUpdate();
            listRecent.Items.Clear();
            foreach (HistoryEntry entry in Enumerable.Reverse(entries))
            {
                string when = entry.When.ToString(entry.When.Year == DateTime.Today.Year ? "d MMM, HH:mm" : "d MMM yyyy");
                if (entry.Source != ChangeSource.You && entry.Changes.Count > ListedOneByOne)
                {
                    listRecent.Items.Add(new ListViewItem(new[] { when, entry.Changes.Count + " settings", "", "", entry.SourceText() })
                        { ForeColor = _theme.Muted, ToolTipText = Names(entry) });
                }
                else
                {
                    foreach (HistoryChange change in entry.Changes)
                    {
                        GameSetting setting = change.Find();
                        listRecent.Items.Add(new ListViewItem(new[]
                            { when, setting.Title, setting.Describe(change.From), setting.Describe(change.To), entry.SourceText() })
                            { Tag = change, ForeColor = entry.Source == ChangeSource.You ? _theme.Text : _theme.Muted });
                    }
                }
                if (listRecent.Items.Count >= MostToList)
                    break;
            }
            listRecent.EndUpdate();

            lblMost.Text = entries.Count == 0 ? "Nothing yet. Each time you press Save, what you changed is added here."
                : uses.Count == 0 ? "You haven't changed any settings by hand yet, only with rigs, quality sets or undo."
                : "The settings you change the most. Rigs and quality sets don't count.";
            btnClearHistory.Enabled = entries.Count > 0;
            ShowHistoryButtons();
        }

        private static string Names(HistoryEntry entry)
        {
            const int most = 12;
            string names = string.Join(Environment.NewLine, entry.Changes.Take(most).Select(c => c.Find().Title));
            return entry.Changes.Count <= most ? names : names + Environment.NewLine + "and " + (entry.Changes.Count - most) + " more";
        }

        private HistoryChange PickedChange
        {
            get { return listRecent.SelectedItems.Count > 0 ? listRecent.SelectedItems[0].Tag as HistoryChange : null; }
        }

        private void ShowHistoryButtons()
        {
            btnPutBack.Enabled = PickedChange != null;
        }

        private void listRecent_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowHistoryButtons();
        }

        // ---------------------------------------------------------------- buttons

        private void btnPutBack_Click(object sender, EventArgs e)
        {
            HistoryChange change = PickedChange;
            GameSetting setting = change?.Find();
            if (setting == null)
                return;
            string value = setting.Describe(change.From);
            if (setting.Matches(change.From, _config.Get))
            {
                Tell(setting.Title + " is already " + value + ".");
                return;
            }
            // The file could have been edited by hand.
            if (change.From.Where((v, i) => !setting.Accepts(setting.Keys[i], v)).Any())
            {
                Tell("The app doesn't know the value " + setting.Title + " had before, so it can't put it back.");
                return;
            }
            Put(setting, change.From);
            _filledIn.Remove(setting);
            ShowEverything();
            Tell(HasChanges ? setting.Title + " is back to " + value + ". Press Save to use it in the game." : setting.Title + " is back to " + value + ".");
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            if (!Ask("Clear the history, and the notes under the settings? This can't be undone."
                + Lines + "The game's settings and their backups stay as they are."))
                return;
            Attempt("The history could not be cleared.", _history.Clear);
            ShowHistory();
        }

        // ---------------------------------------------------------------- drawing

        private void listMost_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
            if (e.ColumnIndex != colMostTimes.Index || !(e.Item.Tag is SettingUse use))
                return;
            // A bar beside the number, the longest for the most changed.
            int left = e.Bounds.Left + TextRenderer.MeasureText("000", listMost.Font).Width;
            int room = e.Bounds.Right - 10 - left;
            int height = Math.Max(4, e.Bounds.Height / 3);
            if (room < 10)
                return;
            using (var bar = new SolidBrush(e.Item.Selected ? _theme.SelectionText : _theme.ChangedColor))
                e.Graphics.FillRectangle(bar, left, e.Bounds.Top + (e.Bounds.Height - height) / 2, Math.Max(3, room * use.Times / _mostTimes), height);
        }

        private void listMost_Resize(object sender, EventArgs e)
        {
            int width = listMost.Width - SystemInformation.VerticalScrollBarWidth - 4;
            colMostLast.Width = Math.Max(160, width - colMostSetting.Width - colMostTimes.Width - colMostBack.Width);
        }

        private void listRecent_Resize(object sender, EventArgs e)
        {
            int width = listRecent.Width - SystemInformation.VerticalScrollBarWidth - 4;
            colRecentBy.Width = Math.Max(90, width - colRecentWhen.Width - colRecentSetting.Width - colRecentFrom.Width - colRecentTo.Width);
        }
    }
}
