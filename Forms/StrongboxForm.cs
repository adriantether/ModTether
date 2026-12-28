using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;
using ModTether.Core.Backups;

namespace ModTether.Forms
{
    /// <summary>
    /// Makes and restores backups. This form only asks and shows: all the work is done by the engine that StrongboxFactory
    /// gives out, in Core\Backups. It asks before every change, and Stop undoes what was done.
    /// </summary>
    public partial class StrongboxForm : Form
    {
        private static readonly int[] Schedules = { 0, 1, 7, 14, 30 };
        private static readonly string[] ScheduleNames = { "Off", "Every day", "Every week", "Every two weeks", "Every month" };
        private static readonly int[] Limits = { 3, 5, 10, 20, 0 };

        private readonly IStrongboxHost _host;
        private readonly Dictionary<string, ThemedCheckBox> _ticks = new Dictionary<string, ThemedCheckBox>();
        private readonly Dictionary<string, PartSize> _sizes = new Dictionary<string, PartSize>();
        private ThemedComboBox _scope, _schedule, _limit;
        private Button _change;
        private OptionRows.Row _folderRow;
        private IStrongbox _box;
        private Theme _theme;
        private WorkControl _work; // The job that is running, or null.
        private BackupProgress _progress = new BackupProgress { Doing = "" };
        private long? _room; // Free on the backup drive.
        private bool _filling;
        private string _seen = ""; // The backup folders there were when the list was last made.
        private int _visit; // Goes up each time the page is opened, so that slow answers for an earlier visit are dropped.

        internal StrongboxForm(Theme theme, IStrongboxHost host)
        {
            _host = host;
            _theme = theme;
            _box = host.CreateStrongbox();
            InitializeComponent();
            FillOptions();
            AppFonts.ApplyTo(this);
        }

        private AppSettings Settings
        {
            get { return _host.Settings; }
        }

        private bool IsWorking
        {
            get { return _work != null; }
        }

        // ---------------------------------------------------------------- opening

        /// <summary>Reads everything afresh. Called each time the page is opened.</summary>
        internal async Task OpenAsync()
        {
            if (IsWorking)
                return;
            int visit = ++_visit;
            _box = _host.CreateStrongbox();
            if (string.IsNullOrEmpty(Settings.BackupFolder))
            {
                Settings.BackupFolder = StrongboxFactory.SuggestFolder(_host.GameFolder);
                _host.SaveSettings();
            }
            _sizes.Clear();
            ShowOptions();
            ShowState();
            if (_box.HasUnfinishedRestore())
                await OfferUndoAsync();
            await ShowBackupsAsync();
            await MeasureAsync(visit);
        }

        /// <summary>Notices backups that were deleted, moved or added in File Explorer while another window was in use.</summary>
        internal async void CatchUp()
        {
            if (IsWorking || _host.IsBusy || FolderNames() == _seen)
                return;
            await ShowBackupsAsync();
            ShowOptions(); // For the free space.
        }

        private string FolderNames()
        {
            try
            {
                return !Directory.Exists(Settings.BackupFolder) ? "" : string.Join("|", Directory.GetDirectories(Settings.BackupFolder));
            }
            catch (Exception)
            {
                return ""; // The drive isn't there at the moment.
            }
        }

        private async Task OfferUndoAsync()
        {
            if (!Confirm("The last restore was cut short, perhaps because the PC was switched off. Your files are part way between the two."
                + Lines + "Put everything back to how it was before that restore?", "Undo it", "Not now", MessageBoxIcon.Warning))
                return;
            if (await RunAsync("Undoing the restore...", (progress, work) =>
            {
                progress.Report(new BackupProgress { Doing = "Undoing the restore", CanStop = false });
                _box.UndoUnfinishedRestore();
                return "The restore was undone.";
            }))
                await _host.ReloadAsync();
        }

        /// <summary>Adds up the sizes, a part at a time, without holding anything up.</summary>
        private async Task MeasureAsync(int visit)
        {
            IStrongbox box = _box;
            foreach (BackupPart part in box.Parts.Where(p => p.Exists).ToList())
            {
                PartSize size = null;
                try
                {
                    size = await Task.Run(() => box.Measure(part, new WorkControl()));
                }
                catch (Exception)
                {
                    // Only the number is missing.
                }
                if (IsDisposed || visit != _visit)
                    return;
                if (size != null)
                    _sizes[part.Id] = size;
                ShowSizes();
            }
        }

