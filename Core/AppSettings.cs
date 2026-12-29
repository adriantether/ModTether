using System;
using System.Collections.Generic;
using System.IO;

namespace ModTether.Core
{
    /// <summary>Everything the app remembers between runs, apart from the mods themselves. Kept in appsettings.json, next to the program.</summary>
    public class AppSettings
    {
        public string ModFolder { get; set; }
        public string SteamFolder { get; set; }
        public string SevenZipPath { get; set; }
        /// <summary>Where modpacks are exported to and imported from.</summary>
        public string ModpackFolder { get; set; }
        public string Theme { get; set; } = "Scrapyard";
        /// <summary>The rig that was switched to last, which decides whose modpack comes out at the next switch.</summary>
        public string Rig { get; set; }
        /// <summary>Where Strongbox keeps the backups. Null until it has been opened.</summary>
        public string BackupFolder { get; set; }
        /// <summary>The Ids of the parts that are ticked. Null for the usual ones.</summary>
        public List<string> BackupParts { get; set; }
        /// <summary>Back up the files that came with the game as well.</summary>
        public bool BackupEverything { get; set; }
        /// <summary>How often to offer a backup, in days. 0 for never.</summary>
        public int BackupEveryDays { get; set; }
        /// <summary>How many to keep. 0 for all of them.</summary>
        public int BackupsToKeep { get; set; } = 5;
        /// <summary>How many times someone without a backup has been asked to make one. It stops at 2.</summary>
        public int BackupOffers { get; set; }
        /// <summary>The last day that a due backup was turned down, so it isn't asked again until the next.</summary>
        public DateTime BackupRefusedOn { get; set; }
        /// <summary>Ask first if a download is over DownloadLimit, which is in megabytes.</summary>
        public bool WarnAboutDownloads { get; set; } = true;
        public int DownloadLimit { get; set; } = 5;
        /// <summary>Offer to take over the Mod Manager Download buttons of the Nexus site. Off once the user has said no.</summary>
        public bool OfferSiteLinks { get; set; } = true;
        /// <summary>The main window's place on the screen. A width of 0 means it hasn't been saved yet.</summary>
        public int WindowLeft { get; set; }
        public int WindowTop { get; set; }
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }
        public bool WindowMaximised { get; set; }
        public int ListWidth { get; set; }

        /// <summary>Null until the first run with this version.</summary>
        public List<CategoryInfo> Categories { get; set; }
        public bool HideEmptyCategories { get; set; }
        /// <summary>Only read, from settings saved by earlier versions.</summary>
        public List<string> CustomCategories { get; set; } = new List<string>();

        public static string DefaultModpackFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Fallout 4 Modpacks");
        }

        /// <summary>The settings file, in the same folder as the program.</summary>
        public static string FilePath()
        {
            return Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        }

        /// <summary>
        /// Where earlier versions kept the settings, from before the app was called ModTether. Still used when Windows won't let the app write to its own folder,
        /// which is the case under Program Files.
        /// </summary>
        public static string FallbackPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Fallout4ModManager", "settings.json");
        }

        /// <summary>Reads whichever file was saved last, so settings from earlier versions are carried over.</summary>
        public static AppSettings Load()
        {
            string first = FilePath();
            string second = FallbackPath();
            // A file that isn't there counts as very old.
            if (File.GetLastWriteTimeUtc(second) > File.GetLastWriteTimeUtc(first))
                (first, second) = (second, first);
            return Read(first) ?? Read(second) ?? new AppSettings();
        }

        private static AppSettings Read(string path)
        {
            if (!File.Exists(path))
                return null;
            try
            {
                return JsonStore.Load<AppSettings>(path);
            }
            catch (Exception)
            {
                // Not worth refusing to open for. Most likely a slip while editing it by hand, so keep a copy to put right.
                try
                {
                    File.Copy(path, Path.ChangeExtension(path, ".unreadable.json"), true);
                }
                catch (Exception)
                {
                }
                return null;
            }
        }

        public void Save()
        {
            try
            {
                JsonStore.Save(FilePath(), this);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
            {
                JsonStore.Save(FallbackPath(), this);
            }
        }
    }
}
