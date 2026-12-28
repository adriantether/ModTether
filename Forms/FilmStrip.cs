using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// Flashback's own look: headers like a strip of old film, with the latest photos as its frames. It's the same in every theme. All below the
    /// header follows the theme that the user chose.
    /// </summary>
    internal static class FilmStrip
    {
        public const int FrameWidth = 68;
        public const int FrameHeight = 40;
        private const int Gap = 7;
        private const int Edge = 12;

        private static readonly Color Film = Color.FromArgb(0x1F, 0x15, 0x0F);
        private static readonly Color Hole = Color.FromArgb(0xB8, 0x94, 0x5F);
        private static readonly Color EmptyFrame = Color.FromArgb(0x4A, 0x36, 0x24);
        private static readonly Color Cream = Color.FromArgb(0xF7, 0xE6, 0xC4);
        private static readonly Color PaleCream = Color.FromArgb(0xD8, 0xBF, 0x96);

        public static void ApplyTo(Panel header, Label title, Label about)
        {
            header.BackColor = Film;
            title.BackColor = about.BackColor = Color.Transparent; // Lets the film show through.
            title.ForeColor = Cream;
            about.ForeColor = PaleCream;
            AppFonts.SetHeading(title, 16);
        }

        /// <param name="frames">From MakeFrame, the newest first. They go from right to left.</param>
        public static void DrawHeader(Graphics g, Rectangle bounds, IReadOnlyList<Image> frames, int titleWidth)
        {
            SmoothingMode before = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var hole = new SolidBrush(Color.FromArgb(150, Hole)))
            {
                for (int x = bounds.Left + 6; x < bounds.Right; x += 15)
                {
                    using (GraphicsPath top = Rounded(new RectangleF(x, bounds.Top + 3, 8, 5), 1.5f))
                        g.FillPath(hole, top);
                    using (GraphicsPath bottom = Rounded(new RectangleF(x, bounds.Bottom - 9, 8, 5), 1.5f))
                        g.FillPath(hole, bottom);
                }
            }
            g.SmoothingMode = before;

            int first = bounds.Left + titleWidth;
            int y = bounds.Top + Edge;
            using (var empty = new SolidBrush(EmptyFrame))
            {
                for (int i = 0, x = bounds.Right - FrameWidth - Gap; x > first; i++, x -= FrameWidth + Gap)
                {
                    if (i < frames.Count)
                        g.DrawImage(frames[i], x, y, FrameWidth, FrameHeight);
                    else
                        g.FillRectangle(empty, x, y, FrameWidth, FrameHeight);
                }
            }
            // The frames fade out towards the title, as memories do.
            var fade = new Rectangle(first, y - 1, Math.Max(1, (bounds.Right - first) * 3 / 4), FrameHeight + 2);
            using (var brush = new LinearGradientBrush(new Rectangle(fade.X - 1, fade.Y, fade.Width + 2, fade.Height), Film, Color.FromArgb(0, Film), LinearGradientMode.Horizontal))
                g.FillRectangle(brush, fade);
            Theme.DrawHeader(g, bounds); // The Scrapyard theme's brass and rivets still belong.
        }

        /// <summary>A small brown copy of a picture, like an old photo.</summary>
        public static Bitmap MakeFrame(Image picture)
        {
            var frame = new Bitmap(FrameWidth * 2, FrameHeight * 2, PixelFormat.Format32bppPArgb); // Twice the size, for sharp screens.
            var sepia = new ColorMatrix(new[]
            {
                new[] { 0.40f, 0.34f, 0.25f, 0, 0 },
                new[] { 0.72f, 0.62f, 0.46f, 0, 0 },
                new[] { 0.17f, 0.15f, 0.11f, 0, 0 },
                new[] { 0f, 0f, 0f, 1f, 0f },
                new[] { 0f, 0f, 0f, 0f, 1f }
            });
            using (Graphics g = Graphics.FromImage(frame))
            using (var brown = new ImageAttributes())
            {
                brown.SetColorMatrix(sepia);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                Rectangle part = Photo.MiddleOf(picture, (float)frame.Width / frame.Height);
                g.DrawImage(picture, new Rectangle(0, 0, frame.Width, frame.Height), part.X, part.Y, part.Width, part.Height, GraphicsUnit.Pixel, brown);
            }
            return frame;
        }

        private static GraphicsPath Rounded(RectangleF box, float radius)
        {
            var path = new GraphicsPath();
            float size = radius * 2;
            path.AddArc(box.Left, box.Top, size, size, 180, 90);
            path.AddArc(box.Right - size, box.Top, size, size, 270, 90);
            path.AddArc(box.Right - size, box.Bottom - size, size, size, 0, 90);
            path.AddArc(box.Left, box.Bottom - size, size, size, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
