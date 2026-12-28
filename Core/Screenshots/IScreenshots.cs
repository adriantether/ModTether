using System;
using System.Collections.Generic;

namespace ModTether.Core.Screenshots
{
    /// <summary>
    /// The pictures that the user took while playing. The forms only know this interface, and get it from ScreenshotsFactory. Whatever goes wrong
    /// comes out as a ScreenshotsException.
    /// </summary>
    public interface IScreenshots
    {
        /// <summary>All of them, from every place they end up in, the newest first.</summary>
        List<Screenshot> Load();

        /// <summary>Puts a picture in the Recycle Bin.</summary>
        void Delete(Screenshot screenshot);
    }

    /// <summary>A problem to show the user in plain words.</summary>
    public class ScreenshotsException : Exception
    {
        public ScreenshotsException(string message, Exception inner = null) : base(message, inner) { }
    }

    public enum ScreenshotSource
    {
        /// <summary>The game's own, with Print Screen. ENB and ReShade put theirs in the same folder.</summary>
        Game,
        /// <summary>With F12, unless the user has changed that in Steam.</summary>
        Steam,
        /// <summary>In the user's Videos folder, from the Windows Game Bar or the graphics card's own program.</summary>
        Windows
    }

    public class Screenshot
    {
        public string Path { get; set; }
        public DateTime Taken { get; set; }
        public ScreenshotSource Source { get; set; }
        public long Size { get; set; }
    }
}
