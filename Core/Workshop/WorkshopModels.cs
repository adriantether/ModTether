using System;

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

        /// <summary>When any of its files last changed.</summary>
        public DateTime GetChanged()
        {
            return Changed;
        }
    }
}
