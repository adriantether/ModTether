using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModTether.Forms
{
    /// <summary>
    /// A page of an album: photos stuck on with tape, a little crooked, under a heading for each day. The one under the mouse, or chosen with the
    /// arrow keys, hangs straight. Pictures are only read for photos that are in view.
    /// </summary>
    public class PhotoAlbum : ScrollableControl
    {
        private const int MostKept = 160;

        private static readonly Color Paper = Color.FromArgb(0xF4, 0xEE, 0xE1);
        private static readonly Color Ink = Color.FromArgb(0x2B, 0x26, 0x20);
        private static readonly Color PaleInk = Color.FromArgb(0x6A, 0x60, 0x53);
        private static readonly Color RedInk = Color.FromArgb(0xA8, 0x2A, 0x1C);
        private static readonly Color Tape = Color.FromArgb(165, 0xE6, 0xD3, 0x9A);
        private static readonly Color NoPicture = Color.FromArgb(0x55, 0x4C, 0x42);

        private class Spot
        {
            public Rectangle Box;
            public float Tilt;
        }

        private readonly Dictionary<string, Bitmap> _pictures = new Dictionary<string, Bitmap>(); // Null for one that couldn't be read.
        private readonly List<int> _wanted = new List<int>();
        private readonly List<KeyValuePair<Rectangle, string>> _days = new List<KeyValuePair<Rectangle, string>>();
        private readonly List<Spot> _spots = new List<Spot>();
        private readonly float _scale;
        private readonly Font _heading;
        private List<Photo> _photos = new List<Photo>();
        private Theme _theme = Theme.Current;
        private Font _bold;
        private int _chosen = -1;
        private bool _reading;

        public PhotoAlbum()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            AutoScroll = true;
            TabStop = true;
            _heading = AppFonts.CreateHeading(13);
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                _scale = g.DpiX / 96f;
        }

        /// <summary>The user wants a closer look at a photo. It gives the number of the photo.</summary>
        internal event Action<int> PhotoOpened;

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            BackColor = theme.Surface;
            Invalidate();
        }

        internal void ShowPhotos(List<Photo> photos)
        {
            string chosen = _chosen >= 0 && _chosen < _photos.Count ? KeyOf(_photos[_chosen]) : null;
            _photos = photos;
            _wanted.Clear();
            _chosen = photos.FindIndex(p => KeyOf(p) == chosen);
            Arrange();
        }

        private static string KeyOf(Photo photo)
        {
            return photo.Path + "|" + photo.Taken.Ticks; // The game writes over quicksaves, so the name isn't enough.
        }

        private int Px(float size)
        {
            return (int)Math.Round(size * _scale);
        }

        private Size PictureSize
        {
            get { return new Size(Px(220), Px(132)); }
        }

        // ---------------------------------------------------------------- where everything goes

        private void Arrange()
        {
            _days.Clear();
            _spots.Clear();
            int border = Px(9);
            var card = new Size(PictureSize.Width + border * 2, PictureSize.Height + border + Px(64));
            int room = Math.Max(card.Width + Px(24), ClientSize.Width - Px(16));
            int across = Math.Max(1, room / (card.Width + Px(24)));
            int column = room / across;
            int y = Px(8);
            int inRow = 0;
            string day = null;
            for (int i = 0; i < _photos.Count; i++)
            {
                string today = Photo.DayOf(_photos[i].Taken);
                if (today != day)
                {
                    if (day != null)
                        y += card.Height + Px(26);
                    _days.Add(new KeyValuePair<Rectangle, string>(new Rectangle(Px(14), y, room - Px(20), Px(28)), today));
                    y += Px(46);
                    inRow = 0;
                    day = today;
                }
                else if (inRow == across)
                {
                    y += card.Height + Px(26);
                    inRow = 0;
                }
                _spots.Add(new Spot
                {
                    Box = new Rectangle(Px(8) + inRow * column + (column - card.Width) / 2, y, card.Width, card.Height),
                    Tilt = TiltOf(_photos[i].Path)
                });
                inRow++;
            }
            AutoScrollMinSize = new Size(0, _photos.Count == 0 ? 0 : y + card.Height + Px(24));
            Invalidate();
        }

        /// <summary>Between 2 degrees to the left and 2 to the right. A photo always hangs the same way.</summary>
        private static float TiltOf(string name)
        {
            int sum = name.Aggregate(17, (total, letter) => unchecked(total * 31 + letter));
            return ((sum & 0x7FFFFFFF) % 41 - 20) / 10f;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Arrange();
        }

        private int PhotoAt(Point point)
        {
            point.Offset(-AutoScrollPosition.X, -AutoScrollPosition.Y);
            return _spots.FindIndex(s => s.Box.Contains(point));
        }

        private Rectangle OnScreen(Rectangle box)
        {
            box.Offset(AutoScrollPosition);
            return box;
        }

        private void Redraw(int photo)
        {
            if (photo >= 0 && photo < _spots.Count)
                Invalidate(Rectangle.Inflate(OnScreen(_spots[photo].Box), Px(18), Px(18)));
        }

        // ---------------------------------------------------------------- mouse and keys

        private void Choose(int photo)
        {
            if (photo == _chosen)
                return;
            Redraw(_chosen);
            _chosen = photo;
            Redraw(_chosen);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int photo = PhotoAt(e.Location);
            Cursor = photo < 0 ? Cursors.Default : Cursors.Hand;
            if (photo >= 0)
                Choose(photo);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus(); // For the wheel and the arrow keys.
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int photo = PhotoAt(e.Location);
            if (e.Button == MouseButtons.Left && photo >= 0)
                PhotoOpened?.Invoke(photo);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Enter || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (_photos.Count == 0)
                return;
            if (e.KeyCode == Keys.Enter && _chosen >= 0)
                PhotoOpened?.Invoke(_chosen);
            else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                GoTo(_chosen + (e.KeyCode == Keys.Left ? -1 : 1));
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
                GoTo(FindRow(e.KeyCode == Keys.Down));
            else
                return;
            e.Handled = true;
        }

        /// <summary>The nearest photo in the row above or below.</summary>
        private int FindRow(bool below)
        {
            if (_chosen < 0)
                return 0;
            Rectangle from = _spots[_chosen].Box;
            List<int> others = Enumerable.Range(0, _spots.Count).Where(i => below ? _spots[i].Box.Y > from.Y : _spots[i].Box.Y < from.Y).ToList();
            return others.Count == 0 ? _chosen : others.OrderBy(i => Math.Abs(_spots[i].Box.Y - from.Y)).ThenBy(i => Math.Abs(_spots[i].Box.X - from.X)).First();
        }

        internal void GoToTop()
        {
            AutoScrollPosition = Point.Empty;
        }

        /// <summary>Chooses a photo, and scrolls to it.</summary>
        internal void GoTo(int photo)
        {
            if (_photos.Count == 0)
                return;
            photo = Math.Max(0, Math.Min(_photos.Count - 1, photo));
            Choose(photo);
            Rectangle box = Rectangle.Inflate(_spots[photo].Box, 0, Px(50));
            int top = -AutoScrollPosition.Y;
            if (box.Top < top)
                AutoScrollPosition = new Point(0, Math.Max(0, box.Top));
            else if (box.Bottom > top + ClientSize.Height)
                AutoScrollPosition = new Point(0, box.Bottom - ClientSize.Height);
        }

        // ---------------------------------------------------------------- drawing

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            _bold?.Dispose();
            _bold = null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            _bold = _bold ?? new Font(Font, FontStyle.Bold);
            using (var line = new Pen(_theme.Border))
            {
                foreach (KeyValuePair<Rectangle, string> day in _days)
                {
                    Rectangle box = OnScreen(day.Key);
                    if (!Rectangle.Inflate(box, Px(4), Px(4)).IntersectsWith(e.ClipRectangle)) // With the line below it.
                        continue;
                    TextRenderer.DrawText(g, day.Value, _heading, box, _theme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    g.DrawLine(line, box.Left, box.Bottom + Px(2), box.Right, box.Bottom + Px(2));
                }
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            for (int i = 0; i < _spots.Count; i++)
            {
                if (i != _chosen)
                    DrawPhoto(g, i, e.ClipRectangle);
            }
            if (_chosen >= 0 && _chosen < _spots.Count)
                DrawPhoto(g, _chosen, e.ClipRectangle); // On top of its neighbours.
            if (_wanted.Count > 0 && !_reading)
                ReadPictures();
        }

        private void DrawPhoto(Graphics g, int index, Rectangle clip)
        {
            Rectangle place = OnScreen(_spots[index].Box);
            if (!Rectangle.Inflate(place, Px(18), Px(18)).IntersectsWith(clip))
                return;
            Photo photo = _photos[index];
            bool isChosen = index == _chosen;
            GraphicsState before = g.Save();
            g.TranslateTransform(place.X + place.Width / 2f, place.Y + place.Height / 2f);
            if (!isChosen)
                g.RotateTransform(_spots[index].Tilt);
            var card = new Rectangle(-place.Width / 2, -place.Height / 2, place.Width, place.Height);

            using (var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
            using (var paper = new SolidBrush(Paper))
            {
                Rectangle under = card;
                under.Offset(Px(isChosen ? 5 : 3), Px(isChosen ? 6 : 4));
                g.FillRectangle(shadow, under);
                g.FillRectangle(paper, card);
            }
            if (isChosen)
            {
                using (var ring = new Pen(_theme.Selection, Px(3)))
                    g.DrawRectangle(ring, card);
            }

            int border = Px(9);
            var picture = new Rectangle(new Point(card.Left + border, card.Top + border), PictureSize);
            if (_pictures.TryGetValue(KeyOf(photo), out Bitmap image) && image != null)
                g.DrawImage(image, picture);
            else
            {
                using (var blank = new SolidBrush(NoPicture))
                    g.FillRectangle(blank, picture);
                if (!_pictures.ContainsKey(KeyOf(photo)) && !_wanted.Contains(index))
                    _wanted.Add(index);
            }
            DrawKind(g, photo.Label, picture);
            DrawWords(g, photo, new Rectangle(picture.Left, picture.Bottom + Px(6), picture.Width, card.Bottom - picture.Bottom - Px(8)));

            g.TranslateTransform(0, card.Top);
            g.RotateTransform(-_spots[index].Tilt * 1.5f);
            using (var tape = new SolidBrush(Tape))
                g.FillRectangle(tape, -Px(32), -Px(8), Px(64), Px(17));
            g.Restore(before);
        }

        /// <summary>A label on the picture for a save that the player didn't make from the menu.</summary>
        private void DrawKind(Graphics g, string kind, Rectangle picture)
        {
            if (kind == "")
                return;
            SizeF size = g.MeasureString(kind, Font);
            var box = new RectangleF(picture.Right - size.Width - Px(10), picture.Bottom - size.Height - Px(8), size.Width + Px(6), size.Height + Px(4));
            using (var back = new SolidBrush(Color.FromArgb(170, 0, 0, 0)))
                g.FillRectangle(back, box);
            g.DrawString(kind, Font, Brushes.White, box.X + Px(3), box.Y + Px(2));
        }

        private void DrawWords(Graphics g, Photo photo, Rectangle box)
        {
            using (var ink = new SolidBrush(Ink))
            using (var pale = new SolidBrush(PaleInk))
            using (var red = new SolidBrush(RedInk))
            using (var oneLine = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter })
            {
                float height = Font.GetHeight(g) + Px(1);
                g.DrawString(photo.Title, _bold, ink, new RectangleF(box.X, box.Y, box.Width, height), oneLine);
                g.DrawString(photo.Line, Font, ink, new RectangleF(box.X, box.Y + height, box.Width, height), oneLine);
                var last = new RectangleF(box.X, box.Y + height * 2, box.Width, height);
                g.DrawString(photo.Small, Font, pale, last, oneLine);
                if (photo.Warning != "")
                {
                    oneLine.Alignment = StringAlignment.Far;
                    g.DrawString(photo.Warning, _bold, red, last, oneLine);
                }
            }
        }

        // ---------------------------------------------------------------- reading pictures

        private async void ReadPictures()
        {
            _reading = true;
            while (_wanted.Count > 0 && !IsDisposed)
            {
                int index = _wanted[0];
                _wanted.RemoveAt(0);
                if (index >= _photos.Count || !IsInView(index))
                    continue; // Scrolled past already.
                Photo photo = _photos[index];
                Size size = PictureSize;
                Bitmap picture = await Task.Run(() =>
                {
                    using (Bitmap full = photo.Read())
                        return full == null ? null : Photo.Shrink(full, size);
                });
                if (IsDisposed)
                {
                    picture?.Dispose();
                    return;
                }
                if (_pictures.TryGetValue(KeyOf(photo), out Bitmap old))
                    old?.Dispose();
                _pictures[KeyOf(photo)] = picture;
                ForgetSome();
                Redraw(index < _photos.Count && _photos[index] == photo ? index : _photos.IndexOf(photo));
            }
            _reading = false;
        }

        private bool IsInView(int photo)
        {
            return Rectangle.Inflate(OnScreen(_spots[photo].Box), Px(18), Px(18)).IntersectsWith(ClientRectangle);
        }

        /// <summary>Lets go of pictures that are out of view once there are a lot of them.</summary>
        private void ForgetSome()
        {
            if (_pictures.Count <= MostKept)
                return;
            var keep = new HashSet<string>(Enumerable.Range(0, _photos.Count).Where(IsInView).Select(i => KeyOf(_photos[i])));
            foreach (string key in _pictures.Keys.Where(k => !keep.Contains(k)).ToList())
            {
                _pictures[key]?.Dispose();
                _pictures.Remove(key);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Bitmap picture in _pictures.Values)
                    picture?.Dispose();
                _pictures.Clear();
                _bold?.Dispose();
                _heading?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