        // ---------------------------------------------------------------- what to back up

        private void FillOptions()
        {
            rowsOptions.SuspendLayout();
            rowsOptions.AddHeading("What to back up");
            foreach (BackupPart part in _box.Parts)
            {
                var tick = new ThemedCheckBox { Tag = part.Id };
                tick.CheckedChanged += Option_Changed;
                _ticks.Add(part.Id, tick);
                rowsOptions.AddRow(part.Title, part.Help, tick);
            }
            _scope = rowsOptions.CreateCombo("Leave them out", "Include them");
            rowsOptions.AddRow("Files that came with the game",
                "Steam can download these again, so leaving them out saves a lot of room. Include them if you stay on an older version of the game, as Steam only has the newest.", _scope);

            rowsOptions.AddHeading("Where and when");
            _change = new Button { Text = "Change..." };
            _change.Click += btnChange_Click;
            _folderRow = rowsOptions.AddRow("Backup folder", "", _change);
            _schedule = rowsOptions.CreateCombo(ScheduleNames);
            rowsOptions.AddRow("Regular backups", "ModTether offers one when it is due and the app is open. It always asks first.", _schedule);
            _limit = rowsOptions.CreateCombo(Limits.Select(l => l == 0 ? "All of them" : "The last " + l).ToArray());
            rowsOptions.AddRow("How many to keep", "Older ones are deleted after a new one is made. Ones marked to keep don't count, and your first is marked for you.", _limit);
            foreach (ThemedComboBox combo in new[] { _scope, _schedule, _limit })
                combo.SelectedIndexChanged += Option_Changed;
            rowsOptions.ResumeLayout();
        }

        private void ShowOptions()
        {
            _filling = true;
            foreach (BackupPart part in _box.Parts)
            {
                ThemedCheckBox tick = _ticks[part.Id];
                tick.Enabled = part.Exists;
                tick.Checked = part.Exists && (Settings.BackupParts == null ? !part.IsOptional : Settings.BackupParts.Contains(part.Id));
            }
            _scope.SelectedIndex = Settings.BackupEverything ? 1 : 0;
            _schedule.SelectedIndex = Math.Max(0, Array.IndexOf(Schedules, Settings.BackupEveryDays));
            _limit.SelectedIndex = Math.Max(0, Array.IndexOf(Limits, Settings.BackupsToKeep));
            _folderRow.ShowHelp(Settings.BackupFolder);
            _room = RoomOn(Settings.BackupFolder);
            _filling = false;
            ShowSizes();
        }

        /// <summary>How much is free on the drive the backups go to, or null if it can't be reached.</summary>
        private static long? RoomOn(string folder)
        {
            try
            {
                return new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder))).AvailableFreeSpace;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void ShowSizes()
        {
            foreach (BackupPart part in _box.Parts)
            {
                _ticks[part.Id].Text = !part.Exists ? "Not found" : !_sizes.TryGetValue(part.Id, out PartSize size) ? "Adding up..."
                    : SizeText(Settings.BackupEverything ? size.Everything : size.Added);
            }
            ShowRoom();
        }

        /// <summary>The two numbers beside the buttons: the size of what is ticked, and what is free. Red if it can't fit.</summary>
        private void ShowRoom()
        {
            List<BackupPart> ticked = _box.Parts.Where(p => p.Exists && _ticks[p.Id].Checked).ToList();
            List<PartSize> known = ticked.Where(p => _sizes.ContainsKey(p.Id)).Select(p => _sizes[p.Id]).ToList();
            long size = known.Sum(s => Settings.BackupEverything ? s.Everything : s.Added);
            string drive = Path.GetPathRoot(Path.GetFullPath(Settings.BackupFolder)).TrimEnd('\\');
            lblRoom.Text = "Ticked:  " + (ticked.Count == 0 ? "nothing" : SizeText(size) + (known.Count < ticked.Count ? ", still adding up..." : "")) + Environment.NewLine
                + (_room == null ? drive + " can't be reached" : "Free on " + drive + "  " + SizeText(_room.Value));
            lblRoom.ForeColor = _room == null || size > _room.Value ? _theme.Missing : _theme.Text;
        }

