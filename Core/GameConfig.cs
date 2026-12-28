using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ModTether.Core
{
    /// <summary>Where one value lives in the game's ini files.</summary>
    public class IniKey
    {
        public IniKey(bool inPrefs, string section, string name, string standard)
        {
            InPrefs = inPrefs;
            Section = section;
            Name = name;
            Standard = standard;
        }

        /// <summary>
        /// The game reads each value from one of two places. Those in Fallout4Prefs.ini win from there. The rest come from
        /// Fallout4.ini, unless Fallout4Custom.ini has them too, in which case Custom wins.
        /// </summary>
        public bool InPrefs { get; private set; }
        public string Section { get; private set; }
        public string Name { get; private set; }
        /// <summary>What the game uses if the value isn't in any file.</summary>
        public string Standard { get; private set; }

        /// <summary>How the value is named in a saved setup.</summary>
        public string Id
        {
            get { return Section + "/" + Name; }
        }
    }

    /// <summary>
    /// The three ini files in Documents\My Games\Fallout4 of whoever is logged in, with a backup before every save.
    /// </summary>
    public class GameConfig
    {
        private const string OriginalName = "Original";
        private const string DateFormat = "yyyy-MM-dd HH.mm.ss";
        private const int BackupsToKeep = 20;

        public GameConfig(string folder)
        {
            Folder = folder;
            Main = new IniFile(Path.Combine(folder, "Fallout4.ini"));
            Prefs = new IniFile(Path.Combine(folder, "Fallout4Prefs.ini"));
            Custom = new IniFile(Path.Combine(folder, "Fallout4Custom.ini"));
        }

        public string Folder { get; private set; }
        public IniFile Main { get; private set; }
        public IniFile Prefs { get; private set; }
        public IniFile Custom { get; private set; }

        /// <summary>
        /// Windows says where the logged-in user's Documents folder is. That's safer than putting their name into
        /// C:\Users\...\Documents, as it is still right if they moved it to another drive or into OneDrive.
        /// </summary>
        public static string DefaultFolder()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Fallout4");
        }

        public IEnumerable<IniFile> Files
        {
            get { return new[] { Main, Prefs, Custom }; }
        }

        /// <summary>False until the game has been started once, which is when it makes its files.</summary>
        public bool Exists
        {
            get { return File.Exists(Prefs.FilePath) || File.Exists(Main.FilePath); }
        }

        public bool IsChanged
        {
            get { return Files.Any(f => f.IsChanged); }
        }

        public bool ChangedOutside
        {
            get { return Files.Any(f => f.ChangedOutside()); }
        }

        internal string BackupFolder
        {
            get { return Path.Combine(Folder, "FO4ModManager backups"); }
        }

        // ---------------------------------------------------------------- values

        /// <summary>The value the game will use, including changes that haven't been saved yet.</summary>
        public string Get(IniKey key)
        {
            return key.InPrefs
                ? Prefs.Get(key.Section, key.Name) ?? Custom.Get(key.Section, key.Name) ?? Main.Get(key.Section, key.Name) ?? key.Standard
                : Custom.Get(key.Section, key.Name) ?? Main.Get(key.Section, key.Name) ?? key.Standard;
        }

        public string GetSaved(IniKey key)
        {
            return key.InPrefs
                ? Prefs.GetSaved(key.Section, key.Name) ?? Custom.GetSaved(key.Section, key.Name) ?? Main.GetSaved(key.Section, key.Name) ?? key.Standard
                : Custom.GetSaved(key.Section, key.Name) ?? Main.GetSaved(key.Section, key.Name) ?? key.Standard;
        }

        /// <summary>Puts the value in the file that the game listens to for it. Nothing is written until Save.</summary>
        public void Set(IniKey key, string value)
        {
            if (SameValue(Get(key), value))
                return;
            if (key.Name.StartsWith("f", StringComparison.Ordinal) && TryNumber(value, out double number))
                value = number.ToString("0.0000", CultureInfo.InvariantCulture); // The way the game writes them.
            (key.InPrefs ? Prefs : Custom).Set(key.Section, key.Name, value);
        }

        /// <summary>"1" and "1.0000" are the same to the game.</summary>
        public static bool SameValue(string a, string b)
        {
            if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
                return true;
            return TryNumber(a, out double x) && TryNumber(b, out double y) && Math.Abs(x - y) < 0.00005;
        }

        /// <summary>Always with a full stop, whatever the language Windows is set to.</summary>
        public static bool TryNumber(string text, out double number)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
                && !double.IsNaN(number) && !double.IsInfinity(number);
        }

        // ---------------------------------------------------------------- saving and backups

        public void Reload()
        {
            foreach (IniFile file in Files)
                file.Reload();
        }

        public void Save()
        {
            KeepOriginal();
            MakeBackup();
            foreach (IniFile file in Files.Where(f => f.IsChanged))
                file.Save();
        }

        /// <summary>Copies the files as they are now, once only, so there is always a way back to the start.</summary>
        public void KeepOriginal()
        {
            string folder = Path.Combine(BackupFolder, OriginalName);
            if (Exists && !Directory.Exists(folder))
                CopyFiles(folder);
        }

        public bool HasOriginal
        {
            get { return Directory.Exists(Path.Combine(BackupFolder, OriginalName)); }
        }

        /// <summary>When the last save that can be undone was made, or null if there isn't one.</summary>
        public DateTime? LastSave
        {
            get
            {
                string newest = Backups().LastOrDefault();
                return newest == null ? (DateTime?)null : DateOf(newest);
            }
        }

        /// <summary>Puts the files back to how they were before the last save. Can be repeated to go further back.</summary>
        public void UndoLastSave()
        {
            string newest = Backups().LastOrDefault();
            if (newest == null)
                return;
            PutBack(newest);
            Directory.Delete(newest, true);
        }

        /// <summary>Puts all three files back to how they were before the tool was first used. This can be undone too.</summary>
        public void RestoreOriginal()
        {
            MakeBackup();
            PutBack(Path.Combine(BackupFolder, OriginalName));
        }

        private void MakeBackup()
        {
            DateTime now = DateTime.Now;
            // Two saves within a second still need a folder each, in the right order.
            while (Directory.Exists(Path.Combine(BackupFolder, now.ToString(DateFormat, CultureInfo.InvariantCulture))))
                now = now.AddSeconds(1);
            CopyFiles(Path.Combine(BackupFolder, now.ToString(DateFormat, CultureInfo.InvariantCulture)));
            List<string> all = Backups();
            foreach (string old in all.Take(all.Count - BackupsToKeep))
                Directory.Delete(old, true);
        }

        private void CopyFiles(string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (IniFile file in Files.Where(f => File.Exists(f.FilePath)))
            {
                string copy = Path.Combine(folder, file.Name);
                File.Copy(file.FilePath, copy);
                File.SetAttributes(copy, FileAttributes.Normal); // A read-only copy couldn't be tidied away later.
            }
        }

        private void PutBack(string folder)
        {
            foreach (IniFile file in Files)
            {
                string copy = Path.Combine(folder, file.Name);
                FileAttributes before = File.Exists(file.FilePath) ? File.GetAttributes(file.FilePath) : FileAttributes.Normal;
                if (File.Exists(file.FilePath))
                    File.SetAttributes(file.FilePath, before & ~FileAttributes.ReadOnly);
                if (File.Exists(copy))
                {
                    File.Copy(copy, file.FilePath, true);
                    File.SetAttributes(file.FilePath, before);
                }
                else if (File.Exists(file.FilePath))
                    File.Delete(file.FilePath); // It didn't exist at the time.
            }
            Reload();
        }

        /// <summary>Oldest first. Only folders named by date, so nothing else put in there is ever touched.</summary>
        private List<string> Backups()
        {
            if (!Directory.Exists(BackupFolder))
                return new List<string>();
            return Directory.GetDirectories(BackupFolder).Where(d => DateOf(d) != null).OrderBy(d => DateOf(d)).ToList();
        }

        private static DateTime? DateOf(string folder)
        {
            return DateTime.TryParseExact(Path.GetFileName(folder), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                ? date : (DateTime?)null;
        }
    }
}
