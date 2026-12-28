using System;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Asks for the name of a category or a setup.</summary>
    public partial class CategoryNameForm : Form
    {
        private readonly Func<string, string> _check;
        private readonly Theme _theme;

        /// <param name="check">Returns what is wrong with a name, or null.</param>
        internal CategoryNameForm(string title, string name, Func<string, string> check, Theme theme, string label = null)
        {
            InitializeComponent();
            AppFonts.ApplyTo(this);
            Text = title;
            txtName.Text = name ?? "";
            if (label != null)
                lblName.Text = label;
            _check = check;
            _theme = theme;
            theme.Apply(this);
        }

        public string GetName()
        {
            return txtName.Text.Trim();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _theme.Apply(this); // Again now the window exists, for the title bar.
            txtName.Focus();
            txtName.SelectAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string problem = _check(GetName());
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
