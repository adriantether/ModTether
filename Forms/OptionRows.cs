using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>A scrolling page of choices that looks like Tinker's, but takes any control. Used by Strongbox.</summary>
    public class OptionRows : Panel
    {
        public OptionRows()
        {
            AutoScroll = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        internal void AddHeading(string text)
        {
            Add(new SettingRows.Heading(text));
        }

        /// <summary>Adds a row. The control goes on the right, and keeps its own height.</summary>
        internal Row AddRow(string title, string help, Control control)
        {
            var row = new Row(title, help, control);
            Add(row);
            return row;
        }

        internal ThemedComboBox CreateCombo(params string[] choices)
        {
            var combo = new SettingRows.QuietComboBox(delta => AutoScrollPosition = new Point(0, -AutoScrollPosition.Y - delta));
            combo.Items.AddRange(choices);
            return combo;
        }

        private void Add(Control control)
        {
            Controls.Add(control);
            Controls.SetChildIndex(control, 0); // The first in the list is docked last, so ends up at the bottom.
            control.TabIndex = Controls.Count;
        }

        internal void UseTheme(Theme theme)
        {
            foreach (Control control in Controls)
            {
                (control as Row)?.UseTheme(theme);
                (control as SettingRows.Heading)?.UseTheme(theme);
            }
        }

        protected override Point ScrollToControl(Control activeControl)
        {
            // Only move if the control is out of sight, so the page doesn't jump about.
            Rectangle place = RectangleToClient(activeControl.RectangleToScreen(activeControl.ClientRectangle));
            return ClientRectangle.Contains(place) ? DisplayRectangle.Location : base.ScrollToControl(activeControl);
        }

        internal sealed class Row : Panel
        {
            private readonly string _title;
            private readonly Control _control;
            private string _help;
            private Theme _theme = Theme.Light;

            public Row(string title, string help, Control control)
            {
                _title = title;
                _help = help;
                _control = control;
                Dock = DockStyle.Top;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                control.AccessibleName = title;
                control.AccessibleDescription = help;
                Controls.Add(control);
            }

            public void ShowHelp(string help)
            {
                if (help == _help)
                    return;
                _help = help;
                _control.AccessibleDescription = help;
                PerformLayout();
                Invalidate();
            }

            public void UseTheme(Theme theme)
            {
                _theme = theme;
                Invalidate();
            }

            private int Unit(int size)
            {
                return size * Math.Max(16, Font.Height) / 16; // Follows the text size, so it suits any screen scaling.
            }

            private int ControlLeft
            {
                get { return Width - Unit(Width < Unit(520) ? 190 : 250); }
            }

            private Rectangle HelpArea(int height)
            {
                return new Rectangle(Unit(14), Unit(9) + Font.Height, Math.Max(60, ControlLeft - Unit(28)), height);
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                if (Width < 100 || Parent == null)
                    return;
                int height = Unit(18) + Font.Height + TextRenderer.MeasureText(_help, Font, new Size(HelpArea(0).Width, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                if (Height != height)
                    Height = height;
                int left = ControlLeft, width = Width - left - Unit(16);
                _control.SetBounds(left, _control is Button ? Unit(4) : Unit(6), width, _control is Button ? Unit(32) : _control is CheckBox ? Unit(24) : _control.Height);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var title = new Rectangle(Unit(14), Unit(8), ControlLeft - Unit(20), Font.Height + 6);
                TextRenderer.DrawText(e.Graphics, _title, Font, title, _theme.SettingNameColor, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(e.Graphics, _help, Font, HelpArea(Height), _theme.Muted, TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }
    }
}
