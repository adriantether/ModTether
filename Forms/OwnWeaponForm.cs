using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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
        private const int FlatSize = 512; // For something without a model to show.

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
        private readonly ColourRow _brush;
        private readonly PieceCanvas _canvas;
        private HelpLine _help;
        private EasyItem _made;
        private EasyItem _item; // The one to start from.
        private string _suggested; // The name that was filled in here, as opposed to typed.
        private string _picture;
        private ItemLook _look;
        private string _lookProblem;
        private LookColours _all = new LookColours(); // For all that isn't painted by itself.
        private int _type, _from; // What is chosen in the two lists, to go back to.
        private int _view; // Which of its models is shown.
        private int _round; // Goes up with every change, to know when a picture is no longer the one that's wanted.
        private bool _looking, _making, _filling;
        private readonly int _aboutTop;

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
            _boxes = new ItemBoxes(edits) { Name = txtName, Damage = txtDamage, Extra = txtExtra, Radiation = txtRadiation, Value = txtValue, Weight = txtWeight, BlastDamage = txtBlastDamage, BlastFull = txtBlastFull, BlastReach = txtBlastReach, DamageLabel = lblDamage, ExtraLabel = lblExtra };
            _aboutTop = lblAboutIt.Top;
            _brush = new ColourRow(pnlColours, btnRed, ShowState);
            _canvas = new PieceCanvas(picYours, picNow, looks, _brush, () => Colours, ShowState);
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
            cboFrom.Items.AddRange(items.Select(i => (object)new Start { Item = i, Text = i.Now.Name + (twice.Contains(i.Now.Name) ? "  (" + i.InsideName + ")" : "") + (_edits.WhyNotHere(i) == null ? "" : "  - for another project") }).ToArray());
            cboFrom.SelectedIndex = items.Count == 0 ? -1 : Math.Max(0, items.IndexOf(chosen));
            cboFrom.DropDownWidth = Math.Max(cboFrom.Width, 400);
            cboFrom.EndUpdate();
            _filling = false;
        }

        private void cboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling || !LeavePainting())
                return;
            FillStarts(null);
            ShowItem(null);
        }

        private void cboFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling && LeavePainting())
                ShowItem(null);
        }

        private bool IsWeapon
        {
            get { return _item?.Type == ItemType.Weapon; }
        }

        private bool IsPainted
        {
            get { return _look != null && _look.Problem == null && Colours != null && _look.Parts.Any(Colours.Changes); }
        }

        /// <summary>Asks before the painting is lost by choosing something else. If the user stays, the lists go back to what they were.</summary>
        private bool LeavePainting()
        {
            if (!IsPainted || PieceCanvas.Confirm(this, _look, "Start from something else?", "Start from that"))
                return true;
            _filling = true;
            cboType.SelectedIndex = _type;
            cboFrom.SelectedIndex = _from;
            _filling = false;
            return false;
        }

        /// <param name="values">What to put in the boxes, or null for what the original has.</param>
        private void ShowItem(ItemValues values)
        {
            _item = (cboFrom.SelectedItem as Start)?.Item;
            _type = cboType.SelectedIndex;
            _from = cboFrom.SelectedIndex;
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
            bool explodes = _item?.Now.Blast != null;
            foreach (Control control in new Control[] { lblBlastDamage, txtBlastDamage, lblBlastDamageWas, lblBlastFull, txtBlastFull, lblBlastFullWas, lblBlastReach, txtBlastReach, lblBlastReachWas })
                control.Visible = explodes;
            // They're only there for weapons, which have a row less than armour above them.
            int aboutTop = explodes ? txtBlastReach.Bottom + row / 3 : _aboutTop;
            lblAboutIt.SetBounds(lblAboutIt.Left, aboutTop, lblAboutIt.Width, lblProblem.Top - aboutTop);
            _filling = false;

            _picture = _item == null ? null : BlueprintPictures.For(_item);
            pnlHeader.Invalidate();
            lblKind.Text = _item == null ? "" : "[" + Describe(_item.Kind).ToUpper() + "]";
            lblAbout.Text = _item == null ? "" : "A new one, copied from " + _item.Now.Name;
            lblAboutIt.Text = _item == null ? "" : _item.Now.Name + " stays as it is. Yours is a new one beside it, so enemies don't get it, unless you choose that afterwards." + (_item.Now.Blast == null ? "" : " The explosion is yours too.")
                + (_item.Now.Blast == null || _item.BlastNotWith.Count == 0 ? "" : " But with " + string.Join(" or ", _item.BlastNotWith) + " fitted, it makes another one.")
                + Lines + "To get one in the game, go to a chemistry station and look under Utility. It takes " + _edits.RecipeCost(_item) + "."
                + (_item.From.StartsWith("Fallout4", StringComparison.OrdinalIgnoreCase) ? "" : Lines + "It's from " + _item.FromName + ", so anybody who uses your mod needs that. One project can have things from the main game and one add-on.")
                + Lines + "It's only there while your mod is. Take the mod out, and yours disappears from your saved games.";
            _look = null;
            _lookProblem = null;
            btnFront.Text = IsWeapon ? "Left" : "Front";
            btnBehind.Text = IsWeapon ? "Right" : "Back";
            toolTip.SetToolTip(btnFront, IsWeapon ? "Turns it to show its left side." : "Turns it to the front.");
            toolTip.SetToolTip(btnBehind, IsWeapon ? "Turns it to show its right side." : "Turns it to the back.");
            _all = new LookColours();
            _view = 0;
            _canvas.Show(null, null);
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
            string clash = _item == null ? null : _edits.WhyNotHere(_item);
            if (clash != null)
            {
                isGood = false;
                problem = "This one can't be used here: " + clash;
            }
            // A slip in a number isn't worth hiding the reason for.
            lblProblem.Text = isGood ? "" : problem;
            ItemValues before = _item?.Now;
            ShowWas(lblDamageWas, txtDamage, before?.Damage.ToString());
            ShowWas(lblExtraWas, txtExtra, before?.Extra?.ToString());
            ShowWas(lblRadiationWas, txtRadiation, before?.Radiation?.ToString());
            ShowWas(lblValueWas, txtValue, before?.Value.ToString());
            ShowWas(lblWeightWas, txtWeight, before == null ? null : ItemBoxes.Write(before.Weight));
            ShowWas(lblBlastDamageWas, txtBlastDamage, before?.Blast?.Damage.ToString());
            ShowWas(lblBlastFullWas, txtBlastFull, before?.Blast == null ? null : ItemBoxes.WriteMetres(before.Blast.Full), " metres");
            ShowWas(lblBlastReachWas, txtBlastReach, before?.Blast == null ? null : ItemBoxes.WriteMetres(before.Blast.Reach), " metres");
            if (_item != null && _item.ExtraName == null)
                lblExtraWas.Text = "it has none";

            bool hasLook = _look != null && _look.Problem == null, isAsked = _item?.Kind == PowerArmour, canColour = hasLook && (!isAsked || chkColour.Checked);
            chkColour.Visible = isAsked && hasLook;
            chkColour.Enabled = !_making;
            canColour &= !_making && !_looking;
            _brush.Show(_theme, canColour);
            _canvas.CanPaint = canColour;
            btnAll.Enabled = btnTextures.Enabled = canColour;
            btnUndo.Enabled = canColour && _canvas.CanUndo;
            btnClear.Enabled = canColour && IsPainted;
            btnPieces.Enabled = canColour && _canvas.HasScene;
            btnFront.Enabled = btnBehind.Enabled = _canvas.HasScene;
            cboView.Enabled = !_looking && !_making;
            cboType.Enabled = cboFrom.Enabled = !_making;
            string noColour = _lookProblem ?? _look?.Problem;
            lblColour.Text = noColour != null ? "Colour: not for this one" : hasLook && isAsked && !chkColour.Checked ? "To paint it, tick the box" : "1. Pick a colour: " + _brush.Words;
            lblNoColour.Visible = noColour != null;
            picYours.Visible = picNow.Visible = lblNow.Visible = btnFront.Visible = btnBehind.Visible = btnPieces.Visible = btnTextures.Visible = noColour == null;
            chkPatch.Visible = noColour == null && _canvas.HasScene;
            chkPatch.Enabled = canColour;
            cboView.Visible = noColour == null && cboView.Items.Count > 1;
            lblNoColour.Text = noColour == null ? "" : "You can't change the colour of this one" + Lines + "Why: " + noColour
                + Lines + "What you can do: change its name and all the numbers on the left. Yours will look the same as the original. Almost everything else can have a colour: pick another one under Start from.";
            int pieces = hasLook ? _look.Parts.Sum(p => p.Pieces.Count) : 0;
            lblLook.Text = noColour != null ? ""
                : _look == null || _looking ? "Getting it ready..."
                : !_canvas.HasScene ? "This one has no model that can be shown, so these are its flat textures. Use Paint all of it, or 2D options."
                : isAsked && !chkColour.Checked ? "Tick Change its colour above to paint your power armour. Without it, yours looks the same as the original."
                : _canvas.WasSame ? "That piece is " + _brush.Words + " already, so there's nothing to change. Pick another colour first."
                : (pieces > 0 ? pieces + (pieces == 1 ? " piece" : " pieces") + " painted. " : "Turn it around by holding the mouse button down and moving. ")
                    + "To paint something small that isn't a piece of its own, such as a " + (IsWeapon ? "label" : "pocket") + ", tick Just this patch and click its middle. "
                    + (IsWeapon ? "Parts that you fit later at a workbench may have their own colours." : "A better material from a workbench" + (isAsked ? ", or a paint from a power armour station," : "") + " can change the colours again.");
            btnMake.Enabled = isGood && !_looking && !_making;
            btnCancel.Enabled = !_making;
            _help.Show();
        }

        /// <param name="unit">What to put after the number, also when it's the same.</param>
        private static void ShowWas(Label label, TextBox box, string before, string unit = "")
        {
            label.Text = before == null || before == box.Text.Trim() ? unit.Trim() : "original has " + before + (unit == "" ? "" : " m");
        }

        // ---------------------------------------------------------------- the colour

        /// <summary>The ones to use now, or null for as it is. What was picked is kept, for when the tick comes back or the next item can have a colour.</summary>
        private LookColours Colours
        {
            get
            {
                return _look == null || _look.Problem != null || (_item?.Kind == PowerArmour && !chkColour.Checked) ? null
                    : _all;
            }
        }

        /// <summary>Call this before a change to the colours, so that Undo can take it back.</summary>
        private void Remember()
        {
            LookColours all = _all;
            Dictionary<LookPart, PartColour> uses = _look.Parts.ToDictionary(p => p, p => p.Colour);
            _canvas.Remember(() =>
            {
                _all = all;
                foreach (KeyValuePair<LookPart, PartColour> use in uses)
                    use.Key.Colour = use.Value;
            });
        }

        /// <summary>Gives all of it one colour, or its own back. That goes for the pieces that were painted too.</summary>
        private void PaintAll(LookColours colours)
        {
            Remember();
            _canvas.TakeOffAll();
            _all = colours;
            Redraw();
        }

        private void Redraw()
        {
            if (_canvas.HasScene)
                _canvas.Redraw();
            else
                ShowPictures();
            ShowState();
        }

        private void chkPatch_CheckedChanged(object sender, EventArgs e)
        {
            _canvas.IsPatch = chkPatch.Checked;
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            PaintAll(new LookColours { Main = _brush.Colour, Second = _brush.Colour });
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (PieceCanvas.Confirm(this, _look, "Undo all your painting?", "Undo all"))
                PaintAll(new LookColours());
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            _canvas.Undo();
            Redraw();
        }

        private void btnFront_Click(object sender, EventArgs e)
        {
            _canvas.Turn(IsWeapon ? 180 : 0);
        }

        private void btnBehind_Click(object sender, EventArgs e)
        {
            _canvas.Turn(IsWeapon ? 0 : 180);
        }

        private void btnPieces_Click(object sender, EventArgs e)
        {
            Remember();
            using (var form = new PiecesForm(_looks, _look, _all, _view, _brush.Colour, _item.Now.Name, IsWeapon, _picture, _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    _canvas.Forget();
            }
            Redraw();
        }

        private void btnTextures_Click(object sender, EventArgs e)
        {
            Remember();
            using (var form = new TexturesForm(_looks, _look, _all, _item.Kind == PowerArmour, _item.Now.Name, _picture, _theme))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    _all = form.GetColours();
                else
                    _canvas.Forget();
            }
            Redraw();
        }

        private void chkColour_CheckedChanged(object sender, EventArgs e)
        {
            Redraw();
        }

        private void cboView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            _view = cboView.SelectedIndex;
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
            LookScene scene = null;
            int round;
            do
            {
                round = _round;
                now = yours = null;
                scene = null;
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
                        _filling = true;
                        cboView.Items.Clear();
                        cboView.Items.AddRange(_looks.ListScenes(look).ToArray());
                        cboView.SelectedIndex = cboView.Items.Count > 0 ? 0 : -1;
                        _filling = false;
                    }
                    if (_look.Problem == null)
                    {
                        ItemLook current = _look;
                        int view = _view;
                        scene = await Task.Run(() => OpenScene(current, view));
                        if (scene == null)
                        {
                            LookPart part = current.Parts.Find(p => p.Colour != PartColour.None) ?? current.Parts[0];
                            LookColours colours = Colours ?? new LookColours();
                            now = await Task.Run(() => _looks.Show(part, null, FlatSize));
                            yours = await Task.Run(() => _looks.Show(part, colours, FlatSize));
                        }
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
            _canvas.Show(_look, scene);
            if (scene == null)
            {
                LookPictures.Put(picNow, now);
                LookPictures.Put(picYours, yours);
            }
            ShowState();
        }

        /// <summary>Null if there's nothing to show in 3D. That's no reason to stop, as there are still the flat textures.</summary>
        private LookScene OpenScene(ItemLook look, int view)
        {
            try
            {
                LookScene scene = _looks.ListScenes(look).Count == 0 ? null : _looks.OpenScene(look, view);
                return scene?.Count > 0 ? scene : null;
            }
            catch (LooksException)
            {
                return null;
            }
        }

        private static LookModel ForLooks(ItemModel model)
        {
            return new LookModel { Name = model.Name, Use = model.Use, Attached = model.Attached, IsCloseUp = model.IsCloseUp, IsSideOn = model.IsSideOn, Swaps = model.Materials.ToDictionary(m => m.Key, m => new LookMaterial { Name = m.Value.Name, Shade = m.Value.Shade }, StringComparer.OrdinalIgnoreCase) };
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
            if (!e.Cancel && DialogResult != DialogResult.OK && IsPainted && !PieceCanvas.Confirm(this, _look, "Close this without making it?", "Close it"))
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _canvas.Clear();
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- help

        private string WhatNext()
        {
            return _making ? "Making it..."
                : lblProblem.Text != "" ? "Something can't be used yet. The red words say what."
                : _looking ? "Getting it ready. The first time takes a few seconds."
                : chkColour.Visible && !chkColour.Checked ? "To paint your power armour, tick Change its colour. Or change its name and numbers, and press Make it."
                : _look != null && _look.Problem == null && (Colours == null || !_look.Parts.Any(Colours.Changes)) ? "Pick a colour and click the pieces that should have it, or press Paint all of it. Change its name and numbers if you like, and then press Make it."
                : "Give it a name, change any numbers you like, and press Make it. It goes in your project, not in the game yet.";
        }

        private string WhyOff(Control control)
        {
            return _making ? "yours is being made."
                : control == txtExtra ? "this weapon doesn't have a second sort of damage."
                : control == btnMake ? (lblProblem.Text != "" ? "something can't be used yet. The red words say what." : "its textures are still being looked up.")
                : _lookProblem != null || _look?.Problem != null ? "this one can't have a colour. The box on the right says why."
                : _looking ? "it's still being looked up."
                : chkColour.Visible && !chkColour.Checked ? "Change its colour isn't ticked."
                : control == btnUndo || control == btnClear ? "you haven't painted anything yet." : control == btnPieces ? "it has no model that can be shown." : null;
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
            _help = _help ?? new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblProblem.ForeColor = _theme.Missing;
            lblLook.ForeColor = _theme.Text;
            lblNoColour.BackColor = _theme.NoticeBack;
            lblNoColour.ForeColor = _theme.NoticeText;
            foreach (Label label in new[] { lblDamageWas, lblExtraWas, lblRadiationWas, lblValueWas, lblWeightWas, lblBlastDamageWas, lblBlastFullWas, lblBlastReachWas })
                label.ForeColor = _theme.Muted;
            picNow.BackColor = picYours.BackColor = _theme.Surface;
            // Right after the title, which is as wide as its letters turn out.
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblTitle.Width = TextRenderer.MeasureText(lblTitle.Text, lblTitle.Font).Width + 4;
            lblKind.BackColor = Color.Transparent;
            lblKind.ForeColor = lblAbout.ForeColor;
            lblKind.Location = new Point(lblTitle.Right, lblTitle.Top + (lblTitle.Height - lblKind.Height) / 2 + 1);
            _brush.Show(_theme, false);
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
