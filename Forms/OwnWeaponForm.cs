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
        private readonly ColourRow _main, _second;
        private HelpLine _help;
        private EasyItem _made;
        private EasyItem _item; // The one to start from.
        private string _suggested; // The name that was filled in here, as opposed to typed.
        private string _picture;
        private ItemLook _look;
        private string _lookProblem;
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
            _main = new ColourRow(pnlColours, btnAsItIs, colour_Changed);
            _second = new ColourRow(pnlSecond, btnSame2, colour_Changed);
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
            // The second colour is only for a texture that has two, or if there are several, one that was given it.
            bool isAlike = hasLook && _look.Parts.Count == 1 && !_look.Parts[0].CanSplit;
            bool usesSecond = hasLook && _look.Parts.Any(p => p.Colour == PartColour.Second || p.Colour == PartColour.Both);
            _main.Show(_theme, canColour && !_making);
            _second.Show(_theme, canColour && !_making && usesSecond);
            cboUse.Enabled = canColour && !_making;
            cboType.Enabled = cboFrom.Enabled = !_making;
            string noColour = _lookProblem ?? _look?.Problem;
            lblColour.Text = "Main colour" + (canColour ? ": " + _main.Words : noColour != null ? ": not for this one" : hasLook ? ": tick the box to pick one" : "");
            lblSecond.Text = "Second colour" + (!canColour ? "" : usesSecond ? ": " + _second.Words : isAlike ? ": not for this one, as it's all one colour" : ": pick it for a texture below the pictures first");
            lblNoColour.Visible = noColour != null;
            lblNow.Visible = lblYours.Visible = picNow.Visible = picYours.Visible = noColour == null;
            lblNoColour.Text = noColour == null ? "" : "You can't change the colour of this one" + Lines + "Why: " + noColour
                + Lines + "What you can do: change its name and all the numbers on the left. Yours will look the same as the original. Most armour and clothing can have a colour: pick one of those under Type.";
            lblLook.Text = noColour != null ? ""
                : _look == null ? "Looking up its textures..."
                : !canColour ? "Tick Change its colour to pick a colour for your power armour. Without it, yours looks the same as the original."
                : (_look.Parts.Count > 1 ? "It has " + _look.Parts.Count + " textures: pick each on the left, and what it gets on the right. " : "")
                    + (Part.Colour == PartColour.Both && Part.IsRough ? "ModTether finds it hard to tell this one's two colours apart, so check the picture. "
                        : "A better material from a workbench" + (isAsked ? ", or a paint from a power armour station," : "") + " can change its colour again.")
                    + (_look.Missed > 0 ? " Some of it can't be recoloured, and stays as it is." : "");
            btnMake.Enabled = isGood && !_looking && !_making;
            btnCancel.Enabled = !_making;
            _help.Show();
        }

        private static void ShowWas(Label label, TextBox box, string before)
        {
            label.Text = before == null || before == box.Text.Trim() ? "" : "original has " + before;
        }

        // ---------------------------------------------------------------- the colour

        private void colour_Changed()
        {
            ShowPictures();
            ShowState();
        }

        /// <summary>The ones to use now, or null for as it is. What was picked is kept, for when the tick comes back or the next item can have a colour.</summary>
        private LookColours Colours
        {
            get
            {
                return _look == null || _look.Problem != null || (_item?.Kind == PowerArmour && !chkColour.Checked) ? null
                    : new LookColours { Main = _main.Colour, Second = _second.IsSame ? _main.Colour : _second.Colour };
            }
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
            cboPart.Visible = cboPart.Items.Count > 1;
            if (cboPart.Items.Count > 0)
                cboPart.SelectedIndex = Math.Max(0, _look.Parts.FindIndex(p => p.Colour == (_look.Parts.Any(o => o.CanSplit) ? PartColour.Both : PartColour.Main)));
            FillUses();
            _filling = false;
        }

        /// <summary>What the texture in the pictures can have.</summary>
        private void FillUses()
        {
            LookPart part = Part;
            cboUse.Items.Clear();
            cboUse.Visible = part != null && (part.CanSplit || _look.Parts.Count > 1);
            if (part == null)
                return;
            foreach (PartColour use in Uses(part))
                cboUse.Items.Add(use == PartColour.Both ? "Both colours, where it has two now" : use == PartColour.Main ? "All of it the main colour" : use == PartColour.Second ? "All of it the second colour" : "Leave it as it is");
            cboUse.SelectedIndex = Uses(part).IndexOf(part.Colour);
        }

        private static List<PartColour> Uses(LookPart part)
        {
            var uses = new List<PartColour> { PartColour.Main, PartColour.Second, PartColour.None };
            if (part.CanSplit)
                uses.Insert(0, PartColour.Both);
            return uses;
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
            FillUses();
            _filling = false;
            ShowPictures();
            ShowState();
        }

        private void cboUse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            Part.Colour = Uses(Part)[cboUse.SelectedIndex];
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
                    LookColours colours = part != null && Colours != null && Colours.Changes(part) ? Colours : null;
                    if (part != null)
                    {
                        now = await Task.Run(() => _looks.Show(part, null, PictureSize));
                        yours = colours == null ? now : await Task.Run(() => _looks.Show(part, colours, PictureSize));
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
            LookColours colours = Colours;
            ItemLook look = colours != null && _look.Parts.Any(colours.Changes) ? _look : null;
            _making = true;
            ShowState();
            string problem = null;
            try
            {
                _made = await Task.Run(() => Make(item, values, look, colours));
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
        private EasyItem Make(EasyItem item, ItemValues values, ItemLook look, LookColours colours)
        {
            EasyItem made = _edits.MakeOwn(item, values);
            if (look == null)
                return made;
            try
            {
                _edits.SetMaterials(made, _looks.Make(look, colours, made.InsideName).ToDictionary(m => m.Key, m => new ItemMaterial { Name = m.Value.Name, Shade = m.Value.Shade }));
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
                : _look != null && _look.Problem == null && (Colours == null || !_look.Parts.Any(Colours.Changes)) ? "Give it a name, change any numbers you like, and pick a colour if you want one. The two pictures show it before and after. Then press Make it."
                : "Give it a name, change any numbers you like, and press Make it. It goes in your project, not in the game yet.";
        }

        private string WhyOff(Control control)
        {
            return _making ? "yours is being made."
                : control == txtExtra ? "this weapon doesn't have a second sort of damage."
                : control == btnMake ? (lblProblem.Text != "" ? "something can't be used yet." : "its textures are still being looked up.")
                : control is Button || control == cboUse ? (_looking ? "its textures are still being looked up." : _look != null && _look.Problem == null ? (chkColour.Visible && !chkColour.Checked ? "Change its colour doesn't have a tick." : _look.Parts.Count == 1 ? "it's all one colour, so there's no second one to change." : "none of its textures use the second colour yet. Pick that in the list under the pictures.") : "this one can't have a colour. The box below it says why.") : null;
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
            _main.Show(_theme, false);
            _second.Show(_theme, false);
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
