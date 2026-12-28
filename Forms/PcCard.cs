using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>
    /// "Your PC" at the top of Tinker: a row of pictures of what the PC has in it, each with its name and a line about it. In a
    /// small window the pictures are left out to make room for the settings, and the words wrap to fit.
    /// </summary>
    public class PcCard : Control
    {
        private sealed class Part
        {
            public string Name, Note;
            public Action<Graphics, RectangleF, PcInfo, Theme> Picture;
        }

        private const TextFormatFlags TextFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

        private readonly List<Part> _parts = new List<Part>();
        private Theme _theme = Theme.Light;
        private PcInfo _pc = new PcInfo();
        private bool _small;

        public PcCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        /// <param name="graphicsNote">What to say under the graphics card.</param>
        /// <param name="screenNote">What to say under the screen.</param>
        internal void Show(PcInfo pc, string graphicsNote, string screenNote)
        {
            _pc = pc;
            _parts.Clear();
            if (pc.Graphics != "")
                Add(pc.Graphics, graphicsNote, PcPictures.DrawGraphics);
            if (pc.Memory >= 1)
            {
                string sticks = pc.MemorySticks > 1 ? pc.MemorySticks + " sticks" : pc.MemorySticks == 1 ? "1 stick" : "";
                Add(Math.Round(pc.Memory) + " GB RAM", Join(sticks, pc.MemoryType), PcPictures.DrawMemory);
            }
            if (pc.Processor != "")
                Add(pc.PlainProcessorName, pc.Cores > 0 ? pc.Cores + " cores" : "", PcPictures.DrawProcessor);
            if (pc.ScreenWidth > 0)
                Add(pc.ScreenText(), screenNote, PcPictures.DrawScreen);
            AccessibleName = "Your PC: " + string.Join("; ", _parts.Select(p => Join(p.Name, p.Note)));
            FitHeight();
            Invalidate();
        }

        private void Add(string name, string note, Action<Graphics, RectangleF, PcInfo, Theme> picture)
        {
            _parts.Add(new Part { Name = name, Note = note, Picture = picture });
        }

        private static string Join(params string[] words)
        {
            return string.Join(", ", words.Where(w => !string.IsNullOrEmpty(w)));
        }

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            FitHeight();
            Invalidate();
        }

        /// <summary>Leaves the pictures out, for a window without much height.</summary>
        internal void MakeSmall(bool small)
        {
            if (_small == small)
                return;
            _small = small;
            FitHeight();
            Invalidate();
        }

        private int Unit(int size)
        {
            return size * Math.Max(16, Font.Height) / 16;
        }

        private bool IsCompact
        {
            get { return _small || _parts.Count == 0 || Width < Unit(135) * _parts.Count; }
        }

        private Color NameColour
        {
            get { return _theme.HasRivets ? _theme.HeaderTitle : _theme.Text; }
        }

        /// <summary>Pictures grow a little in a wide window.</summary>
        private int PictureHeight
        {
            get { return Math.Max(Unit(56), Math.Min(Unit(84), (PartWidth - Unit(16)) * 92 / 212)); }
        }

        private int PartWidth
        {
            get { return (Width - Unit(12)) / Math.Max(1, _parts.Count); }
        }

        private void FitHeight()
        {
            if (Width < 50)
                return;
            int inside = IsCompact
                ? PlaceWords(0, null) + Unit(14)
                : Unit(10) + PictureHeight + Unit(6) + Font.Height * 2 + Unit(12);
            int needed = Unit(8) + inside + Unit(6); // With a gap above and below the plate.
            if (Height != needed)
                Height = needed;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            FitHeight();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            var plate = new Rectangle(0, Unit(8), Width - 1, Height - Unit(14));
            using (var back = new SolidBrush(_theme.Surface))
                g.FillRectangle(back, plate);
            using (var edge = new Pen(_theme.Border))
                g.DrawRectangle(edge, plate);
            if (IsCompact)
            {
                PlaceWords(plate.Y + Unit(7), g);
                return;
            }

            for (int i = 0; i < _parts.Count; i++)
            {
                var area = new Rectangle(Unit(6) + i * PartWidth, plate.Y, PartWidth, plate.Height);
                int top = plate.Y + Unit(10);
                _parts[i].Picture(g, new RectangleF(area.X + Unit(6), top, area.Width - Unit(12), PictureHeight), _pc, _theme);
                top += PictureHeight + Unit(6);
                TextRenderer.DrawText(g, FitName(_parts[i].Name, area.Width - Unit(8)), Font, new Rectangle(area.X + Unit(3), top, area.Width - Unit(6), Font.Height + 6),
                    NameColour, TextFlags | TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, _parts[i].Note, Font, new Rectangle(area.X + Unit(3), top + Font.Height + 1, area.Width - Unit(6), Font.Height + 6),
                    _theme.Muted, TextFlags | TextFormatFlags.HorizontalCenter);
                if (i > 0)
                {
                    using (var line = new Pen(Color.FromArgb(90, _theme.Border)))
                        g.DrawLine(line, area.X, plate.Y + Unit(12), area.X, plate.Bottom - Unit(12));
                }
            }
        }

        /// <summary>Leaves out the maker, which is also in the picture's colour, before cutting a name short.</summary>
        private string FitName(string name, int width)
        {
            if (TextRenderer.MeasureText(name, Font).Width <= width)
                return name;
            foreach (string maker in new[] { "NVIDIA ", "AMD ", "Intel(R) ", "Intel " })
            {
                if (name.StartsWith(maker, StringComparison.OrdinalIgnoreCase))
                    return name.Substring(maker.Length);
            }
            return name;
        }

        /// <summary>
        /// The compact version: each part's name and note side by side, whole parts moving to the next line. Returns how far down
        /// they reach, and draws them if given something to draw on.
        /// </summary>
        private int PlaceWords(int top, Graphics g)
        {
            int left = Unit(12), right = Width - Unit(12), x = left;
            IEnumerable<Part> parts = _parts.Count > 0 ? _parts : new List<Part> { new Part { Name = "This PC's details could not be read.", Note = "" } };
            foreach (Part part in parts)
            {
                int name = Math.Min(right - left, TextRenderer.MeasureText(part.Name, Font).Width);
                int note = string.IsNullOrEmpty(part.Note) ? 0 : TextRenderer.MeasureText(part.Note, Font).Width;
                if (x > left && x + name + note > right)
                {
                    x = left;
                    top += Font.Height + Unit(4);
                }
                note = Math.Min(note, Math.Max(0, right - x - name));
                if (g != null)
                {
                    TextRenderer.DrawText(g, part.Name, Font, new Rectangle(x, top, name, Font.Height + 6), NameColour, TextFlags);
                    TextRenderer.DrawText(g, part.Note, Font, new Rectangle(x + name, top, note, Font.Height + 6), _theme.Muted, TextFlags);
                }
                x += name + note + Unit(16);
            }
            return top + Font.Height + 2;
        }
    }
}
