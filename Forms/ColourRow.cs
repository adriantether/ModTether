using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// A row of buttons to pick a colour with. The name of each button in the designer says what it is: btnRed or btnRed2 is red, and there can be
    /// ones for As it is, Same, Back and Other.
    /// </summary>
    internal class ColourRow
    {
        private static readonly Dictionary<string, Color> Colours = new Dictionary<string, Color>
        {
            { "Black", Color.FromArgb(0x2A, 0x2A, 0x2A) }, { "White", Color.FromArgb(0xD8, 0xD8, 0xD4) }, { "Red", Color.FromArgb(0xA8, 0x24, 0x24) },
            { "Orange", Color.FromArgb(0xD0, 0x68, 0x20) }, { "Yellow", Color.FromArgb(0xD8, 0xB0, 0x30) }, { "Green", Color.FromArgb(0x3A, 0x78, 0x34) },
            { "Blue", Color.FromArgb(0x24, 0x54, 0xA0) }, { "Purple", Color.FromArgb(0x68, 0x3C, 0x98) }, { "Pink", Color.FromArgb(0xD8, 0x6C, 0x98) }
        };

        private readonly List<Button> _buttons;
        private Button _chosen;

        /// <param name="chosen">The one to start with.</param>
        /// <param name="changed">What to do when another one is picked.</param>
        public ColourRow(Control panel, Button chosen, Action changed)
        {
            _buttons = panel.Controls.OfType<Button>().ToList();
            _chosen = chosen;
            Colour = Colours.TryGetValue(Kind(chosen), out Color start) ? start : (Color?)null;
            foreach (Button button in _buttons)
            {
                button.AccessibleName = Describe(button);
                button.Click += (sender, e) =>
                {
                    if (Pick((Button)sender))
                        changed();
                };
            }
        }

        /// <summary>The colour, or null for as it is and for the same as the other row.</summary>
        public Color? Colour;

        /// <summary>Chooses the button for a colour that was picked earlier.</summary>
        public void Choose(Color? colour, bool isSame = false)
        {
            string kind = isSame ? "Same" : colour == null ? "AsItIs" : Colours.Where(c => c.Value == colour).Select(c => c.Key).FirstOrDefault() ?? "Other";
            _chosen = _buttons.First(b => Kind(b) == kind);
            Colour = isSame ? null : colour;
        }

        public bool IsSame
        {
            get { return Kind(_chosen) == "Same"; }
        }

        /// <summary>True for the one that takes a colour off again.</summary>
        public bool IsBack
        {
            get { return Kind(_chosen) == "Back"; }
        }

        /// <summary>What was picked, in words.</summary>
        public string Words
        {
            get { return Describe(_chosen); }
        }

        private static string Kind(Button button)
        {
            return button.Name.Substring(3).TrimEnd('2');
        }

        private static string Describe(Button button)
        {
            string kind = Kind(button);
            return kind == "AsItIs" ? "as it is" : kind == "Other" ? "your own" : kind == "Same" ? "same as the main one" : kind == "Back" ? "the colour it had before" : kind.ToLowerInvariant();
        }

        private bool Pick(Button button)
        {
            if (Kind(button) == "Other")
            {
                using (var dialog = new ColorDialog { FullOpen = true, Color = Colour ?? Color.SteelBlue })
                {
                    if (dialog.ShowDialog(button.FindForm()) != DialogResult.OK)
                        return false;
                    Colour = Color.FromArgb(dialog.Color.R, dialog.Color.G, dialog.Color.B);
                }
            }
            else
                Colour = Colours.TryGetValue(Kind(button), out Color colour) ? colour : (Color?)null;
            _chosen = button;
            return true;
        }

        /// <summary>Each button in its own colour, with a thicker edge around the chosen one. They fade if they can't be used.</summary>
        public void Show(Theme theme, bool canUse)
        {
            foreach (Button button in _buttons)
            {
                button.Enabled = canUse;
                button.FlatStyle = FlatStyle.Flat;
                if (Colours.TryGetValue(Kind(button), out Color colour))
                    button.BackColor = button.FlatAppearance.MouseOverBackColor = button.FlatAppearance.MouseDownBackColor = canUse ? colour : Fade(colour, theme);
                bool isChosen = button == _chosen && canUse;
                button.FlatAppearance.BorderSize = isChosen ? 2 : 1;
                button.FlatAppearance.BorderColor = isChosen ? theme.Text : canUse ? theme.Border : Fade(theme.Border, theme);
            }
        }

        /// <summary>Most of the way to the page's own colour.</summary>
        private static Color Fade(Color colour, Theme theme)
        {
            int Mix(int from, int to) => (from + to * 4) / 5;
            return Color.FromArgb(Mix(colour.R, theme.Window.R), Mix(colour.G, theme.Window.G), Mix(colour.B, theme.Window.B));
        }
    }
}
