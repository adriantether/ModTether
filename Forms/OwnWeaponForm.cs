using System;
using System.Windows.Forms;
using ModTether.Core.EasyEdits;

namespace ModTether.Forms
{
    /// <summary>Asks for the name of a new weapon, and says what making one means. The making itself is up to the caller.</summary>
    public partial class OwnWeaponForm : Form
    {
        private readonly IEasyEdits _edits;
        private readonly ItemValues _values;
        private readonly Theme _theme;
        private HelpLine _help;

        /// <param name="original">What it's a copy of.</param>
        /// <param name="values">The numbers for the new one. The name is asked for here.</param>
        internal OwnWeaponForm(IEasyEdits edits, EasyItem original, ItemValues values, Theme theme)
        {
            _edits = edits;
            _values = values;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            string lines = Environment.NewLine + Environment.NewLine;
            lblAbout.Text = "A new weapon, copied from " + original.Now.Name;
            lblAboutIt.Text = original.Now.Name + " stays as it is. Yours is a new weapon beside it, so enemies don't get it. It takes the same ammo and parts, and looks the same."
                + lines + "To get one in the game, go to a chemistry station and look under Utility. It takes " + edits.RecipeCost + "."
                + lines + "It's only there while your mod is. Take the mod out, and the weapon disappears from your saved games. Keep that in mind before you put a favourite scope on it.";
            txtName.Text = values.Name != original.Now.Name ? values.Name : ("My " + original.Now.Name);
            ApplyTheme();
            ShowProblem();
        }

        /// <summary>The numbers it was given, with the name that was typed.</summary>
        internal ItemValues GetValues()
        {
            return new ItemValues { Name = txtName.Text.Trim(), Damage = _values.Damage, Extra = _values.Extra, Value = _values.Value, Weight = _values.Weight };
        }

        private void ShowProblem()
        {
            string problem = _edits.Check(GetValues());
            lblProblem.Text = problem ?? "";
            btnMake.Enabled = problem == null;
            _help.Show();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (_help != null)
                ShowProblem();
        }

        private void btnMake_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        // ---------------------------------------------------------------- looks

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            txtName.Focus();
            txtName.SelectAll();
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, () => "Give it a name and press Make it. You change its damage, value and weight after that.", c => c == btnMake ? "the name can't be used yet." : null);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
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
