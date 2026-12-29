using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core.Nexus;
using ModTether.Core.NexusMods;
using ModTether.Core.SiteLinks;

namespace ModTether.Forms
{
    // The only part of the main window that touches the Mod Manager Download buttons of the Nexus site. With a free account that's how every download starts:
    // the button gives a ticket for one file, and from there on it's a download like any other.
    public partial class MainForm
    {
        private const int Restore = 9;
        private readonly Queue<SiteLink> _newLinks = new Queue<SiteLink>();
        private readonly Dictionary<long, NexusTicket> _tickets = new Dictionary<long, NexusTicket>(); // By the number of the file. Pressing the button again gives a new one.
        private readonly Dictionary<long, string> _agreed = new Dictionary<long, string>(); // Files that were chosen here, so there's nothing left to ask when they come. With the name of the mod.
        private ISiteLinks _links;
        private bool _isOpen; // The mods have been read.
        private bool _isTakingLinks;
        private DateTime? _lastLink;
        private bool _isTestingLinks;

        /// <summary>A free account, which has to start each download on the site.</summary>
        private bool NeedsSite
        {
            get { return IsConnected && !_nexus.User.IsPremium; }
        }

        private void StartLinks(string first)
        {
            _links = SiteLinksFactory.Create(Application.ExecutablePath);
            _links.Arrived += (sender, e) => TakeLink(e.Link);
            _links.Tested += (sender, e) => _isTestingLinks = false;
            Disposed += (sender, e) => _links.Dispose();
            SiteLink link = SiteLink.Read(first);
            if (link != null)
                _newLinks.Enqueue(link);
            Shown += (sender, e) =>
            {
                _links.Listen(); // Not before, as links have to come in on the window's own thread.
                TakeLink(null);
            };
        }

        // ---------------------------------------------------------------- starting on the site

        /// <summary>The first time, a free account needs the buttons on the site to come here. False if the user doesn't want that.</summary>
        private bool OfferLinks()
        {
            if (_links.Owner == LinkOwner.ThisApp)
                return true;
            string other = _links.Owner == LinkOwner.OtherProgram ? _links.OwnerName : null;
            return ThemedMessage.Confirm(this, "With a free Nexus account, a download has to start on the Nexus site. After that it comes to ModTether by itself." + Line + Line
                + "For that, your browser has to know that the Mod Manager Download buttons on the site belong to ModTether. This only has to be done once."
                + (other == null ? "" : Line + Line + "At the moment they go to " + other + ". For Fallout 4 they'll come here from now on, and for other games they still go to " + other + ".")
                + Line + Line + "You can turn it off again on the Downloads page.", "Set up free downloads", "Set it up", "Not now") && SetLinks(true);
        }

        /// <summary>For anyone who's about to use the site. It asks until it's answered once, and the box on the Downloads page stays.</summary>
        private void OfferLinksForPage()
        {
            LinkOwner owner = _links.Owner;
            if (!IsConnected || owner == LinkOwner.ThisApp || !_settings.OfferSiteLinks)
                return;
            string other = owner == LinkOwner.OtherProgram ? _links.OwnerName : null;
            if (ThemedMessage.Confirm(this, "The Mod Manager Download buttons on the Nexus site " + (other == null ? "don't belong to a program yet" : "go to " + other + " at the moment") + ", so a mod won't come to ModTether if you press one." + Line + Line
                + "Do you want them to come to ModTether?" + (other == null ? "" : " For other games they still go to " + other + ".") + Line + Line + "You can change it at any time, at the bottom of the Downloads page.",
                "Mod Manager Download", "Yes, to ModTether", "No, leave it"))
                SetLinks(true);
            else
            {
                _settings.OfferSiteLinks = false;
                SaveSettings();
            }
        }

        private async void TestLinks()
        {
            if (_isTestingLinks)
                return;
            _isTestingLinks = true;
            try
            {
                _links.Test();
                for (int i = 0; i < 100 && _isTestingLinks; i++)
                    await Task.Delay(100);
            }
            catch (SiteLinksException ex)
            {
                _isTestingLinks = false;
                ShowInfo(ex.Message);
                return;
            }
            bool failed = _isTestingLinks;
            _isTestingLinks = false;
            if (IsDisposed)
                return;
            ShowInfo(failed ? "The test didn't get here. Close any other ModTether that is open, untick the box and tick it again, and then try once more."
                : "It works. Windows gives these links to ModTether." + Line + Line + (Environment.IsPrivilegedProcess ? "But ModTether is open as an administrator, and then your browser can't reach it. Close it, and start it the normal way."
                    : "If a button on the Nexus site still doesn't do anything, it's your browser. Look for a question at the top of the page about opening ModTether, and allow it. In Firefox, look under Settings > General > Applications for nxm, and choose ModTether there."));
        }

        private bool SetLinks(bool on)
        {
            try
            {
                if (on)
                    _links.TurnOn();
                else
                    _links.TurnOff();
                return true;
            }
            catch (SiteLinksException ex)
            {
                ShowInfo(ex.Message);
                return false;
            }
        }

        private void StartOnSite(NexusMod mod, NexusFile file)
        {
            _agreed[file.Id] = mod.Name;
            Open(mod.FilesPage + "&file_id=" + file.Id + "&nmm=1");
            lblStatus.Text = "Your browser is open at " + (file.Name ?? mod.Name) + ". Press Slow download there, and it comes here by itself.";
        }

