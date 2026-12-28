using System;
using System.Drawing;
using System.Linq;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// Turns a theme from the theme designer into one for this app. Colours it doesn't have, such as the one for a missing mod,
    /// come from the Light or Dark theme, and any text that would be hard to read is made darker or lighter.
    /// </summary>
    internal static class ThemeReader
    {
        private const double EasyToRead = 4.5; // The usual advice for small text. 21 is black on white, 1 is no difference.
        private const double Faint = 3.5;

        public static Theme Read(ThemeFile file)
        {
            Color window = file.Get("Form", "backColor") ?? Theme.Light.Window;
            Theme spare = Brightness(window) < 0.18 ? Theme.Dark : Theme.Light;
            Color text = Readable(file.Get("Form", "foreColor") ?? spare.Text, EasyToRead, window);

            // The app has one colour for text on all of these, so they have to suit it.
            Color Area(Color? color, Color instead)
            {
                return color is Color c && Contrast(c, text) >= EasyToRead ? c : instead;
            }
            Color surface = Area(file.Get("TextBox", "backColor"), window);
            Color panel = Area(file.Get("TabControl", "backColor"), window);
            Color hover = Area(file.Get("MenuStrip", "hoverBackColor"), Mix(surface, text, 0.1));

            Color accent = file.Get("Default", "accentColor") ?? spare.Selection;
            // A highlight has to stand out from the list it's in.
            Color selection = Contrast(accent, surface) >= 1.5 ? accent : Mix(accent, text, 0.5);
            Color button = file.Get("Button", "backColor") ?? spare.ButtonBack;
            Color buttonText = Readable(file.Get("Button", "foreColor") ?? text, EasyToRead, button);
            Color bar = file.Get("MenuStrip", "backColor") ?? window;
            Color header = file.Get("Form", "headerBackColor") ?? Mix(window, text, 0.08);
            Color title = Readable(file.Get("Form", "headerForeColor") ?? text, EasyToRead, header);

            return new Theme
            {
                Name = file.Name, IsImported = true, IsDark = spare.IsDark,
                Window = window, Text = text, Surface = surface, Panel = panel, Hover = hover,
                Muted = Readable(file.Get("Default", "disabledForeColor") ?? spare.Muted, Faint, window, surface, panel),
                Border = file.Get("Default", "borderColor") ?? spare.Border,
                Link = Readable(accent, EasyToRead, window, surface, panel),
                Bar = bar, BarText = Readable(file.Get("MenuStrip", "foreColor") ?? text, EasyToRead, bar),
                ButtonBack = button, ButtonText = buttonText,
                ButtonHover = ButtonShade(file.Get("Button", "hoverBackColor"), button, buttonText, 0.1),
                ButtonPressed = ButtonShade(file.Get("Button", "pressedBackColor"), button, buttonText, 0.2),
                ListHeading = Area(file.Find("headerBackColor", "ListBox", "ListView"), Mix(surface, text, 0.06)),
                Header = header, HeaderTitle = title, HeaderText = Readable(Mix(title, header, 0.25), EasyToRead, header),
                Selection = selection,
                SelectionText = Readable(file.Find("foreColor", "PrimaryButton") ?? Opposite(selection), EasyToRead, selection),
                Installed = Readable(spare.Installed, EasyToRead, window, surface, panel),
                Waiting = Readable(spare.Waiting, EasyToRead, window, surface, panel),
                Missing = Readable(spare.Missing, EasyToRead, window, surface, panel),
                NoticeBack = spare.NoticeBack, NoticeText = spare.NoticeText,
                ProblemBack = spare.ProblemBack, ProblemText = spare.ProblemText
            };
        }

        /// <summary>A button's colour under the mouse, or a slightly different shade of the button if its text wouldn't show on that.</summary>
        private static Color ButtonShade(Color? color, Color button, Color text, double amount)
        {
            return color is Color c && Contrast(c, text) >= Faint ? c : Mix(button, Contrast(button, text) > 6 ? text : Opposite(text), amount);
        }

        /// <summary>The same colour, made darker or lighter until it can be read on all of these.</summary>
        internal static Color Readable(Color color, double contrast, params Color[] backs)
        {
            double Worst(Color c)
            {
                return backs.Min(b => Contrast(c, b));
            }
            if (Worst(color) >= contrast)
                return color;
            Color towards = Worst(Color.Black) > Worst(Color.White) ? Color.Black : Color.White;
            for (double amount = 0.05; amount < 1; amount += 0.05)
            {
                Color changed = Mix(color, towards, amount);
                if (Worst(changed) >= contrast)
                    return changed;
            }
            return Color.FromArgb(towards.R, towards.G, towards.B);
        }

        private static Color Opposite(Color color)
        {
            return Brightness(color) < 0.18 ? Color.White : Color.Black;
        }

        private static Color Mix(Color from, Color to, double amount)
        {
            int Part(int a, int b)
            {
                return (int)Math.Round(a + (b - a) * amount);
            }
            return Color.FromArgb(Part(from.R, to.R), Part(from.G, to.G), Part(from.B, to.B));
        }

        /// <summary>How different two colours are in brightness, from 1 to 21, worked out the way the web's accessibility rules do.</summary>
        internal static double Contrast(Color one, Color two)
        {
            double a = Brightness(one), b = Brightness(two);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        private static double Brightness(Color color)
        {
            double Part(int value)
            {
                double v = value / 255.0;
                return v <= 0.03928 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
            }
            return 0.2126 * Part(color.R) + 0.7152 * Part(color.G) + 0.0722 * Part(color.B);
        }
    }
}
