using System.Drawing;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>A tab control that draws itself, because the standard one ignores colours.</summary>
    public class ThemedTabControl : TabControl
    {
        private Theme _theme = Theme.Light;

        public ThemedTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            foreach (TabPage page in TabPages)
                page.UseVisualStyleBackColor = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(_theme.Window);
            using (var border = new Pen(_theme.Border))
            {
                Rectangle page = Rectangle.Inflate(DisplayRectangle, 1, 1);
                e.Graphics.DrawRectangle(border, page.X, page.Y, page.Width - 1, page.Height - 1);
                for (int i = 0; i < TabCount; i++)
                    DrawTab(e.Graphics, i);
            }
        }

        private void DrawTab(Graphics graphics, int index)
        {
            Rectangle tab = GetTabRect(index);
            bool selected = index == SelectedIndex;
            if (selected)
            {
                using (var accent = new SolidBrush(_theme.Selection))
                    graphics.FillRectangle(accent, tab.X + 3, tab.Bottom - 4, tab.Width - 6, 3);
            }
            TextRenderer.DrawText(graphics, TabPages[index].Text, Font, tab, selected ? _theme.Text : _theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }
    }
}
