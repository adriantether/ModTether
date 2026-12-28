using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>A slider in the theme's colours. In the Scrapyard theme the knob is a small brass cog that turns as it moves.</summary>
    public class SettingSlider : Control
    {
        private Theme _theme = Theme.Light;
        private double _least, _most = 1, _step = 1, _value;

        /// <summary>Only when the user moves it, not when the app does.</summary>
        public event EventHandler Moved;

        public SettingSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            AccessibleRole = AccessibleRole.Slider;
        }

        internal double Position
        {
            get { return _value; }
        }

        internal void SetRange(double least, double most, double step)
        {
            _least = least;
            _most = most;
            _step = step;
        }

        /// <summary>A value past the end of the slider leaves the knob at the end. The value itself isn't changed.</summary>
        internal void Show(double value)
        {
            _value = Math.Max(_least, Math.Min(_most, value));
            Invalidate();
        }

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            Invalidate();
        }

        private int Radius
        {
            get { return Math.Max(6, Height / 2 - 3); }
        }

        private float Share
        {
            get { return _most > _least ? (float)((_value - _least) / (_most - _least)) : 0; }
        }

        private void MoveTo(double value)
        {
            value = _least + Math.Round((value - _least) / _step) * _step;
            value = Math.Max(_least, Math.Min(_most, value));
            if (Math.Abs(value - _value) < _step / 1000)
                return;
            _value = value;
            Invalidate();
            Moved?.Invoke(this, EventArgs.Empty);
        }

        private void MoveToMouse(int x)
        {
            double track = Math.Max(1, Width - 2 * Radius - 2);
            MoveTo(_least + (x - Radius - 1) / track * (_most - _least));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button == MouseButtons.Left)
                MoveToMouse(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
                MoveToMouse(e.X);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Up || keyData == Keys.Down || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down)
                MoveTo(_value - _step);
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up)
                MoveTo(_value + _step);
            else if (e.KeyCode == Keys.Home)
                MoveTo(_least);
            else if (e.KeyCode == Keys.End)
                MoveTo(_most);
            else
                return;
            e.Handled = true;
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float middle = Height / 2f;
            float x = Radius + 1 + Share * Math.Max(1, Width - 2 * Radius - 2);
            using (var groove = new SolidBrush(_theme.Surface))
            using (var edge = new Pen(_theme.Border))
            using (var filled = new SolidBrush(_theme.Selection))
            {
                g.FillRectangle(groove, Radius, middle - 2.5f, Width - 2 * Radius, 5);
                g.FillRectangle(filled, Radius, middle - 2.5f, x - Radius, 5);
                g.DrawRectangle(edge, Radius, middle - 2.5f, Width - 2 * Radius, 5);
            }

            Color metal = Focused ? _theme.Link : _theme.HasRivets ? _theme.HeaderTitle : _theme.Selection;
            if (_theme.HasRivets)
                Theme.DrawCog(g, x, middle, Radius * 0.86f, 8, Share * 360, metal, BackColor);
            else
            {
                using (var knob = new SolidBrush(metal))
                    g.FillEllipse(knob, x - Radius, middle - Radius, 2 * Radius, 2 * Radius);
            }
        }
    }
}
