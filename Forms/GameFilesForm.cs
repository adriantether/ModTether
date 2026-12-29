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
    /// <summary>Browses the game's own textures, models and so on, and copies them into a project. All the work is done by the IWorkshop it is given.</summary>
    public partial class GameFilesForm : Form
    {
        private const string Everything = "Everything";

        private readonly IWorkshop _workshop;
        private readonly ModProject _project;
        private readonly Theme _theme;
        private readonly HelpLine _help;
        private List<ProjectFile> _files = new List<ProjectFile>();
        private List<ProjectFile> _shown = new List<ProjectFile>();
        private bool _working;

        internal GameFilesForm(IWorkshop workshop, ModProject project, Theme theme)
        {
            _workshop = workshop;
            _project = project;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = "Copied into " + project.Details.Name;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, button => _working ? "ModTether is still busy." : button == btnCopy ? "no file is selected. Click one first." : null, lblOff);
            ApplyTheme();
            ShowState();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            await WorkAsync("Reading the game's archives...", async () =>
            {
                IProgress<int> progress = ProgressOn("Reading the game's archives... "); // Made here, not in the background, or it couldn't touch the window.
                List<ProjectFile> files = await Task.Run(() => _workshop.LoadGameFiles(progress));
                if (IsDisposed)
                    return;
                _files = files;
                cboKind.Items.Add(new KindChoice { Name = Everything, Count = files.Count });
                cboKind.Items.AddRange(KindChoice.For(files).ToArray());
                cboKind.SelectedIndex = 0; // Shows the files too.
            });
            if (!IsDisposed)
                txtFind.Focus();
        }

        // ---------------------------------------------------------------- showing

        private void ShowFiles()
        {
            string kind = (cboKind.SelectedItem as KindChoice)?.Name ?? Everything;
            string[] words = txtFind.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<ProjectFile> shown = _files.Where(f => (kind == Everything || KindChoice.Fits(f, kind)) && words.All(w => f.Name.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            listFiles.BeginUpdate();
            listFiles.SelectedIndices.Clear(); // While the old files are still there, as the list asks for them.
            listFiles.VirtualListSize = 0;
            _shown = shown;
            listFiles.VirtualListSize = _shown.Count;
            listFiles.EndUpdate();
            listFiles.Invalidate();
            FitColumns();
            ShowState();
            _help.Show();
        }

        private List<ProjectFile> Selected
        {
            get { return listFiles.SelectedIndices.Cast<int>().Where(i => i < _shown.Count).Select(i => _shown[i]).Where(f => f.Problem == null).ToList(); }
        }

        private void ShowState()
        {
            List<ProjectFile> selected = Selected;
            btnCopy.Enabled = !_working && selected.Count > 0;
            txtFind.Enabled = cboKind.Enabled = !_working;
            _help.Show();
            lblNote.Text = selected.Count == 1 ? selected[0].Name.Replace('/', '\\') + Environment.NewLine + _workshop.Explain(selected[0])
                : "Keep a copy's name and folder as they are, and your version replaces the game's everywhere it's used. "
                    + "Share only what you've changed, and check the rules of the site you share it on, above all for files from the add-ons.";
            lblNote.ForeColor = selected.Count == 1 ? _theme.Text : _theme.Muted;
            if (_working)
                return;
            lblStatus.Text = selected.Count > 1 ? selected.Count.ToString("N0") + " selected, " + Describe(selected.Sum(f => f.Size))
                : _files.Count == 0 ? "" : _shown.Count.ToString("N0") + (_shown.Count == _files.Count ? "" : " of " + _files.Count.ToString("N0")) + " files";
        }

        /// <summary>What the user can do next.</summary>
        private string WhatNext()
        {
            return _working ? "One moment..."
                : Selected.Count > 0 ? "Next: press Copy to the project. You can then open it from Look inside, and change it."
                : txtFind.Text.Trim() == "" ? "This is everything in the game. Type what you're looking for in Find, such as bloatfly or 10mm pistol."
                : _shown.Count == 0 ? "Nothing in the game has that in its name. Try one short word, as the game may call it something else."
                : "Click a file to see what it is. To pick more than one, hold Ctrl. To change how something looks, choose Texture: colour in the list beside Find.";
        }

        private void btnGuide_Click(object sender, EventArgs e)
        {
            using (var form = new WorkshopGuideForm(_theme, WorkshopGuide.Files))
                form.ShowDialog(this);
        }

        private static string Describe(long size)
        {
            return size < 1024 ? size + " bytes" : size < 1024 * 1024 ? (size / 1024.0).ToString("N0") + " KB" : (size / 1048576.0).ToString("N1") + " MB";
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            if (_files.Count > 0)
                ShowFiles();
        }

        private void listFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowState();
        }

        private void listFiles_VirtualItemsSelectionRangeChanged(object sender, ListViewVirtualItemsSelectionRangeChangedEventArgs e)
        {
            ShowState(); // Selecting a range with Shift doesn't count as a changed index in a list like this.
        }

        private void listFiles_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            ProjectFile file = _shown[e.ItemIndex];
            e.Item = new ListViewItem(new[] { file.Name.Replace('/', '\\'), file.Kind, file.Problem == null ? Describe(file.Size) : "", file.Problem ?? Path.GetFileNameWithoutExtension(file.Path) })
            {
                ForeColor = file.Problem != null ? _theme.Missing : file.Kind == TextureKey.Paintable ? _theme.Installed : _theme.Text
            };
        }

        // ---------------------------------------------------------------- doing things

        private IProgress<int> ProgressOn(string text)
        {
            return new Progress<int>(p =>
            {
                if (_working && !IsDisposed)
                    lblStatus.Text = text + p + "%";
            });
        }

        private async Task WorkAsync(string status, Func<Task> job)
        {
            _working = true;
            ShowState();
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
            _working = false;
            ShowState();
            if (problem != null)
                ThemedMessage.Show(this, "That didn't work." + Environment.NewLine + Environment.NewLine + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            List<ProjectFile> files = Selected;
            if (files.Count > 200 && !ThemedMessage.Confirm(this, "Copy " + files.Count.ToString("N0") + " files to the project?" + Environment.NewLine + Environment.NewLine
                    + "They take up " + Describe(files.Sum(f => f.Size)) + ".", Text, "Copy them", "Cancel"))
                return;
            int copied = -1;
            IProgress<int> progress = ProgressOn("Copying... ");
            await WorkAsync("Copying...", async () => copied = await Task.Run(() => _workshop.CopyFromGame(_project, files, progress)));
            if (IsDisposed || copied < 0)
                return;
            int there = files.Select(f => f.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() - copied;
            lblStatus.Text = "Copied " + copied.ToString("N0") + (copied == 1 ? " file" : " files") + " to the project." + (there <= 0 ? "" : " It had " + there.ToString("N0") + " already.");
        }

        private void listFiles_ItemActivate(object sender, EventArgs e)
        {
            btnCopy.PerformClick();
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblNote.ForeColor = lblStatus.ForeColor = _theme.Muted;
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
