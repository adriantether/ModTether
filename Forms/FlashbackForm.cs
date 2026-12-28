using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.SavedGames;
using ModTether.Core.Screenshots;

namespace ModTether.Forms
{
    /// <summary>
    /// An album of the saved games, with the picture that the game took of each, or of the pictures that the user took. It sits inside the main
    /// window while Workbench > Flashback is ticked. ISavedGames and IScreenshots do all the reading.
    /// </summary>
    public partial class FlashbackForm : Form
    {
        private const string Everyone = "Everyone";
        private const string AllPictures = "All pictures";
        private const int MostFrames = 12;

        private readonly ISavedGames _saves;
        private readonly IFlashbackHost _host;
        private readonly List<Image> _frames = new List<Image>(); // For the film in the header.
        private List<Photo> _all = new List<Photo>();
        private List<Photo> _shown = new List<Photo>();
        private IScreenshots _screenshots;
        private bool _pictures; // True for the user's own pictures, false for the saved games.
        private Theme _theme;
        private string _framesFor = "";
        private bool _filling;
        private bool _looking;
        private int _reading; // Counts the times the photos were read, so that only the latest is shown.

        internal FlashbackForm(ISavedGames saves, Theme theme, IFlashbackHost host)
        {
            _saves = saves;
            _theme = theme;
            _host = host;
            InitializeComponent();
            AppFonts.ApplyTo(this);
            album.PhotoOpened += Look;
            Disposed += (sender, e) => _frames.ForEach(f => f.Dispose());
        }

        /// <summary>Reads the photos again. Called when the page opens, and when the user comes back from the game or another program.</summary>
        internal async void CatchUp()
        {
            if (_looking)
                return; // The photo's own window is open.
            ShowSwitch();
            try
            {
                if (_pictures)
                    _screenshots = _host.CreateScreenshots(); // Afresh, as the game's folder may have been changed.
                else
                    FillFolders();
                await ReadAsync();
            }
            catch (Exception ex) when (ex is SavedGamesException || ex is ScreenshotsException)
            {
                ShowProblem(ex);
            }
        }

        private void FillFolders()
        {
            string selected = Folder?.Path;
            List<SaveFolder> folders = _saves.FindFolders();
            _filling = true;
            cboFolder.Items.Clear();
            foreach (SaveFolder folder in folders)
                cboFolder.Items.Add(new FolderChoice { Folder = folder });
            cboFolder.SelectedIndex = Math.Max(0, folders.FindIndex(f => f.Path == selected));
            cboFolder.Visible = folders.Count > 1;
            _filling = false;
        }

        /// <summary>Shows which of the two is open.</summary>
        private void ShowSwitch()
        {
            foreach (Button button in new[] { btnSaves, btnPictures })
            {
                bool isOpen = button == (_pictures ? btnPictures : btnSaves);
                button.BackColor = isOpen ? _theme.Selection : _theme.ButtonBack;
                button.ForeColor = isOpen ? _theme.SelectionText : _theme.ButtonTextColor;
            }
            lblAbout.Text = _pictures ? "The pictures you took along the way" : "Your saved games, as you left them";
        }

        private class FolderChoice
        {
            public SaveFolder Folder;

            public override string ToString()
            {
                return Folder.Name + " (" + Folder.Count + ")";
            }
        }

        private SaveFolder Folder
        {
            get { return (cboFolder.SelectedItem as FolderChoice)?.Folder; }
        }

        private async Task ReadAsync()
        {
            SaveFolder folder = Folder;
            bool pictures = _pictures;
            int reading = ++_reading;
            if (_all.Count == 0)
                lblCount.Text = "Looking...";
            List<Photo> photos = await Task.Run(() =>
            {
                if (pictures)
                    return _screenshots.Load().Select(p => (Photo)new ScreenshotPhoto(p)).ToList();
                Func<string, string> check = _host.CheckPlugins();
                return _saves.Load(folder).Select(s => (Photo)new SavePhoto(s, _saves, check)).ToList();
            });
            if (IsDisposed || reading != _reading)
                return;
            _all = photos;
            lblNote.Text = folder.IsTheGames ? "" : "Probably from another mod manager, such as Vortex. The game doesn't see these unless you copy them.";
            lblNote.Visible = btnCopy.Visible = !pictures && !folder.IsTheGames;
            cboFolder.Visible = !pictures && cboFolder.Items.Count > 1;
            FillGroups();
            ShowPhotos();
            await ReadFramesAsync(reading);
        }

