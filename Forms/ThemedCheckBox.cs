using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>A tick box in the theme's colours. Windows always draws its own in blue and white.</summary>
    public class ThemedCheckBox : CheckBox
    {
        public ThemedCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            return ChoicePainter.Measure(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ChoicePainter.Draw(e.Graphics, this, Checked, false);
        }
    }

    /// <summary>The same for "choose one" buttons.</summary>
    public class ThemedRadioButton : RadioButton
    {
        public ThemedRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            return ChoicePainter.Measure(this);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            ChoicePainter.Draw(e.Graphics, this, Checked, true);
        }
    }

    internal static class ChoicePainter
    {
        private const TextFormatFlags Flags = TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix;

        /// <summary>The box follows the text size, so it suits any screen scaling.</summary>
        private static int BoxSize(Control control)
        {
            return Math.Max(14, control.Font.Height + 1);
        }

        private static int TextLeft(Control control)
        {
            return BoxSize(control) + control.Font.Height / 2 + 1;
        }

        public static Size Measure(Control control)
        {
            int left = TextLeft(control);
            int most = control.MaximumSize.Width > 0 ? control.MaximumSize.Width - left : int.MaxValue / 2;
            Size text = TextRenderer.MeasureText(control.Text, control.Font, new Size(most, 0), Flags);
            return new Size(left + text.Width + 2, Math.Max(BoxSize(control), text.Height) + 6);
        }

        public static void Draw(Graphics g, Control control, bool on, bool round)
        {
            Theme theme = Theme.Current;
            g.Clear(control.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Beside the first line if the text takes up more than one.
            int size = BoxSize(control);
            int left = TextLeft(control);
            Size text = TextRenderer.MeasureText(control.Text, control.Font, new Size(Math.Max(1, control.Width - left), 0), Flags);
            int top = Math.Max(0, (control.Height - Math.Max(size, text.Height)) / 2);
            var box = new Rectangle(1, top, size - 1, size - 1);

            bool lit = control.Enabled && (control.Focused || control.ClientRectangle.Contains(control.PointToClient(Control.MousePosition)));
            using (var fill = new SolidBrush(on && control.Enabled ? theme.Selection : theme.Surface))
            using (var edge = new Pen(lit ? theme.Link : theme.Border, lit ? 1.6f : 1f))
            {
                if (round)
                {
                    g.FillEllipse(fill, box);
                    g.DrawEllipse(edge, box);
                }
                else
                {
                    g.FillRectangle(fill, box);
                    g.DrawRectangle(edge, box);
                }
            }
            if (on)
            {
                Color colour = !control.Enabled ? theme.Muted : theme.IsDark ? theme.Text : theme.SelectionText;
                if (round)
                {
                    using (var dot = new SolidBrush(colour))
                        g.FillEllipse(dot, box.X + size * 0.29f, box.Y + size * 0.29f, size * 0.36f, size * 0.36f);
                }
                else
                {
                    using (var tick = new Pen(colour, size / 8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        g.DrawLines(tick, new[]
                        {
                            new PointF(box.X + size * 0.22f, box.Y + size * 0.49f), new PointF(box.X + size * 0.41f, box.Y + size * 0.68f),
                            new PointF(box.X + size * 0.74f, box.Y + size * 0.27f)
                        });
                    }
                }
            }
            var area = new Rectangle(left, top + Math.Max(0, (size - control.Font.Height) / 2), Math.Max(1, control.Width - left), control.Height);
            TextRenderer.DrawText(g, control.Text, control.Font, area, control.Enabled ? control.ForeColor : theme.Muted, Flags);
        }
    }
}
