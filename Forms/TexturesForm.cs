using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>
    /// The colours of an item by its flat textures: a main and a second colour, and which of those each texture gets. For painting single pieces there's
    /// the 3D picture on the page before.
    /// </summary>
    public partial class TexturesForm : Form
    {
        private const int PictureSize = 512; // More than is shown, so it's still sharp on a screen with large letters.

        private readonly ILooks _looks;
        private readonly ItemLook _look;
        private readonly Theme _theme;
        private readonly string _picture;
        private readonly bool _isBare;
        private readonly ColourRow _main, _second;
        private readonly HelpLine _help;
        private readonly Dictionary<LookPart, PartColour> _before;
        private bool _filling;

        /// <param name="colours">The ones to begin with.</param>
        /// <param name="isBare">True for bare metal, where the only other colour is rust.</param>
        internal TexturesForm(ILooks looks, ItemLook look, LookColours colours, bool isBare, string item, string picture, Theme theme)
        {
            _looks = looks;
            _look = look;
            _isBare = isBare;
            _theme = theme;
            _picture = picture;
            _before = look.Parts.ToDictionary(p => p, p => p.Colour);
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = "The flat textures of " + item;
            _main = new ColourRow(pnlColours, btnAsItIs, ShowAll);
            _main.Choose(colours.Main);
            _second = new ColourRow(pnlSecond, btnSame2, ShowAll);
            _second.Choose(colours.Second, colours.Second == colours.Main);
            _filling = true;
            cboPart.Items.AddRange(look.Parts.Select(p => (object)(p.Name + (p.IsBadge ? "  (badge)" : ""))).ToArray());
            cboPart.Visible = look.Parts.Count > 1;
            cboPart.SelectedIndex = Math.Max(0, look.Parts.FindIndex(p => p.Colour == (look.Parts.Any(o => o.CanSplit) ? PartColour.Both : PartColour.Main)));
            _filling = false;
            _help = new HelpLine(this, lblHelp, toolTip, () => "Pick the colours, look at the picture on the right, and press Done.", WhyOff, lblOff);
            ApplyTheme();
            FillUses();
            ShowAll();
        }

        internal LookColours GetColours()
        {
            return new LookColours { Main = _main.Colour, Second = _second.IsSame ? _main.Colour : _second.Colour };
        }

        /// <summary>The one in the pictures.</summary>
        private LookPart Part
        {
            get { return _look.Parts[cboPart.SelectedIndex]; }
        }

        private static List<PartColour> Uses(LookPart part)
        {
            var uses = new List<PartColour> { PartColour.Main, PartColour.Second, PartColour.None };
            if (part.CanSplit)
                uses.Insert(0, PartColour.Both);
            return uses;
        }

        /// <summary>What the texture in the pictures can have.</summary>
        private void FillUses()
        {
            _filling = true;
            cboUse.Items.Clear();
            foreach (PartColour use in Uses(Part))
                cboUse.Items.Add(use == PartColour.Both ? "Both colours, where it has two now" : use == PartColour.Main ? "All of it the main colour" : use == PartColour.Second ? "All of it the second colour" : "Leave it as it is");
            cboUse.SelectedIndex = Uses(Part).IndexOf(Part.Colour);
            _filling = false;
        }

        private void cboPart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            FillUses();
            ShowAll();
        }

        private void cboUse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            Part.Colour = Uses(Part)[cboUse.SelectedIndex];
            ShowAll();
        }

        private bool IsAlike
        {
            get { return _look.Parts.Count == 1 && !Part.CanSplit; }
        }

        private void ShowAll()
        {
            // The second colour is only for a texture that has two, or one that was given it.
            bool usesSecond = _look.Parts.Any(p => p.Colour == PartColour.Second || p.Colour == PartColour.Both);
            _main.Show(_theme, true);
            _second.Show(_theme, usesSecond);
            lblColour.Text = "Main colour: " + _main.Words;
            lblSecond.Text = "Second colour" + (usesSecond ? ": " + _second.Words : IsAlike ? ": not for this one, it's all one colour" : ": pick it for a texture below the pictures first");
            lblLook.Text = (_look.Parts.Count > 1 ? "It has " + _look.Parts.Count + " textures: pick each on the left, and what it gets on the right. " : "")
                + (Part.Colour == PartColour.Both && (Part.IsRough || _isBare) ? "On this one, the second colour goes where the rust and wear are, as it has no other. For clean edges, keep that on Same, and click the pieces in 3D instead."
                    : IsAlike ? "For more than one colour, click its pieces in 3D on the page before." : "Pieces that you painted in 3D keep their own colours.")
                + (_look.Missed > 0 ? " Some of it can't be recoloured, and stays as it is." : "");
            try
            {
                LookPictures.Put(picNow, _looks.Show(Part, null, PictureSize));
                LookPictures.Put(picYours, _looks.Show(Part, GetColours(), PictureSize));
            }
            catch (LooksException ex)
            {
                lblLook.Text = ex.Message;
            }
            _help.Show();
        }

        private string WhyOff(Control control)
        {
            return IsAlike ? "it's all one colour, so there's no second one to change." : "none of its textures use the second colour yet. Pick that in the list under the pictures.";
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
            {
                foreach (KeyValuePair<LookPart, PartColour> part in _before)
                    part.Key.Colour = part.Value;
            }
            LookPictures.Put(picNow, null);
            LookPictures.Put(picYours, null);
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- looks

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            ShowAll();
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            picNow.BackColor = picYours.BackColor = _theme.Surface;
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
