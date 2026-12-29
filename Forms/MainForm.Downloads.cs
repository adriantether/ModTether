using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Downloads;
using ModTether.Core.Nexus;
using ModTether.Core.NexusMods;

namespace ModTether.Forms
{
    // The only part of the main window that touches the downloads: the page, lending the downloader an address for each file, and putting what arrives in the mod list.
    public partial class MainForm : IDownloadsHost, IDownloadSource
    {
        private readonly Dictionary<int, NexusModFiles> _modFiles = new Dictionary<int, NexusModFiles>(); // So that choosing another file of the same mod doesn't take another request.
        private IDownloads _downloads;
        private DownloadsForm _downloadsPage;
        private string _busyDownloads = "";
        private bool _isAtDownloads;
        private bool _isTakingIn, _hasMoreToTakeIn;

        private IDownloads Downloads
        {
            get
            {
                if (_downloads != null)
                    return _downloads;
                _downloads = DownloadsFactory.Create(this);
                _downloads.Changed += (sender, e) => ShowDownloadState();
                _downloads.Arrived += (sender, e) => TakeIn(e.Download);
                return _downloads;
            }
        }

        private bool IsDownloading
        {
            get { return _downloads != null && _downloads.All.Any(d => d.IsActive); }
        }

        /// <summary>It isn't in the menu. The way in is the button on the Trading Post, or the words at the bottom of the window.</summary>
        private void OpenDownloads()
        {
            if (_isAtDownloads || !CloseTools())
                return;
            _isAtDownloads = true;
            if (_downloadsPage == null)
            {
                _downloadsPage = new DownloadsForm(_theme, this, Downloads);
                Embed(_downloadsPage);
                _downloadsPage.UseTheme(_theme);
            }
            OpenTool(null, _downloadsPage);
        }

        /// <summary>The words at the bottom of the window. A click on them opens the page.</summary>
        private void ShowDownloadState()
        {
            string text = DownloadsForm.DescribeAll(_downloads.All);
            int failed = _downloads.All.Count(d => d.State == DownloadState.Failed);
            text = text != "" ? "Downloads: " + text : failed > 0 ? Count(failed, "download") + " didn't work" : "";
            if (lblDownloads.Text != text)
                lblDownloads.Text = text;
            lblDownloads.Visible = text != "";
            string busy = string.Join(" ", _downloads.All.Where(d => d.IsActive).Select(d => d.Request.ModId));
            if (busy == _busyDownloads)
                return; // This happens a few times in a second, and it's only about which mods are on their way.
            _busyDownloads = busy;
            _tradingPost?.CatchUp();
        }

        private void lblDownloads_Click(object sender, EventArgs e)
        {
            OpenDownloads();
        }

        // ---------------------------------------------------------------- choosing and starting

        /// <summary>Why nothing can be downloaded, or null if it can.</summary>
        private string WhyNoDownload()
        {
            return !IsConnected ? "you're not connected to Nexus Mods. Log in with Settings > Nexus Mods account."
                : string.IsNullOrEmpty(_settings.ModFolder) || !Directory.Exists(_settings.ModFolder) ? "there's no mod folder to put it in yet. Choose one with Settings > Mod folder." : null;
        }

        private void ChooseDownload(NexusMod mod)
        {
            if (WhyNoDownload() != null || (NeedsSite && !OfferLinks()))
                return;
            using (var form = new ChooseFileForm(mod, this, _theme))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;
                if (NeedsSite)
                    StartOnSite(mod, form.GetChosen().First());
                else
                    foreach (NexusFile file in form.GetChosen())
                        StartDownload(mod.Id, mod.Name, file);
            }
        }

        /// <param name="modName">Null if it isn't known.</param>
        private bool StartDownload(int modId, string modName, NexusFile file)
        {
            try
            {
                Downloads.Add(new DownloadRequest
                {
                    ModId = modId, FileId = file.Id, FileName = file.FileName, Folder = _settings.ModFolder, Size = file.Size > 0 ? file.Size : (long?)null,
                    Title = modName == null || string.IsNullOrEmpty(file.Name) || file.Name.IndexOf(modName, StringComparison.OrdinalIgnoreCase) >= 0 ? file.Name ?? modName ?? file.FileName : modName + ": " + file.Name
                });
                return true;
            }
            catch (DownloadException ex)
            {
                ShowInfo((file.Name ?? file.FileName) + Line + Line + ex.Message);
                return false;
            }
        }

