using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    public class CategoryEventArgs : EventArgs
    {
        public CategoryEventArgs(string name)
        {
            Name = name;
        }

        public string Name { get; private set; }
    }

    public class CategoryDropEventArgs : CategoryEventArgs
    {
        public CategoryDropEventArgs(string name, string target, DropPlace place) : base(name)
        {
            Target = target;
            Place = place;
        }

        public string Target { get; private set; }
        public DropPlace Place { get; private set; }
    }

    /// <summary>
    /// The list in the categories window. Each category is a card with a handle to drag it by, its name and number of
    /// mods, and three buttons: rename, add a sub-category and delete.
    /// </summary>
    public class CategoryCards : Panel
    {
        private enum CardButton { None, Rename, Add, Delete }

        private sealed class Card
        {
            public string Name;
            public int Depth;
            public int Mods;
        }

        private readonly List<Card> _cards = new List<Card>();
        private readonly ToolTip _toolTip = new ToolTip();
        private readonly Timer _scrollTimer = new Timer { Interval = 40 };
        private Theme _theme = Theme.Light;
        private int _hoverCard = -1;
        private CardButton _hoverButton;
        private int _pressedCard = -1;
        private Point _pressedAt;
        private bool _dragging;
        private int _dropCard = -1;
        private DropPlace _dropPlace;

        public event EventHandler<CategoryEventArgs> RenameClicked;
        public event EventHandler<CategoryEventArgs> AddClicked;
        public event EventHandler<CategoryEventArgs> DeleteClicked;
        public event EventHandler<CategoryDropEventArgs> Dropped;

        public CategoryCards()
        {
            AutoScroll = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            _scrollTimer.Tick += ScrollTimer_Tick;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _scrollTimer.Dispose();
                _toolTip.Dispose();
            }
            base.Dispose(disposing);
        }

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(_toolTip);
            Invalidate();
        }

        internal void Fill(CategoryList categories, IEnumerable<ModEntry> mods)
        {
            Dictionary<string, int> counts = mods.GroupBy(m => m.Category ?? "", StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            _cards.Clear();
            foreach (KeyValuePair<CategoryInfo, int> category in categories.Flatten())
            {
                int count;
                counts.TryGetValue(category.Key.Name, out count);
                _cards.Add(new Card { Name = category.Key.Name, Depth = category.Value, Mods = count });
            }
            AutoScrollMinSize = new Size(0, _cards.Count * RowHeight() + Unit(8));
            _hoverCard = -1;
            Invalidate();
        }

        internal void ScrollToEnd()
        {
            AutoScrollPosition = new Point(0, AutoScrollMinSize.Height);
        }

        // ---------------------------------------------------------------- where things are

        /// <summary>Sizes are given for a 15-pixel font and grow with it, so the cards suit any screen scaling.</summary>
        private int Unit(int size)
        {
            return size * Math.Max(15, Font.Height) / 15;
        }

        private int RowHeight()
        {
            return Unit(58);
        }

        private Rectangle CardBounds(int index)
        {
            int indent = Unit(24) * _cards[index].Depth;
            return new Rectangle(Unit(8) + indent, Unit(8) + index * RowHeight() + AutoScrollPosition.Y,
                Math.Max(Unit(200), ClientSize.Width - Unit(16) - indent), RowHeight() - Unit(6));
        }

        private Rectangle ButtonBounds(int index, CardButton button)
        {
            Rectangle card = CardBounds(index);
            int size = Unit(28);
            int fromRight = button == CardButton.Rename ? 3 : button == CardButton.Add ? 2 : 1;
            return new Rectangle(card.Right - Unit(6) - fromRight * Unit(34), card.Y + (card.Height - size) / 2, size, size);
        }

        private int CardAt(Point point)
        {
            int index = (point.Y - AutoScrollPosition.Y - Unit(8)) / RowHeight();
            return point.Y - AutoScrollPosition.Y >= Unit(8) && index < _cards.Count ? index : -1;
        }

        private CardButton ButtonAt(int card, Point point)
        {
            if (card < 0)
                return CardButton.None;
            return new[] { CardButton.Rename, CardButton.Add, CardButton.Delete }.FirstOrDefault(b => ButtonBounds(card, b).Contains(point));
        }

        // ---------------------------------------------------------------- mouse

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus(); // So that the mouse wheel scrolls the list.
            if (e.Button != MouseButtons.Left)
                return;
            _pressedCard = CardAt(e.Location);
            _pressedAt = e.Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_pressedCard >= 0 && !_dragging && ButtonAt(_pressedCard, _pressedAt) == CardButton.None
                && Math.Abs(e.Y - _pressedAt.Y) > SystemInformation.DragSize.Height)
            {
                _dragging = true;
                Cursor = Cursors.SizeAll;
                _toolTip.SetToolTip(this, "");
                _scrollTimer.Start();
            }
            if (_dragging)
            {
                FindDropPlace(e.Location);
                return;
            }

            int card = CardAt(e.Location);
            CardButton button = ButtonAt(card, e.Location);
            if (card == _hoverCard && button == _hoverButton)
                return;
            _hoverCard = card;
            _hoverButton = button;
            Cursor = button != CardButton.None ? Cursors.Hand : Cursors.Default;
            _toolTip.SetToolTip(this, button == CardButton.Rename ? "Rename"
                : button == CardButton.Add ? "Add a sub-category"
                : button == CardButton.Delete ? "Delete" : "");
            Invalidate();
        }

        private void FindDropPlace(Point point)
        {
            _dropCard = _cards.Count == 0 ? -1 : Math.Max(0, Math.Min(_cards.Count - 1, (point.Y - AutoScrollPosition.Y - Unit(8)) / RowHeight()));
            if (_dropCard >= 0)
            {
                // The edges of a card mean above or below it; the middle means inside it.
                double part = (point.Y - CardBounds(_dropCard).Y) / (double)RowHeight();
                _dropPlace = part < 0.3 ? DropPlace.Before : part > 0.7 ? DropPlace.After : DropPlace.Inside;
                if (IsWithinPressed(_dropCard))
                    _dropCard = -1;
            }
            Invalidate();
        }

        /// <summary>A category can't be dropped on itself or anything inside it.</summary>
        private bool IsWithinPressed(int card)
        {
            if (card < _pressedCard)
                return false;
            for (int i = _pressedCard + 1; i <= card; i++)
            {
                if (_cards[i].Depth <= _cards[_pressedCard].Depth)
                    return false;
            }
            return true;
        }

        private void ScrollTimer_Tick(object sender, EventArgs e)
        {
            Point point = PointToClient(MousePosition);
            int step = point.Y < Unit(30) ? -Unit(14) : point.Y > ClientSize.Height - Unit(30) ? Unit(14) : 0;
            if (step == 0)
                return;
            AutoScrollPosition = new Point(0, -AutoScrollPosition.Y + step);
            FindDropPlace(point);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left)
                return;
            int pressed = _pressedCard;
            int target = _dropCard;
            bool dragged = _dragging;
            StopDragging();
            if (pressed < 0 || pressed >= _cards.Count)
                return;

            string name = _cards[pressed].Name;
            if (dragged)
            {
                if (target >= 0 && Dropped != null)
                    Dropped(this, new CategoryDropEventArgs(name, _cards[target].Name, _dropPlace));
                return;
            }

            CardButton button = ButtonAt(pressed, _pressedAt);
            if (button == CardButton.None || CardAt(e.Location) != pressed || ButtonAt(pressed, e.Location) != button)
                return;
            EventHandler<CategoryEventArgs> clicked = button == CardButton.Rename ? RenameClicked
                : button == CardButton.Add ? AddClicked : DeleteClicked;
            if (clicked != null)
                clicked(this, new CategoryEventArgs(name));
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture && MouseButtons == MouseButtons.None && _dragging)
                StopDragging();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverCard = -1;
            _hoverButton = CardButton.None;
            Invalidate();
        }

        private void StopDragging()
        {
            _scrollTimer.Stop();
            _dragging = false;
            _pressedCard = -1;
            _dropCard = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            Invalidate();
        }

        // ---------------------------------------------------------------- drawing

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(_theme.Window);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < _cards.Count; i++)
            {
                Rectangle bounds = CardBounds(i);
                if (bounds.Bottom >= 0 && bounds.Top <= ClientSize.Height)
                    DrawCard(g, i, bounds);
            }
            if (_dragging && _dropCard >= 0 && _dropPlace != DropPlace.Inside)
            {
                Rectangle card = CardBounds(_dropCard);
                int y = _dropPlace == DropPlace.Before ? card.Top - Unit(3) : card.Bottom + Unit(3);
                using (var pen = new Pen(_theme.Selection, Unit(3)))
                    g.DrawLine(pen, card.Left, y, card.Right, y);
            }
        }

        private void DrawCard(Graphics g, int index, Rectangle bounds)
        {
            Card card = _cards[index];
            bool target = _dragging && index == _dropCard && _dropPlace == DropPlace.Inside;
            bool moving = _dragging && index == _pressedCard;
            using (GraphicsPath shape = RoundedShape(bounds, Unit(5)))
            using (var back = new SolidBrush(target || moving ? _theme.Hover : _theme.Surface))
            using (var border = new Pen(target ? _theme.Selection : _theme.Border, target ? 2 : 1))
            {
                g.FillPath(back, shape);
                g.DrawPath(border, shape);
            }

            int middle = bounds.Y + bounds.Height / 2;
            using (var dots = new SolidBrush(_theme.Muted))
            {
                for (int row = -1; row <= 1; row++)
                {
                    g.FillEllipse(dots, bounds.X + Unit(14), middle + row * Unit(5) - Unit(2), Unit(3), Unit(3));
                    g.FillEllipse(dots, bounds.X + Unit(20), middle + row * Unit(5) - Unit(2), Unit(3), Unit(3));
                }
            }
            DrawIcon(g, new Rectangle(bounds.X + Unit(36), middle - Unit(9), Unit(18), Unit(18)), _theme.Text, DrawArrow);

            int left = bounds.X + Unit(64);
            int right = ButtonBounds(index, CardButton.Rename).Left - Unit(6);
            const TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            using (var bold = new Font(Font, FontStyle.Bold))
                TextRenderer.DrawText(g, card.Name, bold, Rectangle.FromLTRB(left, bounds.Y + Unit(6), right, middle), _theme.Text, flags);
            TextRenderer.DrawText(g, card.Mods == 0 ? "Empty" : card.Mods == 1 ? "1 mod" : card.Mods + " mods", Font,
                Rectangle.FromLTRB(left, middle, right, bounds.Bottom - Unit(6)), _theme.Muted, flags);

            DrawButton(g, index, CardButton.Rename, DrawPencil);
            DrawButton(g, index, CardButton.Add, DrawFolderPlus);
            DrawButton(g, index, CardButton.Delete, DrawBin);
        }

        private void DrawButton(Graphics g, int index, CardButton button, Action<Graphics, Pen> draw)
        {
            Rectangle bounds = ButtonBounds(index, button);
            bool hot = !_dragging && index == _hoverCard && button == _hoverButton;
            if (hot)
            {
                using (GraphicsPath shape = RoundedShape(bounds, Unit(4)))
                using (var back = new SolidBrush(_theme.Hover))
                    g.FillPath(back, shape);
            }
            Color color = hot && button == CardButton.Delete ? _theme.Missing : _theme.Text;
            DrawIcon(g, Rectangle.Inflate(bounds, -Unit(6), -Unit(6)), color, draw);
        }

        /// <summary>Icons are drawn on a 16 x 16 grid and scaled to fit.</summary>
        private static void DrawIcon(Graphics g, Rectangle bounds, Color color, Action<Graphics, Pen> draw)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(bounds.X, bounds.Y);
            g.ScaleTransform(bounds.Width / 16f, bounds.Height / 16f);
            using (var pen = new Pen(color, 1.6f) { LineJoin = LineJoin.Round })
                draw(g, pen);
            g.Restore(state);
        }

        private static void DrawArrow(Graphics g, Pen pen)
        {
            g.DrawLines(pen, new[] { new PointF(3, 2), new PointF(3, 10.5f), new PointF(13, 10.5f) });
            g.DrawLines(pen, new[] { new PointF(9.5f, 7), new PointF(13, 10.5f), new PointF(9.5f, 14) });
        }

        private static void DrawPencil(Graphics g, Pen pen)
        {
            g.DrawPolygon(pen, new[] { new PointF(2, 14), new PointF(2.8f, 10.2f), new PointF(11, 2), new PointF(14, 5), new PointF(5.8f, 13.2f) });
            g.DrawLine(pen, 9, 4, 12, 7);
        }

        private static void DrawFolderPlus(Graphics g, Pen pen)
        {
            g.DrawPolygon(pen, new[] { new PointF(1, 3), new PointF(6, 3), new PointF(7.5f, 5), new PointF(15, 5), new PointF(15, 14), new PointF(1, 14) });
            g.DrawLine(pen, 8, 7, 8, 12);
            g.DrawLine(pen, 5.5f, 9.5f, 10.5f, 9.5f);
        }

        private static void DrawBin(Graphics g, Pen pen)
        {
            g.DrawLine(pen, 2, 3.5f, 14, 3.5f);
            g.DrawLine(pen, 6, 1.5f, 10, 1.5f);
            g.DrawPolygon(pen, new[] { new PointF(3.5f, 3.5f), new PointF(12.5f, 3.5f), new PointF(11.8f, 15), new PointF(4.2f, 15) });
            g.DrawLine(pen, 6.7f, 6.5f, 6.7f, 12);
            g.DrawLine(pen, 9.3f, 6.5f, 9.3f, 12);
        }

        private static GraphicsPath RoundedShape(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d - 1, r.Bottom - d - 1, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d - 1, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
