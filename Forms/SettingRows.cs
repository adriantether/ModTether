using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>A scrolling page of game settings. It makes the right control for each one from the list in Core\GameSettings.cs.</summary>
    public class SettingRows : Panel
    {
        private readonly List<Row> _rows = new List<Row>();

        /// <summary>The user changed something.</summary>
        public event EventHandler Edited;

        public SettingRows()
        {
            AutoScroll = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        internal void Fill(IEnumerable<GameSetting> settings, GameConfig config)
        {
            SuspendLayout();
            string group = null;
            var controls = new List<Control>();
            foreach (GameSetting setting in settings)
            {
                if (setting.Group != group)
                    controls.Add(new Heading(setting.Group));
                group = setting.Group;
                var row = new Row(setting, config, () => Edited?.Invoke(this, EventArgs.Empty), ScrollByWheel);
                _rows.Add(row);
                controls.Add(row);
            }
            // The control added last goes at the top when docking.
            controls.Reverse();
            for (int i = 0; i < controls.Count; i++)
                controls[i].TabIndex = controls.Count - i;
            Controls.AddRange(controls.ToArray());
            ResumeLayout();
        }

        internal void UseTheme(Theme theme)
        {
            foreach (Control control in Controls)
            {
                (control as Row)?.UseTheme(theme);
                (control as Heading)?.UseTheme(theme);
            }
        }

        /// <summary>Shows what is in the files, including changes that haven't been saved.</summary>
        internal void ShowValues()
        {
            foreach (Row row in _rows)
                row.ShowValue();
        }

        /// <summary>Puts a note under each setting that has one. An empty text means none.</summary>
        internal void ShowNotes(Func<GameSetting, string> noteFor)
        {
            SuspendLayout();
            foreach (Row row in _rows)
                row.ShowNote(noteFor(row.Setting));
            ResumeLayout();
        }

        protected override Point ScrollToControl(Control activeControl)
        {
            // Windows would jump the page about whenever a window comes back to the front. Only move if the control is out of sight.
            Rectangle place = RectangleToClient(activeControl.RectangleToScreen(activeControl.ClientRectangle));
            return ClientRectangle.Contains(place) ? DisplayRectangle.Location : base.ScrollToControl(activeControl);
        }

        private void ScrollByWheel(int delta)
        {
            AutoScrollPosition = new Point(0, -AutoScrollPosition.Y - delta);
        }

        /// <summary>The name of a group of settings, in the same lettering as the window's title, with a line under it.</summary>
        internal sealed class Heading : Control
        {
            private Theme _theme = Theme.Light;
            private Font _lettering;

            public Heading(string text)
            {
                Text = text;
                Dock = DockStyle.Top;
                TabStop = false;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                SetStyle(ControlStyles.Selectable, false);
            }

            public void UseTheme(Theme theme)
            {
                _theme = theme;
                _lettering?.Dispose();
                _lettering = AppFonts.CreateHeading(13) ?? new Font(Font.FontFamily, 12, FontStyle.Bold);
                // Room above the name, between it and the line, and below the line.
                Height = Unit(12) + _lettering.Height + Unit(6) + 1 + Unit(8);
                Invalidate();
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    _lettering?.Dispose();
                base.Dispose(disposing);
            }

            private int Unit(int size)
            {
                return size * Math.Max(16, Font.Height) / 16;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (_lettering == null)
                    return;
                // In line with the names on the left and the controls on the right.
                int left = Unit(14), right = Width - Unit(16);
                TextRenderer.DrawText(e.Graphics, Text, _lettering, new Rectangle(left - 2, Unit(12), right - left, _lettering.Height + 2),
                    _theme.HasRivets ? _theme.HeaderTitle : _theme.Text, TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                int y = Unit(12) + _lettering.Height + Unit(6);
                using (var line = new Pen(_theme.Border))
                    e.Graphics.DrawLine(line, left, y, right, y);
            }
        }

        /// <summary>A drop-down list that leaves the mouse wheel to the page, so scrolling past can't change a setting.</summary>
        internal sealed class QuietComboBox : ThemedComboBox
        {
            private readonly Action<int> _scroll;

            public QuietComboBox(Action<int> scroll)
            {
                _scroll = scroll;
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                if (DroppedDown)
                {
                    base.OnMouseWheel(e);
                    return;
                }
                if (e is HandledMouseEventArgs handled)
                    handled.Handled = true;
                _scroll(e.Delta);
            }
        }

        /// <summary>One setting: its name and a line of help on the left, its control on the right.</summary>
        private sealed class Row : Panel
        {
            private readonly GameSetting _setting;
            private readonly GameConfig _config;
            private readonly Action _edited;
            private readonly CheckBox _tick;
            private readonly ComboBox _combo;
            private readonly SettingSlider _slider;
            private readonly TextBox _number;
            private readonly Button _colour;
            private Theme _theme = Theme.Light;
            private bool _filling;
            private string _note = "";

            public GameSetting Setting
            {
                get { return _setting; }
            }

            public Row(GameSetting setting, GameConfig config, Action edited, Action<int> scroll)
            {
                _setting = setting;
                _config = config;
                _edited = edited;
                Dock = DockStyle.Top;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

                if (setting.Kind == SettingKind.Tick)
                {
                    _tick = new ThemedCheckBox();
                    _tick.CheckedChanged += (sender, e) =>
                    {
                        _tick.Text = _tick.Checked ? "On" : "Off";
                        Change(_tick.Checked ? setting.On : setting.Off);
                    };
                    Take(_tick);
                }
                else if (setting.Kind == SettingKind.Choice)
                {
                    _combo = new QuietComboBox(scroll);
                    _combo.SelectedIndexChanged += (sender, e) => Change((_combo.SelectedItem as SettingChoice)?.Values);
                    Take(_combo);
                }
                else if (setting.Kind == SettingKind.Slider)
                {
                    _slider = new SettingSlider();
                    _slider.SetRange(setting.Least, setting.Most, setting.Step);
                    _slider.Moved += (sender, e) =>
                    {
                        _number.Text = Format(_slider.Position);
                        Change(setting.ToFile(_slider.Position));
                    };
                    _number = new TextBox { MaxLength = 10, TextAlign = HorizontalAlignment.Right };
                    _number.Leave += (sender, e) => TakeNumber();
                    _number.KeyDown += (sender, e) =>
                    {
                        if (e.KeyCode != Keys.Enter)
                            return;
                        TakeNumber();
                        e.Handled = e.SuppressKeyPress = true;
                    };
                    Take(_slider);
                    Take(_number);
                }
                else
                {
                    _colour = new Button { Text = "Choose..." };
                    _colour.Click += (sender, e) => PickColour();
                    Take(_colour);
                }
            }

            private void Take(Control control)
            {
                control.AccessibleName = _setting.Title;
                control.AccessibleDescription = _setting.Help;
                Controls.Add(control);
            }

            public void UseTheme(Theme theme)
            {
                _theme = theme;
                _slider?.UseTheme(theme);
                Invalidate();
            }

            // ------------------------------------------------------------ values

            public void ShowValue()
            {
                _filling = true;
                if (_tick != null)
                {
                    _tick.Checked = !GameConfig.SameValue(_config.Get(_setting.Keys[0]), _setting.Off);
                    _tick.Text = _tick.Checked ? "On" : "Off";
                }
                else if (_combo != null)
                {
                    SettingChoice current = _setting.ChoiceFor(_config.Get);
                    // Some combination that isn't in the list is shown too, and stays as it is unless another is chosen.
                    SettingChoice own = current ?? new SettingChoice(OwnText(), _setting.Keys.Select(_config.Get).ToArray());
                    _combo.Items.Clear();
                    _combo.Items.AddRange(_setting.Choices.Cast<object>().ToArray());
                    if (current == null)
                        _combo.Items.Insert(0, own);
                    _combo.SelectedItem = own;
                }
                else if (_slider != null && GameConfig.TryNumber(_config.Get(_setting.Keys[0]), out double number))
                {
                    _slider.Show(number * _setting.Scale);
                    _number.Text = Format(number * _setting.Scale);
                }
                _filling = false;
                Invalidate();
            }

            /// <summary>A line below the help, such as how often this was changed.</summary>
            public void ShowNote(string note)
            {
                if (note == _note)
                    return;
                _note = note;
                PerformLayout();
                Invalidate();
            }

            private string OwnText()
            {
                return _setting.IsResolution ? _config.Get(_setting.Keys[0]) + " x " + _config.Get(_setting.Keys[1]) : "Your own";
            }

            private static string Format(double shown)
            {
                return Math.Round(shown, 2).ToString("0.##", CultureInfo.CurrentCulture);
            }

            private void TakeNumber()
            {
                if (_filling || !GameConfig.TryNumber(_config.Get(_setting.Keys[0]), out double now) || _number.Text == Format(now * _setting.Scale))
                    return;
                // Typing can go past the ends of the slider, within reason.
                if (double.TryParse(_number.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double typed)
                    && typed >= Math.Min(0, _setting.Least) && typed <= _setting.Most * 10)
                    Change(_setting.ToFile(typed));
                ShowValue();
            }

            private void PickColour()
            {
                using (var dialog = new ColorDialog { FullOpen = true, Color = CurrentColour() })
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                        return;
                    byte[] parts = { dialog.Color.R, dialog.Color.G, dialog.Color.B };
                    Change(_setting.Keys.Select((k, i) => IsShare(k)
                        ? (parts[i] / 255.0).ToString("0.0000", CultureInfo.InvariantCulture)
                        : parts[i].ToString(CultureInfo.InvariantCulture)).ToArray());
                }
            }

            /// <summary>The HUD's colours go from 0 to 255, the Pip-Boy's from 0 to 1.</summary>
            private static bool IsShare(IniKey key)
            {
                return key.Name.StartsWith("f", StringComparison.Ordinal);
            }

            private Color CurrentColour()
            {
                int[] parts = _setting.Keys.Select(k =>
                {
                    GameConfig.TryNumber(_config.Get(k), out double part);
                    return (int)Math.Max(0, Math.Min(255, Math.Round(IsShare(k) ? part * 255 : part)));
                }).ToArray();
                return Color.FromArgb(parts[0], parts[1], parts[2]);
            }

            private void Change(params string[] values)
            {
                if (_filling || values == null)
                    return;
                for (int i = 0; i < values.Length; i++)
                    _config.Set(_setting.Keys[i], values[i]);
                Invalidate();
                _edited();
            }

            // ------------------------------------------------------------ layout and drawing

            private int Unit(int size)
            {
                return size * Math.Max(16, Font.Height) / 16; // Follows the text size, so it suits any screen scaling.
            }

            private int ControlLeft
            {
                get { return Width - Unit(Width < Unit(520) ? 190 : 270); }
            }

            private Rectangle HelpArea(int height)
            {
                return new Rectangle(Unit(14), Unit(9) + Font.Height, Math.Max(60, ControlLeft - Unit(28)), height);
            }

            private int TextHeight(string text)
            {
                return text == "" ? 0 : 2 + TextRenderer.MeasureText(text, Font, new Size(HelpArea(0).Width, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                if (Width < 100 || Parent == null)
                    return;
                int height = Unit(16) + Font.Height + TextHeight(_setting.Help) + TextHeight(_note);
                if (Height != height)
                    Height = height;

                int left = ControlLeft, width = Width - left - Unit(16), top = Unit(6);
                if (_tick != null)
                    _tick.SetBounds(left, top, width, Unit(24));
                else if (_combo != null)
                    _combo.SetBounds(left, top, width, _combo.Height);
                else if (_slider != null)
                {
                    _number.SetBounds(left + width - Unit(64), top, Unit(64), _number.Height);
                    _slider.SetBounds(left, top - 1, width - Unit(72), Unit(26));
                }
                else
                    _colour.SetBounds(left + Unit(40), top - 2, Unit(96), Unit(28));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                bool changed = _setting.Keys.Any(k => !GameConfig.SameValue(_config.Get(k), _config.GetSaved(k)));
                if (changed)
                {
                    using (var mark = new SolidBrush(_theme.ChangedColor))
                        e.Graphics.FillRectangle(mark, Unit(3), Unit(7), Unit(4), Height - Unit(14));
                }
                var title = new Rectangle(Unit(14), Unit(8), ControlLeft - Unit(20), Font.Height + 6);
                TextRenderer.DrawText(e.Graphics, _setting.Title, Font, title, changed ? _theme.ChangedColor : _theme.SettingNameColor,
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                if (_setting.Help != "")
                {
                    TextRenderer.DrawText(e.Graphics, _setting.Help, Font, HelpArea(Height), _theme.Muted,
                        TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                }
                if (_note != "")
                {
                    Rectangle area = HelpArea(Height);
                    area.Y += TextHeight(_setting.Help);
                    TextRenderer.DrawText(e.Graphics, _note, Font, area, _theme.Waiting,
                        TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                }
                if (_colour != null)
                {
                    var swatch = new Rectangle(ControlLeft, Unit(6) - 1, Unit(30), Unit(26));
                    using (var fill = new SolidBrush(CurrentColour()))
                        e.Graphics.FillRectangle(fill, swatch);
                    using (var edge = new Pen(_theme.Border))
                        e.Graphics.DrawRectangle(edge, swatch);
                }
            }
        }
    }
}
