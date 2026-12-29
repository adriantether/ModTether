using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>The large window for painting an item piece by piece. The work is done by a PieceCanvas.</summary>
    public partial class PiecesForm : Form
    {
        private readonly ILooks _looks;
        private readonly ItemLook _look;
        private readonly Theme _theme;
        private readonly string _picture;
        private readonly int _start;
        private readonly ColourRow _row;
        private readonly PieceCanvas _canvas;
        private readonly HelpLine _help;
        private readonly Dictionary<LookPart, Dictionary<int, Color?>> _before;
        private readonly bool _isWeapon;
        private bool _opening = true;

        /// <param name="colours">Those for all that isn't painted by itself.</param>
        /// <param name="view">Which of its models to begin with.</param>
        /// <param name="brush">The colour to begin with.</param>
        /// <param name="isWeapon">True for something that has a left and a right side to look at, rather than a front and a back.</param>
        internal PiecesForm(ILooks looks, ItemLook look, LookColours colours, int view, Color? brush, string item, bool isWeapon, string picture, Theme theme)
        {
            _looks = looks;
            _look = look;
            _start = view;
            _isWeapon = isWeapon;
            _theme = theme;
            _picture = picture;
            _before = PieceCanvas.Keep(look);
            InitializeComponent();
            AppFonts.ApplyTo(this);
            if (isWeapon)
            {
                btnFront.Text = "Left";
                btnBehind.Text = "Right";
                toolTip.SetToolTip(btnFront, "Turns it to show its left side.");
                toolTip.SetToolTip(btnBehind, "Turns it to show its right side.");
            }
            lblAbout.Text = "Turn " + item + " around, and click what you want to paint";
            lblHow.Text = "Hold the mouse button down and move to turn it. The wheel zooms." + Environment.NewLine + Environment.NewLine
                + "If two pieces light up together, they always have the same colour.";
            _row = new ColourRow(pnlColours, btnRed, ShowState);
            _row.Choose(brush);
            _canvas = new PieceCanvas(picView, null, looks, _row, () => colours, ShowState) { CanPaint = true };
            _help = new HelpLine(this, lblHelp, toolTip, WhatNext, c => c == btnUndo || c == btnClear ? "you haven't painted a piece here yet." : null, lblOff);
            ApplyTheme();
            ShowState();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            cboView.Items.AddRange(_looks.ListScenes(_look).ToArray());
            cboView.SelectedIndex = _start;
        }

        private async void cboView_SelectedIndexChanged(object sender, EventArgs e)
        {
            int number = cboView.SelectedIndex;
            _opening = true;
            _canvas.Show(_look, null);
            ShowState();
            string problem = null;
            try
            {
                LookScene scene = await Task.Run(() => _looks.OpenScene(_look, number));
                if (IsDisposed)
                    return;
                _canvas.Show(_look, scene);
            }
            catch (LooksException ex)
            {
                problem = ex.Message;
            }
            if (IsDisposed)
                return;
            _opening = false;
            ShowState();
            if (problem != null)
                ThemedMessage.Show(this, "This one can't be shown." + Environment.NewLine + Environment.NewLine + problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnFront_Click(object sender, EventArgs e)
        {
            _canvas.Turn(_isWeapon ? 180 : 0);
        }

        private void btnBehind_Click(object sender, EventArgs e)
        {
            _canvas.Turn(_isWeapon ? 0 : 180);
        }

        private void chkPatch_CheckedChanged(object sender, EventArgs e)
        {
            _canvas.IsPatch = chkPatch.Checked;
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            _canvas.Undo();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!PieceCanvas.Confirm(this, _look, "Undo all your painting?", "Undo all"))
                return;
            _canvas.Remember();
            _canvas.TakeOffAll();
            _canvas.Redraw();
            ShowState();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK && _canvas.CanUndo && !PieceCanvas.Confirm(this, _look, "Go back without what you painted here?", "Go back"))
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
                PieceCanvas.PutBack(_before);
            _canvas.Clear();
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------- help and looks

        private void ShowState()
        {
            _row.Show(_theme, true);
            lblPick.Text = "1. Pick a colour: " + _row.Words;
            lblClick.Text = _canvas.WasSame ? "It has that colour already" : "2. Click a piece to paint it";
            btnUndo.Enabled = _canvas.CanUndo;
            btnClear.Enabled = _look.Parts.Any(p => p.Pieces.Count > 0);
            _help.Show();
        }

        private string WhatNext()
        {
            int painted = _look.Parts.Sum(p => p.Pieces.Count);
            return _opening ? "Getting it ready..."
                : !_canvas.HasScene ? "There's nothing here that can have a colour. Choose another in the list on the right, or press Cancel."
                : painted == 0 ? "Pick a colour on the right, and then click a piece. Turn it around by holding the mouse button down and moving."
                : painted + (painted == 1 ? " piece" : " pieces") + " painted. Press Done when you like it. Nothing is made until you press Make it on the page before.";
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
            Blueprint.DrawHeader(e.Graphics, pnlHeader.ClientRectangle, _picture);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
