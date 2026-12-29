using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.EasyEdits;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>
    /// Makes a new weapon or piece of armour: what to start from, its name, its numbers and its colour, all on one page. IEasyEdits does the plugin
    /// and ILooks the textures. Those two don't know about each other, so what one needs from the other goes through here.
    /// </summary>
    public partial class OwnWeaponForm : Form
    {
        private const int PictureSize = 512; // More than is shown, so it's still sharp on a screen with large letters.

        /// <summary>The choices at the top. Each kind of item is in one of them.</summary>
        private static readonly KeyValuePair<string, Func<EasyItem, bool>>[] Types =
        {
            Choice("Gun", i => i.Type == ItemType.Weapon && i.Kind == "Gun"),
            Choice("Other weapon", i => i.Type == ItemType.Weapon && i.Kind != "Gun"),
            Choice("Armour", i => i.Type == ItemType.Armour && ArmourKinds.Contains(i.Kind)),
            Choice("Clothing", i => i.Type == ItemType.Armour && !ArmourKinds.Contains(i.Kind) && i.Kind != PowerArmour),
            Choice("Power armour", i => i.Kind == PowerArmour)
        };

        private const string PowerArmour = "Power armour";
        private static readonly string[] ArmourKinds = { "Chest", "Arm", "Leg", "Body armour", "Super mutant" };

        private readonly IEasyEdits _edits;
        private readonly ILooks _looks;
        private readonly List<EasyItem> _items;
        private readonly Theme _theme;
        private readonly ItemBoxes _boxes;
        private readonly Dictionary<Button, Color> _colours;
        private HelpLine _help;
        private EasyItem _made;
        private EasyItem _item; // The one to start from.
        private string _suggested; // The name that was filled in here, as opposed to typed.
        private string _picture;
        private ItemLook _look;
        private string _lookProblem;
        private Color? _colour;
        private Button _chosen;
        private int _round; // Goes up with every change, to know when a picture is no longer the one that's wanted.
        private bool _looking, _making, _filling;

        /// <summary>A line in the list of what to start from.</summary>
        private class Start
        {
            public EasyItem Item;
            public string Text;

            public override string ToString()
            {
                return Text;
            }
        }

        private static KeyValuePair<string, Func<EasyItem, bool>> Choice(string name, Func<EasyItem, bool> fits)
        {
            return new KeyValuePair<string, Func<EasyItem, bool>>(name, fits);
        }

        /// <param name="items">Everything there is to start from.</param>
        /// <param name="from">The one that was selected, or null.</param>
        /// <param name="values">What was typed for that one, or null.</param>
        /// <param name="isArmour">Which sort to begin with if nothing was selected.</param>
        internal OwnWeaponForm(IEasyEdits edits, ILooks looks, List<EasyItem> items, EasyItem from, ItemValues values, bool isArmour, Theme theme)
        {
            _edits = edits;
            _looks = looks;
            _items = items;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            _boxes = new ItemBoxes(edits) { Name = txtName, Damage = txtDamage, Extra = txtExtra, Radiation = txtRadiation, Value = txtValue, Weight = txtWeight, DamageLabel = lblDamage, ExtraLabel = lblExtra };
            _colours = new Dictionary<Button, Color>
            {
                { btnBlack, Color.FromArgb(0x2A, 0x2A, 0x2A) }, { btnWhite, Color.FromArgb(0xD8, 0xD8, 0xD4) }, { btnRed, Color.FromArgb(0xA8, 0x24, 0x24) },
                { btnOrange, Color.FromArgb(0xD0, 0x68, 0x20) }, { btnYellow, Color.FromArgb(0xD8, 0xB0, 0x30) }, { btnGreen, Color.FromArgb(0x3A, 0x78, 0x34) },
                { btnBlue, Color.FromArgb(0x24, 0x54, 0xA0) }, { btnPurple, Color.FromArgb(0x68, 0x3C, 0x98) }, { btnPink, Color.FromArgb(0xD8, 0x6C, 0x98) }
            };
            _chosen = btnAsItIs;
            // One of the user's own is a copy already, so this starts from what that was copied from.
            EasyItem original = from == null || !from.IsOwn ? from
                : items.Where(i => !i.IsOwn && i.Type == from.Type && from.InsideName.EndsWith("_" + i.InsideName, StringComparison.OrdinalIgnoreCase)).OrderByDescending(i => i.InsideName.Length).FirstOrDefault() ?? from;
            _filling = true;
            cboType.Items.AddRange(Types.Select(t => (object)t.Key).ToArray());
            cboType.SelectedIndex = original == null ? (isArmour ? 2 : 0) : Array.FindIndex(Types, t => t.Value(original));
            _filling = false;
            ApplyTheme();
            FillStarts(original);
            ShowItem(values);
        }

        /// <summary>The new one, once it's made.</summary>
        internal EasyItem GetMade()
        {
            return _made;
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        // ---------------------------------------------------------------- what to start from

        private void FillStarts(EasyItem chosen)
        {
            Func<EasyItem, bool> fits = Types[cboType.SelectedIndex].Value;
            List<EasyItem> items = _items.Where(i => i == chosen || (!i.IsOwn && i.IsUsual && fits(i))).ToList();
            // Several things in the game have the same name.
            var twice = new HashSet<string>(items.GroupBy(i => i.Now.Name).Where(g => g.Count() > 1).Select(g => g.Key));
            _filling = true;
            cboFrom.BeginUpdate();
            cboFrom.Items.Clear();
            cboFrom.Items.AddRange(items.Select(i => (object)new Start { Item = i, Text = i.Now.Name + (twice.Contains(i.Now.Name) ? "  (" + i.InsideName + ")" : "") }).ToArray());
            cboFrom.SelectedIndex = items.Count == 0 ? -1 : Math.Max(0, items.IndexOf(chosen));
            cboFrom.DropDownWidth = Math.Max(cboFrom.Width, 400);
            cboFrom.EndUpdate();
            _filling = false;
        }

        private void cboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            FillStarts(null);
            ShowItem(null);
        }

        private void cboFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling)
                ShowItem(null);
        }

        /// <param name="values">What to put in the boxes, or null for what the original has.</param>
        private void ShowItem(ItemValues values)
        {
            _item = (cboFrom.SelectedItem as Start)?.Item;
            bool isArmour = _item?.Type == ItemType.Armour;
            _filling = true;
            bool isTyped = _suggested != null && txtName.Text != _suggested;
            string typed = txtName.Text;
            values = values ?? _item?.Now;
            _suggested = _item == null ? "" : values.Name != _item.Now.Name ? values.Name : "My " + _item.Now.Name;
            _boxes.Fill(values);
            txtName.Text = isTyped ? typed : _suggested;
            lblDamage.Text = isArmour ? "Damage protection" : "Damage";
            lblExtra.Text = (_item?.ExtraName ?? "Energy") + (isArmour ? " protection" : " damage");
            txtExtra.Enabled = _item?.ExtraName != null;
            // Radiation goes with the other two sorts, and value and weight move up if there's none.
            lblRadiation.Visible = txtRadiation.Visible = lblRadiationWas.Visible = isArmour;
            int top = isArmour ? txtRadiation.Top : txtExtra.Top, row = txtExtra.Top - txtDamage.Top;
            MoveRow(top + row, lblValue, txtValue, lblValueWas);
            MoveRow(top + row * 2, lblWeight, txtWeight, lblWeightWas);
            _filling = false;

            _picture = _item == null ? null : BlueprintPictures.For(_item);
            pnlHeader.Invalidate();
            lblKind.Text = _item == null ? "" : "[" + Describe(_item.Kind).ToUpper() + "]";
            lblAbout.Text = _item == null ? "" : "A new one, copied from " + _item.Now.Name;
            lblAboutIt.Text = _item == null ? "" : _item.Now.Name + " stays as it is. Yours is a new one beside it, so enemies don't get it."
                + Lines + "To get one in the game, go to a chemistry station and look under Utility. It takes " + _edits.RecipeCost(_item) + "."
                + Lines + "It's only there while your mod is. Take the mod out, and yours disappears from your saved games.";
            _look = null;
            _lookProblem = _item == null ? null : _edits.WhyNoColour(_item);
            FillParts();
            ShowPictures();
            ShowState();
        }

        private static void MoveRow(int top, Label label, TextBox box, Label was)
        {
            int down = label.Top - box.Top;
            box.Top = top;
            label.Top = was.Top = top + down;
        }

        private static string Describe(string kind)
        {
            return kind == "One hand" ? "One-handed weapon" : kind == "Two hands" ? "Two-handed weapon" : kind == "Fist" ? "Fist weapon"
                : kind == "Arm" || kind == "Leg" ? kind + " armour" : kind == "Chest" ? "Chest armour" : kind == "Super mutant" ? "Super mutant armour"
                : kind == "Head" ? "Headwear" : kind == "Face or neck" ? "Face and neck wear" : kind == "For a dog" ? "Dog gear" : kind;
        }

        // ---------------------------------------------------------------- name and numbers

        private void value_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        private void ShowState()
        {
            string problem = "There's nothing to start from here.";
            bool isGood = _item != null && _boxes.Read(_item, _item.Now, out problem) != null;
            // A slip in a number isn't worth hiding the reason for.
            lblProblem.Text = isGood ? "" : problem;
            ItemValues before = _item?.Now;
            ShowWas(lblDamageWas, txtDamage, before?.Damage.ToString());
            ShowWas(lblExtraWas, txtExtra, before?.Extra?.ToString());
            ShowWas(lblRadiationWas, txtRadiation, before?.Radiation?.ToString());
            ShowWas(lblValueWas, txtValue, before?.Value.ToString());
            ShowWas(lblWeightWas, txtWeight, before == null ? null : ItemBoxes.Write(before.Weight));
            if (_item != null && _item.ExtraName == null)
                lblExtraWas.Text = "it has none";

            bool hasLook = _look != null && _look.Problem == null, isAsked = _item?.Kind == PowerArmour, canColour = hasLook && (!isAsked || chkColour.Checked);
            chkColour.Visible = isAsked && hasLook;
            chkColour.Enabled = !_making;
            foreach (Button button in pnlColours.Controls)
                button.Enabled = canColour && !_making;
            ShowColours();
            chkPart.Enabled = canColour && !_making && Colour != null;
            cboType.Enabled = cboFrom.Enabled = !_making;
            string noColour = _lookProblem ?? _look?.Problem;
            lblColour.Text = "Main colour" + (canColour ? ": " + NameOf(_chosen) : noColour != null ? ": not for this one" : hasLook ? ": tick the box to pick one" : "");
            lblNoColour.Visible = noColour != null;
            lblNow.Visible = lblYours.Visible = picNow.Visible = picYours.Visible = noColour == null;
            lblNoColour.Text = noColour == null ? "" : "You can't change the colour of this one" + Lines + "Why: " + noColour
                + Lines + "What you can do: change its name and all the numbers on the left. Yours will look the same as the original. Most armour and clothing can have a colour: pick one of those under Type.";
            lblLook.Text = noColour != null ? ""
                : _look == null ? "Looking up its textures..."
                : !canColour ? "Tick Change its colour to pick a colour for your power armour. Without it, yours looks the same as the original."
                : (_look.Parts.Count > 1 ? "It has " + _look.Parts.Count + " textures, and " + (Colour == null ? "you can give each of them the colour" : _look.Parts.Count(p => p.IsChosen) + " of them get" + (_look.Parts.Count(p => p.IsChosen) == 1 ? "s" : "") + " the colour") + ". " : "")
                    + "These are the flat sheets that the game wraps around it, so it looks a little different when it's worn. A better material from a workbench can change its colour again."
                    + (isAsked ? " So can a paint from a power armour station." : "") + (_look.Missed > 0 ? " Some of it can't be recoloured, and stays as it is." : "");
            btnMake.Enabled = isGood && !_looking && !_making && (Colour == null || _look.Parts.Any(p => p.IsChosen));
            btnCancel.Enabled = !_making;
            _help.Show();
        }

        private static void ShowWas(Label label, TextBox box, string before)
        {
            label.Text = before == null || before == box.Text.Trim() ? "" : "original has " + before;
        }

        // ---------------------------------------------------------------- the colour

        private string NameOf(Button button)
        {
            return button == btnAsItIs ? "as it is" : button == btnOther ? "your own" : button.Name.Substring(3).ToLowerInvariant();
        }

        private void colour_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (button == btnOther)
            {
                using (var dialog = new ColorDialog { FullOpen = true, Color = _colour ?? Color.SteelBlue })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;
                    _colour = Color.FromArgb(dialog.Color.R, dialog.Color.G, dialog.Color.B);
                }
            }
            else
                _colour = button == btnAsItIs ? (Color?)null : _colours[button];
            _chosen = button;
            ShowColours();
            ShowPictures();
            ShowState();
        }

        /// <summary>The one to use now, or null for as it is. A colour that was picked is kept, for when the tick comes back or the next item can have one.</summary>
        private Color? Colour
        {
            get { return _look == null || _look.Problem != null || (_item?.Kind == PowerArmour && !chkColour.Checked) ? null : _colour; }
        }

        private void chkColour_CheckedChanged(object sender, EventArgs e)
        {
            ShowPictures();
            ShowState();
        }

        private void FillParts()
        {
            _filling = true;
            cboPart.Items.Clear();
            if (_look != null && _look.Problem == null)
                cboPart.Items.AddRange(_look.Parts.Select(p => (object)(p.Name + (p.IsBadge ? "  (badge)" : ""))).ToArray());
            cboPart.Visible = chkPart.Visible = cboPart.Items.Count > 1;
            if (cboPart.Items.Count > 0)
                cboPart.SelectedIndex = Math.Max(0, _look.Parts.FindIndex(p => p.IsChosen));
            chkPart.Checked = Part?.IsChosen ?? false;
            _filling = false;
        }

        /// <summary>The one in the pictures.</summary>
        private LookPart Part
        {
            get { return _look == null || _look.Problem != null || cboPart.SelectedIndex < 0 ? null : _look.Parts[cboPart.SelectedIndex]; }
        }

        private void cboPart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            _filling = true;
            chkPart.Checked = Part.IsChosen;
            _filling = false;
            ShowPictures();
            ShowState();
        }

        private void chkPart_CheckedChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            Part.IsChosen = chkPart.Checked;
            ShowPictures();
            ShowState();
        }

        /// <summary>
        /// Gets the pictures ready while the page can still be used. If something else was chosen by the time they are, it goes again for that, so there's
        /// only ever one at work.
        /// </summary>
        private async void ShowPictures()
        {
            _round++;
            if (_looking)
                return;
            _looking = true;
            LookPicture now = null, yours = null;
            int round;
            do
            {
                round = _round;
                now = yours = null;
                EasyItem item = _item;
                if (item == null || _lookProblem != null)
                    continue;
                string problem = null;
                try
                {
                    if (_look == null)
                    {
                        ItemLook look = await Task.Run(() => _looks.Find(_edits.FindModels(item).Select(ForLooks).ToList()));
                        if (IsDisposed)
                            return;
                        if (round != _round && _item != item)
                            continue;
                        round = _round;
                        _look = look;
                        FillParts();
                    }
                    LookPart part = Part;
                    Color? colour = part != null && part.IsChosen ? Colour : null;
                    if (part != null)
                    {
                        now = await Task.Run(() => _looks.Show(part, null, PictureSize));
                        yours = colour == null ? now : await Task.Run(() => _looks.Show(part, colour, PictureSize));
                    }
                }
                catch (Exception ex) when (ex is EasyEditsException || ex is LooksException)
                {
                    problem = ex.Message;
                }
                if (IsDisposed)
                    return;
                if (problem != null && round == _round)
                    _lookProblem = problem;
            }
            while (round != _round);
            _looking = false;
            Put(picNow, now);
            Put(picYours, yours);
            ShowState();
        }

        private static LookModel ForLooks(ItemModel model)
        {
            return new LookModel { Name = model.Name, Swaps = model.Materials.ToDictionary(m => m.Key, m => new LookMaterial { Name = m.Value.Name, Shade = m.Value.Shade }, StringComparer.OrdinalIgnoreCase) };
        }

        private static void Put(PictureBox box, LookPicture picture)
        {
            Image old = box.Image;
            Bitmap image = null;
            if (picture != null)
            {
                image = new Bitmap(picture.Width, picture.Height, PixelFormat.Format32bppArgb);
                BitmapData data = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.WriteOnly, image.PixelFormat);
                Marshal.Copy(picture.Pixels, 0, data.Scan0, picture.Pixels.Length);
                image.UnlockBits(data);
            }
            box.Image = image;
            old?.Dispose();
        }

        // ---------------------------------------------------------------- making it

        private async void btnMake_Click(object sender, EventArgs e)
        {
            ItemValues values = _boxes.Read(_item, _item.Now, out _);
            if (values == null)
                return;
            EasyItem item = _item;
            ItemLook look = Colour != null && _look != null && _look.Problem == null ? _look : null;
            Color colour = Colour ?? Color.Empty;
            _making = true;
            ShowState();
            string problem = null;
            try
            {
                _made = await Task.Run(() => Make(item, values, look, colour));
            }
            catch (Exception ex) when (ex is EasyEditsException || ex is LooksException)
            {
                problem = ex.Message;
            }
            _making = false;
            if (IsDisposed)
                return;
            ShowState();
            if (problem == null)
                DialogResult = DialogResult.OK;
            else
                ThemedMessage.Show(this, "Yours could not be made." + Lines + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>All of it or nothing: if the colour goes wrong, the item goes again too.</summary>
        private EasyItem Make(EasyItem item, ItemValues values, ItemLook look, Color colour)
        {
            EasyItem made = _edits.MakeOwn(item, values);
            if (look == null)
                return made;
            try
            {
                _edits.SetMaterials(made, _looks.Make(look, colour, made.InsideName).ToDictionary(m => m.Key, m => new ItemMaterial { Name = m.Value.Name, Shade = m.Value.Shade }));
                return made;
            }
            catch
            {
                _edits.Undo(made);
                _looks.Delete(made.InsideName);
                throw;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            e.Cancel |= _making; // It only takes a moment, and stopping halfway would leave half of it.
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Put(picNow, null);
            Put(picYours, null);
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- help

        private string WhatNext()
        {
            return _making ? "Making it..."
                : lblProblem.Text != "" ? "Something can't be used yet. The red words say what."
                : _looking ? "Looking up its textures. The first time takes a few seconds."
                : _look != null && _look.Problem == null && Colour == null ? "Give it a name, change any numbers you like, and pick a colour if you want one. The two pictures show it before and after. Then press Make it."
                : "Give it a name, change any numbers you like, and press Make it. It goes in your project, not in the game yet.";
        }

        private string WhyOff(Control control)
        {
            return _making ? "yours is being made."
                : control == txtExtra ? "this weapon doesn't have a second sort of damage."
                : control == btnMake ? (lblProblem.Text != "" ? "something can't be used yet." : _looking ? "its textures are still being looked up." : "none of its textures have a tick, so there's nothing to give the colour to.")
                : control == chkPart ? "you haven't picked a colour."
                : control is Button ? (_looking ? "its textures are still being looked up." : _look != null && _look.Problem == null ? "Change its colour doesn't have a tick." : "this one can't have a colour. The box below it says why.") : null;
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
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblProblem.ForeColor = _theme.Missing;
            lblLook.ForeColor = _theme.Text;
            lblNoColour.BackColor = _theme.NoticeBack;
            lblNoColour.ForeColor = _theme.NoticeText;
            foreach (Label label in new[] { lblDamageWas, lblExtraWas, lblRadiationWas, lblValueWas, lblWeightWas })
                label.ForeColor = _theme.Muted;
            picNow.BackColor = picYours.BackColor = _theme.Surface;
            // Right after the title, which is as wide as its letters turn out.
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTitle.Width = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font).Width + 4;
            lblKind.BackColor = Color.Transparent;
            lblKind.ForeColor = lblAbout.ForeColor;
            lblKind.Location = new Point(lblTitle.Right, lblTitle.Top + (lblTitle.Height - lblKind.Height) / 2 + 1);
            ShowColours();
        }

        /// <summary>Each button in its own colour, with a thicker edge around the chosen one. They fade if they can't be used.</summary>
        private void ShowColours()
        {
            foreach (KeyValuePair<Button, Color> colour in _colours)
            {
                colour.Key.FlatStyle = FlatStyle.Flat;
                colour.Key.BackColor = colour.Key.FlatAppearance.MouseOverBackColor = colour.Key.FlatAppearance.MouseDownBackColor = colour.Key.Enabled ? colour.Value : Fade(colour.Value);
                colour.Key.AccessibleName = NameOf(colour.Key);
            }
            foreach (Button button in pnlColours.Controls)
            {
                bool isChosen = button == _chosen && button.Enabled;
                button.FlatAppearance.BorderSize = isChosen ? 2 : 1;
                button.FlatAppearance.BorderColor = isChosen ? _theme.Text : button.Enabled ? _theme.Border : Fade(_theme.Border);
            }
        }

        /// <summary>Most of the way to the page's own colour.</summary>
        private Color Fade(Color colour)
        {
            int Mix(int from, int to) => (from + to * 4) / 5;
            return Color.FromArgb(Mix(colour.R, _theme.Window.R), Mix(colour.G, _theme.Window.G), Mix(colour.B, _theme.Window.B));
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
