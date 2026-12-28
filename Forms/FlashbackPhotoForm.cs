using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.SavedGames;

namespace ModTether.Forms
{
    /// <summary>A closer look at one save: its picture, what is known about it, and the mods it was made with. The arrow keys go to the next one.</summary>
    public partial class FlashbackPhotoForm : Form
    {
        private readonly ISavedGames _saves;
        private readonly IFlashbackHost _host;
        private readonly List<SavePhoto> _photos;
        private readonly Theme _theme;
        private readonly Image[] _frame = new Image[1]; // The film in the header shows this picture.
        private int _index;
        private bool _changed;
        private int _reading;

        internal FlashbackPhotoForm(ISavedGames saves, IFlashbackHost host, List<SavePhoto> photos, int index, bool canCopy, Theme theme)
        {
            _saves = saves;
            _host = host;
            _photos = photos.ToList();
            _index = index;
            _theme = theme;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            btnCopy.Visible = canCopy;
            ApplyTheme();
            Disposed += (sender, e) =>
            {
                picPhoto.Image?.Dispose();
                _frame[0]?.Dispose();
            };
        }

        /// <summary>True if a save was deleted or copied.</summary>
        internal bool HasChanged()
        {
            return _changed;
        }

        /// <summary>The save it ended on.</summary>
        internal int GetIndex()
        {
            return _index;
        }

        private SavePhoto Current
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

        // ---------------------------------------------------------------- showing

        private async Task ShowPhotoAsync()
        {
            int reading = ++_reading;
            SavePhoto photo = Current;
            SavedGame save = photo.Save;
            lblTitle.Text = photo.Place;
            lblAbout.Text = Photo.DayOf(save.Saved) + " at " + save.Saved.ToString("HH:mm");
            btnNewer.Enabled = _index > 0;
            btnOlder.Enabled = _index < _photos.Count - 1;
            btnPicture.Enabled = false;
            btnCopy.Enabled = save.Problem == null;
            lblDetails.Text = Describe(photo);
            ShowMods(photo);

            Bitmap picture = null;
            try
            {
                if (save.Problem == null)
                    picture = await Task.Run(() => SavePhoto.ToBitmap(_saves.ReadPicture(save)));
            }
            catch (SavedGamesException ex)
            {
                if (!IsDisposed && reading == _reading)
                    lblDetails.Text += Environment.NewLine + ex.Message;
            }
            if (IsDisposed || reading != _reading)
            {
                picture?.Dispose();
                return;
            }
            picPhoto.Image?.Dispose();
            picPhoto.Image = picture;
            _frame[0]?.Dispose();
            _frame[0] = picture == null ? null : FilmStrip.MakeFrame(picture);
            btnPicture.Enabled = picture != null;
            pnlHeader.Invalidate();
        }

        private static string Describe(SavePhoto photo)
        {
            SavedGame save = photo.Save;
            string size = (save.Size / 1048576.0).ToString("N1") + " MB";
            if (save.Problem != null)
                return "This save can't be read." + Environment.NewLine + save.Problem + Environment.NewLine + Environment.NewLine + save.FileName + Environment.NewLine + size;
            return string.Join(Environment.NewLine, new[]
            {
                photo.Who,
                photo.Played == "" ? "" : photo.Played + " played",
                photo.Kind == "" ? "Saved from the menu" : photo.Kind == "On exit" ? "Saved when leaving the game" : photo.Kind == "Named" ? "A save with its own name" : photo.Kind,
                "Game version " + save.GameVersion,
                size,
                "",
                save.FileName
            });
        }

        private void ShowMods(SavePhoto photo)
        {
            bool isFine = photo.Problems.Count == 0;
            lblMods.ForeColor = isFine ? _theme.Installed : _theme.Missing;
            lblMods.Text = photo.Save.Problem != null ? "" : isFine ? "Everything this save was made with is here."
                : photo.Missing + ". What came from " + (photo.Problems.Count == 1 ? "it" : "them") + " will be gone if you load this.";
            var lines = new List<string>();
            foreach (IGrouping<string, KeyValuePair<string, string>> group in photo.Problems.GroupBy(p => p.Value))
            {
                lines.Add(char.ToUpper(group.Key[0]) + group.Key.Substring(1) + ":");
                lines.AddRange(group.Select(p => "   " + p.Key));
                lines.Add("");
            }
            var wrong = new HashSet<string>(photo.Problems.Select(p => p.Key));
            List<string> here = photo.Save.Plugins.Where(p => !wrong.Contains(p)).ToList();
            if (here.Count > 0)
            {
                lines.Add("Here and on:");
                lines.AddRange(here.Select(p => "   " + p));
            }
            txtMods.Text = string.Join(Environment.NewLine, lines);
            txtMods.Select(0, 0);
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
            if ((keyData == Keys.Left || keyData == Keys.Right) && !txtMods.Focused)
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
            _host.OpenFolder(Path.GetDirectoryName(Current.Save.Path));
        }

        private void btnPicture_Click(object sender, EventArgs e)
        {
            string name = string.Concat((Current.Place + " " + Current.Save.Saved.ToString("yyyy-MM-dd HH.mm")).Split(Path.GetInvalidFileNameChars()));
            using (var dialog = new SaveFileDialog { Title = "Keep picture", FileName = name + ".png", Filter = "Picture (*.png)|*.png", DefaultExt = "png" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    picPhoto.Image.Save(dialog.FileName, ImageFormat.Png);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Runtime.InteropServices.ExternalException)
                {
                    ShowError("The picture could not be saved.", ex.Message);
                }
            }
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            if (await FlashbackForm.CopyToGameAsync(this, _saves, new List<SavePhoto> { Current }, Text))
                _changed = true;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            SavePhoto photo = Current;
            string lines = Environment.NewLine + Environment.NewLine;
            if (!ThemedMessage.Confirm(this, "Delete this save?" + lines + photo.Place + ", " + Photo.DayOf(photo.Save.Saved) + " at " + photo.Save.Saved.ToString("HH:mm") + Environment.NewLine + photo.Who
                    + lines + "It goes to the Recycle Bin, so you can still get it back from there until you empty it.", Text, "Delete it", "Keep it"))
                return;
            try
            {
                _saves.Delete(photo.Save);
            }
            catch (SavedGamesException ex)
            {
                ShowError("The save could not be deleted. If the game is running, close it first.", ex.Message);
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

        private void picPhoto_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(_theme.Border))
                e.Graphics.DrawRectangle(pen, 0, 0, picPhoto.Width - 1, picPhoto.Height - 1);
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