        // ---------------------------------------------------------------- when one comes in

        /// <param name="link">Null for only the ones that are waiting.</param>
        private async void TakeLink(SiteLink link)
        {
            if (link != null)
            {
                _newLinks.Enqueue(link);
                _lastLink = DateTime.Now;
                _downloadsPage?.ShowLinks();
                ComeForward();
            }
            if (_isTakingLinks)
                return;
            _isTakingLinks = true;
            try
            {
                while (_newLinks.Count > 0)
                {
                    // It has to wait for its turn if something is going on, or if another window has a question.
                    while (!IsDisposed && (!_isOpen || _busy || _connecting || !CanFocus))
                        await Task.Delay(200);
                    if (IsDisposed)
                        return;
                    await TakeAsync(_newLinks.Dequeue());
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    ShowError("The download from the Nexus site couldn't be started. Press its button once more.", ex);
            }
            finally
            {
                _isTakingLinks = false;
            }
        }

        private async Task TakeAsync(SiteLink link)
        {
            if (!await LogInForAsync())
                return;
            if (WhyNoDownload() is string why)
            {
                ShowInfo("The Nexus site sent a mod to download, but " + why);
                return;
            }
            if (link.UserId > 0 && _nexus.User.Id > 0 && link.UserId != _nexus.User.Id)
            {
                ShowInfo("In your browser you're logged in to Nexus Mods with another account than in ModTether, and a download only works for the account that started it." + Line + Line
                    + "In ModTether you're " + _nexus.User.Name + ". Log in with the same account in both, and press the button on the site again.");
                return;
            }
            if (link.Key != null)
                _tickets[link.FileId] = new NexusTicket(link.Key, link.Expires);

            lblStatus.Text = "Asking Nexus about the file from its site...";
            NexusFile file;
            try
            {
                file = await FindFileAsync(link);
            }
            catch (NexusException ex)
            {
                lblStatus.Text = "";
                ShowInfo("The download from the Nexus site couldn't be started." + Line + Line + ex.Message);
                return;
            }
            if (IsDisposed)
                return;
            lblStatus.Text = "";
            if (file == null)
            {
                ShowInfo("Nexus doesn't show this file any more. Reload its page in your browser, and try again.");
                return;
            }
            bool wasChosenHere = _agreed.TryGetValue(file.Id, out string modName);
            if (!wasChosenHere && !ChooseFileForm.IsSure(this, new List<NexusFile> { file }, this))
                return;
            _agreed.Remove(file.Id);
            if (!StartDownload(link.ModId, modName, file))
                return;
            if (!IsAtWorkbench || menuTradingPost.Checked)
                OpenDownloads(); // So that there's something to see. Anything else that is open stays open.
            else
                lblStatus.Text = (file.Name ?? file.FileName) + " is on its way.";
        }

        /// <summary>The list of files from earlier may be older than the file.</summary>
        private async Task<NexusFile> FindFileAsync(SiteLink link)
        {
            for (int i = 0; ; i++)
            {
                bool isOld = _modFiles.ContainsKey(link.ModId);
                NexusModFiles files = await ((IDownloadsHost)this).FindFilesAsync(link.ModId, CancellationToken.None);
                NexusFile file = files?.Files.FirstOrDefault(f => f.Id == link.FileId);
                if (file != null || !isOld || i > 0)
                    return file;
                _modFiles.Remove(link.ModId);
            }
        }

        private async Task<bool> LogInForAsync()
        {
            if (!IsConnected && _nexus.CanResume)
                await ConnectAsync();
            if (IsDisposed)
                return false;
            if (IsConnected)
                return true;
            if (ThemedMessage.Confirm(this, "The Nexus site sent a mod to download. To get it, ModTether has to be connected to your Nexus Mods account.", "Log in first", "Log in...", "Not now"))
                menuNexus.PerformClick();
            return IsConnected;
        }

        /// <summary>The user is looking at the browser when a link comes in.</summary>
        private void ComeForward()
        {
            if (WindowState == FormWindowState.Minimized)
                ShowWindow(Handle, Restore); // Which makes it as big as it was.
            Activate();
        }

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr window, int how);

        // ---------------------------------------------------------------- what the pages ask for

        bool IDownloadsHost.NeedsSite
        {
            get { return NeedsSite; }
        }

        bool IDownloadsHost.TakesLinks
        {
            get { return _links.Owner == LinkOwner.ThisApp; }
            set { SetLinks(value); }
        }

        string IDownloadsHost.DescribeLinks()
        {
            switch (_links.Owner)
            {
                case LinkOwner.ThisApp: return _lastLink == null ? "On. You can press it on any Fallout 4 mod's page." : "On. The last one came in at " + _lastLink.Value.ToString("HH:mm") + ".";
                case LinkOwner.OtherProgram: return "Off. It goes to " + _links.OwnerName + " now.";
                default: return "Off." + (NeedsSite ? " With a free account you need this on." : "");
            }
        }

        void IDownloadsHost.TestLinks()
        {
            TestLinks();
        }

        void IDownloadsHost.OpenModPage(int modId)
        {
            Open(new NexusMod { Id = modId }.FilesPage);
        }
    }
}
