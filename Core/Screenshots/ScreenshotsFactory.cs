using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualBasic.FileIO;

namespace ModTether.Core.Screenshots
{
    /// <summary>The one place that decides how pictures are found. To use another way, return your own IScreenshots here.</summary>
    public static class ScreenshotsFactory
    {
        /// <param name="gameFolder">Null if the game hasn't been found.</param>
        /// <param name="steamFolder">Null if Steam hasn't been found.</param>
        public static IScreenshots Create(string gameFolder, string steamFolder)
        {
            // The game is in steamapps\common\Fallout 4, so that's another way to find Steam.
            string beside = gameFolder == null ? null : Path.Combine(gameFolder, "..", "..", "..");
            return Create(gameFolder, new[] { steamFolder, beside }, Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
                file => FileSystem.DeleteFile(file, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin));
        }

        /// <summary>For tests, with folders and a bin of their own.</summary>
        internal static IScreenshots Create(string gameFolder, IEnumerable<string> steamFolders, string videos, Action<string> recycle)
        {
            return new ScreenshotsGuard(new ScreenshotFinder(gameFolder, steamFolders, videos, recycle));
        }
    }
}
