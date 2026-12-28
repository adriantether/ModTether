using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Screenshots;

namespace ModTether.Forms
{
    /// <summary>A closer look at a picture that the user took. The arrow keys go to the next one.</summary>
    public partial class ScreenshotForm : Form
    {
        private readonly IScreenshots _screenshots;
        private readonly IFlashbackHost _host;
        private readonly List<ScreenshotPhoto> _photos;
        private readonly Theme _theme;
        private readonly Image[] _frame = new Image[1]; // The film in the header shows this picture.
        private int _index;
        private bool _changed;
        private int _reading;

        internal ScreenshotForm(IScreenshots screenshots, IFlashbackHost host, List<ScreenshotPhoto> photos, int index, Theme theme)
        {
            _screenshots = screenshots;
            _host = host;
            _photos = photos;
            _index = index;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            ApplyTheme();
            Disposed += (sender, e) =>
            {
                picPhoto.Image?.Dispose();
                _frame[0]?.Dispose();
            };
        }

        /// <summary>True if a picture was deleted.</summary>
        internal bool HasChanged()
        {
            return _changed;
        }

        /// <summary>The picture it ended on.</summary>
        internal int GetIndex()
        {
            return _index;
        }

        private ScreenshotPhoto Current
        {
            get { return _photos[_index]; }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ApplyTheme(); // Again now the window exists, for the title bar.
            btnClose.Focus();
            await ShowPhotoAsync();
        }

        private async Task ShowPhotoAsync()
        {
            int reading = ++_reading;
            ScreenshotPhoto photo = Current;
            string about = Path.GetFileName(photo.Path) + ", " + (photo.Size / 1048576.0).ToString("N1") + " MB";
            lblTitle.Text = Photo.DayOf(photo.Taken) + " at " + photo.Taken.ToString("HH:mm");
            lblAbout.Text = about;
            btnNewer.Enabled = _index > 0;
            btnOlder.Enabled = _index < _photos.Count - 1;
            btnCopy.Enabled = false;
            Bitmap picture = await Task.Run(photo.Read);
            if (IsDisposed || reading != _reading)
            {
                picture?.Dispose();
                return;
            }
            picPhoto.Image?.Dispose();
            picPhoto.Image = picture;
            _frame[0]?.Dispose();
            _frame[0] = picture == null ? null : FilmStrip.MakeFrame(picture);
            lblAbout.Text = about + (picture == null ? ". This picture can't be read." : ", " + picture.Width + " x " + picture.Height);
            btnCopy.Enabled = picture != null;
            pnlHeader.Invalidate();
        }

        private async Task GoAsync(int step)
        {
            int next = _index + step;
            if (next < 0 || next >= _photos.Count)
                return;
            _index = next;
            await ShowPhotoAsync();
        }

        // ---------------------------------------------------------------- the user

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Right)
            {
                BeginInvoke(new Action(async () => await GoAsync(keyData == Keys.Left ? -1 : 1)));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void btnNewer_Click(object sender, EventArgs e)
        {
            await GoAsync(-1);
        }

        private async void btnOlder_Click(object sender, EventArgs e)
        {
            await GoAsync(1);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            _host.OpenFolder(Path.GetDirectoryName(Current.Path));
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetImage(picPhoto.Image);
            }
            catch (ExternalException ex)
            {
                ShowError("The picture could not be copied. Another program may be using the clipboard, so try again.", ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            ScreenshotPhoto photo = Current;
            string lines = Environment.NewLine + Environment.NewLine;
            if (!ThemedMessage.Confirm(this, "Delete this picture?" + lines + Photo.DayOf(photo.Taken) + " at " + photo.Taken.ToString("HH:mm") + Environment.NewLine + Path.GetFileName(photo.Path)
                    + lines + "It goes to the Recycle Bin, so you can still get it back from there until you empty it."
                    + (photo.Screenshot.Source == ScreenshotSource.Steam ? lines + "Steam keeps its own list of pictures, so an empty place may be left there. A copy that you put online stays online." : ""), Text, "Delete it", "Keep it"))
                return;
            try
            {
                _screenshots.Delete(photo.Screenshot);
            }
            catch (ScreenshotsException ex)
            {
                ShowError("The picture could not be deleted.", ex.Message);
                return;
            }
            _changed = true;
            _photos.RemoveAt(_index);
            if (_photos.Count == 0)
            {
                Close();
                return;
            }
            _index = Math.Min(_index, _photos.Count - 1);
            await ShowPhotoAsync();
        }

        private void ShowError(string problem, string reason)
        {
            ThemedMessage.Show(this, problem + Environment.NewLine + Environment.NewLine + reason, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------------------------------------------------------------- looks

        private void ApplyTheme()
        {
            _theme.Apply(this);
            _theme.Apply(toolTip);
            FilmStrip.ApplyTo(pnlHeader, lblTitle, lblAbout);
            picPhoto.BackColor = _theme.Surface;
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            FilmStrip.DrawHeader(e.Graphics, pnlHeader.ClientRectangle, _frame[0] == null ? new Image[0] : _frame, Math.Max(lblTitle.PreferredWidth, lblAbout.PreferredWidth) + lblTitle.Left + 16);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