        private void Option_Changed(object sender, EventArgs e)
        {
            if (_filling)
                return;
            // A part that isn't on this PC at the moment keeps the choice it had.
            List<string> before = Settings.BackupParts ?? _box.Parts.Where(p => !p.IsOptional).Select(p => p.Id).ToList();
            Settings.BackupParts = _box.Parts.Where(p => p.Exists ? _ticks[p.Id].Checked : before.Contains(p.Id)).Select(p => p.Id).ToList();
            Settings.BackupEverything = _scope.SelectedIndex == 1;
            Settings.BackupEveryDays = Schedules[Math.Max(0, _schedule.SelectedIndex)];
            Settings.BackupsToKeep = Limits[Math.Max(0, _limit.SelectedIndex)];
            _host.SaveSettings();
            ShowSizes();
            ShowState();
        }

        private async void btnChange_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog { Description = "Choose a folder to keep the backups in. Another drive than the game's is best." })
            {
                if (Directory.Exists(Settings.BackupFolder))
                    dialog.SelectedPath = Settings.BackupFolder;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                string folder = dialog.SelectedPath;
                // A drive or a folder with other things in it gets one of our own.
                if (_box.List(folder).Count == 0 && Directory.GetFileSystemEntries(folder).Length > 0)
                    folder = Path.Combine(folder, "ModTether backups");
                Settings.BackupFolder = folder;
            }
            _host.SaveSettings();
            ShowOptions();
            await ShowBackupsAsync();
        }

        // ---------------------------------------------------------------- backing up

        private async void btnBackUp_Click(object sender, EventArgs e)
        {
            await BackUpAsync("By hand", "");
        }

        /// <summary>Called when a regular backup is due.</summary>
        internal async Task OfferDueAsync(Backup last)
        {
            string name = ScheduleNames[Math.Max(0, Array.IndexOf(Schedules, Settings.BackupEveryDays))];
            bool done = await BackUpAsync(name, "It's time for a backup (" + name.ToLower() + "). "
                + (last == null ? "There isn't one yet." : "The last one was on " + last.When.ToString("d MMMM, HH:mm") + ".") + Lines);
            if (done || IsDisposed)
                return;
            Settings.BackupRefusedOn = DateTime.Today;
            _host.SaveSettings();
        }

        private async Task<bool> BackUpAsync(string reason, string opening)
        {
            if (IsWorking || _host.IsBusy)
                return false;
            var request = new BackupRequest
            {
                Folder = Settings.BackupFolder, Everything = Settings.BackupEverything, Reason = reason,
                PartIds = _box.Parts.Where(p => p.Exists && _ticks[p.Id].Checked).Select(p => p.Id).ToList()
            };
            BackupPlan plan = null;
            var old = new List<Backup>();
            int limit = Settings.BackupsToKeep;
            if (!await RunAsync("Looking through the files...", (progress, work) =>
            {
                progress.Report(new BackupProgress { Doing = "Looking through the files" });
                plan = _box.PlanBackup(request, work);
                // The first backup is marked to keep, so it doesn't push another out.
                List<Backup> there = _box.List(request.Folder);
                old = limit <= 0 || there.Count == 0 ? new List<Backup>() : there.Where(b => !b.Keep).Skip(limit - 1).ToList();
                return "";
            }))
                return false;

            if (plan.Files == 0)
            {
                Tell("There are no files in what you ticked, so there is nothing to back up.");
                return false;
            }
            if (!plan.Fits)
            {
                Tell("There isn't enough room for this backup. It needs " + SizeText(plan.BytesToCopy) + ", and there is " + SizeText(plan.Room.Value) + " free."
                    + Lines + "Choose another drive, untick something, or delete an old backup.", MessageBoxIcon.Warning);
                return false;
            }
            string text = opening + "Back this up?" + Environment.NewLine
                + string.Join(Environment.NewLine, _box.Parts.Where(p => request.PartIds.Contains(p.Id)).Select(p => "  -  " + p.Title)) + Lines
                + "To:  " + request.Folder + Environment.NewLine
                + "Size:  " + SizeText(plan.Bytes) + " in " + FileCount(plan.Files) + ""
                + (plan.BytesToCopy < plan.Bytes ? Environment.NewLine + "Room it takes:  " + SizeText(plan.BytesToCopy) + ", as the rest hasn't changed since an earlier backup" : "")
                + (plan.Room == null ? "" : Environment.NewLine + "Free on that drive:  " + SizeText(plan.Room.Value))
                + (old.Count == 0 ? "" : Lines + "Afterwards " + (old.Count == 1 ? "this old one is" : "these old ones are") + " deleted, to keep the last " + limit + ":" + Environment.NewLine
                    + string.Join(Environment.NewLine, old.Take(6).Select(b => "  -  " + DateText(b))) + (old.Count > 6 ? Environment.NewLine + "  -  and " + (old.Count - 6) + " more" : ""));
            if (!Confirm(text, "Go ahead", "Cancel"))
                return false;

            Backup made = null;
            bool finished = await RunAsync("Backing up...", (progress, work) =>
            {
                made = _box.BackUp(request, progress, work);
                progress.Report(new BackupProgress { Doing = "Tidying up", CanStop = false });
                foreach (Backup backup in old)
                {
                    try
                    {
                        _box.Delete(backup);
                    }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                    {
                        // The new one is safe, which is what matters. It goes next time.
                    }
                }
                return "Backed up " + FileCount(made.Files) + ".";
            });
            await ShowBackupsAsync();
            ShowOptions();
            if (!finished)
                return false;
            Tell("Your backup is made, and every copy was checked." + Lines + FileCount(made.Files) + ", " + SizeText(made.Bytes) + Environment.NewLine
                + "Fingerprint: " + made.ShortFingerprint()
                + (made.Keep ? Lines + "It's your first one, so it is marked to keep." : "") + ProblemText(made));
            return true;
        }

        private static string ProblemText(Backup backup)
        {
            return backup.Problems.Count == 0 ? "" : Lines + "These couldn't be read, and are not in it:" + Environment.NewLine
                + string.Join(Environment.NewLine, backup.Problems.Take(6)) + (backup.Problems.Count > 6 ? Environment.NewLine + "and " + (backup.Problems.Count - 6) + " more" : "");
        }

        // ---------------------------------------------------------------- the list of backups

        private async Task ShowBackupsAsync()
        {
            IStrongbox box = _box;
            string folder = Settings.BackupFolder;
            _seen = FolderNames();
            var backups = new List<KeyValuePair<Backup, BackupMatch>>();
            try
            {
                backups = await Task.Run(() => box.List(folder).Select(b => new KeyValuePair<Backup, BackupMatch>(b, box.Match(b))).ToList());
            }
            catch (Exception)
            {
                // The drive isn't there. The page says so by its folder.
            }
            if (IsDisposed)
                return;
            string picked = Picked?.GetFolder();
            listBackups.BeginUpdate();
            listBackups.Items.Clear();
            foreach (KeyValuePair<Backup, BackupMatch> pair in backups)
            {
                Backup backup = pair.Key;
                listBackups.Items.Add(new ListViewItem(new[]
                {
                    DateText(backup), WhatIsIn(backup), SizeText(backup.Bytes),
                    backup.Reason + (backup.Keep ? ", kept" : ""),
                    (pair.Value == BackupMatch.Same ? "Matches the log" : pair.Value == BackupMatch.NotLogged ? "Not in the log" : "CHANGED")
                })
                {
                    Tag = pair, Selected = backup.GetFolder() == picked,
                    ForeColor = pair.Value == BackupMatch.Same ? _theme.Text : pair.Value == BackupMatch.NotLogged ? _theme.Waiting : _theme.Missing,
                    ToolTipText = string.Join(Environment.NewLine, box.Parts.Where(p => backup.PartIds.Contains(p.Id)).Select(p => p.Title)) + Lines + FileCount(backup.Files) + ". Takes " + SizeText(backup.NewBytes) + " by itself. Fingerprint " + backup.ShortFingerprint()
                });
            }
            listBackups.EndUpdate();
            tabBackups.Text = "Your backups" + (backups.Count == 0 ? "" : " (" + backups.Count + ")");
            lblBackups.Text = backups.Count == 0 ? "No backups in this folder yet." : "Choose a backup to restore it. Every one is an ordinary folder, so you can also look inside.";
            ShowState();
        }

        /// <summary>Short enough for the list. The tooltip has all of them.</summary>
        private string WhatIsIn(Backup backup)
        {
            List<BackupPart> missing = _box.Parts.Where(p => !backup.PartIds.Contains(p.Id)).ToList();
            return missing.Count == 0 ? "All of it" : missing.Count == 1 ? "All but " + missing[0].Title.ToLower()
                : string.Join(", ", _box.Parts.Where(p => backup.PartIds.Contains(p.Id)).Select(p => p.Title));
        }

        private Backup Picked
        {
            get { return listBackups.SelectedItems.Count == 0 ? null : ((KeyValuePair<Backup, BackupMatch>)listBackups.SelectedItems[0].Tag).Key; }
        }

        private BackupMatch PickedMatch
        {
            get { return ((KeyValuePair<Backup, BackupMatch>)listBackups.SelectedItems[0].Tag).Value; }
        }

        private void listBackups_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowState();
        }

        private void listBackups_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listBackups_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listBackups_Resize(object sender, EventArgs e)
        {
            int width = listBackups.Width - SystemInformation.VerticalScrollBarWidth - 4;
            colWhat.Width = Math.Max(140, width - colMade.Width - colSize.Width - colWhy.Width - colMatch.Width);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            string folder = Picked?.GetFolder() ?? Settings.BackupFolder;
            Attempt("The folder could not be opened.", () => Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true })?.Dispose());
        }

        private async void btnKeep_Click(object sender, EventArgs e)
        {
            Backup backup = Picked;
            if (backup == null)
                return;
            Attempt("That could not be saved.", () => _box.SetKeep(backup, !backup.Keep));
            await ShowBackupsAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            Backup backup = Picked;
            if (backup == null || !Confirm("Delete the backup from " + DateText(backup) + "?" + Lines
                + "This can't be undone. Your game and the other backups stay as they are." + (backup.Keep ? Lines + "This one is marked to keep." : ""), "Delete it", "Cancel", MessageBoxIcon.Warning))
                return;
            await RunAsync("Deleting the backup...", (progress, work) =>
            {
                progress.Report(new BackupProgress { Doing = "Deleting the backup", CanStop = false });
                _box.Delete(backup);
                return "The backup was deleted.";
            });
            await ShowBackupsAsync();
            ShowOptions();
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            Backup backup = Picked;
            if (backup == null || !Confirm("Check the backup from " + DateText(backup) + "?" + Lines + "Every file in it is read and compared with its checksum. "
                + "That is " + SizeText(backup.Bytes) + ", so it can take a while. Nothing is changed.", "Go ahead", "Cancel"))
                return;
            List<string> wrong = null;
            if (!await RunAsync("Checking the backup...", (progress, work) =>
            {
                wrong = _box.Verify(backup, progress, work);
                return "The backup was checked.";
            }))
                return;
            if (wrong.Count == 0)
                Tell("This backup is good. " + FileCount(backup.Files) + " checked, and all just as they were when it was made." + Lines + "Fingerprint: " + backup.ShortFingerprint());
            else
                Tell("Something is wrong with this backup, so don't rely on it:" + Lines + string.Join(Environment.NewLine, wrong.Take(10))
                    + (wrong.Count > 10 ? Environment.NewLine + "and " + (wrong.Count - 10) + " more" : ""), MessageBoxIcon.Warning);
        }

        // ---------------------------------------------------------------- restoring

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            Backup backup = Picked;
            if (backup == null || IsWorking || _host.IsBusy)
                return;
            if (!Directory.Exists(backup.GetFolder()))
            {
                Tell("This backup isn't there any more. It may have been moved or deleted.");
                await ShowBackupsAsync();
                return;
            }
            if (PickedMatch == BackupMatch.Different)
            {
                Tell("This isn't the backup that was made on that date. Its contents don't match the fingerprint in the log, so it can't be restored.", MessageBoxIcon.Warning);
                return;
            }
            if (GameLocator.IsGameRunning())
            {
                Tell("Please close Fallout 4 first. Its files can't be changed while it is running.");
                return;
            }
            List<string> ids;
            using (var form = new RestoreForm(backup, DateText(backup), PickedMatch == BackupMatch.NotLogged, _box.Parts, _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                ids = form.GetPartIds();
            }

            RestorePlan plan = null;
            if (!await RunAsync("Comparing the backup with what you have now...", (progress, work) =>
            {
                progress.Report(new BackupProgress { Doing = "Comparing the backup with what you have now" });
                plan = _box.PlanRestore(backup, ids, work);
                return "";
            }))
                return;
            if (plan.FilesToPutBack == 0 && plan.FilesToTakeOut == 0)
            {
                Tell("Nothing has changed since this backup, so there is nothing to restore.");
                return;
            }
            if (!Confirm("Restore the backup from " + DateText(backup) + "?" + Lines
                + "Put back:  " + FileCount(plan.FilesToPutBack) + ", " + SizeText(plan.Bytes) + Environment.NewLine
                + "Take out:  " + FileCount(plan.FilesToTakeOut) + " added to the game since" + Environment.NewLine
                + "Leave alone:  " + FileCount(plan.Same) + " that haven't changed" + Lines
                + "First the backup is checked, and what you have now is backed up. If anything goes wrong, or you press Stop, it all goes back to how it is now.",
                "Go ahead", "Cancel", MessageBoxIcon.Warning))
                return;
            if (GameLocator.IsGameRunning())
            {
                Tell("Please close Fallout 4 first. Nothing was changed.");
                return;
            }

            RestoreResult result = null;
            bool finished = await RunAsync("Restoring...", (progress, work) =>
            {
                result = _box.Restore(plan, progress, work);
                return "The backup was restored.";
            });
            await _host.ReloadAsync();
            await ShowBackupsAsync();
            if (_box.HasUnfinishedRestore())
                await OfferUndoAsync();
            else if (finished)
            {
                Tell("Your backup is restored." + Lines + FileCount(result.PutBack) + " put back, and " + result.TakenOut.ToString("N0") + " taken out."
                    + (result.Before == null ? "" : Lines + "If you change your mind, the way things were before is in the list too: " + DateText(result.Before) + ", Before a restore."));
            }
            ShowOptions();
        }

        // ---------------------------------------------------------------- working and stopping

        private async Task<bool> RunAsync(string status, Func<IProgress<BackupProgress>, WorkControl, string> job)
        {
            if (IsWorking || _host.IsBusy)
                return false;
            var work = new WorkControl();
            _work = work;
            _progress = new BackupProgress { Doing = status.TrimEnd('.') };
            ShowState();
            var progress = new Progress<BackupProgress>(p =>
            {
                if (IsDisposed || _work != work)
                    return;
                _progress = p;
                ShowProgress();
            });
            try
            {
                return await _host.WorkAsync(status, () => job(progress, work));
            }
            finally
            {
                _work = null;
                if (!IsDisposed)
                    ShowState();
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            AskToStop();
        }

        /// <summary>Holds the job still while asking whether to stop it. Also used when the window is being closed.</summary>
        internal void AskToStop()
        {
            WorkControl work = _work;
            if (work == null || !_progress.CanStop)
                return;
            work.Pause();
            if (Confirm("It's paused. Do you want to stop?" + Lines + "Stopping undoes everything it has done so far, so it will be as if it never started.",
                "Stop and undo", "Carry on"))
                work.Stop();
            else
                work.CarryOn();
        }

        private void ShowProgress()
        {
            lblProgress.Text = _progress.Doing + (_progress.Total > 0 ? ":  " + _progress.Percent + "%  (" + SizeText(_progress.Done) + " of " + SizeText(_progress.Total) + ")" : "...");
            btnStop.Enabled = _progress.CanStop;
            pnlBar.Invalidate();
        }

        private void pnlBar_Paint(object sender, PaintEventArgs e)
        {
            Rectangle bar = pnlBar.ClientRectangle;
            using (var back = new SolidBrush(_theme.Surface))
            using (var done = new SolidBrush(_theme.Selection))
            using (var edge = new Pen(_theme.Border))
            {
                e.Graphics.FillRectangle(back, bar);
                e.Graphics.FillRectangle(done, 0, 0, bar.Width * _progress.Percent / 100, bar.Height);
                e.Graphics.DrawRectangle(edge, 0, 0, bar.Width - 1, bar.Height - 1);
            }
        }

        private void ShowState()
        {
            bool free = !IsWorking;
            pnlProgress.Visible = IsWorking;
            btnBackUp.Enabled = free && _ticks.Values.Any(t => t.Enabled && t.Checked);
            rowsOptions.Enabled = free;
            listBackups.Enabled = free;
            Backup picked = Picked;
            btnRestore.Enabled = btnCheck.Enabled = btnKeep.Enabled = btnDelete.Enabled = free && picked != null;
            btnOpen.Enabled = free && (picked != null || Directory.Exists(Settings.BackupFolder));
            btnKeep.Text = picked != null && picked.Keep ? "Don't keep" : "Keep";
            ShowProgress();

            string notice = "";
            string game = _host.GameFolder;
            if (free && !string.IsNullOrEmpty(game) && !string.IsNullOrEmpty(Settings.BackupFolder)
                && string.Equals(Path.GetPathRoot(Path.GetFullPath(game)), Path.GetPathRoot(Path.GetFullPath(Settings.BackupFolder)), StringComparison.OrdinalIgnoreCase))
                notice = "The backups are on the same drive as the game. If that drive fails, you lose both, so another one is safer.";
            lblNotice.Text = notice;
            lblNotice.Visible = notice != "";
        }

        // ---------------------------------------------------------------- looks and messages

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            foreach (TabPage page in tabsStrongbox.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                theme.Apply(page); // Pages that haven't been opened yet aren't reached from the form.
            }
            rowsOptions.UseTheme(theme);
            pnlHeader.BackColor = lblTitle.BackColor = lblAbout.BackColor = theme.Header;
            lblTitle.ForeColor = theme.HeaderTitle;
            lblAbout.ForeColor = theme.HeaderText;
            AppFonts.SetHeading(lblTitle, 16);
            lblBackups.ForeColor = theme.Muted;
            if (!string.IsNullOrEmpty(Settings.BackupFolder))
                ShowRoom(); // For its colour.
            lblNotice.BackColor = theme.NoticeBack;
            lblNotice.ForeColor = theme.NoticeText;
            foreach (ListViewItem item in listBackups.Items)
            {
                BackupMatch match = ((KeyValuePair<Backup, BackupMatch>)item.Tag).Value;
                item.ForeColor = match == BackupMatch.Same ? theme.Text : match == BackupMatch.NotLogged ? theme.Waiting : theme.Missing;
            }
        }

        private void tabsStrongbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBackups.Invalidate(true); // Its headings, if the theme changed while it was out of sight.
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate(); // The rivets on the right have to move with the edge.
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (lblNotice != null)
                lblNotice.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 8), 0); // Wraps instead of running off the edge.
            base.OnLayout(levent);
        }

        internal static string DateText(Backup backup)
        {
            return backup.When.ToString(backup.When.Year == DateTime.Today.Year ? "d MMM, HH:mm" : "d MMM yyyy, HH:mm");
        }

        internal static string SizeText(long bytes)
        {
            const double kilo = 1024, mega = kilo * 1024, giga = mega * 1024;
            return bytes >= giga ? (bytes / giga).ToString("0.0") + " GB" : bytes >= mega ? (bytes / mega).ToString("0.0") + " MB"
                : bytes <= 0 ? "0 KB" : Math.Max(1, Math.Round(bytes / kilo)) + " KB";
        }

        private static string FileCount(int number)
        {
            return number.ToString("N0") + (number == 1 ? " file" : " files");
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        private bool Confirm(string text, string go, string cancel, MessageBoxIcon icon = MessageBoxIcon.Question)
        {
            return ThemedMessage.Confirm(this, text, Text, go, cancel, icon);
        }

        private void Tell(string text, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            ThemedMessage.Show(this, text, Text, MessageBoxButtons.OK, icon);
        }

        private void Attempt(string problem, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Tell(problem + Lines + ex.Message, MessageBoxIcon.Error);
            }
        }
    }
}
