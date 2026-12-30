using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Creatures;
using ModTether.Core.EasyEdits;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>Shows a creature in 3D, and gives it other colours. The painting is done by a PieceCanvas, and the work by the ICreatures and ILooks it is given.</summary>
    public partial class CreatureColourForm : Form
    {
        private readonly ICreatures _creatures;
        private readonly ILooks _looks;
        private readonly Creature _creature;
        private readonly Theme _theme;
        private readonly ColourRow _row;
        private readonly PieceCanvas _canvas;
        private readonly HelpLine _help;
        private ItemLook _look; // Null until it's found.
        private LookColours _all = new LookColours(); // For all that isn't painted by itself.
        private bool _filling;
        private bool _working = true;

        internal CreatureColourForm(ICreatures creatures, ILooks looks, Creature creature, Theme theme)
        {
            _creatures = creatures;
            _looks = looks;
            _creature = creature;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            lblAbout.Text = creature.Now.Name + (creature.IsOwn ? ", made by you" : ". Every one of these in the game gets the colours you save");
            lblHow.Text = "Hold the mouse button down and move to turn it. The wheel zooms." + Environment.NewLine + "Parts that glow in the game keep their glow.";
            _row = new ColourRow(pnlColours, btnRed, ShowState);
            _canvas = new PieceCanvas(picView, null, looks, _row, () => _all, ShowState);
            btnOwn.Visible = creature.IsPainted;
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, WhyOff, lblOff);
            ApplyTheme();
            ShowState();
        }

        /// <summary>Its models as one, as they're all on it at the same time.</summary>
        private static LookModel Together(List<ItemModel> models)
        {
            var swaps = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, ItemMaterial> material in models.SelectMany(m => m.Materials))
                swaps[material.Key] = new LookMaterial { Name = material.Value.Name, Shade = material.Value.Shade };
            List<string> names = models.Select(m => m.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            return new LookModel { Name = names[0], Use = models[0].Use, Attached = names.Skip(1).ToList(), Swaps = swaps };
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            string problem = null;
            try
            {
                ItemLook look = await Task.Run(() => _looks.Find(new[] { Together(_creatures.FindModels(_creature)) }));
                if (IsDisposed)
                    return;
                problem = look.Problem;
                if (problem == null)
                {
                    _look = look;
                    _filling = true;
                    cboView.Items.AddRange(_looks.ListScenes(look).ToArray());
                    if (cboView.Items.Count > 0)
                        cboView.SelectedIndex = 0;
                    _filling = false;
                    lblView.Visible = cboView.Visible = cboView.Items.Count > 1;
                    await ShowSceneAsync();
                }
            }
            catch (Exception ex) when (ex is CreaturesException || ex is LooksException)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _working = false;
            ShowState();
            if (problem != null)
                ThemedMessage.Show(this, "This one can't have other colours." + Lines + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Lines
        {
            get { return Environment.NewLine + Environment.NewLine; }
        }

        private async Task ShowSceneAsync()
        {
            int number = cboView.SelectedIndex;
            LookScene scene = number < 0 ? null : await Task.Run(() => _looks.OpenScene(_look, number));
            if (!IsDisposed)
                _canvas.Show(_look, scene);
        }

        private async void cboView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            try
            {
                await ShowSceneAsync();
            }
            catch (LooksException ex)
            {
                if (!IsDisposed)
                    ThemedMessage.Show(this, "This one can't be shown." + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------- painting

        private bool IsPainted
        {
            get { return _look != null && _look.Parts.Any(_all.Changes); }
        }

        /// <summary>Gives all of it one colour, or its own back. That goes for the pieces that were painted too.</summary>
        private void PaintAll(Color? colour)
        {
            LookColours before = _all;
            _canvas.Remember(() => _all = before);
            _canvas.TakeOffAll();
            _all = new LookColours { Main = colour, Second = colour };
            _canvas.Redraw();
            ShowState();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            PaintAll(_row.Colour);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (PieceCanvas.Confirm(this, _look, "Undo all your painting?", "Undo all"))
                PaintAll(null);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            _canvas.Undo();
        }

        private void btnFront_Click(object sender, EventArgs e)
        {
            _canvas.Turn(0);
        }

        private void btnBehind_Click(object sender, EventArgs e)
        {
            _canvas.Turn(180);
        }

        private void chkPatch_CheckedChanged(object sender, EventArgs e)
        {
            _canvas.IsPatch = chkPatch.Checked;
        }

        // ---------------------------------------------------------------- saving

        private async void btnDone_Click(object sender, EventArgs e)
        {
            _working = true;
            ShowState();
            string problem = null;
            try
            {
                await Task.Run(MakeColours);
            }
            catch (Exception ex) when (ex is CreaturesException || ex is LooksException)
            {
                problem = ex.Message;
            }
            _working = false;
            if (IsDisposed)
                return;
            if (problem == null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            ShowState();
            ThemedMessage.Show(this, "Its colours could not be saved." + Lines + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MakeColours()
        {
            string name = _creatures.LookName(_creature);
            try
            {
                _creatures.SetMaterials(_creature, _looks.Make(_look, _all, name).ToDictionary(m => m.Key, m => new ItemMaterial { Name = m.Value.Name, Shade = m.Value.Shade }));
            }
            catch
            {
                // Its old textures may be gone already, and then it must not ask the game for those any more.
                TakeOff(name);
                throw;
            }
        }

        private void TakeOff(string name)
        {
            _creatures.TakeOffMaterials(_creature);
            _looks.Delete(name);
        }

        private void btnOwn_Click(object sender, EventArgs e)
        {
            if (!ThemedMessage.Confirm(this, "Give " + _creature.Now.Name + " its own colours back?" + Lines + "The colours you saved for it earlier will be gone. Its numbers stay as you made them.", Text, "Give them back", "Keep mine"))
                return;
            try
            {
                TakeOff(_creatures.LookName(_creature));
                DialogResult = DialogResult.Abort; // Closes without asking about what was painted.
            }
            catch (Exception ex) when (ex is CreaturesException || ex is LooksException)
            {
                ThemedMessage.Show(this, "That didn't work." + Lines + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_working && _look != null)
                e.Cancel = true; // It's nearly done.
            else if (DialogResult == DialogResult.Cancel && IsPainted && !PieceCanvas.Confirm(this, _look, "Close this without saving its colours?", "Close it"))
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _canvas.Clear();
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- help and looks

        private void ShowState()
        {
            bool canPaint = _look != null && !_working;
            _row.Show(_theme, canPaint);
            _canvas.CanPaint = canPaint;
            lblPick.Text = "1. Pick a colour: " + _row.Words;
            lblClick.Text = _canvas.WasSame ? "It has that colour already" : "Or click a piece to paint just that";
            btnAll.Enabled = canPaint && !_row.IsBack;
            btnFront.Enabled = btnBehind.Enabled = chkPatch.Enabled = canPaint && _canvas.HasScene;
            btnUndo.Enabled = canPaint && _canvas.CanUndo;
            btnClear.Enabled = btnDone.Enabled = canPaint && IsPainted;
            btnOwn.Enabled = !_working;
            _help.Show();
        }

        private string WhatNext()
        {
            return _working ? (_look == null ? "Getting it ready..." : "Making its textures...")
                : _look == null ? "This one can't have other colours. Press Cancel to go back."
                : IsPainted ? "Press Save its colours when you like it. It goes in your project, not in the game yet."
                : _creature.IsPainted ? "This is what the game's own looks like. What you paint now takes the place of the colours you saved earlier."
                : "Pick a colour on the right, and press Paint all of it. Turn it around by holding the mouse button down and moving.";
        }

        private string WhyOff(Control control)
        {
            return _working ? "ModTether is still busy with it."
                : _look == null ? "this one can't have other colours."
                : control == btnAll ? "Take off is only for one piece. Pick a colour first."
                : control == btnUndo || control == btnClear || control == btnDone ? "you haven't painted anything yet." : null;
        }

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            _help.UseTheme(_theme);
            Blueprint.ApplyTo(pnlHeader, lblTitle, lblAbout);
            picView.BackColor = _theme.Surface;
            _row.Show(_theme, true);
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