        /// <summary>The characters, or the ways that pictures were taken.</summary>
        private void FillGroups()
        {
            string all = _pictures ? AllPictures : Everyone;
            string chosen = cboGroup.SelectedItem as string ?? all;
            List<string> names = _all.Select(p => p.Group).Where(n => !string.IsNullOrEmpty(n)).Distinct(StringComparer.CurrentCultureIgnoreCase).OrderBy(n => n).ToList();
            _filling = true;
            cboGroup.Items.Clear();
            cboGroup.Items.Add(all);
            foreach (string name in names)
                cboGroup.Items.Add(name);
            cboGroup.SelectedIndex = Math.Max(0, cboGroup.Items.IndexOf(chosen));
            cboGroup.Visible = names.Count > 1;
            _filling = false;
        }

        private void ShowPhotos()
        {
            string group = cboGroup.SelectedIndex <= 0 ? null : (string)cboGroup.SelectedItem;
            _shown = _all.Where(p => group == null || group.Equals(p.Group, StringComparison.CurrentCultureIgnoreCase)).ToList();
            string word = _pictures ? "picture" : "save";
            lblCount.Text = _shown.Count == 0 ? "" : _shown.Count + " " + word + (_shown.Count == 1 ? ", " : "s, ") + (_shown.Sum(p => p.Size) / 1048576.0).ToString("N0") + " MB";
            lblEmpty.Text = _pictures
                ? "No pictures yet." + Environment.NewLine + Environment.NewLine + "Press Print Screen while you play, or F12 for Steam's own, and your picture turns up here."
                : "No saved games yet." + Environment.NewLine + Environment.NewLine + "Save in the game, and your photo turns up here.";
            lblEmpty.Visible = _shown.Count == 0;
            album.Visible = _shown.Count > 0;
            album.ShowPhotos(_shown);
        }

        private void ShowProblem(Exception ex)
        {
            _all.Clear();
            ShowPhotos();
            lblEmpty.Text = (_pictures ? "Your pictures" : "Your saved games") + " could not be read." + Environment.NewLine + Environment.NewLine + ex.Message;
        }

        /// <summary>The latest photos go in the film along the top.</summary>
        private async Task ReadFramesAsync(int reading)
        {
            List<Photo> latest = _all.Take(MostFrames).ToList();
            string wanted = string.Join("|", latest.Select(p => p.Path + p.Taken.Ticks));
            if (wanted == _framesFor)
                return;
            var frames = new List<Image>();
            foreach (Photo photo in latest)
            {
                Image frame = await Task.Run(() =>
                {
                    using (Bitmap picture = photo.Read())
                        return picture == null ? null : FilmStrip.MakeFrame(picture);
                });
                if (frame != null)
                    frames.Add(frame);
                if (!IsDisposed && reading == _reading)
                    continue;
                frames.ForEach(f => f.Dispose());
                return;
            }
            _frames.ForEach(f => f.Dispose());
            _frames.Clear();
            _frames.AddRange(frames);
            _framesFor = wanted;
            pnlHeader.Invalidate();
        }

        // ---------------------------------------------------------------- the user

        private void Look(int photo)
        {
            bool changed;
            int last;
            _looking = true;
            if (_pictures)
            {
                using (var form = new ScreenshotForm(_screenshots, _host, _shown.Cast<ScreenshotPhoto>().ToList(), photo, _theme))
                {
                    form.ShowDialog(this);
                    changed = form.HasChanged();
                    last = form.GetIndex();
                }
            }
            else
            {
                using (var form = new FlashbackPhotoForm(_saves, _host, _shown.Cast<SavePhoto>().ToList(), photo, !Folder.IsTheGames, _theme))
                {
                    form.ShowDialog(this);
                    changed = form.HasChanged();
                    last = form.GetIndex();
                }
            }
            _looking = false;
            if (changed)
                CatchUp();
            else
                album.GoTo(last);
        }

        private void btnSaves_Click(object sender, EventArgs e)
        {
            Switch(false);
        }

        private void btnPictures_Click(object sender, EventArgs e)
        {
            Switch(true);
        }

        private void Switch(bool pictures)
        {
            if (pictures == _pictures)
                return;
            _pictures = pictures;
            _all = new List<Photo>();
            cboGroup.Items.Clear(); // A character's name means nothing for pictures.
            cboGroup.Visible = cboFolder.Visible = btnCopy.Visible = lblNote.Visible = false;
            album.GoToTop();
            album.ShowPhotos(_all);
            CatchUp();
        }

