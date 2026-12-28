using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ModTether.Core.Backups
{
    public class BackupLogEntry
    {
        public string Id { get; set; }
        public string Fingerprint { get; set; }
        public DateTime When { get; set; }
        public string Folder { get; set; }
        /// <summary>What happened to it, oldest first.</summary>
        public List<string> Events { get; set; } = new List<string>();
    }

    /// <summary>
    /// The record of every backup made on this PC, kept apart from the backups themselves. A backup that was swapped or changed no
    /// longer has the fingerprint that is in here.
    /// </summary>
    internal class BackupLog
    {
        private readonly string _path;

        public BackupLog(string path)
        {
            _path = path;
        }

        /// <summary>In the user's own app data, so that every copy of the app on this PC shares it.</summary>
        public static string DefaultPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ModTether", "strongbox-log.json");
        }

        public BackupMatch Match(Backup backup)
        {
            BackupLogEntry entry = Read().LastOrDefault(e => e.Id == backup.Id);
            return entry == null ? BackupMatch.NotLogged
                : entry.Fingerprint == backup.Fingerprint ? BackupMatch.Same : BackupMatch.Different;
        }

        public void Add(Backup backup)
        {
            List<BackupLogEntry> entries = Read();
            entries.Add(new BackupLogEntry { Id = backup.Id, Fingerprint = backup.Fingerprint, When = backup.When, Folder = backup.Folder,
                Events = { Line("Made: " + backup.Files + " files, " + backup.Reason) } });
            JsonStore.Save(_path, entries);
        }

        /// <summary>Notes something that happened. Not being able to is no reason to stop.</summary>
        public void Note(Backup backup, string what)
        {
            try
            {
                List<BackupLogEntry> entries = Read();
                BackupLogEntry entry = entries.LastOrDefault(e => e.Id == backup.Id);
                if (entry == null)
                    return;
                entry.Events.Add(Line(what));
                JsonStore.Save(_path, entries);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
            }
        }

        private static string Line(string what)
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + what;
        }

        private List<BackupLogEntry> Read()
        {
            if (!File.Exists(_path))
                return new List<BackupLogEntry>();
            try
            {
                return (JsonStore.Load<List<BackupLogEntry>>(_path) ?? new List<BackupLogEntry>()).Where(e => e?.Id != null).ToList();
            }
            catch (JsonException)
            {
                // Damaged. The backups themselves are fine, and count as not logged from now on.
                File.Copy(_path, Path.ChangeExtension(_path, ".unreadable.json"), true);
                File.Delete(_path);
                return new List<BackupLogEntry>();
            }
        }
    }
}
