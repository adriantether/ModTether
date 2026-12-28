using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.Screenshots
{
    /// <summary>Looks in the places where pictures of the game end up. To add one, add it to Load.</summary>
    internal class ScreenshotFinder : IScreenshots
    {
        private const string GameOnSteam = "377160";
        private static readonly string[] Endings = { ".png", ".jpg", ".jpeg", ".bmp" };

        private readonly string _game;
        private readonly List<string> _steam;
        private readonly string _videos;
        private readonly Action<string> _recycle;

        /// <param name="game">The game's folder, or null.</param>
        /// <param name="steam">Folders that Steam may be in.</param>
        /// <param name="videos">The user's Videos folder.</param>
        /// <param name="recycle">Puts a file in the Recycle Bin.</param>
        public ScreenshotFinder(string game, IEnumerable<string> steam, string videos, Action<string> recycle)
        {
            _game = game;
            _steam = steam.Where(s => !string.IsNullOrEmpty(s)).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            _videos = videos;
            _recycle = recycle;
        }

        public List<Screenshot> Load()
        {
            var found = new List<Screenshot>();
            if (_game != null)
            {
                // Mods sometimes leave pictures of their own here, so the name has to be one that the game, ENB or ReShade gives.
                found.AddRange(PicturesIn(_game, ScreenshotSource.Game).Where(p => Regex.IsMatch(Path.GetFileName(p.Path), @"^(screenshot|enb.*\d{4}|fallout4[ _.-])", RegexOptions.IgnoreCase)));
            }
            foreach (string user in _steam.SelectMany(s => FoldersIn(Path.Combine(s, "userdata"))))
                found.AddRange(PicturesIn(Path.Combine(user, "760", "remote", GameOnSteam, "screenshots"), ScreenshotSource.Steam));
            if (!string.IsNullOrEmpty(_videos))
            {
                found.AddRange(PicturesIn(Path.Combine(_videos, "Fallout 4"), ScreenshotSource.Windows));
                found.AddRange(PicturesIn(Path.Combine(_videos, "Captures"), ScreenshotSource.Windows).Where(p => Regex.IsMatch(Path.GetFileName(p.Path), @"^fallout ?4\b", RegexOptions.IgnoreCase)));
            }
            return found.GroupBy(p => p.Path, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).OrderByDescending(p => p.Taken).ToList();
        }

        private static IEnumerable<string> FoldersIn(string folder)
        {
            return Directory.Exists(folder) ? Directory.GetDirectories(folder) : new string[0];
        }

        private static List<Screenshot> PicturesIn(string folder, ScreenshotSource source)
        {
            if (!Directory.Exists(folder))
                return new List<Screenshot>();
            return new DirectoryInfo(folder).GetFiles().Where(f => Endings.Contains(f.Extension.ToLowerInvariant()))
                .Select(f => new Screenshot { Path = f.FullName, Taken = f.LastWriteTime, Source = source, Size = f.Length }).ToList();
        }

        public void Delete(Screenshot screenshot)
        {
            if (!Endings.Contains(Path.GetExtension(screenshot.Path).ToLowerInvariant()))
                throw new ScreenshotsException("That isn't a picture.");
            if (File.Exists(screenshot.Path))
                _recycle(screenshot.Path);
            string small = Path.Combine(Path.GetDirectoryName(screenshot.Path), "thumbnails", Path.GetFileName(screenshot.Path));
            if (screenshot.Source == ScreenshotSource.Steam && !File.Exists(screenshot.Path) && File.Exists(small))
                _recycle(small); // Steam's own small copy.
        }
    }
}
