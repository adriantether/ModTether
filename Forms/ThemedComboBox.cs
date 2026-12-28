using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// A drop-down list in the theme's colours, both closed and open. Windows draws its own with a pale button and blue
    /// highlight. Only for picking from a list, not for typing in.
    /// </summary>
    public class ThemedComboBox : ComboBox
    {
        private readonly ListFrame _frame = new ListFrame();
        private bool _mouseOver;

        public ThemedComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            FlatStyle = FlatStyle.Flat;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            ItemHeight = Math.Max(17, Font.Height + 2);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                // Without its own style, Windows has no blue outline to draw over ours when the mouse or focus arrives.
                SetWindowTheme(Handle, "", "");
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            ItemHeight = Math.Max(17, Font.Height + 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Theme theme = Theme.Current;
            Graphics g = e.Graphics;
            var area = new Rectangle(0, 0, Width - 1, Height - 1);
            var button = new Rectangle(Width - Height + 2, 1, Height - 3, Height - 2);
            bool lit = Enabled && (_mouseOver || DroppedDown);

            using (var back = new SolidBrush(theme.Surface))
                g.FillRectangle(back, ClientRectangle);
            using (var plate = new SolidBrush(lit ? theme.ButtonHoverColor : theme.ButtonBack))
                g.FillRectangle(plate, button);
            using (var edge = new Pen(Enabled && (Focused || DroppedDown) ? theme.Link : theme.Border))
            {
                g.DrawRectangle(edge, area);
                g.DrawLine(edge, button.Left - 1, 1, button.Left - 1, Height - 2);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            float size = Height / 7f;
            float x = button.Left + button.Width / 2f, y = Height / 2f;
            Color arrowColour = !Enabled ? theme.Muted : theme.HasRivets ? theme.HeaderTitle : theme.ButtonTextColor;
            using (var arrow = new SolidBrush(arrowColour))
                g.FillPolygon(arrow, new[] { new PointF(x - size, y - size * 0.5f), new PointF(x + size, y - size * 0.5f), new PointF(x, y + size * 0.7f) });

            if (SelectedIndex >= 0)
            {
                TextRenderer.DrawText(g, GetItemText(SelectedItem), Font, new Rectangle(3, 0, button.Left - 6, Height),
                    Enabled ? theme.Text : theme.Muted, TextFlags);
            }
        }

        /// <summary>One line of the open list.</summary>
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
                return;
            Theme theme = Theme.Current;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var back = new SolidBrush(selected ? theme.Selection : theme.Surface))
                e.Graphics.FillRectangle(back, e.Bounds);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, new Rectangle(e.Bounds.X + 2, e.Bounds.Y, e.Bounds.Width - 4, e.Bounds.Height),
                selected ? theme.SelectionText : theme.Text, TextFlags);
        }

        private const TextFormatFlags TextFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

        protected override void OnDropDown(EventArgs e)
        {
            base.OnDropDown(e);
            Invalidate();
            try
            {
                // The open list is a window of its own, and its scroll bar belongs to Windows.
                var info = new ComboBoxInfo { Size = Marshal.SizeOf(typeof(ComboBoxInfo)) };
                if (GetComboBoxInfo(Handle, ref info) && info.List != IntPtr.Zero)
                {
                    SetWindowTheme(info.List, Theme.Current.IsDark ? "DarkMode_Explorer" : "Explorer", null);
                    _frame.Watch(info.List);
                }
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _mouseOver = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _mouseOver = false;
            Invalidate();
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

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        /// <summary>Paints the edge of the open list, which Windows otherwise makes blue.</summary>
        private sealed class ListFrame : NativeWindow
        {
            private const int WmPaint = 0x000F, WmNcPaint = 0x0085, WmPrint = 0x0317;

            public void Watch(IntPtr list)
            {
                if (Handle == list)
                    return;
                if (Handle != IntPtr.Zero)
                    ReleaseHandle();
                AssignHandle(list);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WmPrint && m.WParam != IntPtr.Zero)
                    DrawEdge(m.WParam); // While the list slides open, Windows asks for a picture of it.
                else if (m.Msg == WmNcPaint || m.Msg == WmPaint)
                {
                    IntPtr surface = GetWindowDC(Handle);
                    if (surface == IntPtr.Zero)
                        return;
                    DrawEdge(surface);
                    ReleaseDC(Handle, surface);
                }
            }

            private void DrawEdge(IntPtr surface)
            {
                if (!GetWindowRect(Handle, out ListArea area))
                    return;
                using (Graphics g = Graphics.FromHdc(surface))
                using (var edge = new Pen(Theme.Current.Border))
                    g.DrawRectangle(edge, 0, 0, area.Right - area.Left - 1, area.Bottom - area.Top - 1);
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct ListArea
            {
                public int Left, Top, Right, Bottom;
            }

            [DllImport("user32.dll")]
            private static extern IntPtr GetWindowDC(IntPtr window);

            [DllImport("user32.dll")]
            private static extern int ReleaseDC(IntPtr window, IntPtr surface);

            [DllImport("user32.dll")]
            private static extern bool GetWindowRect(IntPtr window, out ListArea area);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ComboBoxInfo
        {
            public int Size;
            public int ItemLeft, ItemTop, ItemRight, ItemBottom;
            public int ButtonLeft, ButtonTop, ButtonRight, ButtonBottom;
            public int ButtonState;
            public IntPtr Combo, Item, List;
        }

        [DllImport("user32.dll")]
        private static extern bool GetComboBoxInfo(IntPtr combo, ref ComboBoxInfo info);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string application, string idList);
    }
}
