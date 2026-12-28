using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// The app's own fonts, loaded from its Fonts folder so that nothing has to be installed in Windows. If they
    /// can't be read, everything stays in Segoe UI, which is what the designer shows.
    /// </summary>
    internal static class AppFonts
    {
        private const string DesignerFont = "Segoe UI";
        private const string BodyName = "Barlow";
        private const string StencilName = "Saira Stencil One";
        /// <summary>Barlow is drawn a little smaller than Segoe UI at the same size.</summary>
        private const float Growth = 10f / 9f;

        // Kept for as long as the app runs: a font stops working once its collection has gone.
        private static readonly List<PrivateFontCollection> Collections = new List<PrivateFontCollection>();
        private static readonly FontFamily Body = Load(BodyName, "Barlow-Regular.ttf", "Barlow-Bold.ttf", "Barlow-Italic.ttf", "Barlow-BoldItalic.ttf");
        private static readonly FontFamily Stencil = Load(StencilName, "SairaStencilOne-Regular.ttf");

        private static FontFamily Load(string name, params string[] files)
        {
            try
            {
                var collection = new PrivateFontCollection();
                Collections.Add(collection);
                foreach (string file in files)
                    collection.AddFontFile(Path.Combine(AppContext.BaseDirectory, "Fonts", file));
                FontFamily family = collection.Families.FirstOrDefault(f => f.Name == name);

                // Try it out here, where a problem only means a plainer font, and not later, where it would stop the app.
                foreach (FontStyle style in files.Length == 1 ? new[] { FontStyle.Regular } : new[] { FontStyle.Regular, FontStyle.Bold, FontStyle.Italic })
                {
                    using (var test = new Font(family, 10, style))
                        test.GetHeight();
                }
                return family;
            }
            catch (Exception)
            {
                return null; // Missing or damaged. The app is still perfectly usable without them.
            }
        }

        /// <summary>Menus don't take their font from the window they are in, so each one is given it. Null if there is none.</summary>
        public static readonly Font Menu = Body == null ? null : new Font(Body, 10);

        /// <summary>Changes a window from the designer's font to the app's. Call it straight after InitializeComponent.</summary>
        public static void ApplyTo(Form form)
        {
            if (Body == null)
                return;
            // The window has already been sized for this screen; a new font mustn't size it all over again.
            form.AutoScaleMode = AutoScaleMode.None;
            form.Font = Convert(form.Font);
            foreach (Control child in form.Controls)
                ApplyToChildren(child);
        }

        private static void ApplyToChildren(Control control)
        {
            // Most controls follow the window. Only those with a font of their own still have the old one.
            if (control.Font.Name == DesignerFont)
                control.Font = Convert(control.Font);
            foreach (Control child in control.Controls)
                ApplyToChildren(child);
        }

        private static Font Convert(Font font)
        {
            return new Font(Body, font.SizeInPoints * Growth, font.Style);
        }

        /// <summary>The theme's heading font, or null if the app's fonts couldn't be loaded.</summary>
        public static Font CreateHeading(float size)
        {
            if (Theme.Current.HasRivets && Stencil != null)
                return new Font(Stencil, size);
            return Body == null ? null : new Font(Body, size, FontStyle.Bold);
        }

        /// <summary>Stencil lettering in any theme, for the name on the picture of the graphics card.</summary>
        public static Font CreatePlate(float size)
        {
            return Stencil != null ? new Font(Stencil, size) : new Font(DesignerFont, size, FontStyle.Bold);
        }

        /// <summary>Gives a title the theme's heading font: stencil lettering for Scrapyard, bold for the others.</summary>
        public static void SetHeading(Label label, float size)
        {
            label.Font = CreateHeading(size) ?? label.Font;

            // Stencil lettering needs a taller line. Grow upwards, so the text below isn't covered.
            int missing = label.Font.Height + 1 - label.Height;
            if (!label.AutoSize && missing > 0)
                label.SetBounds(label.Left, label.Top - missing, label.Width, label.Height + missing);
            label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }
    }
}
