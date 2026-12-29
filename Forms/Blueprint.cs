using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// The Workshop's own look: headers like a blueprint, with a grid and the drawing of a cog, or of what is being made. It's the same in every theme. All below the
    /// header follows the theme that the user chose.
    /// </summary>
    internal static class Blueprint
    {
        private const int Square = 11;

        private static readonly Color Paper = Color.FromArgb(0x14, 0x3F, 0x6B);
        private static readonly Color Ink = Color.FromArgb(0xEA, 0xF4, 0xFF);
        private static readonly Color PaleInk = Color.FromArgb(0xBF, 0xDA, 0xF2);

        public static void ApplyTo(Panel header, Label title, Label about)
        {
            header.BackColor = Paper;
            title.BackColor = about.BackColor = Color.Transparent; // Lets the grid show through.
            title.ForeColor = Ink;
            about.ForeColor = PaleInk;
            AppFonts.SetHeading(title, 16);
        }

        /// <param name="picture">One from BlueprintPictures, or null for the cog.</param>
        public static void DrawHeader(Graphics g, Rectangle bounds, string picture = null)
        {
            using (var thin = new Pen(Color.FromArgb(20, Ink)))
            using (var thick = new Pen(Color.FromArgb(44, Ink)))
            {
                for (int i = 0, x = bounds.Left; x < bounds.Right; i++, x += Square)
                    g.DrawLine(i % 5 == 0 ? thick : thin, x, bounds.Top, x, bounds.Bottom);
                for (int i = 0, y = bounds.Top; y < bounds.Bottom; i++, y += Square)
                    g.DrawLine(i % 5 == 0 ? thick : thin, bounds.Left, y, bounds.Right, y);
            }
            if (bounds.Width > 420)
                DrawPicture(g, picture, bounds.Right - 58, bounds.Top + bounds.Height / 2f, bounds.Height * 0.36f);
            Theme.DrawHeader(g, bounds); // The Scrapyard theme's brass and rivets still belong.
        }

        /// <summary>A drawing in outline, with the centre lines and measurement of a working drawing.</summary>
        private static void DrawPicture(Graphics g, string picture, float x, float y, float radius)
        {
            SmoothingMode before = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var line = new Pen(Color.FromArgb(190, Ink), 1.3f))
            using (var guide = new Pen(Color.FromArgb(120, Ink)) { DashStyle = DashStyle.DashDot })
            {
                float half = radius;
                if (picture == null)
                    DrawCog(g, line, x, y, radius);
                else
                    half = System.Math.Max(radius, BlueprintPictures.Draw(g, line, picture, x, y, radius / 24));
                g.DrawLine(guide, x - half - radius * 0.3f, y, x + half + radius * 0.3f, y);
                g.DrawLine(guide, x, y - radius * 1.2f, x, y + radius * 1.2f);

                float left = x - half - radius * 0.75f;
                g.DrawLine(line, left, y - radius, left, y + radius);
                g.DrawLine(line, left - 4, y - radius, left + 4, y - radius);
                g.DrawLine(line, left - 4, y + radius, left + 4, y + radius);
            }
            g.SmoothingMode = before;
        }

        private static void DrawCog(Graphics g, Pen line, float x, float y, float radius)
        {
            const int Teeth = 10;
            var points = new PointF[Teeth * 4];
            for (int i = 0; i < points.Length; i++)
            {
                // Two points at the top of each tooth, and two at the bottom of each gap.
                double angle = (i / 4 + new[] { -0.17, 0.17, 0.3, 0.7 }[i % 4]) * 2 * System.Math.PI / Teeth;
                float reach = i % 4 < 2 ? radius : radius * 0.78f;
                points[i] = new PointF(x + reach * (float)System.Math.Cos(angle), y + reach * (float)System.Math.Sin(angle));
            }
            g.DrawPolygon(line, points);
            g.DrawEllipse(line, x - radius * 0.32f, y - radius * 0.32f, radius * 0.64f, radius * 0.64f);
        }
    }
}
