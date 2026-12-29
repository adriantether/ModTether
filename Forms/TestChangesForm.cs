using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>Lists what was changed or made in the game's folder while a project was there, and asks what belongs in the project. Bringing it back is up to the caller.</summary>
    public partial class TestChangesForm : Form
    {
        private readonly Theme _theme;
        private HelpLine _help;
        private readonly ImageList _ticks = new ImageList();

        /// <param name="staysIn">True if the project goes straight back in the game, false if it's taken out.</param>
        internal TestChangesForm(string project, List<TestChange> changes, bool staysIn, Theme theme)
        {
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Disposed += (sender, e) => _ticks.Dispose();
            lblAbout.Text = project;
            lblAsk.Text = "These files were changed or made in the game's folder since you put the project there. Tick the ones that belong in it.";
            lblNote.Text = "Changes you leave out are lost" + (staysIn ? " when the test is updated" : "") + ", and new files you leave out stay in the game's folder. What the project has now is kept in its Older versions folder.";
            btnGo.Text = staysIn ? "Update the test" : "Take it out";
            foreach (TestChange change in changes)
            {
                string what = change.IsNew ? "New" : change.IsAlsoChangedHere ? "Changed, and in the project too" : "Changed";
                listChanges.Items.Add(new ListViewItem(new[] { "", change.Path.Replace('/', '\\'), change.Kind, what }) { Tag = change, Name = change.IsLikely ? "yes" : "" });
            }
            ApplyTheme();
        }

        internal List<TestChange> GetWanted()
        {
            return listChanges.Items.Cast<ListViewItem>().Where(IsWanted).Select(i => (TestChange)i.Tag).ToList();
        }

        private static bool IsWanted(ListViewItem item)
        {
            return item.Name == "yes";
        }

        private void Toggle(ListViewItem item)
        {
            item.Name = IsWanted(item) ? "" : "yes";
            listChanges.Invalidate(item.Bounds);
        }

        private void listChanges_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewItem item = listChanges.GetItemAt(e.X, e.Y);
            if (e.Button == MouseButtons.Left && item != null && e.X < colKeep.Width)
                Toggle(item);
        }

        private void listChanges_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space || listChanges.SelectedItems.Count == 0)
                return;
            Toggle(listChanges.SelectedItems[0]);
            e.Handled = e.SuppressKeyPress = true;
        }

        // ---------------------------------------------------------------- looks

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            FitColumns();
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, () => "You're choosing what to keep. Nothing happens until you press " + btnGo.Text + ".", null);
            _help.Show();
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblNote.ForeColor = _theme.Muted;
            StatusIcons.FillTicks(_ticks, Math.Max(16, Font.Height), _theme);
            foreach (ListViewItem item in listChanges.Items)
                item.ForeColor = ((TestChange)item.Tag).IsAlsoChangedHere ? _theme.Missing : _theme.Text;
        }

        private void listChanges_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listChanges_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
            if (e.ColumnIndex == 0)
                e.Graphics.DrawImage(_ticks.Images[IsWanted(e.Item) ? 1 : 0], e.Bounds.Left + 8, e.Bounds.Top + (e.Bounds.Height - _ticks.ImageSize.Height) / 2);
        }

        private void listChanges_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The file's name takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int others = listChanges.Columns.Cast<ColumnHeader>().Where(c => c != colFile).Sum(c => c.Width);
            int width = Math.Max(150, listChanges.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (colFile.Width != width)
                colFile.Width = width;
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
