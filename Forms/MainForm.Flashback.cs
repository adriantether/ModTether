using System;
using ModTether.Core;
using ModTether.Core.SavedGames;
using ModTether.Core.Screenshots;

namespace ModTether.Forms
{
    // The only part of the main window that touches Flashback, the album of saved games and pictures.
    public partial class MainForm : IFlashbackHost
    {
        private FlashbackForm _flashback;

        private void menuFlashback_Click(object sender, EventArgs e)
        {
            bool wasOpen = menuFlashback.Checked;
            if (!CloseTools() || wasOpen)
                return;
            if (_flashback == null)
            {
                _flashback = new FlashbackForm(SavedGamesFactory.Create(), _theme, this);
                Embed(_flashback);
                _flashback.UseTheme(_theme);
            }
            OpenTool(menuFlashback, _flashback);
            _flashback.CatchUp();
        }

        Func<string, string> IFlashbackHost.CheckPlugins()
        {
            if (_engine == null)
                return plugin => null; // Without the game there's nothing to compare with.
            GameState game = _engine.ReadGameState(null);
            return plugin => game.SwitchedOff.Contains(plugin) ? "switched off"
                : game.Plugins.Contains(plugin) ? null
                : game.ReadyToInstall.TryGetValue(plugin, out string mod) ? "not installed, but you have it in " + mod : "not installed";
        }

        IScreenshots IFlashbackHost.CreateScreenshots()
        {
            return ScreenshotsFactory.Create(_engine?.GameFolder, GameLocator.FindSteam());
        }

        void IFlashbackHost.OpenFolder(string folder)
        {
            Open(folder);
        }
    }
}
