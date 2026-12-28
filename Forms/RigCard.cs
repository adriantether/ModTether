using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>One rig in the list: a picture of its PC, what it's set to, and a button to switch to it.</summary>
    public class RigCard : Panel
    {
        private const TextFormatFlags TextFlags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        private readonly Button _switch = new Button { Text = "Switch" };
        private readonly Button _link = new Button { Text = "Link" };
        private readonly Button _more = new Button { Text = "..." };
        private readonly List<string> _lines;
        private readonly PcInfo _pc;
        private readonly string _packLine;
        private readonly bool _packReady;
        private Theme _theme = Theme.Light;
        private Font _heading;

        internal event EventHandler SwitchClicked;
        internal event EventHandler LinkClicked;
        internal event EventHandler MoreClicked;

        /// <param name="setup">Null for the player's original settings, which aren't a setup but a copy of the files.</param>
        /// <param name="isFixed">True for the two that are always there and can't be changed.</param>
        /// <param name="action">What the main button says. Greyed out if it is "In use".</param>
        /// <param name="packLine">About the linked modpack, or null if there isn't one.</param>
        /// <param name="packReady">True if all of the linked modpack's mods are installed.</param>
        internal RigCard(SettingsSetup setup, string title, IEnumerable<string> lines, bool isFixed, bool inUse, string action = "Switch",
            string packLine = null, bool packReady = false)
        {
            _packLine = packLine;
            _packReady = packReady;
            Setup = setup;
            Text = title;
            InUse = inUse;
            _lines = lines.Where(l => l != "").ToList();
            _pc = isFixed ? new PcInfo() : setup.ToPcInfo();
            Dock = DockStyle.Top;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _switch.Text = action;
            _switch.Enabled = action != "In use";
            _switch.AccessibleName = action + ": " + title;
            _switch.Click += (sender, e) => SwitchClicked?.Invoke(this, EventArgs.Empty);
            _link.Text = packLine == null ? "Link" : "Unlink";
            _link.AccessibleName = (packLine == null ? "Link a modpack to " : "Unlink the modpack from ") + title;
            _link.Visible = !isFixed;
            _link.Click += (sender, e) => LinkClicked?.Invoke(this, EventArgs.Empty);
            _more.AccessibleName = "More for " + title;
            _more.Visible = !isFixed;
            _more.Click += (sender, e) => MoreClicked?.Invoke(this, EventArgs.Empty);
            Controls.Add(_switch);
            Controls.Add(_link);
            Controls.Add(_more);
        }

        internal SettingsSetup Setup { get; private set; }

        internal bool InUse { get; private set; }

        internal Control LinkButton
        {
            get { return _link; }
        }

        /// <summary>Where the menu opens.</summary>
        internal Control MoreButton
        {
            get { return _more; }
        }

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            _heading?.Dispose();
            _heading = AppFonts.CreateHeading(13) ?? new Font(Font.FontFamily, 12, FontStyle.Bold);
            Height = Unit(8) + Math.Max(Unit(84), Unit(12) + _heading.Height + (_lines.Count + (_packLine == null ? 0 : 1)) * (Font.Height + Unit(2)) + Unit(10));
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _heading?.Dispose();
            base.Dispose(disposing);
        }

        private int Unit(int size)
        {
            return size * Math.Max(16, Font.Height) / 16;
        }

        private bool HasPicture
        {
            get { return Width >= Unit(600); }
        }

        /// <summary>The card without the gap below it.</summary>
        private Rectangle Plate
        {
            get { return new Rectangle(1, 1, Width - 3, Height - Unit(8) - 2); }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Width < 100)
                return;
            Rectangle plate = Plate;
            int height = Unit(34), top = plate.Y + (plate.Height - height) / 2;
            _more.SetBounds(plate.Right - Unit(12) - Unit(36), top, Unit(36), height);
            _link.SetBounds(_more.Left - Unit(8) - Unit(76), top, Unit(76), height);
            _switch.SetBounds(_link.Left - Unit(8) - Unit(92), top, Unit(92), height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle plate = Plate;
            using (var back = new SolidBrush(_theme.Surface))
                g.FillRectangle(back, plate);
            using (var edge = new Pen(InUse ? _theme.ChangedColor : _theme.Border, InUse ? 2 : 1))
                g.DrawRectangle(edge, plate);

            int left = plate.X + Unit(14);
            if (HasPicture)
            {
                var place = new RectangleF(left, plate.Y + Unit(8), Unit(150), plate.Height - Unit(16));
                if (_pc.Graphics != "")
                    PcPictures.DrawGraphics(g, place, _pc, _theme);
                else
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    Theme.DrawCog(g, place.X + place.Width / 2, place.Y + place.Height / 2, Math.Min(place.Height, place.Width) * 0.42f, 10, 0,
                        _theme.Border, _theme.Surface);
                }
                left += Unit(150) + Unit(16);
            }

            int width = _switch.Left - Unit(10) - left, top = plate.Y + Unit(9);
            TextRenderer.DrawText(g, Text, _heading ?? Font, new Rectangle(left - 1, top, width, (_heading ?? Font).Height + 2),
                _theme.HasRivets ? _theme.HeaderTitle : _theme.Text, TextFlags);
            top += (_heading ?? Font).Height + Unit(3);
            for (int i = 0; i < _lines.Count; i++)
            {
                TextRenderer.DrawText(g, _lines[i], Font, new Rectangle(left, top, width, Font.Height + 2), i == 0 ? _theme.Text : _theme.Muted, TextFlags);
                top += Font.Height + Unit(2);
            }
            if (_packLine != null)
            {
                TextRenderer.DrawText(g, _packLine, Font, new Rectangle(left, top, width, Font.Height + 2),
                    _packReady ? _theme.Installed : _theme.Waiting, TextFlags);
            }
        }
    }

    /// <summary>The scrolling list of rigs.</summary>
    public class RigList : Panel
    {
        public RigList()
        {
            AutoScroll = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        internal void UseTheme(Theme theme)
        {
            foreach (RigCard card in Controls.OfType<RigCard>())
                card.UseTheme(theme);
            FitScrolling();
        }

        /// <summary>Says how much there is to scroll through, as it isn't always worked out when the cards change.</summary>
        private void FitScrolling()
        {
            AutoScrollMinSize = new Size(0, Controls.Cast<Control>().Sum(c => c.Height) + Padding.Vertical);
        }

        internal void Fill(IList<RigCard> cards, Theme theme)
        {
            int scrolled = -AutoScrollPosition.Y;
            SuspendLayout();
            foreach (Control old in Controls.Cast<Control>().ToList())
                old.Dispose(); // Takes it out of the list too.
            // The control added last goes at the top when docking.
            for (int i = cards.Count - 1; i >= 0; i--)
            {
                cards[i].TabIndex = i;
                Controls.Add(cards[i]);
                theme.Apply(cards[i]);
                cards[i].UseTheme(theme);
            }
            ResumeLayout();
            FitScrolling();
            AutoScrollPosition = new Point(0, scrolled);
        }
    }
}
