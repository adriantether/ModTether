using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;
using ModTether.Core.Backups;

namespace ModTether.Forms
{
    // Strongbox, which makes and restores backups. This part only opens it, and offers a backup when one is due.
    public partial class MainForm : IStrongboxHost
    {
        private const int CheckEvery = 30 * 60 * 1000;

        private StrongboxForm _strongbox;
        private readonly Timer _backupTimer = new Timer { Interval = CheckEvery };
        private bool _offering;

        private async void menuStrongbox_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuStrongbox.Checked;
            if (!CloseTools() || wasOpen)
                return;
            await OpenStrongboxAsync();
        }

        private async Task OpenStrongboxAsync()
        {
            if (_strongbox == null)
            {
                _strongbox = new StrongboxForm(_theme, this);
                Embed(_strongbox);
                _strongbox.UseTheme(_theme);
            }
            OpenTool(menuStrongbox, _strongbox);
            await _strongbox.OpenAsync();
        }

        /// <summary>At the start: an unfinished restore comes first, then a first backup, or one that is due.</summary>
        private async Task StartBackupsAsync()
        {
            _backupTimer.Tick += async (sender, e) => await OfferDueBackupAsync();
            _backupTimer.Start();
            Disposed += (sender, e) => _backupTimer.Dispose();
            if (CreateStrongboxQuietly()?.HasUnfinishedRestore() == true)
            {
                if (CloseTools())
                    await OpenStrongboxAsync(); // It asks about it.
                return;
            }
            if (_settings.BackupOffers == 0 && _engine != null && !HasBackups())
            {
                _settings.BackupOffers = 1;
                SaveSettings();
                if (ThemedMessage.Confirm(this, "Would you like to make a backup before you start?" + Environment.NewLine + Environment.NewLine
                    + "Strongbox can copy your saved games, settings, plugin list and the mods you already have, so that you can put them back if anything goes wrong. "
                    + "You choose what to back up and where, and nothing is copied until you say so.", "Strongbox", "Open Strongbox", "Not now"))
                {
                    if (CloseTools())
                        await OpenStrongboxAsync();
                }
                return;
            }
            await OfferDueBackupAsync();
        }

        /// <summary>Before an install, one more time for anyone who has no backup. False if they would rather make one first.</summary>
        private async Task<bool> OfferBackupBeforeInstallAsync()
        {
            if (_settings.BackupOffers >= 2 || HasBackups())
                return true;
            _settings.BackupOffers = 2;
            SaveSettings();
            if (!ThemedMessage.Confirm(this, "You don't have a backup yet. Make one before anything is installed?" + Environment.NewLine + Environment.NewLine
                + "You won't be asked again. Strongbox is always in the Workbench menu.", "Strongbox", "Open Strongbox", "Install without"))
                return true;
            if (CloseTools())
                await OpenStrongboxAsync();
            return false;
        }

        private bool HasBackups()
        {
            try
            {
                return CreateStrongbox().List(_settings.BackupFolder).Count > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private IStrongbox CreateStrongboxQuietly()
        {
            try
            {
                return CreateStrongbox();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task OfferDueBackupAsync()
        {
            int days = _settings.BackupEveryDays;
            if (_offering || _busy || _launching || days <= 0 || string.IsNullOrEmpty(_settings.BackupFolder) || _settings.BackupRefusedOn.Date == DateTime.Today
                || !Visible || OwnedForms.Length > 0 || GameLocator.IsGameRunning())
                return;
            _offering = true;
            try
            {
                string drive = Path.GetPathRoot(Path.GetFullPath(_settings.BackupFolder));
                if (!Directory.Exists(drive))
                {
                    lblStatus.Text = "A backup is due, but the drive for it isn't there: " + drive;
                    return;
                }
                string folder = _settings.BackupFolder;
                IStrongbox box = CreateStrongbox();
                Backup last = await Task.Run(() => box.List(folder).FirstOrDefault());
                if (last != null && last.When.Date.AddDays(days) > DateTime.Today)
                    return;
                if (_busy || IsDisposed || !CloseTools())
                    return;
                await OpenStrongboxAsync();
                await _strongbox.OfferDueAsync(last);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "A backup is due, but it couldn't be offered: " + ex.Message;
            }
            finally
            {
                _offering = false;
            }
        }

        // ---------------------------------------------------------------- what the page needs

        AppSettings IStrongboxHost.Settings
        {
            get { return _settings; }
        }

        void IStrongboxHost.SaveSettings()
        {
            SaveSettings();
        }

        string IStrongboxHost.GameFolder
        {
            get { return _engine?.GameFolder; }
        }

        bool IStrongboxHost.IsBusy
        {
            get { return _busy; }
        }

        IStrongbox IStrongboxHost.CreateStrongbox()
        {
            return CreateStrongbox();
        }

        private IStrongbox CreateStrongbox()
        {
            return StrongboxFactory.Create(_engine?.GameFolder, _settings.ModFolder);
        }

        async Task<bool> IStrongboxHost.WorkAsync(string status, Func<string> job)
        {
            bool finished = false;
            await RunAsync(status, async () =>
            {
                progressMain.Style = ProgressBarStyle.Marquee;
                try
                {
                    string result = await Task.Run(job);
                    finished = true;
                    return result;
                }
                catch (OperationCanceledException)
                {
                    return "Stopped, and undone. Everything is as it was.";
                }
            });
            return finished;
        }

        async Task IStrongboxHost.ReloadAsync()
        {
            await OpenGameAsync();
        }
    }
}
