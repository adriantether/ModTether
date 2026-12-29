using System;
using System.Drawing;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// The line at the bottom of each modding page. It says what the user can do next. While the mouse is over a button or box it says what
    /// that is for, and why a button is greyed out. The words come from the page's own tooltips.
    /// </summary>
    internal class HelpLine
    {
        private readonly Label _line;
        private readonly ToolTip _tips;
        private readonly Func<string> _next;
        private readonly Func<Control, string> _whyOff;
        private Control _over;

        /// <param name="next">What to say while the mouse isn't over anything.</param>
        /// <param name="whyOff">Why a control is greyed out, or null if there's nothing to say about it.</param>
        public HelpLine(Control page, Label line, ToolTip tips, Func<string> next, Func<Control, string> whyOff = null)
        {
            _line = line;
            _tips = tips;
            _next = next;
            _whyOff = whyOff;
            _tips.AutoPopDelay = 20000; // The usual five seconds is too short to read some of them.
            Watch(page);
        }

        private void Watch(Control parent)
        {
            // Windows doesn't tell a greyed out button about the mouse, only what is behind it.
            parent.MouseMove += (sender, e) => Point(FindOff(parent, e.Location));
            parent.MouseLeave += (sender, e) => Point(null);
            foreach (Control control in parent.Controls)
            {
                string tip = _tips.GetToolTip(control);
                if (!string.IsNullOrEmpty(tip))
                {
                    control.AccessibleDescription = tip; // For screen readers.
                    control.MouseEnter += (sender, e) => Point(control);
                    control.MouseLeave += (sender, e) => Point(null);
                }
                else if (control.HasChildren)
                    Watch(control);
            }
        }

        private Control FindOff(Control parent, Point place)
        {
            Control control = parent.GetChildAtPoint(place, GetChildAtPointSkip.Invisible);
            return control != null && !control.Enabled && !string.IsNullOrEmpty(_tips.GetToolTip(control)) ? control : null;
        }

        private void Point(Control control)
        {
            if (_over == control)
                return;
            _over = control;
            Show();
        }

        /// <summary>Call this when something on the page changed.</summary>
        public void Show()
        {
            string text = _over == null ? _next() : _tips.GetToolTip(_over);
            string why = _over == null || _over.Enabled ? null : _whyOff?.Invoke(_over);
            text += why == null ? "" : " It's greyed out because " + why;
            if (_line.Text != text)
                _line.Text = text;
        }

        public void UseTheme(Theme theme)
        {
            _line.BackColor = theme.Surface;
            _line.ForeColor = theme.Text;
        }
    }
}
