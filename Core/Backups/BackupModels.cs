using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.Backups
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class StrongboxException : ModException
    {
        public StrongboxException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>One tick box: something the user can choose to back up or restore.</summary>
    public class BackupPart
    {
        public BackupPart(string id, string title, string help, params BackupSource[] sources)
        {
            Id = id;
            Title = title;
            Help = help;
            Sources = sources;
        }

        public string Id { get; private set; }
        public string Title { get; private set; }
        public string Help { get; private set; }
        public BackupSource[] Sources { get; private set; }
        /// <summary>
        /// Restoring makes the folder just as it was, so files added since are taken out. Otherwise they stay, as nobody wants to
        /// lose the saved games they made after a backup.
        /// </summary>
        public bool IsExact { get; set; }
        /// <summary>Not ticked unless the user does so.</summary>
        public bool IsOptional { get; set; }

        public bool Exists
        {
            get { return Sources.Any(s => s.Exists); }
        }
    }

    /// <summary>One folder on this PC, and its name inside a backup.</summary>
    public class BackupSource
    {
        public BackupSource(string name, string folder)
        {
            Name = name;
            Folder = folder;
        }

        public string Name { get; private set; }
        public string Folder { get; private set; }
        /// <summary>Files that are never part of it.</summary>
        public Func<BackupFile, bool> Skips { get; set; }
        /// <summary>Files that came with the game, which are only backed up if the user asks for everything.</summary>
        public Func<BackupFile, bool> IsOfficial { get; set; }

        public bool Exists
        {
            get { return !string.IsNullOrEmpty(Folder) && System.IO.Directory.Exists(Folder); }
        }

        public bool Covers(BackupFile file, bool everything)
        {
            return (Skips == null || !Skips(file)) && (everything || IsOfficial == null || !IsOfficial(file));
        }
    }

    public class BackupFile
    {
        /// <summary>Inside its source's folder, with forward slashes.</summary>
        public string Path;
        public string FullPath;
        public long Size;
        public DateTime Changed;
    }

    public class PartSize
    {
        public int Files;
        /// <summary>Without what came with the game, and with it.</summary>
        public long Added, Everything;
    }

    public class BackupRequest
    {
        /// <summary>The folder that holds the backups.</summary>
        public string Folder;
        public List<string> PartIds = new List<string>();
        /// <summary>Include the files that came with the game.</summary>
        public bool Everything;
        /// <summary>Why it is being made, for the list. For instance "Weekly".</summary>
        public string Reason = "By hand";
    }

    /// <summary>What a backup would do. Shown to the user before it starts.</summary>
    public class BackupPlan
    {
        public int Files;
        public long Bytes;
        /// <summary>What has to be copied. The rest hasn't changed since the last backup, and is shared with it.</summary>
        public long BytesToCopy;
        /// <summary>Null if Windows won't say, as for some network folders.</summary>
        public long? Room;

        public bool Fits
        {
            get { return Room == null || Room.Value > BytesToCopy + StrongboxEngine.SpareRoom; }
        }
    }

    public class BackupProgress
    {
        public string Doing;
        public long Done, Total;
        /// <summary>False while it is being undone.</summary>
        public bool CanStop = true;

        public int Percent
        {
            get { return Total <= 0 ? 0 : (int)Math.Min(100, Done * 100 / Total); }
        }
    }

    /// <summary>A finished backup. Saved inside it as backup.json.</summary>
    public class Backup
    {
        public const string CurrentFormat = "modtether-backup";
        public string Format { get; set; }
        public int FormatVersion { get; set; }
        /// <summary>Only a label to find it by in the log. The fingerprint is what proves that it is the same backup.</summary>
        public string Id { get; set; }
        public DateTime When { get; set; }
        public string Reason { get; set; }
        public bool Everything { get; set; }
        public bool Keep { get; set; }
        public List<string> PartIds { get; set; } = new List<string>();
        public int Files { get; set; }
        public long Bytes { get; set; }
        /// <summary>The room it takes by itself, without what it shares with earlier backups.</summary>
        public long NewBytes { get; set; }
        /// <summary>Files that couldn't be read at the time.</summary>
        public List<string> Problems { get; set; } = new List<string>();

        internal string Folder;
        internal string Fingerprint;

        public string GetFolder()
        {
            return Folder;
        }

        /// <summary>The start of the fingerprint, to show.</summary>
        public string ShortFingerprint()
        {
            return string.IsNullOrEmpty(Fingerprint) ? "" : Fingerprint.Substring(0, 8);
        }
    }

    public enum BackupMatch
    {
        /// <summary>The contents are exactly what was logged when it was made.</summary>
        Same,
        /// <summary>The log on this PC doesn't have it, for instance because it was made on another PC.</summary>
        NotLogged,
        /// <summary>The log has this ID, but with other contents. It must not be restored.</summary>
        Different
    }

    public class RestorePlan
    {
        internal Backup Backup;
        internal List<BackupPart> Parts = new List<BackupPart>();
        internal List<RestoreFile> PutBack = new List<RestoreFile>();
        internal List<RestoreFile> TakeOut = new List<RestoreFile>();

        public BackupMatch Match;
        public int Same;
        public long Bytes;

        public int FilesToPutBack
        {
            get { return PutBack.Count; }
        }

        public int FilesToTakeOut
        {
            get { return TakeOut.Count; }
        }
    }

    internal class RestoreFile
    {
        /// <summary>To is inside the source's folder.</summary>
        public string From, To, Crc;
        public BackupSource Source;
        public long Size;
        public DateTime Changed;
    }

    public class RestoreResult
    {
        public int PutBack, TakenOut;
        /// <summary>The backup of how things were just before.</summary>
        public Backup Before;
    }
}
