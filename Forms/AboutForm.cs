using System;
using System.Drawing;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Who made the app, and which version it is. The words are all in the designer.</summary>
    public partial class AboutForm : Form
    {
        private readonly Theme _theme;

        internal AboutForm(Theme theme)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            picIcon.Image = AppIcon.Draw(picIcon.Width);
            _theme = theme;
            ApplyTheme();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawHeader(e.Graphics, pnlHeader.ClientRectangle);
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            pnlHeader.BackColor = _theme.Header;
            foreach (Control control in pnlHeader.Controls)
                control.BackColor = _theme.Header;
            lblTitle.ForeColor = _theme.HeaderTitle;
            AppFonts.SetHeading(lblTitle, 17);
            lblVersion.ForeColor = _theme.HeaderText;
            lblUnofficial.ForeColor = _theme.Muted;
        }
    }
}
