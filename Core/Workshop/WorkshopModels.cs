using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class WorkshopException : Exception
    {
        public WorkshopException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>A program for making mods.</summary>
    public class WorkshopTool
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>What it's for, in a few words.</summary>
        public string Purpose { get; set; }
        /// <summary>Which part of the list it goes in, such as "The basics".</summary>
        public string Group { get; set; }
        /// <summary>Where to get it.</summary>
        public string Link { get; set; }
        /// <summary>Where it is, or null if it wasn't found.</summary>
        public string Path { get; set; }
        /// <summary>True for something that is added to another tool, rather than opened by itself.</summary>
        public bool IsAddOn { get; set; }
        /// <summary>Something the user should know about it, or null.</summary>
        public string Warning { get; set; }

        public bool IsFound
        {
            get { return Path != null; }
        }

        public bool CanOpen
        {
            get { return IsFound && !IsAddOn; }
        }
    }

    public enum FilePlace
    {
        /// <summary>In the mod, as a file of its own.</summary>
        Loose,
        /// <summary>In the mod, inside a .ba2 archive.</summary>
        InArchive,
        /// <summary>With the project's other files, such as Blender ones.</summary>
        NotInMod
    }

    /// <summary>A file in a project, or in one of its archives.</summary>
    public class ProjectFile
    {
        /// <summary>Its place in the game's Data folder, with forward slashes. In the project's folder if it isn't in the mod.</summary>
        public string Name { get; set; }
        /// <summary>Such as Texture or Model.</summary>
        public string Kind { get; set; }
        public long Size { get; set; }
        public FilePlace Place { get; set; }
        /// <summary>Where it is on the disk. For a file in an archive, that's the archive.</summary>
        public string Path { get; set; }
        /// <summary>True for one in an archive that also has a loose copy. The game uses the loose one.</summary>
        public bool IsReplaced { get; set; }
        /// <summary>What is wrong with it, or null.</summary>
        public string Problem { get; set; }

        internal ArchivedFile Archived;
    }

    /// <summary>What happens if the user opens a file.</summary>
    public class OpeningPlan
    {
        public bool CanOpen { get; set; }
        /// <summary>For the user: what it opens in, or why it can't be opened.</summary>
        public string Text { get; set; }

        internal string Program; // Null to leave it to Windows.
    }

    /// <summary>A file that was changed or made in the game's folder while a project was in the game.</summary>
    public class TestChange
    {
        /// <summary>Its place in the game folder, with forward slashes.</summary>
        public string Path { get; set; }
        public string Kind { get; set; }
        public long Size { get; set; }
        /// <summary>True if it isn't in the project yet.</summary>
        public bool IsNew { get; set; }
        /// <summary>True if the user also changed it in the project since, so that one of the two has to give way.</summary>
        public bool IsAlsoChangedHere { get; set; }
        /// <summary>False for something that probably isn't part of the mod.</summary>
        public bool IsLikely { get; set; }
    }

    /// <summary>What goes in a packed mod.</summary>
    public class PackPlan
    {
        /// <summary>Their places in the game folder, with forward slashes.</summary>
        public List<string> Files { get; set; }
        /// <summary>Files that aren't of any use to the people who install it.</summary>
        public List<string> LeftOut { get; set; }
        public long Size { get; set; }
        /// <summary>True if the project is in the game now, where it may have changes that aren't in the project yet.</summary>
        public bool IsBeingTested { get; set; }

        internal string Name;

        /// <summary>The name of the packed file for a version.</summary>
        public string FileFor(string version)
        {
            string name = (Name + " " + version).Trim();
            // A project's name can be changed to anything, but a file's can't.
            return new string(name.Select(c => c < ' ' || "\\/:*?\"<>|".IndexOf(c) >= 0 ? '-' : c).ToArray()) + ".7z";
        }
    }

    public class ProjectDetails
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
    }

    /// <summary>The mod that a project started as a copy of. Kept so that its maker always gets the credit.</summary>
    public class ProjectOrigin
    {
        public string Name { get; set; }
        public string Version { get; set; }
        public string Author { get; set; }
        public string Page { get; set; }
    }

    /// <summary>A mod that the user is making. Its folder has this in project.json.</summary>
    public class ModProject
    {
        public const string CurrentFormat = "modtether-project";

        public string Format { get; set; }
        public int FormatVersion { get; set; }
        public ProjectDetails Details { get; set; }
        /// <summary>Null if it was started from nothing.</summary>
        public ProjectOrigin Origin { get; set; }
        public DateTime Made { get; set; }

        internal string Folder;
        internal DateTime Changed;

        public string GetFolder()
        {
            return Folder;
        }

        /// <summary>The files of the mod, laid out as they are in the game folder.</summary>
        public string GetModFolder()
        {
            return System.IO.Path.Combine(Folder, "Mod files");
        }

        /// <summary>True once there is something in the mod.</summary>
        public bool HasFiles()
        {
            return System.IO.Directory.Exists(GetModFolder()) && System.IO.Directory.EnumerateFiles(GetModFolder(), "*", System.IO.SearchOption.AllDirectories).Any();
        }

        /// <summary>When any of its files last changed.</summary>
        public DateTime GetChanged()
        {
            return Changed;
        }
    }
}
