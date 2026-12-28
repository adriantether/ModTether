using System;
using System.Collections.Generic;

namespace ModTether.Core
{
    public enum ModState
    {
        NotInstalled,
        /// <summary>Files are being copied in. Seen at start-up only if the app was killed mid-install.</summary>
        Installing,
        Installed,
        /// <summary>Files are being removed. Seen at start-up only if the app was killed mid-uninstall.</summary>
        Removing
    }

    /// <summary>One file that a mod put into the game folder.</summary>
    public class InstalledFile
    {
        /// <summary>Path relative to the game folder, always with forward slashes.</summary>
        public string Path { get; set; }
        public long Size { get; set; }
        /// <summary>True if the mod took the place of a file that was already there.</summary>
        public bool Replaced { get; set; }
        /// <summary>Recorded for .ini files only, to notice when the user has edited one.</summary>
        public string Hash { get; set; }
    }

    /// <summary>
    /// Everything known about one mod archive. Saved as one JSON file per mod in
    /// &lt;game&gt;\FO4ModManager\Mods, which is what makes uninstall and upgrade possible.
    /// </summary>
    public class ModEntry
    {
        public string Id { get; set; }
        public string ArchiveFile { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        /// <summary>True if the user chose the category, rather than the app guessing it.</summary>
        public bool Placed { get; set; }
        public string Version { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
        /// <summary>The text of the mod's own help or instructions file.</summary>
        public string Help { get; set; }
        /// <summary>Whatever the user has typed. The app never changes this by itself.</summary>
        public string Notes { get; set; }
        public int NexusId { get; set; }
        /// <summary>What the last look on Nexus found, or null.</summary>
        public UpdateCheck LastCheck { get; set; }

        /// <summary>For a project of the user's own that is in the game for testing: its folder. Null for any other mod.</summary>
        public string Project { get; set; }
        /// <summary>For such a project: plugins of other mods that it replaced, and that were switched off. They go off again after the test.</summary>
        public List<string> WereOff { get; set; }

        public ModState State { get; set; }
        public int InstallOrder { get; set; }
        public DateTime? InstalledOn { get; set; }
        public List<InstalledFile> Files { get; set; } = new List<InstalledFile>();
        public List<string> Plugins { get; set; } = new List<string>();
        /// <summary>True for a mod that an imported modpack asks for and that hasn't been downloaded yet.</summary>
        public bool Wanted { get; set; }
        /// <summary>Null until the mod has been checked.</summary>
        public ModNeeds Needs { get; set; }
        /// <summary>Which version of the background check this mod has had; 0 means none.</summary>
        public int Checked { get; set; }

        /// <summary>Raise this when the check learns to find something new, and every mod is read again.</summary>
        public const int CurrentCheck = 4;
        public List<string> Log { get; set; } = new List<string>();

        public bool IsInstalled()
        {
            return State == ModState.Installed;
        }

        public void AddLog(string message)
        {
            Log.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message);
        }
    }

    /// <summary>One line of an install plan: this unpacked file goes to that place.</summary>
    public class PlannedFile
    {
        public string Source { get; set; }
        /// <summary>Relative to the game folder, forward slashes.</summary>
        public string Target { get; set; }
    }

    /// <summary>A problem to show the user in plain words.</summary>
    public class ModException : Exception
    {
        public ModException(string message) : base(message) { }
        public ModException(string message, Exception inner) : base(message, inner) { }
    }
}
