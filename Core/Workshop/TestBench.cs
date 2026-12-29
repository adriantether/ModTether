using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Keeps track of a project while it's in the game for testing: what was put in, and what was in the Data folder at the time. From that it
    /// can tell what the user changed or made there since, with FO4Edit, the Creation Kit or anything else, and bring it back to the project.
    /// Putting mods in the game and taking them out is the app's job, not the Workshop's.
    /// </summary>
    internal static class TestBench
    {
        private const string RecordFile = "test.json";
        public const string OldFolder = "Older versions";

        // What the tools and the game leave behind for themselves.
        private static readonly Regex NotOurs = new Regex(@"^(fo4edit|xedit|logs/|video/|f4se/plugins/.*\.log$)|\.(log|tmp|bak|dmp|unfinished)$", RegexOptions.IgnoreCase);

        /// <summary>Saved with the project for as long as it's in the game.</summary>
        internal class TestRecord
        {
            public DateTime Started { get; set; }
            public List<TestFile> Files { get; set; } = new List<TestFile>();
            /// <summary>Every file in Data when the test started.</summary>
            public List<string> Before { get; set; } = new List<string>();
        }

        internal class TestFile
        {
            /// <summary>Its place in the game folder, with forward slashes.</summary>
            public string Path { get; set; }
            public long Size { get; set; }
            public DateTime Time { get; set; }
        }

        private static string RecordPath(ModProject project)
        {
            return Path.Combine(project.GetFolder(), RecordFile);
        }

        public static bool IsRecord(ModProject project, string path)
        {
            return path.Equals(RecordPath(project), StringComparison.OrdinalIgnoreCase);
        }

        public static bool HasRecord(ModProject project)
        {
            return File.Exists(RecordPath(project));
        }

        // ---------------------------------------------------------------- in and out

        /// <summary>From each file's place in the game folder to where it is in the project.</summary>
        public static Dictionary<string, string> FilesOf(ModProject project)
        {
            string root = project.GetModFolder();
            Dictionary<string, string> files = Directory.Exists(root)
                ? Directory.GetFiles(root, "*", SearchOption.AllDirectories).ToDictionary(f => f.Substring(root.Length + 1).Replace('\\', '/'), f => f, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>();
            if (files.Count == 0)
                throw new WorkshopException("There are no files in this project's Mod files folder yet.");
            return files;
        }

        /// <summary>Call this once the files are in the game.</summary>
        public static void Start(ModProject project, string game)
        {
            TestRecord last = WorkshopFiles.Load<TestRecord>(RecordPath(project));
            Dictionary<string, string> files = FilesOf(project);
            WorkshopFiles.Save(RecordPath(project), new TestRecord
            {
                Started = DateTime.Now,
                Files = files.Keys.Select(f => Look(InGame(game, f), f)).Where(f => f != null).ToList(),
                // For a project that was in the game already, the first look still counts, so that nothing made since then is missed.
                Before = last?.Before ?? DataFiles(game).ToList()
            });
        }

        public static void End(ModProject project)
        {
            File.Delete(RecordPath(project));
        }

        private static string InGame(string game, string path)
        {
            return SafePath.Inside(game, path);
        }

        private static TestFile Look(string path, string name)
        {
            var file = new FileInfo(path);
            return file.Exists ? new TestFile { Path = name, Size = file.Length, Time = file.LastWriteTimeUtc } : null;
        }

        private static IEnumerable<string> DataFiles(string game)
        {
            string data = Path.Combine(game, "Data");
            return Directory.Exists(data)
                ? Directory.EnumerateFiles(data, "*", SearchOption.AllDirectories).Select(f => "Data/" + f.Substring(data.Length + 1).Replace('\\', '/'))
                : new string[0];
        }

        // ---------------------------------------------------------------- what changed

        /// <param name="others">Files that belong to other mods now, which are none of our business.</param>
        public static List<TestChange> FindChanges(ModProject project, string game, ICollection<string> others)
        {
            TestRecord record = WorkshopFiles.Load<TestRecord>(RecordPath(project));
            if (record == null)
                return new List<TestChange>();
            var notOurs = new HashSet<string>(others, StringComparer.OrdinalIgnoreCase);
            var changes = new List<TestChange>();
            foreach (TestFile file in record.Files.Where(f => !notOurs.Contains(f.Path)))
            {
                string inGame = InGame(game, file.Path);
                string inProject = SafePath.Inside(project.GetModFolder(), file.Path);
                TestFile now = Look(inGame, file.Path);
                if (now == null || IsSame(now, file) || (File.Exists(inProject) && HaveSameContents(inGame, inProject)))
                    continue;
                TestFile here = Look(inProject, file.Path); // Some drives only keep the time to the nearest two seconds.
                changes.Add(Describe(file.Path, now.Size, false, here == null || here.Size != file.Size || Math.Abs((here.Time - file.Time).TotalSeconds) > 2));
            }

            var known = new HashSet<string>(record.Before.Concat(record.Files.Select(f => f.Path)), StringComparer.OrdinalIgnoreCase);
            foreach (string path in DataFiles(game).Where(f => !known.Contains(f) && !notOurs.Contains(f) && !NotOurs.IsMatch(f.Substring(5))))
                changes.Add(Describe(path, new FileInfo(InGame(game, path)).Length, true, false));
            return changes.OrderBy(c => c.IsNew).ThenBy(c => c.Path, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static bool IsSame(TestFile one, TestFile other)
        {
            return one.Size == other.Size && Math.Abs((one.Time - other.Time).TotalSeconds) < 0.01; // Saving a time can round it a little.
        }

        private static TestChange Describe(string path, long size, bool isNew, bool alsoHere)
        {
            string kind = FileKinds.Of(path).Name;
            return new TestChange
            {
                Path = path,
                Kind = kind,
                Size = size,
                IsNew = isNew,
                IsAlsoChangedHere = alsoHere,
                // A new text file or picture is more often some program's own than part of the mod.
                IsLikely = !isNew || (kind != FileKinds.Other.Name && kind != "Text" && kind != "Picture")
            };
        }

        private static bool HaveSameContents(string one, string other)
        {
            using (var a = new BufferedStream(new FileStream(one, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), 1 << 16))
            using (var b = new BufferedStream(new FileStream(other, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), 1 << 16))
            {
                if (a.Length != b.Length)
                    return false;
                int next;
                while ((next = a.ReadByte()) >= 0)
                {
                    if (next != b.ReadByte())
                        return false;
                }
                return true;
            }
        }

        // ---------------------------------------------------------------- bringing it back

        /// <summary>
        /// Copies files from the game to the project. What the project had is kept in its Older versions folder. New files are moved rather than
        /// copied, as they belong to the project from now on, and would be left behind in the game otherwise.
        /// </summary>
        public static void BringBack(ModProject project, string game, IEnumerable<TestChange> changes)
        {
            string old = Path.Combine(project.GetFolder(), OldFolder, DateTime.Now.ToString("yyyy-MM-dd HH.mm.ss"));
            foreach (TestChange change in changes)
            {
                string source = InGame(game, change.Path);
                string target = SafePath.Inside(project.GetModFolder(), change.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                string unfinished = target + ".unfinished";
                File.Copy(source, unfinished, true);
                if (File.Exists(target))
                {
                    string kept = SafePath.Inside(old, change.Path);
                    Directory.CreateDirectory(Path.GetDirectoryName(kept));
                    File.Move(target, kept);
                }
                File.Move(unfinished, target);
                if (change.IsNew)
                    File.Delete(source);
            }
        }
    }
}
