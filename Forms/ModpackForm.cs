using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Asks for a modpack's name and description.</summary>
    public partial class ModpackForm : Form
    {
        private readonly List<string> _taken;
        private readonly Theme _theme;

        internal ModpackForm(string title, string name, string description, IEnumerable<string> mods, IEnumerable<string> taken, Theme theme)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Text = title;
            txtName.Text = name;
            txtDescription.Text = description ?? "";
            txtMods.Text = string.Join(Environment.NewLine, mods);
            _taken = taken.ToList();
            _theme = theme;
            theme.Apply(this);
        }

        public string GetPackName()
        {
            return txtName.Text.Trim();
        }

        public string GetDescription()
        {
            return txtDescription.Text;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.Apply(this); // Again now the window exists, for the title bar and scroll bars.
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string problem = GetPackName() == "" ? "Please give the modpack a name."
                : _taken.Contains(GetPackName(), StringComparer.OrdinalIgnoreCase) ? "You already have a modpack with that name. Please choose another."
                : null;
            if (problem == null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            ThemedMessage.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtName.Focus();
        }
    }
}
