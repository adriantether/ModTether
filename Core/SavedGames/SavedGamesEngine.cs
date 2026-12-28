using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.SavedGames
{
    /// <summary>Finds the saves. SaveReader reads them.</summary>
    internal class SavedGamesEngine : ISavedGames
    {
        private const string Usual = "Saves";

        private readonly string _settings;
        private readonly Action<string> _recycle;

        /// <param name="settingsFolder">Documents\My Games\Fallout4.</param>
        /// <param name="recycle">Puts a file in the Recycle Bin.</param>
        public SavedGamesEngine(string settingsFolder, Action<string> recycle)
        {
            _settings = settingsFolder;
            _recycle = recycle;
        }

        public List<SaveFolder> FindFolders()
        {
            string games = FolderInUse();
            string usual = Path.GetFullPath(Path.Combine(_settings, Usual));
            var others = new List<string> { usual };
            if (Directory.Exists(usual))
                others.AddRange(Directory.GetDirectories(usual));
            return new[] { new SaveFolder { Path = games, Name = "The game's saves", IsTheGames = true, Count = FilesIn(games).Length } }
                .Concat(others.Where(f => !f.Equals(games, StringComparison.OrdinalIgnoreCase))
                    .Select(f => new SaveFolder { Path = f, Name = Path.GetFileName(f), Count = FilesIn(f).Length }).Where(f => f.Count > 0)).ToList();
        }

        /// <summary>Mod managers can point the game to another folder, with a line in its settings.</summary>
        private string FolderInUse()
        {
            string set = new[] { "Fallout4Custom.ini", "Fallout4.ini" }.Select(f => ReadSetting(Path.Combine(_settings, f))).FirstOrDefault(v => !string.IsNullOrEmpty(v));
            string path = (set ?? Usual).Replace('\\', Path.DirectorySeparatorChar).Trim(Path.DirectorySeparatorChar, ' ', '"');
            return Path.GetFullPath(Path.Combine(_settings, path == "" ? Usual : path));
        }

        private static string ReadSetting(string ini)
        {
            if (!File.Exists(ini))
                return null;
            string section = "";
            foreach (string line in File.ReadAllLines(ini).Select(l => l.Trim()))
            {
                int equals = line.IndexOf('=');
                if (line.StartsWith("["))
                    section = line;
                else if (section.Equals("[General]", StringComparison.OrdinalIgnoreCase) && equals > 0 && line.Substring(0, equals).Trim().Equals("SLocalSavePath", StringComparison.OrdinalIgnoreCase))
                    return line.Substring(equals + 1).Trim();
            }
            return null;
        }

        private static string[] FilesIn(string folder)
        {
            // The ending is checked again, as Windows also finds longer ones such as .fosbackup.
            return Directory.Exists(folder) ? Directory.GetFiles(folder, "*.fos").Where(f => f.EndsWith(".fos", StringComparison.OrdinalIgnoreCase)).ToArray() : new string[0];
        }

        public List<SavedGame> Load(SaveFolder folder)
        {
            return FilesIn(folder.Path).Select(SaveReader.Read).OrderByDescending(s => s.Saved).ToList();
        }

        public SavePicture ReadPicture(SavedGame save)
        {
            return SaveReader.ReadPicture(save);
        }

        public void Delete(SavedGame save)
        {
            if (!save.Path.EndsWith(".fos", StringComparison.OrdinalIgnoreCase))
                throw new SavedGamesException("That isn't a save.");
            if (File.Exists(save.Path))
                _recycle(save.Path);
            string beside = Path.ChangeExtension(save.Path, ".f4se");
            if (!File.Exists(save.Path) && File.Exists(beside)) // Never without the save itself.
                _recycle(beside);
        }

        public int CopyToGame(List<SavedGame> saves)
        {
            string folder = FolderInUse();
            Directory.CreateDirectory(folder);
            return saves.Count(s => CopyOne(s, folder));
        }

        /// <summary>False if the same save is there already.</summary>
        private static bool CopyOne(SavedGame save, string folder)
        {
            string name = Path.GetFileNameWithoutExtension(save.Path);
            string target = Path.Combine(folder, name + ".fos");
            for (int number = 2; File.Exists(target); number++)
            {
                if (IsSame(save.Path, target))
                    return false;
                target = Path.Combine(folder, name + " (" + number + ").fos"); // Another save with that name. The game doesn't mind what a save is called.
            }
            string beside = Path.ChangeExtension(save.Path, ".f4se");
            if (File.Exists(beside))
                File.Copy(beside, Path.ChangeExtension(target, ".f4se"), true); // First, so that the game never sees the save without it.
            string unfinished = target + ".unfinished";
            try
            {
                File.Copy(save.Path, unfinished, true);
                File.Move(unfinished, target);
            }
            finally
            {
                File.Delete(unfinished);
            }
            return true;
        }

        private static bool IsSame(string one, string other)
        {
            using (var a = new FileStream(one, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var b = new FileStream(other, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                if (a.Length != b.Length)
                    return false;
                var left = new BufferedStream(a, 1 << 16);
                var right = new BufferedStream(b, 1 << 16);
                int next;
                while ((next = left.ReadByte()) >= 0)
                {
                    if (next != right.ReadByte())
                        return false;
                }
                return true;
            }
        }
    }
}