        private async void cboFolder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            album.GoToTop();
            try
            {
                await ReadAsync();
            }
            catch (SavedGamesException ex)
            {
                ShowProblem(ex);
            }
        }

        private void cboGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_filling)
                return;
            album.GoToTop();
            ShowPhotos();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string folder = _pictures ? Path.GetDirectoryName(_shown.FirstOrDefault()?.Path ?? "") : Folder?.Path;
            if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                _host.OpenFolder(folder);
            else
                ThemedMessage.Show(this, _pictures ? "There's no folder to show until you've taken a picture." : "The folder isn't there yet. The game makes it the first time you save.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            List<SavePhoto> photos = _shown.OfType<SavePhoto>().Where(p => p.Save.Problem == null).ToList();
            btnCopy.Enabled = false;
            bool copied = await CopyToGameAsync(this, _saves, photos, Text);
            if (IsDisposed)
                return;
            btnCopy.Enabled = true;
            if (copied)
                CatchUp(); // For the number of saves in each folder.
        }

        /// <summary>Asks, copies saves to the folder that the game uses, and tells how it went. True if any were copied.</summary>
        internal static async Task<bool> CopyToGameAsync(Form owner, ISavedGames saves, List<SavePhoto> photos, string title)
        {
            if (photos.Count == 0)
                return false;
            string lines = Environment.NewLine + Environment.NewLine;
            int incomplete = photos.Count(p => p.Problems.Count > 0);
            string question = photos.Count == 1 ? "Copy this save to the game?" + lines + photos[0].Place + ", " + Photo.DayOf(photos[0].Save.Saved) + ", " + photos[0].Who
                : "Copy these " + photos.Count + " saves to the game?";
            question += lines + "You can load " + (photos.Count == 1 ? "it there afterwards. This one stays where it is" : "them there afterwards. These stay where they are") + ", and no save in the game is replaced.";
            if (incomplete > 0)
            {
                question += lines + (photos.Count == 1 ? "This one was" : incomplete == photos.Count ? "All of them were" : incomplete + " of them were")
                    + " made with plugins that you don't have in the game now. If you save after loading one without those, what came from them is gone from the new save for good.";
            }
            if (!ThemedMessage.Confirm(owner, question, title, "Copy", "Cancel"))
                return false;
            string result;
            int copied = 0;
            var icon = MessageBoxIcon.Information;
            try
            {
                copied = await Task.Run(() => saves.CopyToGame(photos.Select(p => p.Save).ToList()));
                int there = photos.Count - copied;
                result = copied == 0 ? (photos.Count == 1 ? "That save is in the game already." : "They are all in the game already.")
                    : (copied == 1 ? "1 save was" : copied + " saves were") + " copied to the game." + (there == 0 ? "" : " " + there + (there == 1 ? " was" : " were") + " there already.");
            }
            catch (SavedGamesException ex)
            {
                result = "Not everything could be copied." + lines + ex.Message;
                icon = MessageBoxIcon.Error;
            }
            if (!owner.IsDisposed)
                ThemedMessage.Show(owner, result, title, MessageBoxButtons.OK, icon);
            return copied > 0 || icon == MessageBoxIcon.Error;
        }

        // ---------------------------------------------------------------- looks

        internal void UseTheme(Theme theme)
        {
            _theme = theme;
            theme.Apply(this);
            theme.Apply(toolTip);
            FilmStrip.ApplyTo(pnlHeader, lblTitle, lblAbout);
            album.UseTheme(theme);
            lblCount.ForeColor = theme.Muted;
            ShowSwitch();
            lblNote.BackColor = theme.NoticeBack;
            lblNote.ForeColor = theme.NoticeText;
            lblEmpty.BackColor = theme.Surface;
            lblEmpty.Font = new Font(Font.FontFamily, 13);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (lblNote != null)
                lblNote.MaximumSize = new Size(Math.Max(200, ClientSize.Width), 0); // Wraps instead of running off the edge.
            base.OnLayout(levent);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            FilmStrip.DrawHeader(e.Graphics, pnlHeader.ClientRectangle, _frames, lblAbout.PreferredWidth + lblAbout.Left + 16);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            pnlHeader.Invalidate();
        }
    }
}
