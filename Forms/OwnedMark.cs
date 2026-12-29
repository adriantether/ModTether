using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Makes the mods that the user already has stand out in a list from Nexus: the row gets a stripe and a tint, and a filled label says Installed, Downloaded or Downloading.</summary>
    internal static class OwnedMark
    {
        public const string Installed = "Installed", Downloaded = "Downloaded", Downloading = "Downloading";
        private const int Stripe = 5;

        /// <summary>Green for what's in the game, and the colour of the waiting mods in the mod list for the rest.</summary>
        public static Color ColourOf(string place, Theme theme)
        {
            return string.IsNullOrEmpty(place) ? theme.Text : place == Installed ? theme.Installed : theme.Waiting;
        }

        /// <summary>Draws a cell of a row. For a mod that isn't on this PC, it's like any other.</summary>
        /// <param name="column">The one that says where the mod is.</param>
        public static void DrawCell(DrawListViewSubItemEventArgs e, Theme theme, ColumnHeader column)
        {
            string place = e.Item.SubItems[column.Index].Text;
            if (place == "")
            {
                theme.DrawCell(e);
                return;
            }
            Color colour = ColourOf(place, theme);
            theme.DrawCell(e, Mix(theme.Surface, colour, 0.16f));
            if (e.ColumnIndex == 0)
                using (var stripe = new SolidBrush(colour))
                    e.Graphics.FillRectangle(stripe, e.Bounds.X, e.Bounds.Y, Stripe, e.Bounds.Height);
            if (e.Header == column)
                DrawLabel(e, theme, colour, place);
        }

        private static void DrawLabel(DrawListViewSubItemEventArgs e, Theme theme, Color colour, string place)
        {
            using (var back = new SolidBrush(e.Item.Selected ? theme.Selection : Mix(theme.Surface, colour, 0.16f)))
                e.Graphics.FillRectangle(back, e.Bounds); // Over the plain word.
            var box = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 1, e.Bounds.Width - 5, e.Bounds.Height - 3);
            if (box.Width < 8 || box.Height < 8)
                return;
            SmoothingMode before = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath shape = Rounded(box))
            using (var fill = new SolidBrush(colour))
            using (var edge = new Pen(e.Item.Selected ? theme.SelectionText : colour)) // It has to stand out from the selection too.
            {
                e.Graphics.FillPath(fill, shape);
                e.Graphics.DrawPath(edge, shape);
            }
            e.Graphics.SmoothingMode = before;
            TextRenderer.DrawText(e.Graphics, place, e.Item.ListView.Font, box, colour.GetBrightness() > 0.5 ? Color.Black : Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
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

        private static Color Mix(Color from, Color to, float amount)
        {
            return Color.FromArgb((int)(from.R + (to.R - from.R) * amount), (int)(from.G + (to.G - from.G) * amount), (int)(from.B + (to.B - from.B) * amount));
        }
    }
}
