using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ModTether.Core.Backups
{
    /// <summary>
    /// The engine the app uses. Each backup is an ordinary folder named by its date, that can be looked through and copied from
    /// by hand. Files that haven't changed since an earlier backup are shared with it, so they take no extra room.
    /// A folder is a finished backup once backup.json is in it. Until then, and while it is being deleted, it has unfinished.txt
    /// instead. The folders are never renamed, as Windows doesn't allow that while one is open in File Explorer.
    /// </summary>
    internal class StrongboxEngine : IStrongbox
    {
        /// <summary>Always left free on the drive.</summary>
        public const long SpareRoom = 500L * 1024 * 1024;
        private const string InfoFile = "backup.json", ListFile = "files.txt";
        private const string UnfinishedMark = "unfinished.txt";
        private const string NameFormat = "yyyy-MM-dd HH.mm.ss", OldEnding = " (unfinished)"; // The first version put that after the name.

        private readonly BackupLog _log;

        public StrongboxEngine(List<BackupPart> parts, BackupLog log)
        {
            Parts = parts;
            _log = log;
        }

        public IReadOnlyList<BackupPart> Parts { get; private set; }

        private List<BackupPart> Pick(ICollection<string> ids)
        {
            return Parts.Where(p => ids.Contains(p.Id)).ToList();
        }

        public PartSize Measure(BackupPart part, WorkControl work)
        {
            var size = new PartSize();
            foreach (BackupSource source in part.Sources)
            {
                foreach (BackupFile file in FileCopier.Files(source.Folder, null, work).Where(f => source.Covers(f, true)))
                {
                    size.Files++;
                    size.Everything += file.Size;
                    size.Added += source.Covers(file, false) ? file.Size : 0;
                }
            }
            return size;
        }

        // ---------------------------------------------------------------- the list of backups

        public List<Backup> List(string folder)
        {
            var backups = new List<Backup>();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return backups;
            foreach (string path in Directory.GetDirectories(folder).Where(d => !d.EndsWith(OldEnding, StringComparison.Ordinal)))
            {
                try
                {
                    string info = Path.Combine(path, InfoFile);
                    if (!File.Exists(info))
                        continue;
                    Backup backup = JsonStore.Load<Backup>(info);
                    if (backup == null || backup.Format != Backup.CurrentFormat || backup.FormatVersion != 1 || backup.Id == null || backup.PartIds == null)
                        continue;
                    backup.Problems = backup.Problems ?? new List<string>();
                    backup.Folder = path;
                    backup.Fingerprint = FingerprintOf(backup, Path.Combine(path, ListFile));
                    backups.Add(backup);
                }
                catch (Exception)
                {
                    // Something else that is kept there, or a damaged one that couldn't be restored anyway.
                }
            }
            return backups.OrderByDescending(b => b.When).ToList();
        }

        public List<Backup> FindOld(string folder, int keep)
        {
            return keep <= 0 ? new List<Backup>() : List(folder).Where(b => !b.Keep).Skip(keep).ToList();
        }

        public void Delete(Backup backup)
        {
            // Marked first, so that a half-deleted one can't be taken for a good one.
            string mark = Path.Combine(backup.Folder, UnfinishedMark);
            try
            {
                if (File.Exists(mark))
                    FileCopier.Delete(mark);
                FileCopier.Patiently(() => File.Move(Path.Combine(backup.Folder, InfoFile), mark));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new StrongboxException("The backup couldn't be deleted, and is still complete. Another program is using it, so close anything you opened from it."
                    + Environment.NewLine + Environment.NewLine + ex.Message, ex);
            }
            _log.Note(backup, "Deleted");
            try
            {
                FileCopier.DeleteFolder(backup.Folder, UnfinishedMark);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new StrongboxException("The backup is gone from the list, but another program is still using part of its folder. Close anything you opened from it. "
                    + "What is left is cleared up the next time you make a backup." + Environment.NewLine + Environment.NewLine + backup.Folder, ex);
            }
        }

        public void SetKeep(Backup backup, bool keep)
        {
            backup.Keep = keep;
            FileCopier.Patiently(() => JsonStore.Save(Path.Combine(backup.Folder, InfoFile), backup));
        }

        // ---------------------------------------------------------------- checksums

        /// <summary>
        /// One checksum for the whole backup: its ID, what is in it, and the name, size and checksum of every file. Whether it is
        /// marked to keep isn't part of it, as that may change.
        /// </summary>
        private static string FingerprintOf(Backup backup, string listPath)
        {
            string head = string.Join("|", backup.Id, backup.When.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), backup.Everything,
                string.Join(",", backup.PartIds), backup.Files, backup.Bytes) + "\n";
            using (SHA256 sha = SHA256.Create())
            {
                byte[] start = Encoding.UTF8.GetBytes(head);
                sha.TransformBlock(start, 0, start.Length, null, 0);
                byte[] list = File.ReadAllBytes(listPath);
                sha.TransformFinalBlock(list, 0, list.Length);
                return string.Concat(sha.Hash.Select(b => b.ToString("X2")));
            }
        }

        private class ListedFile
        {
            public string Crc, Path; // The path starts with the source's name.
            public long Size;
        }

        private static List<ListedFile> ReadList(Backup backup)
        {
            var files = new List<ListedFile>();
            foreach (string line in File.ReadAllLines(Path.Combine(backup.Folder, ListFile), Encoding.UTF8).Where(l => l != ""))
            {
                string[] parts = line.Split(new[] { '\t' }, 3);
                if (parts.Length != 3 || !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out long size)
                    || parts[2].Split('/').Contains(".."))
                    throw new StrongboxException("This backup's list of files is damaged.");
                files.Add(new ListedFile { Crc = parts[0], Size = size, Path = parts[2] });
            }
            return files;
        }

        public BackupMatch Match(Backup backup)
        {
            return _log.Match(backup);
        }

        public List<string> Verify(Backup backup, IProgress<BackupProgress> progress, WorkControl work)
        {
            var wrong = new List<string>();
            if (Match(backup) == BackupMatch.Different)
                wrong.Add("Its contents aren't what was logged when it was made.");
            List<ListedFile> files = ReadList(backup);
            var report = new Reporter(progress, "Checking the backup", files.Sum(f => f.Size));
            foreach (ListedFile file in files)
            {
                work.Check();
                string problem = ProblemWith(Path.Combine(backup.Folder, file.Path), file.Size, file.Crc, report.Add, work);
                if (problem != null)
                    wrong.Add(file.Path + ": " + problem);
            }
            _log.Note(backup, wrong.Count == 0 ? "Checked, and all of it is right" : "Checked, and " + wrong.Count + " things are wrong");
            return wrong;
        }

        private static string ProblemWith(string path, long size, string crc, Action<long> done, WorkControl work)
        {
            try
            {
                var file = new FileInfo(path);
                return !file.Exists ? "missing" : file.Length != size ? "the wrong size"
                    : FileCopier.Crc(path, done, work) != crc ? "changed or damaged" : null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return ex.Message;
            }
        }

        // ---------------------------------------------------------------- backing up

        /// <summary>One file to back up, and the same file in an earlier backup if there is one.</summary>
        private class Step
        {
            public BackupFile File;
            public string Path; // Inside the backup.
            public string Earlier, Crc;
        }

        private List<Step> Prepare(BackupRequest request, List<string> problems, WorkControl work)
        {
            CheckFolder(request);
            List<Backup> earlier = List(request.Folder);
            var steps = new List<Step>();
            foreach (BackupPart part in Pick(request.PartIds))
            {
                // The newest one that has this part is the most alike. It also has to be one we know is good.
                Backup last = earlier.FirstOrDefault(b => b.PartIds.Contains(part.Id) && Match(b) == BackupMatch.Same);
                Dictionary<string, ListedFile> known = last == null ? new Dictionary<string, ListedFile>()
                    : ReadList(last).GroupBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
                foreach (BackupSource source in part.Sources)
                {
                    foreach (BackupFile file in FileCopier.Files(source.Folder, problems, work).Where(f => source.Covers(f, request.Everything)))
                    {
                        var step = new Step { File = file, Path = source.Name + "/" + file.Path };
                        if (known.TryGetValue(step.Path, out ListedFile listed) && listed.Size == file.Size)
                        {
                            var there = new FileInfo(Path.Combine(last.Folder, listed.Path));
                            if (there.Exists && FileCopier.LooksSame(file.Size, file.Changed, there.Length, there.LastWriteTimeUtc))
                            {
                                step.Earlier = there.FullName;
                                step.Crc = listed.Crc;
                            }
                        }
                        steps.Add(step);
                    }
                }
            }
            return steps;
        }

        private void CheckFolder(BackupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Folder))
                throw new StrongboxException("Choose a folder to keep the backups in first.");
            if (Pick(request.PartIds).Count == 0)
                throw new StrongboxException("Nothing is ticked, so there is nothing to back up.");
            // Backing up the backups would go on for ever, and a restore could take them out.
            BackupSource around = Parts.SelectMany(p => p.Sources).FirstOrDefault(s => !string.IsNullOrEmpty(s.Folder) && FileCopier.IsInside(request.Folder, s.Folder));
            if (around != null)
                throw new StrongboxException("The backups can't be kept inside a folder that gets backed up:" + Environment.NewLine + around.Folder);
        }

        public BackupPlan PlanBackup(BackupRequest request, WorkControl work)
        {
            List<Step> steps = Prepare(request, null, work);
            bool canShare = CanShare(request.Folder);
            return new BackupPlan
            {
                Files = steps.Count, Bytes = steps.Sum(s => s.File.Size),
                BytesToCopy = steps.Where(s => !canShare || s.Earlier == null).Sum(s => s.File.Size), Room = RoomIn(request.Folder)
            };
        }

        private static long? RoomIn(string folder)
        {
            try
            {
                return new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder))).AvailableFreeSpace;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>Tries it out. Some drives, such as memory sticks, can't share files.</summary>
        private static bool CanShare(string folder)
        {
            if (!Directory.Exists(folder))
                return false;
            string a = Path.Combine(folder, "share-test-" + Guid.NewGuid().ToString("N")), b = a + "-2";
            try
            {
                File.WriteAllText(a, "");
                return FileCopier.Share(a, b);
            }
            finally
            {
                File.Delete(a);
                File.Delete(b);
            }
        }

        public Backup BackUp(BackupRequest request, IProgress<BackupProgress> progress, WorkControl work)
        {
            return BackUp(request, progress, work, "Backing up");
        }

        private Backup BackUp(BackupRequest request, IProgress<BackupProgress> progress, WorkControl work, string doing)
        {
            progress?.Report(new BackupProgress { Doing = "Looking through the files" });
            var problems = new List<string>();
            List<Step> steps = Prepare(request, problems, work);
            if (steps.Count == 0)
                throw new StrongboxException("There are no files in what you ticked, so no backup was made.");
            bool isFirst = List(request.Folder).Count == 0;
            Directory.CreateDirectory(request.Folder);
            ClearUnfinished(request.Folder);

            DateTime when = DateTime.Now;
            // Whole seconds, and without the time zone, so that the fingerprint is the same wherever it is read.
            when = new DateTime(when.Ticks - when.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
            while (Directory.Exists(Path.Combine(request.Folder, NameOf(when))))
                when = when.AddSeconds(1);
            string folder = Path.Combine(request.Folder, NameOf(when));
            Directory.CreateDirectory(folder);
            Backup finished;
            string mark = Path.Combine(folder, UnfinishedMark);
            File.WriteAllText(mark, "ModTether is still making this backup, or was stopped. If it was stopped, this folder is removed at the next backup.");
            try
            {
                var backup = new Backup
                {
                    Format = Backup.CurrentFormat, FormatVersion = 1, Id = Guid.NewGuid().ToString(), When = when, Reason = request.Reason,
                    Everything = request.Everything, PartIds = Pick(request.PartIds).Select(p => p.Id).ToList(), Problems = problems,
                    Keep = isFirst // From before the app changed much, so it's worth more than the rest.
                };
                var list = new StringBuilder();
                var report = new Reporter(progress, doing, steps.Sum(s => s.File.Size));
                foreach (Step step in steps)
                {
                    work.Check();
                    string crc;
                    long size = step.File.Size;
                    string to = Path.Combine(folder, step.Path);
                    if (step.Earlier != null && FileCopier.Share(step.Earlier, to))
                    {
                        crc = step.Crc;
                        report.Add(size);
                    }
                    else
                    {
                        try
                        {
                            crc = FileCopier.Copy(step.File.FullPath, to, step.File.Changed, report.Add, work);
                            size = new FileInfo(to).Length; // It may have been written to in the meantime.
                            backup.NewBytes += size;
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                        {
                            if (FileCopier.IsFull(ex))
                                throw new StrongboxException("The drive with the backups is full. This backup was removed again.", ex);
                            if (!Directory.Exists(folder))
                                throw new StrongboxException("The drive with the backups can't be reached any more.", ex);
                            if (File.Exists(to))
                                FileCopier.Delete(to);
                            backup.Problems.Add(step.File.FullPath + ": " + ex.Message);
                            continue;
                        }
                    }
                    list.Append(crc).Append('\t').Append(size.ToString(CultureInfo.InvariantCulture)).Append('\t').Append(step.Path).Append('\n');
                    backup.Files++;
                    backup.Bytes += size;
                }
                if (backup.Files == 0)
                    throw new StrongboxException("None of the files could be read, so no backup was made." + Environment.NewLine + backup.Problems.FirstOrDefault());
                work.Check();
                string listPath = Path.Combine(folder, ListFile);
                File.WriteAllText(listPath, list.ToString(), new UTF8Encoding(false));
                backup.Fingerprint = FingerprintOf(backup, listPath);
                backup.Folder = folder;
                _log.Add(backup); // First, as a backup that isn't in the log can't be trusted later.
                FileCopier.Patiently(() => JsonStore.Save(Path.Combine(folder, InfoFile), backup), FileCopier.VeryPatient);
                finished = backup;
            }
            catch
            {
                progress?.Report(new BackupProgress { Doing = "Removing the unfinished backup", CanStop = false });
                TryDelete(folder);
                throw;
            }
            // It is finished from here on, so nothing may undo it any more.
            try
            {
                FileCopier.Delete(mark);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // It does no harm. The backup counts as finished because it has its backup.json.
            }
            return finished;
        }

        private static string NameOf(DateTime when)
        {
            return when.ToString(NameFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>What is left if the PC was switched off in the middle of one.</summary>
        private static void ClearUnfinished(string folder)
        {
            foreach (string path in Directory.GetDirectories(folder))
            {
                string name = Path.GetFileName(path);
                bool isOld = name.EndsWith(OldEnding, StringComparison.Ordinal);
                if (isOld)
                    name = name.Substring(0, name.Length - OldEnding.Length);
                // Only folders that are named like ours and say themselves that they aren't finished. Empty ones are what is left of a deleted one.
                if (DateTime.TryParseExact(name, NameFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _) && !File.Exists(Path.Combine(path, InfoFile))
                    && (isOld || File.Exists(Path.Combine(path, UnfinishedMark)) || !Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories).Any()))
                    TryDelete(path);
            }
        }

        private static void TryDelete(string folder)
        {
            try
            {
                FileCopier.DeleteFolder(folder, UnfinishedMark);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // The next backup tries again.
            }
        }

        // ---------------------------------------------------------------- restoring

        public RestorePlan PlanRestore(Backup backup, ICollection<string> partIds, WorkControl work)
        {
            var plan = new RestorePlan { Backup = backup, Match = Match(backup), Parts = Pick(partIds).Where(p => backup.PartIds.Contains(p.Id)).ToList() };
            List<ListedFile> files = ReadList(backup);
            foreach (BackupPart part in plan.Parts)
            {
                foreach (BackupSource source in part.Sources.Where(s => !string.IsNullOrEmpty(s.Folder)))
                {
                    Dictionary<string, BackupFile> now = FileCopier.Files(source.Folder, null, work).Where(f => source.Covers(f, backup.Everything))
                        .GroupBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
                    string start = source.Name + "/";
                    foreach (ListedFile file in files.Where(f => f.Path.StartsWith(start, StringComparison.Ordinal)))
                    {
                        string path = file.Path.Substring(start.Length);
                        var from = new FileInfo(Path.Combine(backup.Folder, file.Path));
                        bool same = now.TryGetValue(path, out BackupFile there) && from.Exists
                            && FileCopier.LooksSame(file.Size, from.LastWriteTimeUtc, there.Size, there.Changed);
                        now.Remove(path);
                        if (same)
                        {
                            plan.Same++;
                            continue;
                        }
                        plan.PutBack.Add(new RestoreFile { From = from.FullName, To = path, Source = source, Size = file.Size, Crc = file.Crc,
                            Changed = from.Exists ? from.LastWriteTimeUtc : DateTime.UtcNow });
                        plan.Bytes += file.Size;
                    }
                    if (part.IsExact)
                        plan.TakeOut.AddRange(now.Values.Select(f => new RestoreFile { To = f.Path, Source = source }));
                }
            }
            return plan;
        }

        public RestoreResult Restore(RestorePlan plan, IProgress<BackupProgress> progress, WorkControl work)
        {
            if (HasUnfinishedRestore())
                throw new StrongboxException("An earlier restore didn't finish. Undo that one first.");
            // Looked up again, in case the folder was swapped since the user chose it.
            Backup backup = List(Path.GetDirectoryName(plan.Backup.Folder)).FirstOrDefault(b => b.Folder == plan.Backup.Folder);
            if (backup == null || backup.Fingerprint != plan.Backup.Fingerprint || Match(backup) == BackupMatch.Different)
                throw new StrongboxException("This isn't the backup that was logged, so it was not restored. Nothing was changed.");

            var checking = new Reporter(progress, "Checking the backup", plan.Bytes);
            var wrong = new List<string>();
            foreach (RestoreFile file in plan.PutBack)
            {
                work.Check();
                string problem = ProblemWith(file.From, file.Size, file.Crc, checking.Add, work);
                if (problem != null)
                    wrong.Add(file.To + ": " + problem);
            }
            if (wrong.Count > 0)
            {
                _log.Note(backup, "Not restored, as " + wrong.Count + " files are damaged or missing");
                throw new StrongboxException("Some files in this backup are damaged or missing, so it was not restored. Nothing was changed."
                    + Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, wrong.Take(8)) + (wrong.Count > 8 ? Environment.NewLine + "and " + (wrong.Count - 8) + " more" : ""));
            }

            var result = new RestoreResult();
            if (plan.Parts.SelectMany(p => p.Sources).Any(s => FileCopier.Files(s.Folder, null, work).Any(f => s.Covers(f, backup.Everything))))
            {
                var request = new BackupRequest
                {
                    Folder = Path.GetDirectoryName(backup.Folder), PartIds = plan.Parts.Select(p => p.Id).ToList(),
                    Everything = backup.Everything, Reason = "Before a restore"
                };
                BackupPlan room = PlanBackup(request, work);
                if (!room.Fits)
                    throw new StrongboxException("There isn't enough room to back up what you have now first, so nothing was changed.");
                result.Before = BackUp(request, progress, work, "Backing up what you have now");
                if (result.Before.Problems.Count > 0)
                    throw new StrongboxException("Some of what you have now couldn't be backed up, so nothing was changed." + Environment.NewLine + result.Before.Problems[0]);
            }

            Dictionary<BackupSource, RestoreJob> jobs = plan.PutBack.Concat(plan.TakeOut).Select(f => f.Source).Distinct().ToDictionary(s => s, s => new RestoreJob(s.Folder));
            try
            {
                foreach (RestoreJob job in jobs.Values)
                    job.Begin();
                var report = new Reporter(progress, "Putting the files back", plan.Bytes);
                foreach (RestoreFile file in plan.TakeOut)
                {
                    work.Check();
                    AtFile(file, () => jobs[file.Source].TakeOut(file.To));
                }
                foreach (RestoreFile file in plan.PutBack)
                {
                    work.Check();
                    AtFile(file, () => jobs[file.Source].PutBack(file, file.To, report.Add, work));
                }
                work.Check(); // The last chance to stop.
                foreach (RestoreJob job in jobs.Values)
                    job.Finish();
            }
            catch
            {
                progress?.Report(new BackupProgress { Doing = "Undoing it all", CanStop = false });
                Undo(jobs.Values);
                _log.Note(backup, "A restore was stopped and undone");
                throw;
            }
            foreach (KeyValuePair<BackupSource, RestoreJob> job in jobs)
                job.Value.CleanUp(plan.TakeOut.Where(f => f.Source == job.Key).Select(f => f.To));
            result.PutBack = plan.PutBack.Count;
            result.TakenOut = plan.TakeOut.Count;
            _log.Note(backup, "Restored: " + result.PutBack + " files put back, " + result.TakenOut + " taken out");
            return result;
        }

        /// <summary>Says which file it was if something goes wrong.</summary>
        private static void AtFile(RestoreFile file, Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new StrongboxException((FileCopier.IsFull(ex) ? "The drive is full." : file.To + " could not be changed. Another program may be using it.")
                    + " Everything has been put back as it was." + Environment.NewLine + Environment.NewLine + ex.Message, ex);
            }
        }

        private IEnumerable<RestoreJob> Jobs()
        {
            return Parts.SelectMany(p => p.Sources).Where(s => !string.IsNullOrEmpty(s.Folder)).Select(s => new RestoreJob(s.Folder));
        }

        public bool HasUnfinishedRestore()
        {
            return Jobs().Any(j => j.IsUnfinished);
        }

        public void UndoUnfinishedRestore()
        {
            Undo(Jobs().ToList());
        }

        /// <summary>Undoes all it can. What can't be undone yet stays where it is, so it can be tried again.</summary>
        private static void Undo(IEnumerable<RestoreJob> jobs)
        {
            Exception problem = null;
            foreach (RestoreJob job in jobs)
            {
                try
                {
                    job.Undo();
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    problem = ex;
                }
            }
            if (problem != null)
                throw new StrongboxException("The restore was stopped, but some files couldn't be put back yet. Close any program that may be using them, "
                    + "then open Strongbox again to finish undoing it." + Environment.NewLine + Environment.NewLine + problem.Message, problem);
        }

        /// <summary>Passes progress on, but only a few times a second.</summary>
        private class Reporter
        {
            private readonly IProgress<BackupProgress> _progress;
            private readonly string _doing;
            private readonly long _total;
            private readonly Stopwatch _since = Stopwatch.StartNew();
            private long _done;

            public Reporter(IProgress<BackupProgress> progress, string doing, long total)
            {
                _progress = progress;
                _doing = doing;
                _total = total;
                progress?.Report(new BackupProgress { Doing = doing, Total = total });
            }

            public void Add(long bytes)
            {
                _done += bytes;
                if (_since.ElapsedMilliseconds < 100)
                    return;
                _since.Restart();
                _progress?.Report(new BackupProgress { Doing = _doing, Done = _done, Total = _total });
            }
        }
    }
}
