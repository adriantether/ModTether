using System;
using System.Drawing;
using System.Windows.Forms;
using ModTether.Core.EasyEdits;

namespace ModTether.Forms
{
    /// <summary>Asks for the name of a new weapon or piece of armour, and says what making one means. The making itself is up to the caller.</summary>
    public partial class OwnWeaponForm : Form
    {
        private readonly IEasyEdits _edits;
        private readonly ItemValues _values;
        private readonly Theme _theme;
        private readonly string _picture;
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
            bool isArmour = original.Type == ItemType.Armour;
            _picture = BlueprintPictures.For(original);
            lblKind.Text = "[" + Describe(original.Kind).ToUpper() + "]";
            lblAbout.Text = "A new one, copied from " + original.Now.Name;
            lblAboutIt.Text = original.Now.Name + " stays as it is. Yours is a new one beside it, so enemies don't get it. It takes the same " + (isArmour ? "parts" : "ammo and parts") + ", and looks the same."
                + lines + "To get one in the game, go to a chemistry station and look under Utility. It takes " + edits.RecipeCost(original) + "."
                + lines + "It's only there while your mod is. Take the mod out, and yours disappears from your saved games. Keep that in mind before you put your best parts on it.";
            txtName.Text = values.Name != original.Now.Name ? values.Name : ("My " + original.Now.Name);
            ApplyTheme();
            ShowProblem();
        }

        /// <summary>The numbers it was given, with the name that was typed.</summary>
        internal ItemValues GetValues()
        {
            return _values.Copy(txtName.Text.Trim());
        }

        private static string Describe(string kind)
        {
            return kind == "One hand" ? "One-handed weapon" : kind == "Two hands" ? "Two-handed weapon" : kind == "Fist" ? "Fist weapon"
                : kind == "Arm" || kind == "Leg" ? kind + " armour" : kind == "Chest" ? "Chest armour" : kind == "Super mutant" ? "Super mutant armour"
                : kind == "Head" ? "Headwear" : kind == "Face or neck" ? "Face and neck wear" : kind == "For a dog" ? "Dog gear" : kind;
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
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, () => "Give it a name and press Make it. You can change its numbers after that.", c => c == btnMake ? "the name can't be used yet." : null);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblProblem.ForeColor = _theme.Missing;
            // Right after the title, which is as wide as its letters turn out.
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTitle.Width = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font).Width + 4;
            lblKind.BackColor = Color.Transparent;
            lblKind.ForeColor = lblAbout.ForeColor;
            lblKind.Location = new Point(lblTitle.Right, lblTitle.Top + (lblTitle.Height - lblKind.Height) / 2 + 1);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle, _picture);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
