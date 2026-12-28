using System;
using System.IO;
using Microsoft.VisualBasic.FileIO;

namespace ModTether.Core.SavedGames
{
    /// <summary>The one place that decides how saves are read. To use another way, return your own ISavedGames here.</summary>
    public static class SavedGamesFactory
    {
        public static ISavedGames Create()
        {
            return Create(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Fallout4"),
                file => FileSystem.DeleteFile(file, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin));
        }

        /// <summary>For tests, with a folder and a bin of their own.</summary>
        internal static ISavedGames Create(string settingsFolder, Action<string> recycle)
        {
            return new SavedGamesGuard(new SavedGamesEngine(settingsFolder, recycle));
        }
    }
}
