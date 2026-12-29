using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// A line above a list of files that says what the end of a texture's name means, as picking the wrong one is an easy mistake. The one to paint has
    /// the same colour as it has in the list.
    /// </summary>
    public class TextureKey : Control
    {
        public const string Paintable = "Texture: colour"; // The kind that the list has for it.

        private const int Gap = 8;
        private static readonly string[][] Others = { new[] { "_n", "bumps" }, new[] { "_s", "shine" }, new[] { "_g", "glow" } };

        public TextureKey()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            AccessibleName = "Which texture is which. Paint the ones that end in _d, as those are the colours. _n is the bumps, _s is the shine and _g is the glow.";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme theme = Theme.Current;
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(theme.Window))
                g.FillRectangle(back, ClientRectangle);
            using (var bold = new Font(Font, FontStyle.Bold))
            {
                int x = Write(g, "Which texture?", Font, theme.Text, 12);
                const string paint = "_d is the colours: paint this one";
                int wide = TextRenderer.MeasureText(g, paint, bold, Size.Empty, TextFormatFlags.NoPadding).Width + Gap * 2;
                var box = new Rectangle(x, 3, wide, Height - 7);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath shape = Rounded(box))
                using (var fill = new SolidBrush(theme.Installed))
                    g.FillPath(fill, shape);
                Write(g, paint, bold, theme.Installed.GetBrightness() > 0.5 ? Color.Black : Color.White, x + Gap);
                x = box.Right + Gap * 2;
                foreach (string[] other in Others)
                {
                    x = Write(g, other[0], bold, theme.Text, x) - Gap / 2;
                    x = Write(g, other[1], Font, theme.Text, x) + Gap;
                }
            }
        }

        /// <summary>Gives where the next words can go.</summary>
        private int Write(Graphics g, string text, Font font, Color colour, int x)
        {
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            int wide = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding).Width;
            TextRenderer.DrawText(g, text, font, new Rectangle(x, 0, wide + 2, Height), colour, flags);
            return x + wide + Gap;
        }

        private static GraphicsPath Rounded(Rectangle box)
        {
            const int size = 8;
            var path = new GraphicsPath();
            path.AddArc(box.X, box.Y, size, size, 180, 90);
            path.AddArc(box.Right - size, box.Y, size, size, 270, 90);
            path.AddArc(box.Right - size, box.Bottom - size, size, size, 0, 90);
            path.AddArc(box.X, box.Bottom - size, size, size, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