        async Task<Uri> IDownloadSource.FindAsync(DownloadRequest request, CancellationToken stop)
        {
            try
            {
                return await _nexus.GetDownloadAddressAsync(request.ModId, request.FileId, _tickets.TryGetValue(request.FileId, out NexusTicket ticket) ? ticket : null, stop);
            }
            catch (NexusException ex)
            {
                if (ex.InnerException is HttpRequestException || ex.InnerException is OperationCanceledException)
                    throw new IOException(ex.Message, ex);
                throw new DownloadException(ex.Message, ex);
            }
            finally
            {
                if (!IsDisposed)
                    ShowNexusBar();
            }
        }

        // ---------------------------------------------------------------- when one has arrived

        /// <summary>Puts it in the mod list, as soon as nothing else is going on.</summary>
        private async void TakeIn(Download download)
        {
            _hasMoreToTakeIn = true;
            if (_isTakingIn)
                return; // The one that's waiting takes this along.
            _isTakingIn = true;
            try
            {
                while (_hasMoreToTakeIn)
                {
                    while (_busy)
                        await Task.Delay(200);
                    if (IsDisposed)
                        return;
                    _hasMoreToTakeIn = false;
                    bool isTyping = txtNotes.Focused;
                    int caret = txtNotes.SelectionStart;
                    SaveNotes();
                    FillList();
                    if (isTyping && txtNotes.Focused)
                        txtNotes.SelectionStart = Math.Min(caret, txtNotes.TextLength); // The user may be writing something.
                    _tradingPost?.CatchUp();
                    await CheckNeedsAsync();
                }
                if (!IsDisposed && !_busy)
                    lblStatus.Text = download.Request.Title + " has arrived, and is under " + WaitingGroup + ".";
            }
            catch (Exception ex)
            {
                ShowError("The download has arrived, but the mod list could not be refreshed. Press F5 to try again.", ex);
            }
            finally
            {
                _isTakingIn = false;
            }
        }

        // ---------------------------------------------------------------- closing

        /// <summary>False if the window has to stay open, either because the user wants to wait, or until the downloads have stopped. In that case it closes by itself.</summary>
        private bool SettleDownloads(CloseReason reason)
        {
            if (!IsDownloading || reason == CloseReason.WindowsShutDown)
                return true; // Windows doesn't wait for an answer.
            int busy = _downloads.All.Count(d => d.IsActive);
            if (!ThemedMessage.Confirm(this, (busy == 1 ? "A download is" : busy + " downloads are") + " still going. If you close ModTether now, " + (busy == 1 ? "it stops, and has" : "they stop, and have") + " to start again next time.",
                "Downloads", "Close anyway", "Keep downloading", MessageBoxIcon.Warning, true))
                return false;
            StopAndClose();
            return false;
        }

        private async void StopAndClose()
        {
            await _downloads.StopAsync();
            if (!IsDisposed)
                Close();
        }

        // ---------------------------------------------------------------- what the page asks for

        int? IDownloadsHost.WarnAbove
        {
            get { return _settings.WarnAboutDownloads ? Math.Max(1, _settings.DownloadLimit) : (int?)null; }
            set
            {
                _settings.WarnAboutDownloads = value != null;
                _settings.DownloadLimit = value ?? _settings.DownloadLimit;
                SaveSettings();
            }
        }

        async Task<NexusModFiles> IDownloadsHost.FindFilesAsync(int modId, CancellationToken stop)
        {
            if (_modFiles.TryGetValue(modId, out NexusModFiles files))
                return files;
            try
            {
                files = await _nexus.GetFilesAsync(modId, stop);
            }
            finally
            {
                if (!IsDisposed)
                {
                    ShowNexusBar();
                    _tradingPost?.CatchUp();
                }
            }
            if (files != null)
                _modFiles[modId] = files;
            return files;
        }

        bool IDownloadsHost.IsHere(NexusFile file)
        {
            try
            {
                return !string.IsNullOrEmpty(file.FileName) && !string.IsNullOrEmpty(_settings.ModFolder) && File.Exists(Path.Combine(_settings.ModFolder, Path.GetFileName(file.FileName)));
            }
            catch (ArgumentException)
            {
                return false; // Not a name that Windows can have.
            }
        }

        string IDownloadsHost.GuessTime(long bytes)
        {
            double? speed = _downloads?.UsualSpeed;
            return speed > 0 && bytes > 0 ? Amounts.Time(TimeSpan.FromSeconds(Math.Min(1e6, bytes / speed.Value))) : null;
        }

        void IDownloadsHost.OpenPage(string address)
        {
            Open(address);
        }

        void IDownloadsHost.OpenModFolder()
        {
            Open(_settings.ModFolder);
        }

        void IDownloadsHost.OpenTradingPost()
        {
            menuTradingPost.PerformClick();
        }
    }
}
