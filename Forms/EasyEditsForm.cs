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
    /// <summary>Changes weapons, armour and clothing in plain boxes, and makes new ones. All the work is done by the IEasyEdits and ILooks it is given.</summary>
    public partial class EasyEditsForm : Form
    {
        private static readonly int[] Chances = { 0, 10, 25, 50 }; // Out of 100, in the order of the list.
        private readonly IEasyEdits _edits;
        private readonly ILooks _looks;
        private readonly ItemBoxes _boxes;
        private readonly Theme _theme;
        private readonly HelpLine _help;
        private List<EasyItem> _items = new List<EasyItem>();
        private EasyItem _item; // The one in the boxes.
        private bool _working = true;
        private bool _filling;
        private bool? _hasBlastBoxes;
        private int? _places = 0; // In how many of the game's lists the one in the boxes is. Null if that can't be changed.

        internal EasyEditsForm(IEasyEdits edits, ILooks looks, string project, Theme theme)
        {
            _edits = edits;
            _looks = looks;
            _theme = theme;
            InitializeComponent();
            _boxes = new ItemBoxes(edits) { Name = txtName, Damage = txtDamage, Extra = txtExtra, Radiation = txtRadiation, Value = txtValue, Weight = txtWeight, BlastDamage = txtBlastDamage, BlastFull = txtBlastFull, BlastReach = txtBlastReach, DamageLabel = lblDamage, ExtraLabel = lblExtra };
            AppFonts.ApplyTo(this);
            lblAbout.Text = "Change weapons, armour and clothing, or make your own, in " + project;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            ApplyTheme();
            _hasBlastBoxes = false; // They're under the other boxes, where the problem and the buttons are now.
            _filling = true;
            cboType.SelectedIndex = 0;
            _filling = false;
            ShowType();
            ShowItem(null);
        }

        private bool IsArmour
        {
            get { return cboType.SelectedIndex == 1; }
        }

        /// <summary>The ones of the type that was chosen.</summary>
        private IEnumerable<EasyItem> Listed
        {
            get { return _items.Where(i => i.Type == (IsArmour ? ItemType.Armour : ItemType.Weapon)); }
        }

        /// <summary>One of those, in words.</summary>
        private string Thing
        {
            get { return IsArmour ? "item" : "weapon"; }
        }

        private void cboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            // Until the boxes are cleared, the item in them is still one of the other type.
            var chosen = IsArmour ? ItemType.Armour : ItemType.Weapon;
            if (_item != null && _item.Type != chosen && !LeaveItem())
            {
                _filling = true;
                cboType.SelectedIndex = 1 - cboType.SelectedIndex;
                _filling = false;
                return;
            }
            _filling = true;
            txtFind.Text = "";
            _filling = false;
            ShowType();
            ShowItem(null);
            FillChoices();
            ShowItems();
        }

        /// <summary>Only things that explode have these boxes, so what's under them moves up for the others.</summary>
        private void ShowBlastBoxes(bool isOn)
        {
            if (_hasBlastBoxes == isOn)
                return;
            _hasBlastBoxes = isOn;
            foreach (Control control in new Control[] { lblBlastDamage, txtBlastDamage, lblBlastDamageWas, lblBlastFull, txtBlastFull, lblBlastFullWas, lblBlastReach, txtBlastReach, lblBlastReachWas })
                control.Visible = isOn;
            int rows = (txtBlastFull.Top - txtBlastDamage.Top) * (isOn ? 3 : -3);
            foreach (Control control in new Control[] { lblChance, cboChance, btnChance, lblProblem, btnSave, btnUndo, btnMake, lblNote })
                control.Top += rows;
        }

        private static void MoveRow(int top, Label label, TextBox box, Label was)
        {
            box.Top = top;
            label.Top = was.Top = top + 3;
        }

        /// <summary>Armour has the same boxes, but they mean something else, and there's one more.</summary>
        private void ShowType()
        {
            pnlEdit.AutoScrollPosition = Point.Empty; // The places of the boxes below count from the top.
            lblDamage.Text = IsArmour ? "Damage protection" : "Damage";
            lblRadiation.Visible = txtRadiation.Visible = lblRadiationWas.Visible = IsArmour;
            btnMake.Text = IsArmour ? "Make my own version, and paint it..." : "Make my own version...";
            colName.Text = IsArmour ? "Armour or clothing" : "Weapon";
            colDamage.Text = IsArmour ? "Protection" : "Damage";
            colDamage.Width = IsArmour ? 175 : 130;
            // Radiation goes with the other two sorts, and value and weight move down for it.
            MoveRow(IsArmour ? 172 : 232, lblRadiation, txtRadiation, lblRadiationWas);
            MoveRow(IsArmour ? 202 : 172, lblValue, txtValue, lblValueWas);
            MoveRow(IsArmour ? 232 : 202, lblWeight, txtWeight, lblWeightWas);
            toolTip.SetToolTip(txtDamage, IsArmour ? "How well it protects against bullets and blows. Leather and raider pieces have a few, and a T-45 chest piece has 200."
                : "How much each hit does before perks and attachments. A higher number does more damage. Most pistols are about 20 and the Gauss Rifle is 110.");
            toolTip.SetToolTip(txtExtra, IsArmour ? "How well it protects against lasers and other energy weapons."
                : "A second sort of damage, on top of the first. Laser weapons only have this one. Enemies resist each sort separately.");
            FitColumns();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            lblStatus.Text = "Reading the game's weapons and armour...";
            string problem = null;
            try
            {
                List<EasyItem> items = await Task.Run(_edits.Load);
                if (IsDisposed)
                    return;
                _items = items;
            }
            catch (EasyEditsException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _working = false;
            FillChoices();
            ShowItems();
            ShowState();
            if (problem != null)
                ThemedMessage.Show(this, "The game's weapons and armour could not be read." + Lines + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtFind.Focus();
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        // ---------------------------------------------------------------- the list

        private void FillChoices()
        {
            int chosen = Math.Max(0, cboShow.SelectedIndex);
            _filling = true;
            cboShow.Items.Clear();
            cboShow.Items.Add((IsArmour ? "Things you can wear (" : "Weapons you can use (") + Listed.Count(i => i.IsUsual || i.IsChanged) + ")");
            cboShow.Items.Add("Changed or made in this project (" + Listed.Count(i => i.IsChanged) + ")");
            cboShow.Items.Add("Everything (" + Listed.Count() + ")");
            cboShow.SelectedIndex = chosen;
            _filling = false;
        }

        private void ShowItems()
        {
            string[] words = txtFind.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<EasyItem> shown = Listed.Where(i => cboShow.SelectedIndex == 2 || i.IsChanged || (cboShow.SelectedIndex == 0 && i.IsUsual))
                .ToList();
            List<EasyItem> fitting = shown.Where(i => words.All(w => Has(i, w))).ToList();
            // The 10mm pistol is just 10mm in here, so if not all the words fit, one will do.
            shown = fitting.Count > 0 ? fitting : shown.Where(i => words.Any(w => Has(i, w))).ToList();
            _filling = true;
            listItems.BeginUpdate();
            listItems.Items.Clear();
            foreach (EasyItem item in shown)
                listItems.Items.Add(new ListViewItem(TextsOf(item)) { Tag = item, ForeColor = ColourOf(item), Selected = item == _item });
            listItems.EndUpdate();
            _filling = false;
            FitColumns();
            ShowState();
        }

        private static bool Has(EasyItem item, string word)
        {
            return (item.Now.Name + " " + item.Before.Name + " " + item.InsideName).IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static string[] TextsOf(EasyItem item)
        {
            ItemValues now = item.Now;
            string damage = item.Type == ItemType.Armour ? now.Damage.ToString("N0") + (now.Extra > 0 ? " + " + now.Extra.Value.ToString("N0") + " energy" : "") + (now.Radiation > 0 ? " + " + now.Radiation.Value.ToString("N0") + " rad" : "")
                : now.Blast != null ? (now.Damage == 0 ? "" : now.Damage.ToString("N0") + " + ") + (now.Extra > 0 ? now.Extra.Value.ToString("N0") + " " + item.ExtraName.ToLowerInvariant() + " + " : "") + now.Blast.Damage.ToString("N0") + " explosion"
                : item.ExtraName == null ? now.Damage.ToString("N0")
                : (now.Damage == 0 ? "" : now.Damage.ToString("N0") + " + ") + now.Extra?.ToString("N0") + " " + item.ExtraName.ToLowerInvariant();
            return new[] { now.Name, damage, now.Value.ToString("N0"), ItemBoxes.Write(now.Weight), item.Kind, item.FromName };
        }

        private Color ColourOf(EasyItem item)
        {
            return item.IsChanged ? _theme.Installed : item.IsUsual && _edits.WhyNotHere(item) == null ? _theme.Text : _theme.Muted;
        }

        /// <summary>After a change, with the list and the place in it left alone.</summary>
        private void RefreshRows()
        {
            foreach (ListViewItem row in listItems.Items)
            {
                string[] texts = TextsOf((EasyItem)row.Tag);
                for (int i = 0; i < texts.Length; i++)
                {
                    if (row.SubItems[i].Text != texts[i])
                        row.SubItems[i].Text = texts[i];
                }
                row.ForeColor = ColourOf((EasyItem)row.Tag);
            }
            listItems.Invalidate();
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowItems();
        }

        private void listItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Moving from one to another first says that nothing is selected.
            if (_filling || listItems.SelectedItems.Count == 0 || listItems.SelectedItems[0].Tag == _item)
                return;
            var next = (EasyItem)listItems.SelectedItems[0].Tag;
            if (LeaveItem())
                ShowItem(next);
            else
                SelectRow(_item);
        }

        private void SelectRow(EasyItem item)
        {
            _filling = true;
            foreach (ListViewItem row in listItems.Items)
                row.Selected = row.Tag == item;
            _filling = false;
        }

        // ---------------------------------------------------------------- the boxes

        private void ShowItem(EasyItem item)
        {
            _item = item;
            pnlEdit.AutoScrollPosition = Point.Empty; // It scrolls if the notes don't fit.
            _filling = true;
            lblItem.Text = item == null ? "Click " + (IsArmour ? "an item" : "a weapon") + " to change it" : item.Now.Name;
            lblInside.Text = item == null ? "" : item.IsOwn ? (item.CopyOf == null ? "Made by you" : "Made by you, from " + item.CopyOf) : item.FromName + ", where it's called " + item.InsideName;
            _boxes.Fill(item?.Now);
            cboChance.SelectedIndex = item == null || !item.IsOwn ? -1 : Array.IndexOf(Chances, Chances.OrderBy(c => Math.Abs(c - item.Now.Chance)).First());
            _places = item == null ? 0 : _edits.PlacesFor(item);
            lblChance.Visible = cboChance.Visible = btnChance.Visible = _places != null;
            ShowBlastBoxes(item?.Now.Blast != null);
            lblExtra.Text = (item?.ExtraName ?? "Energy") + (IsArmour ? " protection" : " damage");
            btnUndo.Text = item != null && item.IsOwn ? "Delete my version" : "Put it back as it was";
            toolTip.SetToolTip(btnUndo, item != null && item.IsOwn ? "Takes this one and its recipe out of the project. The one it was copied from stays."
                : "Takes your changes to this one out of the project. Your changes to others stay.");
            _filling = false;
            ShowState();
        }

        private void ShowState()
        {
            string clash = _item == null || _working ? null : _edits.WhyNotHere(_item);
            bool canType = _item != null && !_working && clash == null;
            txtName.Enabled = txtDamage.Enabled = txtValue.Enabled = txtWeight.Enabled = txtRadiation.Enabled = canType;
            txtBlastDamage.Enabled = txtBlastFull.Enabled = txtBlastReach.Enabled = canType;
            txtExtra.Enabled = canType && _item.ExtraName != null;
            cboChance.Enabled = canType && _item.IsOwn && (_places > 0 || _item.Now.Chance > 0);
            txtFind.Enabled = cboShow.Enabled = cboType.Enabled = !_working;
            string problem = null;
            ItemValues typed = canType ? ReadBoxes(out problem) : null;
            bool isDifferent = canType && (typed == null || !typed.IsSame(_item.Now));
            lblProblem.Text = problem ?? "";
            btnSave.Enabled = isDifferent && problem == null;
            btnUndo.Enabled = canType && (_item.IsChanged || isDifferent);
            btnMake.Enabled = !_working && clash == null && problem == null && _items.Count > 0; // Without one, it can be chosen on that page.

            ItemValues before = _item?.Before;
            lblNameWas.Text = before == null || _item.IsOwn || txtName.Text.Trim() == before.Name ? "" : "was " + before.Name;
            ShowWas(lblDamageWas, txtDamage, before?.Damage.ToString());
            ShowWas(lblExtraWas, txtExtra, _item == null ? null : _item.ExtraName == null ? "" : before.Extra?.ToString());
            ShowWas(lblValueWas, txtValue, before?.Value.ToString());
            ShowWas(lblWeightWas, txtWeight, before == null ? null : ItemBoxes.Write(before.Weight));
            ShowWas(lblRadiationWas, txtRadiation, before?.Radiation?.ToString());
            ShowWas(lblBlastDamageWas, txtBlastDamage, before?.Blast?.Damage.ToString(), "");
            ShowWas(lblBlastFullWas, txtBlastFull, before?.Blast == null ? null : ItemBoxes.WriteMetres(before.Blast.Full), " metres");
            ShowWas(lblBlastReachWas, txtBlastReach, before?.Blast == null ? null : ItemBoxes.WriteMetres(before.Blast.Reach), " metres");
            if (_item != null && _item.ExtraName == null)
                lblExtraWas.Text = "it has none";
            lblNote.Text = _working ? "" : NoteFor(_item);
            if (!_working)
            {
                int changed = _items.Count(i => i.IsChanged && !i.IsOwn), made = _items.Count(i => i.IsOwn);
                lblStatus.Text = changed + made == 0 ? Count(listItems.Items.Count)
                    : (changed == 0 ? "" : changed + " changed") + (changed > 0 && made > 0 ? " and " : "") + (made == 0 ? "" : made + " made by you") + ", weapons and armour together, in " + _edits.PluginName;
            }
            _help.Show();
        }

        private string Count(int items)
        {
            return items.ToString("N0") + " " + Thing + (items == 1 ? "" : "s");
        }

        /// <param name="unit">What to put after the number, also when it's as it was.</param>
        private void ShowWas(Label label, TextBox box, string before, string unit = "")
        {
            label.Text = before == null || before == box.Text.Trim() ? unit.Trim() : (_item.IsOwn ? "original has " : "was ") + before + (unit == "" ? "" : " m");
        }

        private string NoteFor(EasyItem item)
        {
            var notes = new List<string>();
            if (item?.Now.Blast != null)
                notes.AddRange(BlastNotes(item));
            else if (item != null && item.Explodes)
                notes.Add("What this one does when it goes off can't be changed here. The damage above is only for being hit by it.");
            if (item != null && !item.IsOwn && _places > 0)
                notes.Add("Enemies and loot is for ones of your own. Press Make my own version first, and then you can have it turn up wherever this one does.");
            if (item == null || !item.IsOwn)
                notes.Add(RuleFor(item));
            if (item == null)
                return notes[0];
            if (item.IsOwn)
            {
                if (_places != null)
                    notes.Insert(0, WorldNote(item));
                notes.Add("To get it in the game, make it at a chemistry station, under Utility. It takes " + _edits.RecipeCost(item) + ".");
                notes.Add("Or in the console, type  help \"" + item.Now.Name + "\" 4 " + (item.Type == ItemType.Armour ? "ARMO" : "WEAP") + "  to see its code. Then type  player.additem CODE 1  with that in place of CODE.");
            }
            if (!item.IsOwn && item.Kind == "Power armour")
                notes.Add("How much a piece of power armour can take before it breaks stays as it is. That can't be changed here yet.");
            if (_edits.Unread.Count > 0)
                notes.Add("These plugins could not be read, so what they change isn't here: " + string.Join(", ", _edits.Unread) + ".");
            return string.Join(Lines, notes);
        }

        /// <summary>Who else can have it.</summary>
        private string WorldNote(EasyItem item)
        {
            string original = "the original" + (item.CopyOf == null ? "" : ", " + item.CopyOf + ",");
            return _places == 0 && item.Now.Chance == 0 ? "Enemies and loot can't have this one, as " + original + " isn't in any list that they get their things from."
                : cboChance.SelectedIndex <= 0 ? "Pick something at Enemies and loot, and it also turns up on enemies, in shops and in loot, wherever " + original + " does."
                : "It turns up wherever " + original + " does: on enemies, in shops and in loot. Try somewhere you haven't been yet, as what's there already stays as it is.";
        }

        private static IEnumerable<string> BlastNotes(EasyItem item)
        {
            if (item.IsOwn)
                yield return "It has an explosion of its own, so the original keeps its own.";
            else if (item.BlastSharedWith.Count > 0)
                yield return "This explosion is also used by: " + string.Join(", ", item.BlastSharedWith) + ". Save this change changes it for all of them. Make my own version leaves them alone.";
            if (item.BlastNotWith.Count > 0)
                yield return "With " + string.Join(" or ", item.BlastNotWith) + " fitted at a workbench, it makes another explosion, and these numbers don't count.";
        }

        /// <summary>A project is for the main game and one add-on. This says which that is, before the user runs into it.</summary>
        private string RuleFor(EasyItem item)
        {
            string addOn = _edits.AddOn;
            bool isFromGame = item == null || item.From.StartsWith("Fallout4", StringComparison.OrdinalIgnoreCase);
            if (addOn != null)
            {
                return "This project is for the main game and " + addOn + ", so anybody who uses your mod needs " + addOn + "."
                    + (item != null && _edits.WhyNotHere(item) != null ? " This one is from " + item.FromName + ". To use it, close this, and press New project to make one for " + item.FromName + "." : "");
            }
            return isFromGame ? "One project, one add-on: it can have things from the main game, and from one add-on, such as Far Harbor. For another add-on, make another project."
                : "This one is from " + item.FromName + ". If you use it, this project becomes the one for " + item.FromName + ", and anybody who uses your mod needs that too. For another add-on, make another project.";
        }

        /// <summary>Null if something in the boxes can't be used.</summary>
        private ItemValues ReadBoxes(out string problem)
        {
            ItemValues values = _boxes.Read(_item, _item.Now, out problem);
            if (values != null)
            {
                // Another tool may have left a number in between. That only changes if the user picks another.
                int chosen = cboChance.SelectedIndex, now = _item.Now.Chance;
                values.Chance = chosen < 0 || Chances[chosen] == Chances.OrderBy(c => Math.Abs(c - now)).First() ? now : Chances[chosen];
            }
            return values;
        }

        private void value_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        // ---------------------------------------------------------------- doing things

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveItem();
        }

        private bool SaveItem()
        {
            ItemValues values = ReadBoxes(out string problem);
            if (values == null || !Attempt("That change could not be saved.", () => _edits.Save(_item, values)))
                return false;
            // With everything as it was, there's nothing to keep.
            if (!_item.IsOwn && values.IsSame(_item.Before))
                Attempt("It could not be put back.", () => _edits.Undo(_item));
            ShowChange();
            return true;
        }

        private void btnMake_Click(object sender, EventArgs e)
        {
            ItemValues values = _item == null ? null : ReadBoxes(out _);
            using (var form = new OwnWeaponForm(_edits, _looks, _items, _item, values, IsArmour, _theme))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    ShowOwn(form.GetMade());
            }
        }

        /// <summary>Puts a new one in the list, and in the boxes.</summary>
        private void ShowOwn(EasyItem made)
        {
            _items.Add(made);
            _items = _items.OrderBy(i => i.Now.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(i => i.InsideName, StringComparer.Ordinal).ToList();
            _filling = true;
            txtFind.Text = "";
            cboType.SelectedIndex = made.Type == ItemType.Armour ? 1 : 0; // The user can pick the other type on that page.
            _filling = false;
            ShowType();
            FillChoices();
            ShowItem(made); // What was typed belongs to the new one now.
            ShowItems();
            listItems.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.EnsureVisible();
        }

        private void DeleteOwn()
        {
            if (!ThemedMessage.Confirm(this, "Delete " + _item.Now.Name + "?" + Lines + "It goes from your project, with its recipe. If you have one in a saved game, that disappears too, once the project in the game is updated.", Text, "Delete it", "Keep it")
                || !Attempt("It could not be deleted.", () => _edits.Undo(_item)))
                return;
            Attempt("It's deleted, but its textures are still in the project's folder.", () => _looks.Delete(_item.InsideName));
            _items.Remove(_item);
            ShowItem(null);
            FillChoices();
            ShowItems();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (_item.IsOwn)
            {
                DeleteOwn();
                return;
            }
            if (!_item.IsChanged || Attempt("It could not be put back.", () => _edits.Undo(_item)))
                ShowChange();
        }

        private void ShowChange()
        {
            RefreshRows(); // All of them, as the first thing from an add-on decides about the others, and an explosion can be shared.
            FillChoices();
            ShowItem(_item);
        }

        private bool Attempt(string problem, Action job)
        {
            try
            {
                job();
                return true;
            }
            catch (Exception ex) when (ex is EasyEditsException || ex is LooksException)
            {
                ThemedMessage.Show(this, problem + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>Asks about a change that isn't saved yet. False to stay with this one.</summary>
        private bool LeaveItem()
        {
            if (_item == null || _working)
                return true;
            ItemValues typed = ReadBoxes(out string problem);
            if (typed != null && typed.IsSame(_item.Now))
                return true;
            if (typed == null)
                return ThemedMessage.Confirm(this, "Your change to " + _item.Now.Name + " can't be saved as it is." + Lines + problem, Text, "Leave it out", "Go back to it");
            return !ThemedMessage.Confirm(this, "Save your change to " + _item.Now.Name + "?", Text, "Save it", "Leave it out") || SaveItem();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!LeaveItem())
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void btnChance_Click(object sender, EventArgs e)
        {
            using (var form = new WorkshopGuideForm(_theme, WorkshopGuide.World))
                form.ShowDialog(this);
        }

        private void btnGuide_Click(object sender, EventArgs e)
        {
            using (var form = new WorkshopGuideForm(_theme, IsArmour ? WorkshopGuide.Armour : WorkshopGuide.Weapons))
                form.ShowDialog(this);
        }

        // ---------------------------------------------------------------- help

        /// <summary>What the user can do next.</summary>
        private string WhatNext()
        {
            return _working ? "One moment..."
                : _items.Count == 0 ? "There's nothing to change here, as the game's weapons and armour could not be read."
                : listItems.Items.Count == 0 ? (cboShow.SelectedIndex == 1 && txtFind.Text.Trim() == "" ? "You haven't changed or made anything yet. Choose the first one in the list above, and click something."
                    : IsArmour ? "Nothing to wear has that in its name. Try one short word, such as leather, combat or suit."
                    : "No weapon has that in its name. Try one short word: the game calls the 10mm pistol just 10mm, and laser guns just Laser.")
                : _item == null ? "Click " + (IsArmour ? "an item" : "a weapon") + " in the list. Its name and numbers then show on the right, for you to change. Or press Make my own version to start there."
                : _edits.WhyNotHere(_item) != null ? "This one belongs in another project. The ones in grey are all like that. Click one in the ordinary colour."
                : lblProblem.Text != "" ? "Something in the boxes can't be used yet. The red words say what."
                : btnSave.Enabled && !_item.IsOwn ? "Next: Save this change alters it for everybody in the game, enemies too. Make my own version leaves it alone, and adds a new one with these numbers."
                : btnSave.Enabled ? "Next: press Save this change. It goes in your project, not in the game yet."
                : _item.IsOwn && _places > 0 && _item.Now.Chance == 0 ? "This one is yours. Want enemies to use it, or to find it? Pick how often at Enemies and loot. Or close this and press Put in the game."
                : _item.IsOwn ? "This one is yours. Type over the boxes to change it, or close this and press Put in the game, or Update the test if it's there already."
                : _item.IsChanged ? "Saved in your project. Change some more, or close this and press Put in the game, or Update the test if it's there already."
                : "Type over the boxes on the right to change this one, or press Make my own version to add a new one beside it.";
        }

        private string WhyOff(Control control)
        {
            return _working ? "ModTether is still reading."
                : _item != null && _edits.WhyNotHere(_item) != null ? _edits.WhyNotHere(_item)
                : control == btnMake ? (_items.Count == 0 ? "there's nothing to make one from." : "something in the boxes can't be used yet. The red words say what.")
                : _item == null ? "nothing is selected. Click one in the list first."
                : control == cboChance ? (_item.IsOwn ? "the original isn't in any list that enemies and loot get their things from." : "this one is the game's own. Press Make my own version, and then enemies and loot can have yours.")
                : control == txtExtra ? "this weapon doesn't have a second sort of damage."
                : control == btnSave ? (lblProblem.Text != "" ? "something in the boxes can't be used yet. The red words say what." : "you haven't changed anything in the boxes yet.")
                : control == btnUndo ? "this one hasn't been changed." : null;
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblItem.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);
            foreach (Label label in new[] { lblInside, lblNameWas, lblDamageWas, lblExtraWas, lblValueWas, lblWeightWas, lblRadiationWas, lblBlastDamageWas, lblBlastFullWas, lblBlastReachWas, lblStatus, lblNote })
                label.ForeColor = _theme.Muted;
            lblProblem.ForeColor = _theme.Missing;
        }

        private void listItems_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listItems_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listItems_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The name takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int others = listItems.Columns.Cast<ColumnHeader>().Where(c => c != colName).Sum(c => c.Width);
            int width = Math.Max(150, listItems.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (colName.Width != width)
                colName.Width = width;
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
