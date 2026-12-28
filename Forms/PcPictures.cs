using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// Draws the parts of the PC for the top of Tinker. They are made-up designs, not copies of real ones: green trim for
    /// NVIDIA, red for AMD and blue for Intel, with the model's name on it. Built-in graphics are drawn as a chip.
    /// </summary>
    internal static class PcPictures
    {
        // The drawings are worked out at this size, then stretched to fit.
        private const float Width = 212, Height = 92;

        public static Color ColourOf(PartMaker maker, Theme theme)
        {
            switch (maker)
            {
                case PartMaker.Nvidia: return Color.FromArgb(0x7D, 0xB9, 0x43);
                case PartMaker.Amd: return Color.FromArgb(0xD6, 0x4B, 0x3A);
                case PartMaker.Intel: return Color.FromArgb(0x4C, 0x97, 0xD8);
                default: return theme.HasRivets ? theme.HeaderTitle : theme.Border;
            }
        }

        public static void DrawGraphics(Graphics g, RectangleF area, PcInfo pc, Theme theme)
        {
            Color trim = ColourOf(PcInfo.MakerOf(pc.Graphics), theme);
            Fit(g, area, () =>
            {
                if (pc.IsBuiltIn)
                    DrawChip(g, pc.ShortGraphicsName, trim);
                else
                    DrawCard(g, pc.ShortGraphicsName, trim, pc.GraphicsMemory >= 11 ? 3 : 2, theme);
            });
        }

        /// <summary>As many sticks as there are in the PC, one behind the other.</summary>
        public static void DrawMemory(Graphics g, RectangleF area, PcInfo pc, Theme theme)
        {
            Color trim = theme.HasRivets ? theme.HeaderTitle : theme.Selection;
            int sticks = Math.Max(1, Math.Min(4, pc.MemorySticks));
            Fit(g, area, () =>
            {
                for (int i = sticks - 1; i >= 0; i--)
                {
                    GraphicsState state = g.Save();
                    g.TranslateTransform((sticks - 1) * -4.5f + i * 9, 32 - (4 - sticks) * 5 - i * 10);
                    DrawStick(g, i == 0 ? Math.Round(pc.Memory) + " GB" : "", trim);
                    g.Restore(state);
                }
            });
        }

        public static void DrawProcessor(Graphics g, RectangleF area, PcInfo pc, Theme theme)
        {
            Color trim = ColourOf(PcInfo.MakerOf(pc.Processor), theme);
            Fit(g, area, () => DrawSocket(g, pc.ShortProcessorName, trim));
        }

        /// <summary>A monitor in the same shape as the real one, with a sunset over the wasteland.</summary>
        public static void DrawScreen(Graphics g, RectangleF area, PcInfo pc, Theme theme)
        {
            float shape = Math.Max(0.6f, Math.Min(3.6f, pc.ScreenWidth / (float)Math.Max(1, pc.ScreenHeight)));
            Fit(g, area, () => DrawMonitor(g, shape, GameSettings.NameOfSize(pc.ScreenWidth, pc.ScreenHeight)));
        }

        private static void Fit(Graphics g, RectangleF area, Action draw)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            float scale = Math.Min(area.Width / Width, area.Height / Height);
            g.TranslateTransform(area.X + (area.Width - Width * scale) / 2, area.Y + (area.Height - Height * scale) / 2);
            g.ScaleTransform(scale, scale);
            draw();
            g.Restore(state);
        }

        private static void DrawStick(Graphics g, string name, Color trim)
        {
            using (var board = new SolidBrush(Color.FromArgb(0x1B, 0x33, 0x29)))
                g.FillRectangle(board, 18, 12, 176, 36);
            using (var gold = new SolidBrush(Color.FromArgb(0xC9, 0x9A, 0x3C)))
            {
                for (float x = 22; x < 188; x += 5)
                {
                    if (x < 112 || x > 120) // The notch.
                        g.FillRectangle(gold, x, 48, 3.4f, 7);
                }
            }
            // The metal cover, with a stepped top edge.
            using (var shape = new GraphicsPath())
            {
                shape.AddPolygon(new[]
                {
                    new PointF(14, 8), new PointF(50, 8), new PointF(57, 2), new PointF(155, 2), new PointF(162, 8), new PointF(198, 8),
                    new PointF(198, 42), new PointF(14, 42)
                });
                using (var metal = new LinearGradientBrush(new PointF(0, 1), new PointF(0, 43), Color.FromArgb(0x5A, 0x61, 0x66), Color.FromArgb(0x26, 0x2A, 0x2D)))
                    g.FillPath(metal, shape);
                using (var edge = new Pen(Color.FromArgb(0x0F, 0x11, 0x12), 1.4f))
                    g.DrawPath(edge, shape);
            }
            using (var light = new Pen(trim, 2f))
            {
                g.DrawLines(light, new[] { new PointF(17, 11), new PointF(51, 11), new PointF(58, 5), new PointF(154, 5), new PointF(161, 11), new PointF(195, 11) });
                foreach (float x in new[] { 26f, 34f, 42f, 176f, 184f, 192f })
                    g.DrawLine(light, x, 18, x - 6, 37);
            }
            using (var plate = new SolidBrush(Color.FromArgb(0x15, 0x17, 0x19)))
                g.FillRectangle(plate, 56, 13, 100, 24);
            DrawName(g, name, new RectangleF(60, 14, 92, 22), Lighter(trim), 14);
        }

        private static void DrawSocket(Graphics g, string name, Color trim)
        {
            // A square board with a metal lid, seen from above.
            using (var board = new SolidBrush(Color.FromArgb(0x1F, 0x3A, 0x2E)))
            using (var edge = new Pen(Color.FromArgb(0x10, 0x1E, 0x18), 1.2f))
            {
                g.FillRectangle(board, 58, 1, 96, 90);
                g.DrawRectangle(edge, 58, 1, 96, 90);
            }
            using (var gold = new SolidBrush(Color.FromArgb(0xC9, 0x9A, 0x3C)))
            {
                for (int i = 0; i < 10; i++)
                {
                    float along = 66 + i * 8.4f;
                    g.FillRectangle(gold, along, 3.2f, 4, 2.6f);
                    g.FillRectangle(gold, along, 86.2f, 4, 2.6f);
                }
                g.FillPolygon(gold, new[] { new PointF(60, 90), new PointF(60, 81), new PointF(69, 90) }); // Marks which way round it goes.
            }
            using (var shape = new GraphicsPath())
            {
                shape.AddPolygon(new[]
                {
                    new PointF(71, 10), new PointF(141, 10), new PointF(141, 20), new PointF(148, 20), new PointF(148, 72), new PointF(141, 72),
                    new PointF(141, 82), new PointF(71, 82), new PointF(71, 72), new PointF(64, 72), new PointF(64, 20), new PointF(71, 20)
                });
                using (var lid = new LinearGradientBrush(new PointF(64, 9), new PointF(148, 83), Color.FromArgb(0xC8, 0xCD, 0xCF), Color.FromArgb(0x74, 0x7B, 0x7F)))
                    g.FillPath(lid, shape);
                using (var edge = new Pen(Color.FromArgb(0x4C, 0x52, 0x55), 1))
                    g.DrawPath(edge, shape);
            }
            using (var plate = new SolidBrush(Color.FromArgb(0x1A, 0x1D, 0x1F)))
                g.FillRectangle(plate, 64, 28, 84, 36);
            using (var line = new SolidBrush(trim))
            {
                g.FillRectangle(line, 64, 26.2f, 84, 1.8f);
                g.FillRectangle(line, 64, 64, 84, 1.8f);
            }
            // Two lines, split at the space nearest the middle, leave room for larger letters.
            int split = Enumerable.Range(0, name.Length).Where(i => name[i] == ' ').OrderBy(i => Math.Abs(i - name.Length / 2.0)).DefaultIfEmpty(-1).First();
            if (split < 0)
                DrawName(g, name, new RectangleF(66, 29, 80, 34), Lighter(trim), 13);
            else
            {
                DrawName(g, name.Substring(0, split), new RectangleF(66, 29, 80, 17), Lighter(trim), 10.5f);
                DrawName(g, name.Substring(split + 1), new RectangleF(66, 46, 80, 17), Lighter(trim), 10.5f);
            }
        }

        private static void DrawMonitor(Graphics g, float shape, string name)
        {
            float height = Math.Min(70, 196 / shape), width = height * shape;
            var frame = new RectangleF(106 - width / 2, (72 - height) / 2 + 1, width, height);
            using (var stand = new LinearGradientBrush(new PointF(0, 70), new PointF(0, 92), Color.FromArgb(0x4A, 0x50, 0x54), Color.FromArgb(0x7C, 0x84, 0x88)))
            {
                g.FillPolygon(stand, new[] { new PointF(99, frame.Bottom - 1), new PointF(113, frame.Bottom - 1), new PointF(116, 86), new PointF(96, 86) });
                g.FillPolygon(stand, new[] { new PointF(80, 86), new PointF(132, 86), new PointF(138, 91), new PointF(74, 91) });
            }
            using (var plastic = new SolidBrush(Color.FromArgb(0x16, 0x18, 0x1A)))
            using (var edge = new Pen(Color.FromArgb(0x6C, 0x74, 0x79), 1.2f))
            {
                g.FillRectangle(plastic, frame);
                g.DrawRectangle(edge, frame.X, frame.Y, frame.Width, frame.Height);
            }

            RectangleF view = RectangleF.Inflate(frame, -3.5f, -3.5f);
            GraphicsState state = g.Save();
            g.SetClip(view, CombineMode.Intersect);
            using (var sky = new LinearGradientBrush(new PointF(0, view.Top - 1), new PointF(0, view.Bottom + 1), Color.FromArgb(0x3A, 0x2A, 0x33), Color.FromArgb(0xE0, 0x8A, 0x3C)))
                g.FillRectangle(sky, view);
            float ground = view.Bottom - view.Height * 0.16f;
            using (var sun = new SolidBrush(Color.FromArgb(0xFF, 0xD3, 0x7A)))
                g.FillEllipse(sun, view.Left + view.Width * 0.7f, ground - 17, 20, 20);
            using (var ruin = new SolidBrush(Color.FromArgb(0x2B, 0x1C, 0x18)))
            {
                g.FillRectangle(ruin, view.Left, ground, view.Width, view.Height);
                // A broken skyline, repeated for as wide as the screen is.
                float[] heights = { 14, 24, 9, 19, 30, 12, 7, 21, 16, 10 };
                float x = view.Left + 3;
                for (int i = 0; x < view.Right; i++)
                {
                    float tall = heights[i % heights.Length] * view.Height / 66, wide = 8 + i * 5 % 7;
                    g.FillPolygon(ruin, new[]
                    {
                        new PointF(x, ground + 1), new PointF(x, ground - tall), new PointF(x + wide * 0.4f, ground - tall + 3),
                        new PointF(x + wide * 0.6f, ground - tall - 1), new PointF(x + wide, ground - tall + 5), new PointF(x + wide, ground + 1)
                    });
                    x += wide + 2 + i % 3 * 4;
                }
            }
            g.Restore(state);
            DrawName(g, name, new RectangleF(view.Left + 4, view.Top + 2, view.Width - 8, view.Height * 0.55f), Color.FromArgb(0xFF, 0xF0, 0xD2), 22);
        }

        private static void DrawCard(Graphics g, string name, Color trim, int fans, Theme theme)
        {
            // The gold edge that goes in the slot, with the gap that stops it going in the wrong way round.
            using (var gold = new SolidBrush(Color.FromArgb(0xC9, 0x9A, 0x3C)))
            using (var gap = new Pen(Color.FromArgb(0x5C, 0x43, 0x18), 0.8f))
            {
                foreach (RectangleF part in new[] { new RectangleF(34, 78, 18, 9), new RectangleF(56, 78, 74, 9) })
                {
                    g.FillRectangle(gold, part);
                    for (float x = part.Left + 3; x < part.Right - 1; x += 3)
                        g.DrawLine(gap, x, part.Top + 1, x, part.Bottom);
                }
            }

            // The case.
            using (var shape = new GraphicsPath())
            {
                shape.AddPolygon(new[]
                {
                    new PointF(10, 6), new PointF(196, 6), new PointF(208, 18), new PointF(208, 68), new PointF(197, 80), new PointF(10, 80)
                });
                using (var metal = new LinearGradientBrush(new PointF(0, 5), new PointF(0, 81), Color.FromArgb(0x4A, 0x50, 0x54), Color.FromArgb(0x22, 0x26, 0x29)))
                    g.FillPath(metal, shape);
                using (var edge = new Pen(Color.FromArgb(0x0F, 0x11, 0x12), 1.4f))
                    g.DrawPath(edge, shape);
            }

            // The name goes on a dark strip along the top.
            using (var strip = new SolidBrush(Color.FromArgb(0x15, 0x17, 0x19)))
                g.FillPolygon(strip, new[] { new PointF(14, 9), new PointF(194, 9), new PointF(204, 19), new PointF(204, 25), new PointF(14, 25) });
            using (var light = new SolidBrush(trim))
            {
                g.FillRectangle(light, 14, 25, 190, 1.8f);
                g.FillPolygon(light, new[] { new PointF(14, 9), new PointF(20, 9), new PointF(17, 25), new PointF(14, 25) });
            }
            DrawName(g, name, new RectangleF(24, 9.5f, 166, 15.5f), Lighter(trim));

            // Slanted bars of trim between the fans.
            float[] places = fans == 3 ? new[] { 43f, 107f, 171f } : new[] { 58f, 156f };
            using (var bar = new Pen(trim, 2.4f))
            {
                for (int i = 1; i < places.Length; i++)
                {
                    float middle = (places[i - 1] + places[i]) / 2;
                    int bars = fans == 3 ? 1 : 4;
                    for (int n = 0; n < bars; n++)
                    {
                        float x = middle + (n - (bars - 1) / 2f) * 7;
                        g.DrawLine(bar, x + 5, 34, x - 5, 73);
                    }
                }
            }
            foreach (float x in places)
                DrawFan(g, x, 53.5f, 24, trim);

            using (var rivet = new SolidBrush(theme.HasRivets ? theme.Border : Color.FromArgb(0x80, 0x88, 0x8C)))
            using (var shine = new SolidBrush(theme.HasRivets ? theme.HeaderTitle : Color.FromArgb(0xC4, 0xCA, 0xCD)))
            {
                foreach (PointF at in new[] { new PointF(17, 32), new PointF(17, 74), new PointF(199, 32), new PointF(195, 73) })
                {
                    g.FillEllipse(rivet, at.X - 2.2f, at.Y - 2.2f, 4.4f, 4.4f);
                    g.FillEllipse(shine, at.X - 1.5f, at.Y - 1.5f, 1.8f, 1.8f);
                }
            }

            // The bracket that screws to the back of the PC, with its sockets.
            using (var steel = new LinearGradientBrush(new PointF(2, 0), new PointF(10, 0), Color.FromArgb(0xC9, 0xCE, 0xD0), Color.FromArgb(0x80, 0x87, 0x8A)))
                g.FillRectangle(steel, 3, 1, 6, 89);
            using (var hole = new SolidBrush(Color.FromArgb(0x1A, 0x1C, 0x1D)))
            {
                foreach (float y in new[] { 14f, 30f, 46f, 62f })
                    g.FillRectangle(hole, 4.6f, y, 2.8f, 10);
            }
        }

        private static void DrawFan(Graphics g, float x, float y, float radius, Color trim)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            using (var hole = new SolidBrush(Color.FromArgb(0x0E, 0x10, 0x11)))
                g.FillEllipse(hole, -radius, -radius, radius * 2, radius * 2);
            using (var blade = new SolidBrush(Color.FromArgb(0x43, 0x49, 0x4D)))
            using (var edge = new Pen(Color.FromArgb(0x6C, 0x74, 0x79), 0.7f))
            using (var shape = new GraphicsPath())
            {
                float tip = radius - 2;
                shape.AddBezier(new PointF(3, -5), new PointF(tip * 0.42f, -tip * 0.42f), new PointF(tip * 0.45f, -tip * 0.72f), new PointF(tip * 0.28f, -tip * 0.95f));
                shape.AddBezier(new PointF(tip * 0.28f, -tip * 0.95f), new PointF(tip * 0.08f, -tip), new PointF(-tip * 0.12f, -tip * 0.97f), new PointF(-tip * 0.24f, -tip * 0.93f));
                shape.AddBezier(new PointF(-tip * 0.24f, -tip * 0.93f), new PointF(tip * 0.02f, -tip * 0.62f), new PointF(tip * 0.02f, -tip * 0.4f), new PointF(-3, -5));
                shape.CloseFigure();
                for (int i = 0; i < 9; i++)
                {
                    g.FillPath(blade, shape);
                    g.DrawPath(edge, shape);
                    g.RotateTransform(40);
                }
            }
            using (var ring = new Pen(trim, 1.6f))
                g.DrawEllipse(ring, -radius, -radius, radius * 2, radius * 2);
            using (var hub = new SolidBrush(Color.FromArgb(0x23, 0x27, 0x2A)))
                g.FillEllipse(hub, -7, -7, 14, 14);
            using (var ring = new Pen(trim, 1.4f))
                g.DrawEllipse(ring, -4.2f, -4.2f, 8.4f, 8.4f);
            g.Restore(state);
        }

        private static void DrawChip(Graphics g, string name, Color trim)
        {
            using (var pin = new SolidBrush(Color.FromArgb(0xC9, 0x9A, 0x3C)))
            {
                for (int i = 0; i < 9; i++)
                {
                    float along = 47 + i * 13.6f;
                    g.FillRectangle(pin, along, 1, 5, 8);
                    g.FillRectangle(pin, along, 83, 5, 8);
                }
                for (int i = 0; i < 5; i++)
                {
                    g.FillRectangle(pin, 29, 16 + i * 14, 8, 5);
                    g.FillRectangle(pin, 175, 16 + i * 14, 8, 5);
                }
            }
            using (var board = new SolidBrush(Color.FromArgb(0x1F, 0x3A, 0x2E)))
                g.FillRectangle(board, 36, 8, 140, 76);
            using (var lid = new LinearGradientBrush(new PointF(0, 16), new PointF(0, 76), Color.FromArgb(0xB4, 0xBA, 0xBD), Color.FromArgb(0x76, 0x7D, 0x81)))
                g.FillRectangle(lid, 46, 16, 120, 60);
            using (var plate = new SolidBrush(Color.FromArgb(0x1A, 0x1D, 0x1F)))
                g.FillRectangle(plate, 52, 34, 108, 24);
            using (var line = new SolidBrush(trim))
                g.FillRectangle(line, 52, 58, 108, 2);
            DrawName(g, name, new RectangleF(55, 35, 102, 22), Lighter(trim));
        }

        /// <summary>Makes the lettering as large as the space allows.</summary>
        private static void DrawName(Graphics g, string name, RectangleF area, Color colour, float largest = 9.5f)
        {
            if (string.IsNullOrEmpty(name))
                return;
            using (var format = new StringFormat(StringFormat.GenericTypographic)
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip })
            using (var ink = new SolidBrush(colour))
            {
                for (float size = largest; size >= 4; size -= 0.5f)
                {
                    using (Font font = AppFonts.CreatePlate(size))
                    {
                        if (g.MeasureString(name, font, PointF.Empty, format).Width > area.Width && size > 4)
                            continue;
                        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                        g.DrawString(name, font, ink, area, format);
                        return;
                    }
                }
            }
        }

        private static Color Lighter(Color colour)
        {
            return Color.FromArgb(colour.R + (255 - colour.R) * 2 / 5, colour.G + (255 - colour.G) * 2 / 5, colour.B + (255 - colour.B) * 2 / 5);
        }
    }
}
