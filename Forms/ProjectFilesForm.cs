using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>Shows what is in a project, archives included, and opens each file in the right tool. All the work is done by the IWorkshop it is given.</summary>
    public partial class ProjectFilesForm : Form
    {
        private const string Everything = "Everything";

        private readonly IWorkshop _workshop;
        private readonly IWorkshopHost _host;
        private readonly ModProject _project;
        private readonly Theme _theme;
        private List<ProjectFile> _files = new List<ProjectFile>();
        private List<ProjectFile> _shown = new List<ProjectFile>();
        private bool _working;
        private bool _filling;
        private int _reading; // Counts the times the files were read, so that only the latest is shown.

        internal ProjectFilesForm(IWorkshop workshop, IWorkshopHost host, ModProject project, Theme theme)
        {
            _workshop = workshop;
            _host = host;
            _project = project;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblTitle.Text = project.Details.Name;
            lblAbout.Text = "What's in your mod, and the files you're working with";
            ApplyTheme();
            ShowFile();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
        }

        /// <summary>Reads the files when the window opens, and again when the user comes back from another program.</summary>
        protected override async void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (_working)
                return;
            if (_reading == 0)
            {
                await WorkAsync("Reading the files...", ReadAsync);
                return;
            }
            try
            {
                await ReadAsync(); // Quietly, as nothing may have changed.
            }
            catch (WorkshopException)
            {
                // Being written by another program, most likely. The next look will do.
            }
        }

        // ---------------------------------------------------------------- showing

        private async Task ReadAsync()
        {
            int reading = ++_reading;
            List<ProjectFile> files = await Task.Run(() => _workshop.LoadFiles(_project));
            if (IsDisposed || reading != _reading)
                return;
            bool isSame = files.Count == _files.Count && files.Zip(_files, (a, b) => a.Name == b.Name && a.Path == b.Path && a.Size == b.Size && a.Place == b.Place).All(s => s);
            if (isSame && files.Count > 0)
                return;
            _files = files;
            FillKinds();
            ShowFiles();
        }

        private void FillKinds()
        {
            string chosen = (cboKind.SelectedItem as KindChoice)?.Name ?? Everything;
            _filling = true;
            cboKind.Items.Clear();
            cboKind.Items.Add(new KindChoice { Name = Everything, Count = _files.Count });
            foreach (IGrouping<string, ProjectFile> kind in _files.GroupBy(f => f.Kind).OrderBy(g => g.Key))
                cboKind.Items.Add(new KindChoice { Name = kind.Key, Count = kind.Count() });
            cboKind.SelectedItem = cboKind.Items.Cast<KindChoice>().FirstOrDefault(k => k.Name == chosen) ?? cboKind.Items[0];
            _filling = false;
        }

        private class KindChoice
        {
            public string Name;
            public int Count;

            public override string ToString()
            {
                return Name + " (" + Count.ToString("N0") + ")";
            }
        }

        private void ShowFiles()
        {
            var selected = new HashSet<string>(Selected.Select(KeyOf));
            string kind = (cboKind.SelectedItem as KindChoice)?.Name ?? Everything;
            string find = txtFind.Text.Trim();
            List<ProjectFile> shown = _files.Where(f => (kind == Everything || f.Kind == kind) && f.Name.IndexOf(find, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            listFiles.BeginUpdate();
            listFiles.SelectedIndices.Clear(); // While the old files are still there, as the list asks for them.
            listFiles.VirtualListSize = 0;
            _shown = shown;
            listFiles.VirtualListSize = _shown.Count;
            for (int i = 0; selected.Count > 0 && i < _shown.Count; i++)
            {
                if (selected.Contains(KeyOf(_shown[i])))
                    listFiles.SelectedIndices.Add(i);
            }
            listFiles.EndUpdate();
            listFiles.Invalidate();
            lblEmpty.Text = _files.Count == 0
                ? "There's nothing in here yet." + Environment.NewLine + Environment.NewLine + "Put your mod's files in Mod files\\Data in the project's folder. Press Show in folder to go there, or Add from the game to start with one of its own."
                : "None of the files match that.";
            lblEmpty.Visible = _shown.Count == 0;
            listFiles.Visible = _shown.Count > 0;
            FitColumns();
            ShowFile();
        }

        private static string KeyOf(ProjectFile file)
        {
            return file.Path + "|" + file.Name;
        }

        private List<ProjectFile> Selected
        {
            get { return listFiles.SelectedIndices.Cast<int>().Where(i => i < _shown.Count).Select(i => _shown[i]).ToList(); }
        }

        private void ShowFile()
        {
            List<ProjectFile> files = Selected;
            ProjectFile file = files.Count == 1 ? files[0] : null;
            OpeningPlan plan = null;
            try
            {
                plan = file == null ? null : _workshop.PlanOpening(_project, file);
            }
            catch (WorkshopException)
            {
                // Then it just can't be opened.
            }
            btnOpen.Enabled = !_working && plan != null && plan.CanOpen;
            btnTakeOut.Enabled = !_working && files.Any(f => f.Place == FilePlace.InArchive && !f.IsReplaced);
            btnShow.Enabled = !_working && files.Count <= 1;
            btnFromGame.Enabled = !_working;
            cboKind.Enabled = txtFind.Enabled = !_working;
            if (file != null)
            {
                lblFile.Text = string.Join(Environment.NewLine, new[] { file.Name, file.Problem ?? plan?.Text, Explain(file) }.Where(t => !string.IsNullOrEmpty(t)));
            }
            else
                lblFile.Text = files.Count == 0 ? "" : files.Count.ToString("N0") + " files selected, " + Describe(files.Sum(f => f.Size)) + ".";
            if (!_working)
                lblStatus.Text = _files.Count == 0 ? "" : _shown.Count.ToString("N0") + (_shown.Count == _files.Count ? "" : " of " + _files.Count.ToString("N0")) + " files, " + Describe(_shown.Sum(f => f.Size));
        }

        private static string Explain(ProjectFile file)
        {
            if (file.Place == FilePlace.NotInMod)
                return "This is one of your working files. It doesn't go in the mod.";
            if (file.Place != FilePlace.InArchive)
                return null;
            string archive = Path.GetFileName(file.Path);
            return file.IsReplaced ? "There's a copy of it outside " + archive + ", and the game uses that one. Open the copy to change it."
                : "It's inside " + archive + ". Take it out to change it. The game then uses yours in place of the one in there.";
        }

        private static string Describe(long size)
        {
            return size < 1024 ? size + " bytes" : size < 1024 * 1024 ? (size / 1024.0).ToString("N0") + " KB"
                : size < 1024L * 1024 * 1024 ? (size / 1048576.0).ToString("N1") + " MB" : (size / 1073741824.0).ToString("N2") + " GB";
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowFiles();
        }

        private void listFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowFile();
        }

        private void listFiles_VirtualItemsSelectionRangeChanged(object sender, ListViewVirtualItemsSelectionRangeChangedEventArgs e)
        {
            ShowFile(); // Selecting a range with Shift doesn't count as a changed index in a list like this.
        }

        private void listFiles_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            ProjectFile file = _shown[e.ItemIndex];
            string place = file.Place == FilePlace.InArchive ? "In " + Path.GetFileName(file.Path) : file.Place == FilePlace.NotInMod ? "Not in the mod" : "";
            e.Item = new ListViewItem(new[] { file.Name.Replace('/', '\\'), file.Kind, Describe(file.Size), place })
            {
                ForeColor = file.Problem != null ? _theme.Missing : file.IsReplaced || file.Place == FilePlace.NotInMod ? _theme.Muted : _theme.Text
            };
        }

        // ---------------------------------------------------------------- doing things

        private async Task WorkAsync(string status, Func<Task> job)
        {
            _working = true;
            ShowFile();
            lblStatus.Text = status;
            string problem = null;
            try
            {
                await job();
            }
            catch (WorkshopException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            if (problem != null)
                ThemedMessage.Show(this, "That didn't work." + Environment.NewLine + Environment.NewLine + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            _working = false; // Not before the message has gone, or coming back from it would read the files again.
            ShowFile();
        }

        private async void btnOpen_Click(object sender, EventArgs e)
        {
            ProjectFile file = Selected[0];
            if (file.Place == FilePlace.InArchive)
            {
                if (!file.IsReplaced)
                {
                    _working = true; // Coming back from the question shouldn't read the files again.
                    bool goAhead = ThemedMessage.Confirm(this, "This file is inside " + Path.GetFileName(file.Path) + ". Take a copy out and open that?" + Environment.NewLine + Environment.NewLine
                        + "The game uses your copy in place of the one in the archive. The archive stays as it is.", Text, "Take it out", "Cancel");
                    _working = false;
                    if (!goAhead)
                        return;
                    await TakeOutAsync(new List<ProjectFile> { file });
                    if (IsDisposed)
                        return;
                }
                file = CopyOf(file);
                if (file == null)
                    return; // It went wrong, and the user has been told.
                SelectOnly(file);
            }
            await WorkAsync("Opening " + Path.GetFileName(file.Name) + "...", () =>
            {
                _workshop.OpenFile(_project, file);
                return Task.CompletedTask;
            });
        }

        /// <summary>The loose copy of a file in an archive, or null.</summary>
        private ProjectFile CopyOf(ProjectFile file)
        {
            return _files.FirstOrDefault(f => f.Place == FilePlace.Loose && f.Name.Equals(file.Name, StringComparison.OrdinalIgnoreCase));
        }

        private void SelectOnly(ProjectFile file)
        {
            int index = _shown.IndexOf(file);
            if (index < 0)
                return;
            listFiles.SelectedIndices.Clear();
            listFiles.SelectedIndices.Add(index);
            listFiles.EnsureVisible(index);
        }

        private async void btnTakeOut_Click(object sender, EventArgs e)
        {
            await TakeOutAsync(Selected.Where(f => f.Place == FilePlace.InArchive).ToList());
        }

        private async Task TakeOutAsync(List<ProjectFile> files)
        {
            int taken = 0;
            var progress = new Progress<int>(p =>
            {
                if (_working && !IsDisposed)
                    lblStatus.Text = "Taking files out... " + p + "%";
            });
            await WorkAsync("Taking files out...", async () =>
            {
                try
                {
                    taken = await Task.Run(() => _workshop.TakeOut(_project, files, progress));
                }
                finally
                {
                    if (!IsDisposed)
                        await ReadAsync(); // Some may be out even if another one went wrong.
                }
            });
            if (IsDisposed)
                return;
            if (files.Count == 1)
                SelectOnly(CopyOf(files[0])); // It's the one to change from now on.
            if (taken > 0)
                lblStatus.Text = "Took out " + taken.ToString("N0") + (taken == 1 ? " file." : " files.");
        }

        private async void btnFromGame_Click(object sender, EventArgs e)
        {
            _working = true; // Coming back from that window reads the files once, below.
            using (var form = new GameFilesForm(_workshop, _project, _theme))
                form.ShowDialog(this);
            await WorkAsync("Reading the files...", ReadAsync);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ProjectFile file = Selected.FirstOrDefault();
            _host.OpenTarget(file != null ? Path.GetDirectoryName(file.Path) : Path.Combine(_project.GetModFolder(), "Data"));
        }

        private void listFiles_ItemActivate(object sender, EventArgs e)
        {
            btnOpen.PerformClick();
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblEmpty.BackColor = _theme.Surface;
            lblEmpty.Font = new Font(Font.FontFamily, 13);
            lblStatus.ForeColor = _theme.Muted;
        }

        private void listFiles_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listFiles_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listFiles_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The file's name takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int others = listFiles.Columns.Cast<ColumnHeader>().Where(c => c != colName).Sum(c => c.Width);
            int width = Math.Max(200, listFiles.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (colName.Width != width)
                colName.Width = width;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
