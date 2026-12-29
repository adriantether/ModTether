using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>Asks for the details of a new project, or changes those of one there is. Making and saving it is up to the caller.</summary>
    public partial class NewProjectForm : Form
    {
        private readonly Theme _theme;
        private HelpLine _help;
        private readonly Func<string, string> _check;
        private readonly ModProject _project; // Null for a new one.
        private string _filledName = ""; // The name that was filled in for the user, as long as they haven't typed their own.

        /// <summary>For a new project.</summary>
        /// <param name="check">Returns what is wrong with a name, or null.</param>
        internal NewProjectForm(List<ModToCopy> mods, string author, Func<string, string> check, Theme theme)
        {
            _theme = theme;
            _check = check;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = "Its files go in a folder of their own, so your game stays as it is";
            cboMods.Items.AddRange(mods.ToArray());
            radCopy.Enabled = mods.Count > 0;
            txtVersion.Text = "1.0";
            txtAuthor.Text = author;
            ShowStart();
            ApplyTheme();
        }

        /// <summary>For changing the details of a project.</summary>
        internal NewProjectForm(ModProject project, Theme theme)
        {
            _theme = theme;
            _project = project;
            _check = name => name == "" ? "Please type a name." : null; // Its folder keeps the old name, so any will do.
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Text = lblTitle.Text = "Project details";
            lblAbout.Text = project.GetFolder();
            btnSave.Text = "Save";
            radEmpty.Visible = radCopy.Visible = cboMods.Visible = false;
            txtName.Text = project.Details.Name;
            txtVersion.Text = project.Details.Version;
            txtAuthor.Text = project.Details.Author;
            txtDescription.Text = project.Details.Description;
            lblCredit.Text = project.Origin == null ? "You started this one from nothing." : Credit(project.Origin.Name, project.Origin.Author);
            MoveUp(lblCredit.Top - radEmpty.Top);
            ApplyTheme();
        }

        /// <summary>Closes the gap where the first choices are for a new project.</summary>
        private void MoveUp(int distance)
        {
            foreach (Control control in Controls.Cast<Control>().Where(c => c != pnlHeader && (c.Anchor & AnchorStyles.Top) != 0))
                control.Top -= distance;
            txtDescription.Height += distance;
        }

        internal ProjectDetails GetDetails()
        {
            return new ProjectDetails
            {
                Name = txtName.Text.Trim(),
                Version = txtVersion.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };
        }

        /// <summary>The mod to copy, or null for an empty project.</summary>
        internal ModToCopy GetMod()
        {
            return radCopy.Checked ? cboMods.SelectedItem as ModToCopy : null;
        }

        private static string Credit(string mod, string author)
        {
            return "Started from " + mod + (string.IsNullOrEmpty(author) ? "" : ", by " + author) + ". It's fine to change it for yourself, but ask its author before you share it with others.";
        }

        private void ShowStart()
        {
            cboMods.Enabled = radCopy.Checked;
            ModToCopy mod = GetMod();
            lblCredit.Text = !radCopy.Checked ? (radCopy.Enabled ? "You get empty folders to put your own files in." : "You get empty folders to put your own files in. You have no mods to copy yet.")
                : mod == null ? "Choose one of your mods. The mod itself stays exactly as it is." : Credit(mod.Name, mod.Author);
            if (mod != null && (txtName.Text.Trim() == "" || txtName.Text == _filledName))
                txtName.Text = _filledName = CleanName("My " + mod.Name);
        }

        private static string CleanName(string name)
        {
            string clean = new string(name.Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) || ":*?\"<>|/\\".Contains(c) ? ' ' : c).ToArray());
            return (clean.Length > 80 ? clean.Substring(0, 80) : clean).TrimEnd('.', ' ');
        }

        private void start_CheckedChanged(object sender, EventArgs e)
        {
            ShowStart();
            if (radCopy.Checked && cboMods.SelectedIndex < 0)
                cboMods.Focus();
        }

        private void cboMods_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStart();
            lblProblem.Text = "";
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            lblProblem.Text = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                lblProblem.Text = radCopy.Checked && GetMod() == null ? "Please choose the mod to copy." : _check(txtName.Text.Trim()) ?? "";
            }
            catch (WorkshopException ex)
            {
                lblProblem.Text = ex.Message;
            }
            if (lblProblem.Text == "")
                DialogResult = DialogResult.OK;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            txtName.Focus();
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, () => "A project is a folder for your mod while you're making it. Nothing goes in the game until you say so.", c => c == radCopy ? "there are no mods in ModTether to copy yet. Install one first, or start from nothing." : c == cboMods ? "you're starting from nothing." : null, lblOff);
            _help.Show();
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblCredit.ForeColor = _theme.Muted;
            lblProblem.ForeColor = _theme.Missing;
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
