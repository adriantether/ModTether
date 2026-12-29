using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// The line at the bottom of each modding page. It says what the user can do next. While the mouse is over a button or box it says what
    /// that is for. The words come from the page's own tooltips. A second line above it says which buttons are greyed out and why, all the time,
    /// as they look broken to somebody who doesn't know.
    /// </summary>
    internal class HelpLine
    {
        private const int MostNames = 3; // With more of them, it says how many others there are.

        private readonly Label _line, _off;
        private readonly List<Control> _controls = new List<Control>(); // All that have a tip.
        private readonly Control _page;
        private Theme _theme;
        private readonly ToolTip _tips;
        private readonly Func<string> _next;
        private readonly Func<Control, string> _whyOff;
        private Control _over;

        /// <param name="next">What to say while the mouse isn't over anything.</param>
        /// <param name="whyOff">Why a control is greyed out, or null if there's nothing to say about it.</param>
        /// <param name="off">Where to say what is greyed out, or null for a page where nothing ever is.</param>
        public HelpLine(Control page, Label line, ToolTip tips, Func<string> next, Func<Control, string> whyOff = null, Label off = null)
        {
            _page = page;
            _line = line;
            _off = off;
            _tips = tips;
            _next = next;
            _whyOff = whyOff;
            _tips.AutoPopDelay = 20000; // The usual five seconds is too short to read some of them.
            Watch(page);
            page.VisibleChanged += (sender, e) => ShowOff(); // Before that, nothing on it counts as visible.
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
                    _controls.Add(control);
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
            ShowOff();
        }

        private void ShowOff()
        {
            if (_off == null || _whyOff == null || _theme == null || !_page.Visible)
                return;
            string text = string.Join(Environment.NewLine, _controls.Where(c => !c.Enabled && c.Visible && c is ButtonBase && c.Text != "").GroupBy(c => _whyOff(c)).Where(g => g.Key != null).Select(g => Describe(g.ToList(), g.Key)));
            _off.BackColor = text == "" ? _page.BackColor : _theme.NoticeBack; // It keeps its room, or the page would jump up and down.
            _off.ForeColor = _theme.NoticeText;
            if (_off.Text != text)
                _off.Text = text;
        }

        private static string Describe(List<Control> controls, string why)
        {
            List<string> names = controls.Select(c => c.Text.TrimEnd('.', ':')).ToList();
            if (names.Count > MostNames)
                names = names.Take(MostNames - 1).Concat(new[] { "and " + (names.Count - MostNames + 1) + " more" }).ToList();
            return "Greyed out: " + string.Join(", ", names) + ". Why: " + why;
        }

        public void UseTheme(Theme theme)
        {
            _theme = theme;
            _line.BackColor = theme.Surface;
            _line.ForeColor = theme.Text;
            ShowOff();
        }
    }
}
