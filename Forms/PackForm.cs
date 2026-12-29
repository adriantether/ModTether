using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>Shows what goes in a packed mod, and asks which version it is. The packing itself is up to the caller.</summary>
    public partial class PackForm : Form
    {
        private readonly PackPlan _plan;
        private readonly string _folder;
        private readonly Theme _theme;
        private HelpLine _help;

        /// <param name="folder">Where the packed file goes.</param>
        internal PackForm(ModProject project, PackPlan plan, string folder, Theme theme)
        {
            _plan = plan;
            _folder = folder;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = project.Details.Name;
            txtVersion.Text = string.IsNullOrWhiteSpace(project.Details.Version) ? "1.0" : project.Details.Version;
            lblNotes.Text = string.Join(Environment.NewLine + Environment.NewLine, Notes(project));
            ApplyTheme();
            ShowFile();
        }

        internal string GetVersion()
        {
            return txtVersion.Text.Trim();
        }

        private IEnumerable<string> Notes(ModProject project)
        {
            yield return Count(_plan.Files.Count) + ", " + Describe(_plan.Size) + ", and a readme."
                + (_plan.LeftOut.Count == 0 ? "" : " Left out as they're only of use to you: " + Count(_plan.LeftOut.Count) + ", such as " + Path.GetFileName(_plan.LeftOut[0]) + ".");
            if (_plan.IsBeingTested)
                yield return "It's in the game for testing. If you changed it there with FO4Edit or the Creation Kit, press Update the test first, so that those changes come along.";
            if (project.Origin != null)
                yield return "It started as a copy of " + project.Origin.Name + (string.IsNullOrEmpty(project.Origin.Author) ? "" : ", by " + project.Origin.Author) + ". Ask its author before you share it.";
            else
                yield return "If you share it, share only what you made or changed yourself.";
        }

        private static string Count(int files)
        {
            return files.ToString("N0") + (files == 1 ? " file" : " files");
        }

        private static string Describe(long size)
        {
            return size < 1024 ? size + " bytes" : size < 1024 * 1024 ? (size / 1024.0).ToString("N0") + " KB"
                : size < 1024L * 1024 * 1024 ? (size / 1048576.0).ToString("N1") + " MB" : (size / 1073741824.0).ToString("N2") + " GB";
        }

        private void ShowFile()
        {
            string file = _plan.FileFor(GetVersion());
            bool isThere = File.Exists(Path.Combine(_folder, file));
            btnPack.Enabled = GetVersion() != "";
            lblFile.Text = GetVersion() == "" ? "Please type a version, such as 1.0."
                : "Makes " + file + " in your mod folder." + (isThere ? Environment.NewLine + "There's one with that name already, and this replaces it." : "");
            lblFile.ForeColor = isThere || GetVersion() == "" ? _theme.Missing : _theme.Text;
            _help?.Show(); // Null while the page is still being made.
        }

        private void txtVersion_TextChanged(object sender, EventArgs e)
        {
            ShowFile();
        }

        private void btnPack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        // ---------------------------------------------------------------- looks

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            ShowFile();
            txtVersion.Focus();
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, () => "This makes one file from your project. The project and the game stay as they are.", c => c == btnPack ? "it needs a version. Type one, such as 1.0." : null, lblOff);
            _help.Show();
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblHint.ForeColor = lblNotes.ForeColor = _theme.Muted;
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
