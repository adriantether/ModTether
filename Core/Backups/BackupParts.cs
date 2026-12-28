using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Backups
{
    /// <summary>Where things are on this PC. Any of them can be null.</summary>
    public class BackupPlaces
    {
        public string GameFolder, ModFolder, SavesFolder, PluginFolder, RigFolder, ThemeFolder;

        public static BackupPlaces OnThisPc(string gameFolder, string modFolder)
        {
            return new BackupPlaces
            {
                GameFolder = gameFolder,
                ModFolder = modFolder,
                SavesFolder = GameConfig.DefaultFolder(),
                PluginFolder = Path.GetDirectoryName(PluginList.DefaultPath()),
                RigFolder = SettingsSetup.DefaultFolder(),
                ThemeFolder = Path.Combine(AppContext.BaseDirectory, "Themes")
            };
        }
    }

    /// <summary>
    /// The list of what can be backed up. To add something, add a part here: the page shows it, and backing up and restoring it
    /// need nothing else. A part's Id and its sources' names are used inside the backups, so don't change those later on.
    /// </summary>
    public static class BackupParts
    {
        public const string Saves = "saves", Plugins = "plugins", Data = "data", Game = "game", Rigs = "rigs", Downloads = "downloads";

        // What comes with the game in its Data folder. Steam can download these again.
        private static readonly string[] OfficialStarts =
        {
            "Fallout4 - ", "Fallout4.", "DLCRobot", "DLCworkshop0", "DLCCoast", "DLCNukaWorld", "DLCUltraHighResolution"
        };
        private static readonly string[] OfficialTypes = { ".ba2", ".esm", ".cdx" };

        public static List<BackupPart> Create(BackupPlaces places)
        {
            string game = places.GameFolder;
            string mods = places.ModFolder;
            string records = ModEngine.WorkFolderName;
            var parts = new List<BackupPart>
            {
                new BackupPart(Saves, "Saved games and settings", "Documents\\My Games\\Fallout4: your saves, and the game's settings files.",
                    new BackupSource("Saves and settings", places.SavesFolder)),
                new BackupPart(Plugins, "Plugin list", "Which plugins are switched on, and the order they load in.",
                    new BackupSource("Plugin list", places.PluginFolder)),
                // The app's records of what it installed have to match what is in Data, so they go together.
                new BackupPart(Data, "Installed mods", "The game's Data folder, and ModTether's records of what it installed.",
                    new BackupSource("Data", Inside(game, "Data")) { IsOfficial = IsOfficial, Skips = file => IsIn(file, mods) },
                    new BackupSource(records, Inside(game, records)) { Skips = file => file.Path.StartsWith("Temp/", StringComparison.OrdinalIgnoreCase) })
                    { IsExact = true },
                new BackupPart(Game, "Main game folder", "F4SE, ENB and anything else next to Fallout4.exe.",
                    new BackupSource("Game folder", game)
                    {
                        Skips = file => file.Path.StartsWith("Data/", StringComparison.OrdinalIgnoreCase)
                            || file.Path.StartsWith(records + "/", StringComparison.OrdinalIgnoreCase) || IsIn(file, mods)
                    }) { IsExact = true },
                new BackupPart(Rigs, "Rigs and themes", "Your saved rigs, and the themes you've imported.",
                    new BackupSource("Rigs", places.RigFolder), new BackupSource("Themes", places.ThemeFolder)),
                new BackupPart(Downloads, "Downloaded mods", "Your mod folder, with the original .7z, .zip and .rar files.",
                    new BackupSource("Downloaded mods", mods)) { IsOptional = true }
            };
            return parts;
        }

        private static string Inside(string folder, string name)
        {
            return string.IsNullOrEmpty(folder) ? null : Path.Combine(folder, name);
        }

        /// <summary>For a mod folder that somebody keeps inside the game's folder. It is a part of its own.</summary>
        private static bool IsIn(BackupFile file, string folder)
        {
            return !string.IsNullOrEmpty(folder) && FileCopier.IsInside(file.FullPath, folder);
        }

        internal static bool IsOfficial(BackupFile file)
        {
            if (file.Path.StartsWith("Video/", StringComparison.OrdinalIgnoreCase))
                return file.Path.EndsWith(".bk2", StringComparison.OrdinalIgnoreCase);
            return !file.Path.Contains("/")
                && OfficialTypes.Any(t => file.Path.EndsWith(t, StringComparison.OrdinalIgnoreCase))
                && OfficialStarts.Any(s => file.Path.StartsWith(s, StringComparison.OrdinalIgnoreCase));
        }
    }
}
