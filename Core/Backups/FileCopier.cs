using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace ModTether.Core.Backups
{
    /// <summary>Copies files, checks the copies, and shares ones that haven't changed.</summary>
    internal static class FileCopier
    {
        private const int BufferSize = 1024 * 1024;
        private static readonly uint[] Table = CreateTable();

        /// <summary>Copies a file and reads the copy back to check it. Returns its CRC.</summary>
        /// <param name="copied">Told how many bytes were done each time.</param>
        public static string Copy(string from, string to, DateTime changed, Action<long> copied, WorkControl work)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            for (int attempt = 1; ; attempt++)
            {
                uint crc = 0xFFFFFFFFu;
                long size = 0;
                var buffer = new byte[BufferSize];
                using (FileStream source = Open(from))
                using (FileStream target = Patiently(() => new FileStream(to, FileMode.Create, FileAccess.Write, FileShare.None)))
                {
                    int read;
                    while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        work.Check();
                        target.Write(buffer, 0, read);
                        crc = Add(crc, buffer, read);
                        size += read;
                        copied?.Invoke(read);
                    }
                }
                Patiently(() => File.SetLastWriteTimeUtc(to, changed));
                string expected = Finish(crc);
                if (new FileInfo(to).Length == size && Crc(to, null, work) == expected)
                    return expected;
                copied?.Invoke(-size);
                if (attempt == 2)
                    throw new IOException("The copy didn't come out the same as the original, twice. The drive may be failing.");
            }
        }

        public static string Crc(string path, Action<long> done, WorkControl work)
        {
            uint crc = 0xFFFFFFFFu;
            var buffer = new byte[BufferSize];
            using (FileStream stream = Open(path))
            {
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    work.Check();
                    crc = Add(crc, buffer, read);
                    done?.Invoke(read);
                }
            }
            return Finish(crc);
        }

        private static FileStream Open(string path)
        {
            return Patiently(() => new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 4096, FileOptions.SequentialScan));
        }

        /// <summary>For the last step of a long job, which shouldn't be lost for want of a little waiting. About half a minute.</summary>
        public const int VeryPatient = 16000;

        /// <summary>
        /// Tries again for a couple of seconds if a file is in use. Virus scanners and the like often hold on to one for a moment
        /// just after it was written.
        /// </summary>
        /// <param name="longest">The longest wait between two tries, in milliseconds. The waits double each time.</param>
        public static T Patiently<T>(Func<T> action, int longest = 1000)
        {
            for (int wait = 50; ; wait *= 2)
            {
                try
                {
                    return action();
                }
                catch (Exception ex) when (wait <= longest && (ex is IOException || ex is UnauthorizedAccessException)
                    && !(ex is FileNotFoundException) && !(ex is DirectoryNotFoundException) && !(ex is PathTooLongException) && !IsFull(ex))
                {
                    Thread.Sleep(wait);
                }
            }
        }

        public static void Patiently(Action action, int longest = 1000)
        {
            Patiently(() =>
            {
                action();
                return true;
            }, longest);
        }

        private static uint Add(uint crc, byte[] buffer, int count)
        {
            for (int i = 0; i < count; i++)
                crc = (crc >> 8) ^ Table[(crc ^ buffer[i]) & 0xFF];
            return crc;
        }

        private static string Finish(uint crc)
        {
            return (crc ^ 0xFFFFFFFFu).ToString("X8");
        }

        private static uint[] CreateTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint value = i;
                for (int bit = 0; bit < 8; bit++)
                    value = (value & 1) != 0 ? (value >> 1) ^ 0xEDB88320u : value >> 1;
                table[i] = value;
            }
            return table;
        }

        // ---------------------------------------------------------------- sharing

        /// <summary>
        /// Gives a file in an earlier backup a second place in the new one, which takes no room. Each backup is still a complete
        /// folder, and deleting one leaves the other alone. False if the drive can't do that, so copy instead.
        /// </summary>
        /// <remarks>Only ever between backups. The game's files change, and a shared file would change with them.</remarks>
        public static bool Share(string existing, string to)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            try
            {
                return Linker(to, existing);
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                return false;
            }
        }

        /// <summary>Tests replace this, as they don't run on Windows.</summary>
        internal static Func<string, string, bool> Linker = (to, existing) => CreateHardLink(Long(to), Long(existing), IntPtr.Zero);

        /// <summary>Windows needs this in front of a path of 260 letters or more.</summary>
        private static string Long(string path)
        {
            path = Path.GetFullPath(path);
            if (path.Length < 250 || path.StartsWith(@"\\?\", StringComparison.Ordinal))
                return path;
            return path.StartsWith(@"\\", StringComparison.Ordinal) ? @"\\?\UNC\" + path.Substring(2) : @"\\?\" + path;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateHardLinkW", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CreateHardLink(string to, string existing, IntPtr security);

        // ---------------------------------------------------------------- folders

        /// <summary>The end of the name of the folder that a restore works in. It is never part of a backup.</summary>
        public const string UndoEnding = ".strongbox-undo";

        /// <summary>Every file in a folder. Links to other folders aren't followed, as they could go round in circles.</summary>
        public static List<BackupFile> Files(string folder, List<string> problems, WorkControl work)
        {
            var files = new List<BackupFile>();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return files;
            string root = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var waiting = new Stack<DirectoryInfo>();
            waiting.Push(new DirectoryInfo(root));
            while (waiting.Count > 0)
            {
                work.Check();
                DirectoryInfo at = waiting.Pop();
                try
                {
                    foreach (FileSystemInfo item in at.GetFileSystemInfos())
                    {
                        if (item is FileInfo file)
                        {
                            files.Add(new BackupFile
                            {
                                FullPath = file.FullName, Path = file.FullName.Substring(root.Length).Replace('\\', '/'),
                                Size = file.Length, Changed = file.LastWriteTimeUtc
                            });
                        }
                        else if ((item.Attributes & FileAttributes.ReparsePoint) == 0
                            && !item.Name.EndsWith(UndoEnding, StringComparison.OrdinalIgnoreCase))
                            waiting.Push((DirectoryInfo)item);
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    problems?.Add(at.FullName + ": " + ex.Message);
                }
            }
            return files;
        }

        /// <summary>The same size, and the same time to within what every kind of drive can store.</summary>
        public static bool LooksSame(long size, DateTime changed, long otherSize, DateTime otherChanged)
        {
            return size == otherSize && Math.Abs((changed - otherChanged).TotalSeconds) <= 2;
        }

        public static bool IsInside(string path, string folder)
        {
            string outer = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string inner = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            return inner.StartsWith(outer, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Deletes a file even if it is marked read-only.</summary>
        public static void Delete(string path)
        {
            FileAttributes attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReadOnly) != 0)
                File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
            Patiently(() => File.Delete(path));
        }

        /// <summary>Deletes a folder and all that's in it, even files marked read-only.</summary>
        /// <param name="mark">
        /// A file in it that says what state the folder is in, or null. It goes last, so the folder is never without it while there
        /// are still other files.
        /// </param>
        public static void DeleteFolder(string folder, string mark = null)
        {
            if (!Directory.Exists(folder))
                return;
            string last = mark == null ? null : Path.Combine(folder, mark);
            foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
            {
                if (file != last)
                    Delete(file);
            }
            if (last != null && File.Exists(last))
                Delete(last);
            Patiently(() => Directory.Delete(folder, true));
        }

        /// <summary>Moves a file, in place of any that is there.</summary>
        public static void Move(string from, string to)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(to));
            if (File.Exists(to))
                Delete(to);
            Patiently(() => File.Move(from, to));
        }

        public static void DeleteEmptyFolders(string folder, string upTo)
        {
            while (folder != null && IsInside(folder, upTo) && !IsInside(upTo, folder)
                && Directory.Exists(folder) && Directory.GetFileSystemEntries(folder).Length == 0)
            {
                Directory.Delete(folder);
                folder = Path.GetDirectoryName(folder);
            }
        }

        /// <summary>True for "there is not enough space on the disk".</summary>
        public static bool IsFull(Exception ex)
        {
            int code = ex.HResult & 0xFFFF;
            return ex is IOException && (code == 0x70 || code == 0x27 || code == 28); // 28 is Linux, for the tests.
        }
    }
}
