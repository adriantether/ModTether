using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// The Trading Post's own look: a header like a rusty corrugated sign, with painted letters, a string of bulbs, and a workbench with a box of mods under
    /// it. It's the same in every theme. All below the header follows the theme that the user chose.
    /// </summary>
    internal static class TradingPost
    {
        private const int Rib = 14; // From one ridge in the metal to the next.
        private const int BulbGap = 46;
        private const float BenchWidth = 176, BenchHeight = 84; // What the drawing is made for. It's scaled to fit.

        private static readonly Color Metal = Color.FromArgb(0x5E, 0x35, 0x22), Ridge = Color.FromArgb(0x86, 0x4E, 0x31), Groove = Color.FromArgb(0x3A, 0x20, 0x16);
        private static readonly Color Rust = Color.FromArgb(0xA8, 0x55, 0x24), OldPaint = Color.FromArgb(0x3F, 0x6B, 0x62);
        private static readonly Color Paint = Color.FromArgb(0xF6, 0xE7, 0xC1), PalePaint = Color.FromArgb(0xE6, 0xCF, 0xA2);
        private static readonly Color Wood = Color.FromArgb(0xB0, 0x7E, 0x48), DarkWood = Color.FromArgb(0x7C, 0x54, 0x2C), Line = Color.FromArgb(0x24, 0x14, 0x0C);
        private static readonly Color Steel = Color.FromArgb(0xA9, 0xB2, 0xB4), Brass = Color.FromArgb(0xE0, 0xAE, 0x3E), Red = Color.FromArgb(0xB7, 0x37, 0x2B);

        public static void ApplyTo(Panel header, Label title, Label about)
        {
            header.BackColor = Metal;
            title.BackColor = about.BackColor = Color.Transparent; // Lets the metal show through.
            title.ForeColor = Paint;
            about.ForeColor = PalePaint;
            AppFonts.SetHeading(title, 20);
        }

        public static void DrawHeader(Graphics g, Rectangle bounds)
        {
            if (bounds.Width < 1 || bounds.Height < 1)
                return;
            SmoothingMode before = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DrawMetal(g, bounds);
            float scale = (bounds.Height - 14) / BenchHeight;
            if (bounds.Width > 460)
            {
                GraphicsState state = g.Save();
                g.TranslateTransform(bounds.Right - 14 - BenchWidth * scale, bounds.Bottom - 4 - BenchHeight * scale);
                g.ScaleTransform(scale, scale);
                DrawBench(g);
                g.Restore(state);
            }
            DrawBulbs(g, bounds);
            using (var edge = new Pen(Groove, 2))
                g.DrawLine(edge, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            g.SmoothingMode = before;
        }

        // ---------------------------------------------------------------- the sign

        private static void DrawMetal(Graphics g, Rectangle bounds)
        {
            for (int x = bounds.Left; x < bounds.Right; x += Rib)
            {
                var rib = new Rectangle(x, bounds.Top, Rib, bounds.Height);
                using (var shine = new LinearGradientBrush(new Rectangle(rib.X - 1, rib.Y, rib.Width + 2, rib.Height), Groove, Groove, LinearGradientMode.Horizontal))
                {
                    shine.InterpolationColors = new ColorBlend { Positions = new[] { 0, 0.35f, 0.5f, 0.75f, 1 }, Colors = new[] { Groove, Metal, Ridge, Metal, Groove } };
                    g.FillRectangle(shine, rib);
                }
            }
            // The same patches every time, or they would jump about while the window changes size.
            var random = new Random(76);
            for (int x = bounds.Left - 20; x < bounds.Right; x += 38)
            {
                float width = 20 + random.Next(46), height = 8 + random.Next(26), top = bounds.Top + random.Next(Math.Max(1, bounds.Height - 8));
                bool isPaint = random.Next(4) == 0;
                using (var patch = new SolidBrush(Color.FromArgb(isPaint ? 70 : 46 + random.Next(40), isPaint ? OldPaint : Rust)))
                    g.FillPolygon(patch, Blob(random, x, top, width, height));
                if (random.Next(2) == 0)
                {
                    using (var streak = new Pen(Color.FromArgb(60, Rust), 2))
                        g.DrawLine(streak, x + width / 2, top + height / 2, x + width / 2, Math.Min(bounds.Bottom, top + height + random.Next(30)));
                }
            }
        }

        private static PointF[] Blob(Random random, float x, float y, float width, float height)
        {
            var points = new PointF[9];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = i * 2 * Math.PI / points.Length;
                float reach = 0.32f + (float)random.NextDouble() * 0.2f;
                points[i] = new PointF(x + width / 2 + (float)Math.Cos(angle) * width * reach, y + height / 2 + (float)Math.Sin(angle) * height * reach);
            }
            return points;
        }

        private static void DrawBulbs(Graphics g, Rectangle bounds)
        {
            using (var wire = new Pen(Line, 1.4f))
            using (var cap = new SolidBrush(Line))
            using (var warm = new SolidBrush(Color.FromArgb(0xFF, 0xE2, 0x8A)))
            using (var dead = new SolidBrush(Color.FromArgb(0x6E, 0x5A, 0x44)))
            {
                for (int i = 0, x = bounds.Left; x < bounds.Right; i++, x += BulbGap)
                {
                    g.DrawBezier(wire, x, bounds.Top, x + BulbGap * 0.3f, bounds.Top + 7, x + BulbGap * 0.7f, bounds.Top + 7, x + BulbGap, bounds.Top);
                    float middle = x + BulbGap / 2f, top = bounds.Top + 5;
                    bool isDead = i % 7 == 4; // Out here, there's always one.
                    if (!isDead)
                    {
                        using (var path = new GraphicsPath())
                        {
                            path.AddEllipse(middle - 13, top - 6, 26, 26);
                            using (var glow = new PathGradientBrush(path) { CenterColor = Color.FromArgb(120, 0xFF, 0xD2, 0x60), SurroundColors = new[] { Color.Transparent } })
                                g.FillPath(glow, path);
                        }
                    }
                    g.FillRectangle(cap, middle - 1.5f, top - 1, 3, 3);
                    g.FillEllipse(isDead ? dead : warm, middle - 3, top + 2, 6, 7);
                }
            }
        }

        // ---------------------------------------------------------------- the workbench

        private static void DrawBench(Graphics g)
        {
            const float top = 40, floor = 82;
            using (var line = new Pen(Line, 1.3f) { LineJoin = LineJoin.Round })
            using (var wood = new SolidBrush(Wood))
            using (var dark = new SolidBrush(DarkWood))
            using (var shade = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
            {
                g.FillEllipse(shade, 4, floor - 4, 168, 8);
                // The far legs and the rail between them come first, and then the box, so that it stands under the table.
                Box(g, dark, line, 24, top + 6, 7, 32);
                Box(g, dark, line, 145, top + 6, 7, 32);
                Box(g, dark, line, 24, top + 14, 128, 4);
                DrawModBox(g, line);
                Box(g, wood, line, 8, top + 6, 9, floor - top - 6);
                Box(g, wood, line, 159, top + 6, 9, floor - top - 6);
                Box(g, wood, line, 2, top, 172, 7);
                using (var grain = new Pen(DarkWood, 0.8f))
                {
                    g.DrawLine(grain, 10, top + 2.5f, 70, top + 2.5f);
                    g.DrawLine(grain, 84, top + 4.5f, 160, top + 4.5f);
                }
                DrawVice(g, line, top);
                DrawHammer(g, line, wood, top);
                DrawToolbox(g, line, top);
                DrawSpanner(g, line, 0.85f, 160, top - 15, 78);
            }
        }

        private static void Box(Graphics g, Brush fill, Pen line, float x, float y, float width, float height)
        {
            g.FillRectangle(fill, x, y, width, height);
            g.DrawRectangle(line, x, y, width, height);
        }

        private static void DrawVice(Graphics g, Pen line, float top)
        {
            using (var steel = new SolidBrush(Steel))
            using (var body = new SolidBrush(OldPaint))
            {
                Box(g, body, line, 14, top - 5, 22, 5);
                Box(g, body, line, 19, top - 11, 12, 6);
                Box(g, body, line, 10, top - 18, 9, 11);
                Box(g, body, line, 24, top - 18, 12, 11);
                Box(g, steel, line, 19, top - 14, 5, 3);
                g.DrawLine(line, 10, top - 12, 4, top - 12);
                g.DrawLine(line, 4, top - 18, 4, top - 6);
            }
        }

        private static void DrawHammer(Graphics g, Pen line, Brush wood, float top)
        {
            using (var steel = new SolidBrush(Steel))
            {
                Box(g, wood, line, 58, top - 4.5f, 34, 3.5f);
                g.FillPolygon(steel, new[] { new PointF(47, top - 9), new PointF(59, top - 11), new PointF(59, top), new PointF(51, top), new PointF(51, top - 6) });
                g.DrawPolygon(line, new[] { new PointF(47, top - 9), new PointF(59, top - 11), new PointF(59, top), new PointF(51, top), new PointF(51, top - 6) });
            }
        }

        private static void DrawToolbox(Graphics g, Pen line, float top)
        {
            using (var red = new SolidBrush(Red))
            using (var brass = new SolidBrush(Brass))
            {
                g.DrawArc(line, 112, top - 25, 18, 14, 180, 180);
                Box(g, red, line, 100, top - 14, 42, 14);
                g.FillPolygon(red, new[] { new PointF(100, top - 14), new PointF(105, top - 19), new PointF(137, top - 19), new PointF(142, top - 14) });
                g.DrawPolygon(line, new[] { new PointF(100, top - 14), new PointF(105, top - 19), new PointF(137, top - 19), new PointF(142, top - 14) });
                Box(g, brass, line, 118, top - 15.5f, 6, 5);
            }
        }

        private static void DrawSpanner(Graphics g, Pen line, float size, float x, float y, float angle)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angle);
            g.ScaleTransform(size, size);
            using (var steel = new SolidBrush(Steel))
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[]
                {
                    new PointF(-17, -5), new PointF(-11, -6), new PointF(-7, -2), new PointF(8, -2), new PointF(12, -6), new PointF(18, -4), new PointF(13, -1), new PointF(13, 1),
                    new PointF(18, 4), new PointF(12, 6), new PointF(8, 2), new PointF(-7, 2), new PointF(-11, 6), new PointF(-17, 5), new PointF(-12, 1.5f), new PointF(-12, -1.5f)
                });
                g.FillPath(steel, path);
                g.DrawPath(line, path);
            }
            g.Restore(state);
        }

        // ---------------------------------------------------------------- the box of mods

        private static void DrawModBox(Graphics g, Pen line)
        {
            const float left = 58, right = 120, top = 64, bottom = 82;
            using (var wood = new SolidBrush(Wood))
            using (var dark = new SolidBrush(DarkWood))
            using (var letters = new SolidBrush(Line))
            using (var font = new Font(FontFamily.GenericSansSerif, 8, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var middle = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.FillRectangle(dark, left + 3, top - 4, right - left - 6, 6);
                DrawCog(g, line, 74, top - 4, 8);
                DrawJigsaw(g, line, 88, top - 13);
                DrawSpanner(g, line, 0.7f, 111, top - 5, -65);
                Box(g, wood, line, left, top, right - left, bottom - top);
                g.DrawLine(line, left, top + 5, right, top + 5);
                g.DrawLine(line, left, bottom - 4, right, bottom - 4);
                g.FillRectangle(dark, left + 2, top + 2, 3, bottom - top - 4);
                g.FillRectangle(dark, right - 5, top + 2, 3, bottom - top - 4);
                g.DrawString("MODS", font, letters, new RectangleF(left, top + 4, right - left, bottom - top - 7), middle);
            }
        }

        private static void DrawCog(Graphics g, Pen line, float x, float y, float radius)
        {
            const int teeth = 8;
            var points = new PointF[teeth * 4];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = (i + 0.5) * 2 * Math.PI / points.Length;
                float reach = i % 4 < 2 ? radius : radius * 0.74f;
                points[i] = new PointF(x + (float)Math.Cos(angle) * reach, y + (float)Math.Sin(angle) * reach);
            }
            using (var brass = new SolidBrush(Brass))
            using (var hole = new SolidBrush(DarkWood))
            {
                g.FillPolygon(brass, points);
                g.DrawPolygon(line, points);
                g.FillEllipse(hole, x - radius * 0.3f, y - radius * 0.3f, radius * 0.6f, radius * 0.6f);
                g.DrawEllipse(line, x - radius * 0.3f, y - radius * 0.3f, radius * 0.6f, radius * 0.6f);
            }
        }

        private static void DrawJigsaw(Graphics g, Pen line, float x, float y)
        {
            using (var green = new SolidBrush(Color.FromArgb(0x6F, 0xA8, 0x5C)))
            using (var path = new GraphicsPath())
            {
                // Around the edge from the top left, with a knob on top and one on the right.
                path.AddLine(x, y, x + 5, y);
                path.AddArc(x + 4, y - 5, 6, 6, 120, 300);
                path.AddLine(x + 9, y, x + 14, y);
                path.AddLine(x + 14, y, x + 14, y + 4);
                path.AddArc(x + 13, y + 3, 6, 6, 210, 300);
                path.AddLine(x + 14, y + 9, x + 14, y + 14);
                path.AddLine(x + 14, y + 14, x, y + 14);
                path.CloseFigure();
                g.FillPath(green, path);
                g.DrawPath(line, path);
            }
        }
    }
}
