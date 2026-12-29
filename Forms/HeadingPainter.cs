using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// Draws the column headings of a list in the theme's colours. A list has an event for that, but Windows Forms looks up the headings' font
    /// first, and that fails for the app's own fonts, as they aren't installed in Windows. It then gives up and leaves plain white headings.
    /// This sits in front of the list and answers before it gets that far.
    /// </summary>
    internal class HeadingPainter : NativeWindow
    {
        private const int Notify = 0x4E, CustomDraw = -12, GetHeader = 0x101F;
        private const int BeforePaint = 1, AfterPaint = 2, BeforeItem = 0x10001;
        private const int SkipDefault = 4, TellAfterPaint = 0x10, TellEachItem = 0x20;

        private static readonly ConditionalWeakTable<ListView, HeadingPainter> Painters = new ConditionalWeakTable<ListView, HeadingPainter>();

        private readonly ListView _list;
        private Theme _theme;

        private HeadingPainter(ListView list)
        {
            _list = list;
        }

        /// <summary>For a list that has its window already. Call it again when the theme changes, or when the list gets a new window.</summary>
        public static void Attach(ListView list, Theme theme)
        {
            HeadingPainter painter = Painters.GetValue(list, l => new HeadingPainter(l));
            painter._theme = theme;
            if (painter.Handle != list.Handle)
            {
                painter.ReleaseHandle();
                painter.AssignHandle(list.Handle);
            }
            InvalidateRect(SendMessage(list.Handle, GetHeader, IntPtr.Zero, IntPtr.Zero), IntPtr.Zero, true);
        }

        /// <summary>Draws the headings again, after something about them changed that Windows doesn't know of.</summary>
        public static void Refresh(ListView list)
        {
            if (list.IsHandleCreated && Painters.TryGetValue(list, out _))
                InvalidateRect(SendMessage(list.Handle, GetHeader, IntPtr.Zero, IntPtr.Zero), IntPtr.Zero, true);
        }

        protected override void WndProc(ref Message m)
        {
            // The rows are drawn through another message, so this one is always about the headings.
            if (m.Msg == Notify && _list.OwnerDraw && Marshal.PtrToStructure<NotifyHeader>(m.LParam).Code == CustomDraw)
            {
                int answer = TryDraw(Marshal.PtrToStructure<DrawNotice>(m.LParam));
                if (answer != 0)
                {
                    m.Result = (IntPtr)answer;
                    return;
                }
            }
            base.WndProc(ref m);
        }

        private int TryDraw(DrawNotice notice)
        {
            try
            {
                return Draw(notice);
            }
            catch (Exception ex) when (ex is ExternalException || ex is ArgumentException)
            {
                return 0; // A plain heading is better than an error each time it's drawn.
            }
        }

        /// <summary>What to tell Windows, or 0 to leave it to the list.</summary>
        private int Draw(DrawNotice notice)
        {
            switch (notice.Stage)
            {
                case BeforePaint:
                    return TellEachItem | TellAfterPaint;

                case BeforeItem:
                    int index = (int)notice.Item;
                    if (index < 0 || index >= _list.Columns.Count)
                        return 0;
                    using (Graphics g = Graphics.FromHdc(notice.Canvas))
                        _theme.DrawHeading(g, Rectangle.FromLTRB(notice.Box.Left, notice.Box.Top, notice.Box.Right, notice.Box.Bottom), _list.Columns[index], _list.Font);
                    return SkipDefault;

                case AfterPaint:
                    // The part to the right of the last column.
                    int used = _list.Columns.Cast<ColumnHeader>().Sum(c => c.Width);
                    if (GetClientRect(notice.Header.From, out Box all) && all.Right > used)
                    {
                        using (Graphics g = Graphics.FromHdc(notice.Canvas))
                            _theme.DrawHeading(g, Rectangle.FromLTRB(used, 0, all.Right, all.Bottom), null, null);
                    }
                    return SkipDefault;

                default:
                    return 0;
            }
        }

        // ---------------------------------------------------------------- Windows

        [StructLayout(LayoutKind.Sequential)]
        private struct NotifyHeader
        {
            public IntPtr From;
            public IntPtr Id;
            public int Code;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Box
        {
            public int Left, Top, Right, Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DrawNotice
        {
            public NotifyHeader Header;
            public int Stage;
            public IntPtr Canvas;
            public Box Box;
            public IntPtr Item;
            public int State;
            public IntPtr Extra;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr first, IntPtr second);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool InvalidateRect(IntPtr window, IntPtr box, [MarshalAs(UnmanagedType.Bool)] bool erase);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetClientRect(IntPtr window, out Box box);
    }
}
