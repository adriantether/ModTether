using System;
using System.Collections.Generic;

namespace ModTether.Core.Backups
{
    /// <summary>
    /// Everything the rest of the app can ask of the backups. The forms only know this interface, and get it from
    /// StrongboxFactory, so whatever is behind it can be changed without touching them. Nothing here shows a window or asks a
    /// question: the caller does that first, with what Measure and PlanRestore return.
    /// </summary>
    public interface IStrongbox
    {
        /// <summary>What can be backed up on this PC, in the order to show it. The list is made in BackupParts.</summary>
        IReadOnlyList<BackupPart> Parts { get; }

        /// <summary>Adds up a part's files. Can take a while.</summary>
        PartSize Measure(BackupPart part, WorkControl work);

        /// <summary>The finished backups in a folder, newest first.</summary>
        List<Backup> List(string folder);

        /// <summary>What a backup would copy, and whether there is room. Changes nothing.</summary>
        BackupPlan PlanBackup(BackupRequest request, WorkControl work);

        /// <summary>Makes a backup. If it is stopped or fails, nothing of it is left behind.</summary>
        Backup BackUp(BackupRequest request, IProgress<BackupProgress> progress, WorkControl work);

        /// <summary>Compares a backup's ID and fingerprint with the log that is kept apart from the backups.</summary>
        BackupMatch Match(Backup backup);

        /// <summary>Reads every file in a backup and compares it with its checksum. Returns what is wrong, or an empty list.</summary>
        List<string> Verify(Backup backup, IProgress<BackupProgress> progress, WorkControl work);

        /// <summary>What restoring would change. Changes nothing.</summary>
        RestorePlan PlanRestore(Backup backup, ICollection<string> partIds, WorkControl work);

        /// <summary>
        /// Checks the backup, backs up what is there now, and then puts the files back. If it is stopped, or anything goes wrong,
        /// every file goes back to where it was, so it is either all done or not done at all.
        /// </summary>
        RestoreResult Restore(RestorePlan plan, IProgress<BackupProgress> progress, WorkControl work);

        /// <summary>True if the PC or the app stopped in the middle of a restore.</summary>
        bool HasUnfinishedRestore();

        /// <summary>Puts everything back to how it was before that restore.</summary>
        void UndoUnfinishedRestore();

        /// <summary>The backups that would go if only this many were kept. Ones marked to keep don't count.</summary>
        List<Backup> FindOld(string folder, int keep);

        void Delete(Backup backup);

        /// <summary>Marks a backup to be kept, whatever the limit is.</summary>
        void SetKeep(Backup backup, bool keep);
    }
}
