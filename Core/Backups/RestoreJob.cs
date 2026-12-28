using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core.Backups
{
    /// <summary>
    /// Changes the files in one folder so that all of it can be undone. Nothing is deleted: the files that were there are moved to
    /// a folder beside it until it is finished, and the new ones are listed. That is enough to undo it even after a power cut.
    /// Folders are never renamed, as Windows doesn't allow that while one is open in File Explorer.
    /// </summary>
    internal class RestoreJob
    {
        private const string DoneMark = "done.txt";
        private readonly string _target, _undo, _list;
        private bool _finished;

        public RestoreJob(string target)
        {
            _target = Path.GetFullPath(target).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            _undo = _target + FileCopier.UndoEnding;
            _list = Path.Combine(_undo, "added.txt");
        }

        private string Old
        {
            get { return Path.Combine(_undo, "old"); }
        }

        public bool IsUnfinished
        {
            get { return Directory.Exists(_undo) && !File.Exists(Path.Combine(_undo, DoneMark)); }
        }

        public void Begin()
        {
            FileCopier.DeleteFolder(_undo, DoneMark); // From an earlier one that finished, but couldn't clear up.
            Directory.CreateDirectory(Old);
        }

        /// <summary>Puts a file from the backup in place. It is copied and checked first, so the old one is only gone for a moment.</summary>
        public void PutBack(RestoreFile file, string path, Action<long> copied, WorkControl work)
        {
            string fresh = Path.Combine(_undo, "new", "file");
            if (FileCopier.Copy(file.From, fresh, file.Changed, copied, work) != file.Crc)
                throw new IOException("It isn't the same as when it was backed up.");
            string to = Path.Combine(_target, path);
            if (File.Exists(to))
                TakeOut(path);
            else
            {
                // Written down before the file is there, so there is never one that the list doesn't have.
                using (var list = new FileStream(_list, FileMode.Append, FileAccess.Write, FileShare.Read))
                {
                    byte[] line = Encoding.UTF8.GetBytes(path + "\n");
                    list.Write(line, 0, line.Length);
                    list.Flush(true);
                }
            }
            FileCopier.Move(fresh, to);
        }

        public void TakeOut(string path)
        {
            string from = Path.Combine(_target, path);
            string to = Path.Combine(Old, path);
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            FileCopier.Patiently(() => File.Move(from, to));
        }

        /// <summary>Marks it as done. This object can still undo it until CleanUp, in case another folder's job can't finish.</summary>
        public void Finish()
        {
            FileCopier.Patiently(() => File.WriteAllText(Path.Combine(_undo, DoneMark), "This restore is finished. The folder can be deleted."), FileCopier.VeryPatient);
            _finished = true;
        }

        /// <summary>Clears up afterwards. If that doesn't work, the next restore does it.</summary>
        public void CleanUp(IEnumerable<string> takenOut)
        {
            try
            {
                FileCopier.DeleteFolder(_undo, DoneMark);
                foreach (string path in takenOut)
                    FileCopier.DeleteEmptyFolders(Path.GetDirectoryName(Path.Combine(_target, path)), _target);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
            }
        }

        /// <summary>Puts everything back as it was at Begin. Can be repeated if it was cut short itself.</summary>
        public void Undo()
        {
            if (_finished)
            {
                FileCopier.Delete(Path.Combine(_undo, DoneMark));
                _finished = false;
            }
            if (!IsUnfinished)
                return;
            if (File.Exists(_list))
            {
                foreach (string path in File.ReadAllLines(_list, Encoding.UTF8).Where(l => l != ""))
                {
                    string added = Path.Combine(_target, path);
                    if (File.Exists(added))
                        FileCopier.Delete(added);
                    FileCopier.DeleteEmptyFolders(Path.GetDirectoryName(added), _target);
                }
            }
            foreach (BackupFile file in FileCopier.Files(Old, null, new WorkControl()))
            {
                var there = new FileInfo(Path.Combine(_target, file.Path));
                // A file that was in use may have been copied without the original going. That original is still right.
                if (there.Exists && FileCopier.LooksSame(file.Size, file.Changed, there.Length, there.LastWriteTimeUtc))
                    FileCopier.Delete(file.FullPath);
                else
                    FileCopier.Move(file.FullPath, there.FullName);
            }
            FileCopier.DeleteFolder(_undo);
        }
    }
}
