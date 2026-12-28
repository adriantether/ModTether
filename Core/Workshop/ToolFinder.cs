using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>Finds tools on this PC. It only looks at names of files, and never starts anything.</summary>
    internal class ToolFinder
    {
        private const int DeepestFolder = 5;

        private readonly WorkshopPlaces _places;

        public ToolFinder(WorkshopPlaces places)
        {
            _places = places;
        }

        /// <summary>Looks where the tool is usually put. Null if it isn't there.</summary>
        public string Find(ToolInfo tool)
        {
            List<string> folders = tool.Places.SelectMany(Expand).ToList();
            // The best name first, wherever it is, so that a 64-bit program is preferred to a 32-bit one elsewhere.
            return tool.Files.SelectMany(file => folders.Select(folder => Path.Combine(folder, file))).Where(File.Exists).Select(Path.GetFullPath).FirstOrDefault();
        }

        /// <summary>Looks in a folder that the user chose, and the ones inside it.</summary>
        public Dictionary<ToolInfo, string> Search(string folder, IEnumerable<ToolInfo> tools)
        {
            var found = new Dictionary<ToolInfo, string>();
            List<ToolInfo> wanted = tools.Where(t => !t.IsAddOn).ToList();
            var waiting = new Queue<KeyValuePair<string, int>>();
            waiting.Enqueue(new KeyValuePair<string, int>(folder, 0));
            while (waiting.Count > 0 && found.Count < wanted.Count)
            {
                KeyValuePair<string, int> next = waiting.Dequeue();
                foreach (ToolInfo tool in wanted.Where(t => !found.ContainsKey(t)))
                {
                    string path = tool.Files.Select(f => Path.Combine(next.Key, f)).FirstOrDefault(File.Exists);
                    if (path != null)
                        found[tool] = path;
                }
                if (next.Value >= DeepestFolder)
                    continue;
                foreach (string inside in FoldersIn(next.Key))
                    waiting.Enqueue(new KeyValuePair<string, int>(inside, next.Value + 1));
            }
            return found;
        }

        private IEnumerable<string> Expand(string place)
        {
            if (place.StartsWith("{game}"))
                return _places.GameFolder == null ? Enumerable.Empty<string>() : Fill(_places.GameFolder, place.Substring(6));
            if (place.StartsWith("{programs}"))
                return _places.ProgramFolders.SelectMany(p => Fill(p, place.Substring(10)));
            if (place.StartsWith("{roaming}"))
                return Fill(_places.Roaming, place.Substring(9));
            return Fill(_places.Local, place.Substring(7)); // {local}
        }

        /// <summary>Follows a place from a folder. For a * the last by name comes first, as that is usually the newest version.</summary>
        private static IEnumerable<string> Fill(string folder, string rest)
        {
            IEnumerable<string> folders = new[] { folder };
            foreach (string part in rest.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries))
            {
                folders = part == "*"
                    ? folders.SelectMany(f => FoldersIn(f).OrderByDescending(n => n, StringComparer.OrdinalIgnoreCase)).ToList()
                    : folders.Select(f => Path.Combine(f, part)).ToList();
            }
            return folders;
        }

        private static string[] FoldersIn(string folder)
        {
            try
            {
                return Directory.GetDirectories(folder).Where(f => (File.GetAttributes(f) & FileAttributes.ReparsePoint) == 0).ToArray();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return new string[0];
            }
        }

        // ---------------------------------------------------------------- the Creation Kit's version

        /// <summary>
        /// The game changed a lot with version 1.10.980 in 2024, and each side of that has its own Creation Kit. Null if they go
        /// together, or if either version can't be read.
        /// </summary>
        public string CheckKit(string kit)
        {
            Version own = ReadVersion(kit);
            Version game = _places.GameFolder == null ? null : ReadVersion(Path.Combine(_places.GameFolder, "Fallout4.exe"));
            if (own == null || game == null || IsAfterChange(own) == IsAfterChange(game))
                return null;
            return "It is version " + own.ToString(3) + ", and your game is " + game.ToString(3) + ". " + (IsAfterChange(own)
                ? "Mods you save with it may not work in a game as old as yours." : "It may not be able to open the files of a game as new as yours.");
        }

        private static bool IsAfterChange(Version version)
        {
            return version >= new Version(1, 10, 900);
        }

        private static Version ReadVersion(string path)
        {
            try
            {
                FileVersionInfo info = FileVersionInfo.GetVersionInfo(path);
                return info.FileMajorPart == 0 ? null : new Version(info.FileMajorPart, info.FileMinorPart, info.FileBuildPart);
            }
            catch (IOException)
            {
                return null;
            }
        }
    }
}
