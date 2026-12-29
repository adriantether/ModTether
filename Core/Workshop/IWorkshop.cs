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

        /// <summary>Sends a project's whole folder to the Recycle Bin. It has to be out of the game first. If Windows asks about it and the user says no, it stays.</summary>
        void Delete(ModProject project);

        /// <summary>What would go in the packed mod.</summary>
        PackPlan PlanPack(ModProject project);

        /// <summary>Makes one file of a project, to install or share. It has the name from the plan, and replaces one with the same name. Returns where it is.</summary>
        /// <param name="folder">Where to put it.</param>
        string Pack(ModProject project, IModPacker packer, string folder, IProgress<int> progress);

        // ---- the files in a project

        /// <summary>Everything in a project, and in the archives of its mod.</summary>
        List<ProjectFile> LoadFiles(ModProject project);

        /// <summary>What a file is, in plain words for somebody new to this. Empty if there's nothing to say about it.</summary>
        string Explain(ProjectFile file);

        /// <summary>What a file would open in.</summary>
        OpeningPlan PlanOpening(ModProject project, ProjectFile file);

        /// <summary>Opens a file in the right tool. One in an archive has to be taken out first.</summary>
        void OpenFile(ModProject project, ProjectFile file);

        /// <summary>
        /// Puts loose copies of files from archives in the project, where they can be changed. The game uses those in place of the ones in the
        /// archive. Copies that are there already stay as they are. Returns how many were taken out.
        /// </summary>
        /// <param name="progress">Told the percentage that is done.</param>
        int TakeOut(ModProject project, List<ProjectFile> files, IProgress<int> progress);

        // ---- the game's own files

        /// <summary>Everything in the archives of the game and its add-ons. The first time takes a moment.</summary>
        /// <param name="progress">Told the percentage that is read.</param>
        List<ProjectFile> LoadGameFiles(IProgress<int> progress);

        /// <summary>Copies some of those into a project. One that it has already is left alone. Returns how many were copied.</summary>
        int CopyFromGame(ModProject project, List<ProjectFile> files, IProgress<int> progress);

        // ---- testing a project in the game. The app puts the files in and takes them out.

        /// <summary>The files to put in the game: from each one's place in the game folder to where it is now.</summary>
        Dictionary<string, string> FilesToTest(ModProject project);

        /// <summary>Call this once they are in the game. It remembers how things are, to tell what changes after this.</summary>
        void StartTest(ModProject project);

        /// <summary>What was changed or made in the game's folder since then.</summary>
        /// <param name="others">Files in the game that belong to other mods.</param>
        List<TestChange> FindChanges(ModProject project, ICollection<string> others);

        /// <summary>Puts those in the project. What it had before is kept in its Older versions folder.</summary>
        void BringBack(ModProject project, List<TestChange> changes);

        /// <summary>Call this once the files are out of the game.</summary>
        void EndTest(ModProject project);
    }
}
