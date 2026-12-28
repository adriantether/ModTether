using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>Draws the small icons used in the mod list, at whatever size the screen needs.</summary>
    internal static class StatusIcons
    {
        public const string Category = "category";
        public const string Pack = "pack";
        public const string NotInstalled = "not-installed";
        public const string Ghost = "ghost";
        public const string NotInstalledMissing = "not-installed-missing";
        public const string Installed = "installed";
        public const string InstalledMissing = "installed-missing";

        public static void Fill(ImageList list, int size, Theme theme)
        {
            list.Images.Clear();
            list.ColorDepth = ColorDepth.Depth32Bit;
            list.ImageSize = new Size(size + Gap(size), size);
            list.Images.Add(Category, DrawFolder(size));
            list.Images.Add(Pack, DrawBox(size));
            list.Images.Add(NotInstalled, DrawArrow(size, theme.Waiting));
            list.Images.Add(Ghost, DrawArrow(size, Color.FromArgb(120, theme.Waiting)));
            list.Images.Add(NotInstalledMissing, DrawArrow(size, theme.Missing));
            list.Images.Add(Installed, DrawTick(size, theme.Installed, theme.Surface));
            list.Images.Add(InstalledMissing, DrawWarning(size, theme.Missing, theme.Surface));
        }

        /// <summary>A small padlock.</summary>
        public static void DrawLock(Graphics g, Rectangle bounds, Color color)
        {
            SmoothingMode before = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float unit = bounds.Height / 14f;
            using (var brush = new SolidBrush(color))
            using (var pen = new Pen(color, 1.6f * unit))
            {
                g.DrawArc(pen, bounds.X + 4 * unit, bounds.Y + 1.5f * unit, 6 * unit, 8 * unit, 180, 180);
                g.FillRectangle(brush, bounds.X + 2 * unit, bounds.Y + 6 * unit, 10 * unit, 7 * unit);
            }
            g.SmoothingMode = before;
        }

        /// <summary>The box beside a mod that can be checked for updates: first empty, then ticked.</summary>
        public static void FillTicks(ImageList list, int size, Theme theme)
        {
            list.Images.Clear();
            list.ColorDepth = ColorDepth.Depth32Bit;
            list.ImageSize = new Size(size, size);
            list.Images.Add(DrawTickBox(size, theme, false));
            list.Images.Add(DrawTickBox(size, theme, true));
        }

        private static Bitmap DrawTickBox(int size, Theme theme, bool on)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics g = Begin(bitmap))
            using (var fill = new SolidBrush(on ? theme.Selection : theme.Surface))
            using (var edge = new Pen(on ? theme.Selection : theme.Muted, 1.2f))
            using (var tick = new Pen(theme.TickColor, 1.9f))
            {
                g.Clear(theme.Surface);
                g.FillRectangle(fill, 1.5f, 1.5f, 12, 12);
                g.DrawRectangle(edge, 1.5f, 1.5f, 12, 12);
                if (on)
                    g.DrawLines(tick, new[] { new PointF(4, 7.7f), new PointF(6.6f, 10.3f), new PointF(11.2f, 4.8f) });
            }
            return bitmap;
        }

        /// <summary>Empty space on the right of each icon, to keep it clear of the text.</summary>
        private static int Gap(int size)
        {
            return size / 4;
        }

        // Everything is drawn on a 16 x 16 grid and scaled up from there.
        private static Graphics Begin(Bitmap bitmap)
        {
            Graphics g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(bitmap.Height / 16f, bitmap.Height / 16f);
            return g;
        }

        private static Bitmap DrawFolder(int size)
        {
            var bitmap = new Bitmap(size + Gap(size), size);
            using (Graphics g = Begin(bitmap))
            using (var back = new SolidBrush(Color.FromArgb(214, 160, 60)))
            using (var front = new SolidBrush(Color.FromArgb(244, 196, 98)))
            {
                g.FillRectangle(back, 1, 3, 6, 3);
                g.FillRectangle(back, 1, 4.5f, 14, 9);
                g.FillRectangle(front, 1, 6.5f, 14, 7);
            }
            return bitmap;
        }

        private static Bitmap DrawBox(int size)
        {
            var bitmap = new Bitmap(size + Gap(size), size);
            using (Graphics g = Begin(bitmap))
            using (var top = new SolidBrush(Color.FromArgb(222, 176, 118)))
            using (var left = new SolidBrush(Color.FromArgb(186, 132, 74)))
            using (var right = new SolidBrush(Color.FromArgb(154, 104, 54)))
            {
                g.FillPolygon(top, new[] { new PointF(8, 1), new PointF(15, 4.6f), new PointF(8, 8.2f), new PointF(1, 4.6f) });
                g.FillPolygon(left, new[] { new PointF(1, 5.2f), new PointF(7.7f, 8.7f), new PointF(7.7f, 15.4f), new PointF(1, 11.9f) });
                g.FillPolygon(right, new[] { new PointF(15, 5.2f), new PointF(8.3f, 8.7f), new PointF(8.3f, 15.4f), new PointF(15, 11.9f) });
            }
            return bitmap;
        }

        /// <summary>An arrow going down into a tray: waiting to be installed.</summary>
        private static Bitmap DrawArrow(int size, Color color)
        {
            var bitmap = new Bitmap(size + Gap(size), size);
            using (Graphics g = Begin(bitmap))
            using (var brush = new SolidBrush(color))
            using (var pen = new Pen(color, 1.8f))
            {
                g.FillRectangle(brush, 6.8f, 1, 2.4f, 5.5f);
                g.FillPolygon(brush, new[] { new PointF(3.8f, 5.8f), new PointF(12.2f, 5.8f), new PointF(8, 10.6f) });
                g.DrawLines(pen, new[] { new PointF(2, 9.5f), new PointF(2, 14), new PointF(14, 14), new PointF(14, 9.5f) });
            }
            return bitmap;
        }

        private static Bitmap DrawTick(int size, Color color, Color mark)
        {
            var bitmap = new Bitmap(size + Gap(size), size);
            using (Graphics g = Begin(bitmap))
            using (var brush = new SolidBrush(color))
            using (var pen = new Pen(mark, 2))
            {
                g.FillEllipse(brush, 1, 1, 14, 14);
                g.DrawLines(pen, new[] { new PointF(4.4f, 8.2f), new PointF(7, 10.8f), new PointF(11.6f, 5.4f) });
            }
            return bitmap;
        }

        private static Bitmap DrawWarning(int size, Color color, Color mark)
        {
            var bitmap = new Bitmap(size + Gap(size), size);
            using (Graphics g = Begin(bitmap))
            using (var brush = new SolidBrush(color))
            using (var markBrush = new SolidBrush(mark))
            {
                g.FillPolygon(brush, new[] { new PointF(8, 0.8f), new PointF(15.6f, 14.8f), new PointF(0.4f, 14.8f) });
                g.FillRectangle(markBrush, 7.1f, 5.4f, 1.8f, 4.8f);
                g.FillRectangle(markBrush, 7.1f, 11.4f, 1.8f, 1.8f);
            }
            return bitmap;
        }
    }
}
