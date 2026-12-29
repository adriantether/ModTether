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

        string ITradingPostHost.WhereIs(int nexusId)
        {
            List<ModEntry> mods = _mods.Where(m => m.NexusId == nexusId).ToList();
            return mods.Any(m => m.IsInstalled()) ? "Installed" : mods.Any(HasArchive) ? "Downloaded" : "";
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

        void ITradingPostHost.OpenPage(string address)
        {
            Open(address);
        }
    }
}
