using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Explains modding to somebody new to it. The words are in WorkshopGuide.</summary>
    public partial class WorkshopGuideForm : Form
    {
        private readonly Theme _theme;
        private readonly string _first;
        private Font _heading;

        /// <param name="page">The page to open on, or null for the first.</param>
        internal WorkshopGuideForm(Theme theme, string page = null)
        {
            _theme = theme;
            _first = page;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Disposed += (sender, e) => _heading?.Dispose();
            foreach (KeyValuePair<string, string> item in WorkshopGuide.Pages)
                listPages.Items.Add(new ListViewItem(item.Key) { Tag = item.Value });
            ApplyTheme();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            listPages.Focus();
            (listPages.Items.Cast<ListViewItem>().FirstOrDefault(i => i.Text == _first) ?? listPages.Items[0]).Selected = true; // Shows it too.
        }

        private void ShowPage()
        {
            if (listPages.SelectedItems.Count == 0)
                return;
            _heading = _heading ?? new Font(Font.FontFamily, Font.Size + 2, FontStyle.Bold);
            txtPage.Clear();
            foreach (string line in ((string)listPages.SelectedItems[0].Tag).Split('\n'))
            {
                bool isHeading = line.StartsWith("# ");
                txtPage.SelectionStart = txtPage.TextLength;
                txtPage.SelectionFont = isHeading ? _heading : Font;
                txtPage.SelectionColor = isHeading ? _theme.Link : _theme.Text;
                txtPage.AppendText((isHeading ? line.Substring(2) : line) + "\n");
            }
            txtPage.SelectionStart = 0;
            txtPage.ScrollToCaret();
        }

        private void listPages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
                ShowPage();
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            pnlText.BackColor = txtPage.BackColor = _theme.Surface;
            txtPage.ForeColor = _theme.Text;
        }

        private void listPages_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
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
