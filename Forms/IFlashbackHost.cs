using System;
using ModTether.Core.Screenshots;

namespace ModTether.Forms
{
    /// <summary>What the Flashback page needs from the main window.</summary>
    internal interface IFlashbackHost
    {
        /// <summary>
        /// Looks at the game as it is now, and gives back a check for one plugin: what is wrong with it, such as "not installed", or null if it's
        /// there and on.
        /// </summary>
        Func<string, string> CheckPlugins();

        /// <summary>From ScreenshotsFactory, for the game as it is set up now.</summary>
        IScreenshots CreateScreenshots();

        /// <summary>Opens a folder.</summary>
        void OpenFolder(string folder);
    }
}
