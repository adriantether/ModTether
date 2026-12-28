using System;
using System.Collections.Generic;

namespace ModTether.Core.SavedGames
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class SavedGamesException : Exception
    {
        public SavedGamesException(string message, Exception inner = null) : base(message, inner) { }
    }

    public class SaveFolder
    {
        public string Path { get; set; }
        public string Name { get; set; }
        /// <summary>True for the folder that the game itself uses. Other mod managers keep saves in folders beside it, which the game doesn't see.</summary>
        public bool IsTheGames { get; set; }
        public int Count { get; set; }
    }

    public enum SaveKind
    {
        /// <summary>Saved from the menu.</summary>
        Manual,
        Quick,
        Auto,
        /// <summary>Made when leaving the game.</summary>
        Exit,
        /// <summary>One with a name of its own, made with the console or downloaded.</summary>
        Named
    }

    public class SavedGame
    {
        public string Path { get; set; }
        public string FileName { get; set; }
        public SaveKind Kind { get; set; }
        /// <summary>When it was made, in this PC's time.</summary>
        public DateTime Saved { get; set; }
        /// <summary>Empty if the character didn't have a name yet.</summary>
        public string Character { get; set; }
        public int Level { get; set; }
        public string Place { get; set; }
        /// <summary>Null if it can't be made out.</summary>
        public TimeSpan? Played { get; set; }
        public string GameVersion { get; set; }
        /// <summary>The plugins that were on when it was made, in their order.</summary>
        public List<string> Plugins { get; set; } = new List<string>();
        public long Size { get; set; }
        /// <summary>Why it can't be read, or null.</summary>
        public string Problem { get; set; }

        internal long PictureAt;
        internal int PictureWidth;
        internal int PictureHeight;
    }

    public class SavePicture
    {
        public int Width { get; set; }
        public int Height { get; set; }
        /// <summary>Four bytes for each pixel, row by row from the top: blue, green, red and 255.</summary>
        public byte[] Pixels { get; set; }
    }
}
