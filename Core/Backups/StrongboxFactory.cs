using System;
using System.IO;

namespace ModTether.Core.Backups
{
    /// <summary>
    /// The one place that decides which engine the app uses and what it is given. To try out another engine, return it from here.
    /// </summary>
    public static class StrongboxFactory
    {
        /// <param name="gameFolder">Null if Fallout 4 hasn't been found, which leaves its own folders out.</param>
        /// <param name="modFolder">Where the downloaded mods are, or null.</param>
        public static IStrongbox Create(string gameFolder, string modFolder)
        {
            return new StrongboxEngine(BackupParts.Create(BackupPlaces.OnThisPc(gameFolder, modFolder)), new BackupLog(BackupLog.DefaultPath()));
        }

        /// <summary>For tests, which mustn't go near the real folders.</summary>
        internal static IStrongbox Create(BackupPlaces places, string logPath)
        {
            return new StrongboxEngine(BackupParts.Create(places), new BackupLog(logPath));
        }

        /// <summary>A good place for the backups: the drive with the most room, other than the game's if there is a choice.</summary>
        public static string SuggestFolder(string gameFolder)
        {
            const long enough = 20L * 1024 * 1024 * 1024;
            string gameDrive = string.IsNullOrEmpty(gameFolder) ? "" : Path.GetPathRoot(Path.GetFullPath(gameFolder));
            string best = null;
            long most = -1;
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (drive.DriveType != DriveType.Fixed || !drive.IsReady)
                        continue;
                    long room = drive.AvailableFreeSpace;
                    // The game's own drive only wins if no other has a sensible amount of room.
                    if (drive.Name.Equals(gameDrive, StringComparison.OrdinalIgnoreCase))
                        room = Math.Min(room, enough);
                    if (room <= most)
                        continue;
                    most = room;
                    best = drive.Name;
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
            return Path.Combine(best ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ModTether backups");
        }
    }
}
