using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Creatures;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>Changes the numbers and colours of the game's creatures, and makes copies of them. All the work is done by the ICreatures and ILooks it is given.</summary>
    public partial class CreaturesForm : Form
    {
        private readonly ICreatures _creatures;
        private readonly ILooks _looks;
        private readonly Theme _theme;
        private readonly HelpLine _help;
        private readonly Dictionary<string, string> _noColour = new Dictionary<string, string>(); // Why not, for the ones that were looked at. Null if it can.
        private List<Creature> _all = new List<Creature>();
        private Creature _creature; // The one in the boxes.
        private bool _working = true;
        private bool _filling;

        internal CreaturesForm(ICreatures creatures, ILooks looks, string project, Theme theme)
        {
            _creatures = creatures;
            _looks = looks;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = "Change the numbers and colours of creatures, or make your own from them, in " + project;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            ApplyTheme();
            FillChoices();
            ShowCreature(null);
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            lblStatus.Text = "Reading the game's creatures...";
            string problem = null;
            try
            {
                List<Creature> all = await Task.Run(() =>
                {
                    List<Creature> found = _creatures.Load();
                    foreach (Creature first in found.Where(c => !c.IsOwn).GroupBy(c => c.From).Select(g => g.First()))
                        FindNoColour(first); // The first one from each plugin takes a moment, so that's done here.
                    return found;
                });
                if (IsDisposed)
                    return;
                _all = all;
            }
            catch (CreaturesException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _working = false;
            FillChoices();
            ShowList();
            if (problem != null)
                ThemedMessage.Show(this, "The game's creatures could not be read." + Lines + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtFind.Focus();
        }

        // ---------------------------------------------------------------- the list

        private void FillChoices()
        {
            int shown = Math.Max(0, cboShow.SelectedIndex);
            string kind = cboKind.SelectedIndex > 0 ? cboKind.Text : null;
            _filling = true;
            cboShow.Items.Clear();
            cboShow.Items.Add("Creatures you can meet (" + _all.Count(c => c.IsUsual || c.IsChanged) + ")");
            cboShow.Items.Add("Changed or made in this project (" + _all.Count(c => c.IsChanged) + ")");
            cboShow.Items.Add("Everything (" + _all.Count + ")");
            cboShow.SelectedIndex = shown;
            cboKind.Items.Clear();
            cboKind.Items.Add("All kinds");
            cboKind.Items.AddRange(_all.Select(c => c.Kind).Distinct().OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase).ToArray());
            cboKind.SelectedIndex = kind == null ? 0 : Math.Max(0, cboKind.Items.IndexOf(kind));
            _filling = false;
        }

        private void ShowList()
        {
            string[] words = txtFind.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            List<Creature> shown = _all.Where(c => cboShow.SelectedIndex == 2 || c.IsChanged || (cboShow.SelectedIndex == 0 && c.IsUsual))
                .Where(c => cboKind.SelectedIndex <= 0 || c.Kind == cboKind.Text).Where(c => words.All(w => Has(c, w))).ToList();
            _filling = true;
            listCreatures.BeginUpdate();
            listCreatures.Items.Clear();
            foreach (Creature creature in shown)
                listCreatures.Items.Add(new ListViewItem(TextsOf(creature)) { Tag = creature, ForeColor = ColourOf(creature), Selected = creature == _creature });
            listCreatures.EndUpdate();
            _filling = false;
            FitColumns();
            ShowState();
        }

        private static bool Has(Creature creature, string word)
        {
            return (creature.Now.Name + " " + creature.Before.Name + " " + creature.InsideName).IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static string[] TextsOf(Creature creature)
        {
            CreatureValues now = creature.Now;
            return new[]
            {
                now.Name + (creature.IsPainted ? "  (painted)" : ""), now.Level.ToString("N0") + (creature.GrowsWithPlayer ? "+" : ""), now.Health.ToString("N0"), now.Damage?.ToString("N0") ?? "-",
                now.Resistance.ToString("N0") + " / " + now.EnergyResistance.ToString("N0"), creature.Kind, creature.FromName
            };
        }

        private Color ColourOf(Creature creature)
        {
            return creature.IsChanged ? _theme.Installed : creature.IsUsual && _creatures.WhyNotHere(creature) == null ? _theme.Text : _theme.Muted;
        }

        /// <summary>After a change, with the list and the place in it left alone.</summary>
        private void RefreshRows()
        {
            foreach (ListViewItem row in listCreatures.Items)
            {
                string[] texts = TextsOf((Creature)row.Tag);
                for (int i = 0; i < texts.Length; i++)
                {
                    if (row.SubItems[i].Text != texts[i])
                        row.SubItems[i].Text = texts[i];
                }
                row.ForeColor = ColourOf((Creature)row.Tag);
            }
            listCreatures.Invalidate();
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowList();
        }

        private void listCreatures_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Moving from one to another first says that nothing is selected.
            if (_filling || listCreatures.SelectedItems.Count == 0 || listCreatures.SelectedItems[0].Tag == _creature)
                return;
            var next = (Creature)listCreatures.SelectedItems[0].Tag;
            if (LeaveCreature())
                ShowCreature(next);
            else
                SelectRow(_creature);
        }

        private void SelectRow(Creature creature)
        {
            _filling = true;
            foreach (ListViewItem row in listCreatures.Items)
                row.Selected = row.Tag == creature;
            _filling = false;
        }

        // ---------------------------------------------------------------- the boxes

        private void ShowCreature(Creature creature)
        {
            _creature = creature;
            pnlEdit.AutoScrollPosition = Point.Empty; // It scrolls if the notes don't fit.
            _filling = true;
            lblCreature.Text = creature == null ? "Click a creature to change it" : creature.Now.Name;
            lblInside.Text = creature == null ? "" : creature.IsOwn ? (creature.CopyOf == null ? "Made by you" : "Made by you, from " + creature.CopyOf) : creature.FromName + ", where it's called " + creature.InsideName;
            CreatureValues now = creature?.Now;
            txtName.Text = now?.Name ?? "";
            txtHealth.Text = now?.Health.ToString() ?? "";
            txtDamage.Text = now?.Damage?.ToString() ?? "";
            txtResistance.Text = now?.Resistance.ToString() ?? "";
            txtEnergy.Text = now?.EnergyResistance.ToString() ?? "";
            txtLevel.Text = now?.Level.ToString() ?? "";
            lblLevel.Text = creature != null && creature.GrowsWithPlayer ? "Level, at least" : "Level";
            btnUndo.Text = creature != null && creature.IsOwn ? "Delete my version" : "Put it back as it was";
            toolTip.SetToolTip(btnUndo, creature != null && creature.IsOwn ? "Takes this one out of the project, with its colours. The one it was copied from stays."
                : "Takes your changes to this one out of the project, its colours too. Your changes to others stay.");
            _filling = false;
            ShowState();
        }

        private void ShowState()
        {
            string clash = _creature == null || _working ? null : _creatures.WhyNotHere(_creature);
            bool canType = _creature != null && !_working && clash == null;
            txtName.Enabled = txtHealth.Enabled = txtResistance.Enabled = txtEnergy.Enabled = txtLevel.Enabled = canType;
            txtDamage.Enabled = canType && _creature.Now.Damage != null;
            txtFind.Enabled = cboShow.Enabled = cboKind.Enabled = !_working;
            string problem = null;
            CreatureValues typed = canType ? ReadBoxes(out problem) : null;
            bool isDifferent = canType && (typed == null || !typed.IsSame(_creature.Now));
            lblProblem.Text = problem ?? "";
            btnSave.Enabled = isDifferent && problem == null;
            btnUndo.Enabled = canType && (_creature.IsChanged || isDifferent);
            btnMake.Enabled = canType && problem == null;
            btnColour.Enabled = canType && FindNoColour(_creature) == null;
            btnColour.Text = _creature != null && _creature.IsPainted ? "Change its colours again..." : "Change its colours...";

            CreatureValues before = _creature?.Before;
            lblNameWas.Text = before == null || _creature.IsOwn || txtName.Text.Trim() == before.Name ? "" : "was " + before.Name;
            ShowWas(lblHealthWas, txtHealth, before?.Health);
            ShowWas(lblDamageWas, txtDamage, before?.Damage);
            ShowWas(lblResistanceWas, txtResistance, before?.Resistance);
            ShowWas(lblEnergyWas, txtEnergy, before?.EnergyResistance);
            ShowWas(lblLevelWas, txtLevel, before?.Level);
            if (_creature != null && _creature.Now.Damage == null)
                lblDamageWas.Text = "it only shoots";
            if (_creature != null && _creature.GrowsWithPlayer && lblLevelWas.Text == "")
                lblLevelWas.Text = "or yours, if higher";
            lblNote.Text = _working ? "" : NoteFor(_creature);
            if (!_working)
            {
                int changed = _all.Count(c => c.IsChanged && !c.IsOwn), made = _all.Count(c => c.IsOwn), shown = listCreatures.Items.Count;
                lblStatus.Text = changed + made == 0 ? shown.ToString("N0") + (shown == 1 ? " creature" : " creatures")
                    : (changed == 0 ? "" : changed + " changed") + (changed > 0 && made > 0 ? " and " : "") + (made == 0 ? "" : made + " made by you") + ", in " + _creatures.PluginName;
            }
            _help.Show();
        }

        private void ShowWas(Label label, TextBox box, int? before)
        {
            label.Text = before == null || before.ToString() == box.Text.Trim() ? "" : (_creature.IsOwn ? "original has " : "was ") + before;
        }

        /// <summary>Null if something in the boxes can't be used.</summary>
        private CreatureValues ReadBoxes(out string problem)
        {
            string wrong = null;
            int Number(TextBox box, Label label)
            {
                if (int.TryParse(box.Text.Trim(), NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out int number))
                    return number;
                wrong = wrong ?? label.Text.Split(',')[0] + " has to be a whole number, such as 100.";
                return 1;
            }
            var values = new CreatureValues
            {
                Name = txtName.Text.Trim(),
                Health = Number(txtHealth, lblHealth),
                Damage = _creature.Now.Damage == null ? (int?)null : Number(txtDamage, lblDamage),
                Resistance = Number(txtResistance, lblResistance),
                EnergyResistance = Number(txtEnergy, lblEnergy),
                Level = Number(txtLevel, lblLevel)
            };
            // Some of the game's own have a number that can't be typed here, such as level 0. That's fine as long as it stays.
            problem = wrong ?? (values.IsSame(_creature.Now) ? null : _creatures.Check(values));
            return problem == null ? values : null;
        }

        private void value_Changed(object sender, EventArgs e)
        {
            if (!_filling)
                ShowState();
        }

        /// <summary>Why it can't have other colours, or null if it can.</summary>
        private string FindNoColour(Creature creature)
        {
            if (_noColour.TryGetValue(creature.InsideName, out string why))
                return why;
            try
            {
                _creatures.FindModels(creature);
            }
            catch (CreaturesException ex)
            {
                why = ex.Message;
            }
            return _noColour[creature.InsideName] = why;
        }

        private string NoteFor(Creature creature)
        {
            var notes = new List<string>();
            if (creature == null)
                notes.Add("This changes what's in the game already. It doesn't put anything new in the world. One project can have creatures from the main game and one add-on, such as Far Harbor.");
            else if (_creatures.WhyNotHere(creature) != null)
                notes.Add(char.ToUpperInvariant(_creatures.WhyNotHere(creature)[0]) + _creatures.WhyNotHere(creature).Substring(1) + " To use it, close this, and press New project to make one for " + creature.FromName + ".");
            else
            {
                if (creature.IsOwn)
                    notes.Add("It isn't in the world by itself. To meet it, save your game, open the console and type  help \"" + creature.Now.Name + "\" 4 NPC_  to see its code. Then type  player.placeatme CODE 1  with that code.");
                else
                    notes.Add("A change goes for every one of these in the game. Ones you've met already may keep their old numbers for a while.");
                if (creature.AlsoFor.Count > 0)
                    notes.Add("These get the same numbers, but keep their own name and colours: " + string.Join(", ", creature.AlsoFor.Take(8)) + (creature.AlsoFor.Count > 8 ? ", and " + (creature.AlsoFor.Count - 8) + " more" : "") + ".");
                string noColour = FindNoColour(creature);
                if (noColour != null)
                    notes.Add("Colours: " + noColour);
                else if (creature.Kind == "Feral ghoul" || creature.Kind == "Super mutant")
                    notes.Add("Colours: its head is a separate part, and keeps its own colour.");
                if (!creature.IsOwn && !creature.From.StartsWith("Fallout4", StringComparison.OrdinalIgnoreCase))
                    notes.Add("The game takes this one from " + creature.FromName + ", so anybody who uses your mod needs that too, and this project is then the one for " + creature.FromName + ".");
            }
            if (_creatures.Unread.Count > 0)
                notes.Add("These plugins could not be read, so what they change isn't here: " + string.Join(", ", _creatures.Unread) + ".");
            return string.Join(Lines, notes);
        }

        // ---------------------------------------------------------------- doing things

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveCreature();
        }

        private bool SaveCreature()
        {
            CreatureValues values = ReadBoxes(out _);
            if (values == null || !Attempt("That change could not be saved.", () => _creatures.Save(_creature, values)))
                return false;
            ShowChange();
            return true;
        }

        private void btnColour_Click(object sender, EventArgs e)
        {
            if (!LeaveCreature())
                return;
            ShowCreature(_creature); // Without what was typed, if that was left out.
            using (var form = new CreatureColourForm(_creatures, _looks, _creature, _theme))
                form.ShowDialog(this);
            ShowChange();
        }

        private void btnMake_Click(object sender, EventArgs e)
        {
            CreatureValues values = ReadBoxes(out _);
            if (values == null)
                return;
            // With the same name, there would be no telling them apart.
            if (_all.Any(c => c.Now.Name.Equals(values.Name, StringComparison.CurrentCultureIgnoreCase)))
                values = values.Copy(NewName(values.Name));
            Creature made = null;
            if (!Attempt("It could not be made.", () => made = _creatures.MakeOwn(_creature, values)))
                return;
            _all.Add(made);
            _all = _all.OrderBy(c => c.Now.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(c => c.Now.Level).ThenBy(c => c.InsideName, StringComparer.Ordinal).ToList();
            _filling = true;
            txtFind.Text = "";
            cboKind.SelectedIndex = 0;
            _filling = false;
            FillChoices();
            ShowCreature(made); // What was typed belongs to the new one now.
            ShowList();
            listCreatures.SelectedItems.Cast<ListViewItem>().FirstOrDefault()?.EnsureVisible();
            txtName.Focus();
            txtName.SelectAll();
        }

        private string NewName(string name)
        {
            string stem = name.StartsWith("My ") ? name : "My " + name;
            stem = stem.Length > CreatureValues.LongestName - 4 ? stem.Substring(0, CreatureValues.LongestName - 4).Trim() : stem;
            for (int i = 1; ; i++)
            {
                string free = i == 1 ? stem : stem + " " + i;
                if (!_all.Any(c => c.Now.Name.Equals(free, StringComparison.CurrentCultureIgnoreCase)))
                    return free;
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            string name = _creature.Now.Name;
            if (_creature.IsOwn && !ThemedMessage.Confirm(this, "Delete " + name + "?" + Lines + "It goes from your project, with its colours. If there's one in a saved game, that disappears too, once the project in the game is updated.", Text, "Delete it", "Keep it"))
                return;
            if (_creature.IsPainted && !_creature.IsOwn && !ThemedMessage.Confirm(this, "Put " + name + " back as it was?" + Lines + "The colours you gave it will be gone too.", Text, "Put it back", "Keep my changes"))
                return;
            if (_creature.IsChanged)
            {
                bool wasPainted = _creature.IsPainted;
                string look = _creatures.LookName(_creature);
                if (!Attempt("It could not be put back.", () => _creatures.Undo(_creature)))
                    return;
                if (wasPainted)
                    Attempt("It's done, but its textures are still in the project's folder.", () => _looks.Delete(look));
            }
            if (!_creature.IsOwn)
            {
                ShowChange();
                return;
            }
            _all.Remove(_creature);
            ShowCreature(null);
            FillChoices();
            ShowList();
        }

        private void ShowChange()
        {
            RefreshRows(); // All of them, as the first one from an add-on decides about the others.
            FillChoices();
            ShowCreature(_creature);
        }

        private bool Attempt(string problem, Action job)
        {
            try
            {
                job();
                return true;
            }
            catch (Exception ex) when (ex is CreaturesException || ex is LooksException)
            {
                ThemedMessage.Show(this, problem + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>Asks about a change that isn't saved yet. False to stay with this one.</summary>
        private bool LeaveCreature()
        {
            if (_creature == null || _working)
                return true;
            CreatureValues typed = ReadBoxes(out string problem);
            if (typed != null && typed.IsSame(_creature.Now))
                return true;
            if (typed == null)
                return ThemedMessage.Confirm(this, "Your change to " + _creature.Now.Name + " can't be saved as it is." + Lines + problem, Text, "Leave it out", "Go back to it");
            return !ThemedMessage.Confirm(this, "Save your change to " + _creature.Now.Name + "?", Text, "Save it", "Leave it out") || SaveCreature();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!LeaveCreature())
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void btnGuide_Click(object sender, EventArgs e)
        {
            using (var form = new WorkshopGuideForm(_theme, WorkshopGuide.Creatures))
                form.ShowDialog(this);
        }

        // ---------------------------------------------------------------- help

        /// <summary>What the user can do next.</summary>
        private string WhatNext()
        {
            return _working ? "One moment..."
                : _all.Count == 0 ? "There's nothing to change here, as the game's creatures could not be read."
                : listCreatures.Items.Count == 0 ? (cboShow.SelectedIndex == 1 && txtFind.Text.Trim() == "" ? "You haven't changed or made any here. Choose the first one in the list above, and click a creature."
                    : "No creature fits that. Try one short word, such as roach, ghoul or bot, and choose All kinds.")
                : _creature == null ? "Click a creature in the list. Its name and numbers then show on the right, for you to change."
                : _creatures.WhyNotHere(_creature) != null ? "This one belongs in another project. The ones in grey are all like that. Click one in the ordinary colour."
                : lblProblem.Text != "" ? "Something in the boxes can't be used yet. The red words say what."
                : btnSave.Enabled && !_creature.IsOwn ? "Next: Save this change alters every one of these in the game. Make my own version leaves them alone, and adds a new one with these numbers."
                : btnSave.Enabled ? "Next: press Save this change. It goes in your project, not in the game yet."
                : _creature.IsOwn ? "This one is yours. Change its name, numbers and colours. Then close this and press Put in the game, or Update the test if it's there already."
                : _creature.IsChanged ? "Saved in your project. Change some more, or close this and press Put in the game, or Update the test if it's there already."
                : "Type over the boxes on the right, or press Change its colours. Make my own version adds a new one beside it.";
        }

        private string WhyOff(Control control)
        {
            string clash = _working || _creature == null ? null : _creatures.WhyNotHere(_creature);
            return _working ? "ModTether is still reading."
                : _creature == null ? "nothing is selected. Click a creature in the list first."
                : clash != null ? clash
                : control == btnColour ? FindNoColour(_creature)
                : control == txtDamage ? "this one has no claws, teeth or fists. It only shoots."
                : lblProblem.Text != "" ? "something in the boxes can't be used yet. The red words say what."
                : control == btnSave ? "you haven't changed anything in the boxes yet."
                : control == btnUndo ? "this one hasn't been changed." : null;
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            lblCreature.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);
            foreach (Label label in new[] { lblInside, lblNameWas, lblHealthWas, lblDamageWas, lblResistanceWas, lblEnergyWas, lblLevelWas, lblStatus, lblNote })
                label.ForeColor = _theme.Muted;
            lblProblem.ForeColor = _theme.Missing;
        }

        private void listCreatures_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            _theme.DrawHeading(e);
        }

        private void listCreatures_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            _theme.DrawCell(e);
        }

        private void listCreatures_Resize(object sender, EventArgs e)
        {
            FitColumns();
        }

        /// <summary>The name takes up whatever the other columns leave.</summary>
        private void FitColumns()
        {
            int others = listCreatures.Columns.Cast<ColumnHeader>().Where(c => c != colName).Sum(c => c.Width);
            int width = Math.Max(150, listCreatures.Width - SystemInformation.VerticalScrollBarWidth - 4 - others);
            if (colName.Width != width)
                colName.Width = width;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle, "Paw");
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
