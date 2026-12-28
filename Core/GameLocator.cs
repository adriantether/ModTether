using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ModTether.Core
{
    /// <summary>Finds Steam, Fallout 4 and 7-Zip on this PC.</summary>
    public static class GameLocator
    {
        public const string GameExe = "Fallout4.exe";

        public static string FindSteam()
        {
            string[] candidates =
            {
                ReadRegistry(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath"),
                ReadRegistry(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath"),
                @"C:\Program Files (x86)\Steam"
            };
            foreach (string path in candidates)
            {
                if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                    return Path.GetFullPath(path);
            }
            return null;
        }

        /// <summary>
        /// Turns the folder the user picked into the Fallout 4 folder. Accepts the Steam folder, a Steam
        /// library on another drive, or the game folder itself. Returns null if the game isn't there.
        /// </summary>
        public static string ResolveGameFolder(string picked)
        {
            if (string.IsNullOrEmpty(picked) || !Directory.Exists(picked))
                return null;

            string direct = LookIn(picked);
            if (direct != null)
                return direct;

            // Steam lists its libraries on other drives in this file.
            string vdf = Path.Combine(picked, "steamapps", "libraryfolders.vdf");
            if (File.Exists(vdf))
            {
                foreach (Match match in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                {
                    string found = LookIn(match.Groups[1].Value.Replace(@"\\", @"\"));
                    if (found != null)
                        return found;
                }
            }
            return null;
        }

        private static string LookIn(string folder)
        {
            var candidates = new List<string>
            {
                folder,
                Path.Combine(folder, "Fallout 4"),
                Path.Combine(folder, "common", "Fallout 4"),
                Path.Combine(folder, "steamapps", "common", "Fallout 4")
            };
            return candidates.Find(c => File.Exists(Path.Combine(c, GameExe)));
        }

        public static string FindSevenZip()
        {
            string[] folders =
            {
                ReadRegistry(@"HKEY_LOCAL_MACHINE\SOFTWARE\7-Zip", "Path"),
                ReadRegistry(@"HKEY_CURRENT_USER\Software\7-Zip", "Path"),
                @"C:\Program Files\7-Zip",
                @"C:\Program Files (x86)\7-Zip"
            };
            foreach (string folder in folders)
            {
                if (!string.IsNullOrEmpty(folder) && File.Exists(Path.Combine(folder, "7z.exe")))
                    return Path.Combine(folder, "7z.exe");
            }
            return null;
        }

        /// <summary>The game's version, such as 1.11.240, or null if it can't be read.</summary>
        public static string GameVersion(string gameFolder)
        {
            try
            {
                FileVersionInfo info = FileVersionInfo.GetVersionInfo(Path.Combine(gameFolder, GameExe));
                if (info.FileMajorPart == 0)
                    return null;
                return info.FileMajorPart + "." + info.FileMinorPart + "." + info.FileBuildPart;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static bool IsGameRunning()
        {
            return Process.GetProcessesByName("Fallout4").Length > 0;
        }

        private static string ReadRegistry(string key, string value)
        {
            try
            {
                return Registry.GetValue(key, value, null) as string;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
