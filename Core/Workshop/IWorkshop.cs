using System;
using System.Collections.Generic;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Everything the app can ask of the Workshop: the modding tools on this PC, and the mods the user is making. The forms only
    /// know this interface and the plain data it hands out, and get it from WorkshopFactory. Whatever goes wrong comes out as a
    /// WorkshopException.
    /// </summary>
    public interface IWorkshop
    {
        // ---- tools

        /// <summary>Every tool the Workshop knows, with where it is on this PC if it was found.</summary>
        List<WorkshopTool> FindTools();

        /// <summary>Remembers where a tool is. Null goes back to looking for it.</summary>
        void SetTool(string id, string path);

        /// <summary>Looks in a folder, and the ones inside it, for tools that weren't found. Returns the names of those it found.</summary>
        List<string> SearchFolder(string folder);

        void OpenTool(string id);

        // ---- projects

        /// <summary>Where projects are kept.</summary>
        string ProjectFolder { get; set; }

        /// <summary>The name to put on new projects: the one used last.</summary>
        string LastAuthor { get; }

        /// <summary>The newest first. Folders that aren't projects are left out.</summary>
        List<ModProject> LoadProjects();

        /// <summary>What is wrong with a name for a new project, or null.</summary>
        string CheckName(string name);

        /// <summary>Makes a new project, with a copy of a mod's files if there is one to start from. The mod itself is never changed.</summary>
        /// <param name="source">Null for an empty project.</param>
        /// <param name="progress">Told the percentage that is copied.</param>
        ModProject Create(ProjectDetails details, IModSource source, IProgress<int> progress);

        /// <summary>Changes a project's details. Its folder keeps its name.</summary>
        void Save(ModProject project);
    }
}
