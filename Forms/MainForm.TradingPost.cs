using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using ModTether.Core;
using ModTether.Core.Nexus;
using ModTether.Core.NexusMods;
using ModTether.Core.Pictures;

namespace ModTether.Forms
{
    // The only part of the main window that touches the Trading Post: opening its page, and telling it which mods the user has.
    public partial class MainForm : ITradingPostHost
    {
        private TradingPostForm _tradingPost;

        private void menuTradingPost_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuTradingPost.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_tradingPost == null)
            {
                _tradingPost = new TradingPostForm(_theme, this, NexusModsFactory.Create(new AccountPass(_nexus)), PictureReaderFactory.Create());
                Embed(_tradingPost);
                _tradingPost.UseTheme(_theme);
            }
            OpenTool(menuTradingPost, _tradingPost);
            _tradingPost.CatchUp();
        }

        string ITradingPostHost.WhereIs(NexusMod mod)
        {
            List<ModEntry> mods = FindOwned(mod);
            return mods.Any(m => m.IsInstalled()) ? OwnedMark.Installed : mods.Any(HasArchive) ? OwnedMark.Downloaded
                : _downloads != null && _downloads.All.Any(d => d.IsActive && d.Request.ModId == mod.Id) ? OwnedMark.Downloading : "";
        }

        string ITradingPostHost.DescribeOwned(NexusMod mod)
        {
            List<ModEntry> mods = FindOwned(mod);
            ModEntry installed = mods.FirstOrDefault(m => m.IsInstalled()), waiting = mods.FirstOrDefault(m => !m.IsInstalled() && HasArchive(m)), one = installed ?? waiting;
            return one == null ? null : (installed != null ? "You have this mod installed" : "You have this mod in your mod folder, not installed yet") + (string.IsNullOrEmpty(one.Version) ? "" : ": version " + one.Version) + ".";
        }

        /// <summary>By its number on Nexus. A file that was renamed doesn't have that any more, so then its name has to be the same.</summary>
        private List<ModEntry> FindOwned(NexusMod mod)
        {
            string letters = ModNaming.Letters(mod.Name);
            return _mods.Where(m => m.NexusId == mod.Id || (m.NexusId <= 0 && m.Project == null && letters.Length > 4 && ModNaming.Letters(m.Name) == letters)).ToList();
        }

        string ITradingPostHost.DescribeUse()
        {
            int used = _nexus.UsedLastDay;
            return used.ToString("N0") + (used == 1 ? " request" : " requests") + " in 24 hours" + (IsConnected && _nexus.Allowance != null ? ", " + _nexus.Allowance.Describe() : "");
        }

        void ITradingPostHost.ShowUse()
        {
            ShowNexusBar();
        }

        /// <summary>The Trading Post and the account don't know about each other. This hands the one to the other.</summary>
        private class AccountPass : INexusPass
        {
            private readonly INexusAccount _account;

            public AccountPass(INexusAccount account)
            {
                _account = account;
            }

            public void Sign(HttpRequestMessage request)
            {
                _account.Sign(request);
            }

            public void Count(HttpRequestMessage request, HttpResponseMessage reply)
            {
                _account.Count(request, reply);
            }
        }

        string ITradingPostHost.WhyNoDownload()
        {
            return WhyNoDownload();
        }

        string ITradingPostHost.DownloadNote()
        {
            return NeedsSite ? "You have a free Nexus account. That works too: choose a file with Download, press Slow download on the page that opens, and it comes here by itself." : null;
        }

        void ITradingPostHost.ChooseDownload(NexusMod mod)
        {
            ChooseDownload(mod);
        }

        void ITradingPostHost.OpenDownloads()
        {
            OpenDownloads();
        }

        void ITradingPostHost.OpenPage(string address)
        {
            OfferLinksForPage();
            Open(address);
        }
    }
}
