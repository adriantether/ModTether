using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Keeps projects, each in a folder of its own:
    ///   project.json      its details
    ///   Mod files         what goes in the mod, laid out as in the game folder, so textures are in Mod files\Data\Textures
    ///   Older versions    files that were replaced by newer ones from the game
    ///   test.json         only there while the project is in the game; see TestBench
    ///   Working files     anything that doesn't go in the mod, such as Blender and GIMP files
    /// </summary>
    internal static class ProjectStore
    {
        public const string DetailsFile = "project.json";

        public static List<ModProject> Load(string folder)
        {
            if (!Directory.Exists(folder))
                return new List<ModProject>();
            return Directory.GetDirectories(folder).Select(LoadOne).Where(p => p != null).OrderByDescending(p => p.Changed).ToList();
        }

        private static ModProject LoadOne(string folder)
        {
            try
            {
                var project = WorkshopFiles.Load<ModProject>(Path.Combine(folder, DetailsFile));
                if (project?.Format != ModProject.CurrentFormat || string.IsNullOrWhiteSpace(project.Details?.Name))
                    return null;
                project.Folder = folder;
                project.Changed = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Select(File.GetLastWriteTime).DefaultIfEmpty(project.Made).Max();
                return project;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return null; // One that can't be read shouldn't hide the others.
            }
        }

        public static string CheckName(string parent, string name)
        {
            name = (name ?? "").Trim();
            if (name == "")
                return "Please type a name.";
            if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.IndexOfAny("\\/:*?\"<>|".ToCharArray()) >= 0 || name.EndsWith("."))
                return "A name can't end with a dot, or have any of these in it:  \\ / : * ? \" < > |";
            if (name.Length > 80)
                return "Please choose a shorter name.";
            string stem = name.Split('.')[0].TrimEnd().ToUpperInvariant();
            if (new[] { "CON", "PRN", "AUX", "NUL" }.Contains(stem) || (stem.Length == 4 && (stem.StartsWith("COM") || stem.StartsWith("LPT")) && char.IsDigit(stem[3])))
                return "Windows keeps that name for itself. Please choose another.";
            return Directory.Exists(Path.Combine(parent, name)) || File.Exists(Path.Combine(parent, name)) ? "There is already something called " + name + " in your projects folder." : null;
        }

        public static ModProject Create(string parent, ProjectDetails details, IModSource source, IProgress<int> progress)
        {
            string problem = CheckName(parent, details.Name);
            if (problem != null)
                throw new WorkshopException(problem);
            var project = new ModProject
            {
                Format = ModProject.CurrentFormat,
                FormatVersion = 1,
                Details = details,
                Made = DateTime.Now,
                Changed = DateTime.Now,
                Folder = Path.Combine(parent, details.Name.Trim()),
                Origin = source == null ? null : new ProjectOrigin { Name = source.Name, Version = source.Version, Author = source.Author, Page = source.Page }
            };
            details.Name = details.Name.Trim();
            try
            {
                Directory.CreateDirectory(Path.Combine(project.GetModFolder(), "Data"));
                Directory.CreateDirectory(Path.Combine(project.Folder, "Working files"));
                if (source != null)
                    CopyFiles(source, project.GetModFolder(), progress);
                Save(project); // Last, so that a folder with this in it is always a whole project.
                return project;
            }
            catch (Exception)
            {
                RemoveUnfinished(project.Folder);
                throw;
            }
        }

        private static void CopyFiles(IModSource source, string folder, IProgress<int> progress)
        {
            if (source.Files.Count == 0)
                throw new WorkshopException("There are no files to copy from " + source.Name + ".");
            List<KeyValuePair<string, FileInfo>> files = source.Files.Select(f => new KeyValuePair<string, FileInfo>(f.Key, new FileInfo(f.Value))).ToList();
            long all = Math.Max(1, files.Sum(f => f.Value.Length));
            long done = 0;
            foreach (KeyValuePair<string, FileInfo> file in files)
            {
                string target = SafePath.Inside(folder, file.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                file.Value.CopyTo(target, false);
                File.SetAttributes(target, FileAttributes.Normal); // A copy to work on shouldn't be read-only.
                done += file.Value.Length;
                progress?.Report((int)(done * 100 / all));
            }
        }

        public static void Save(ModProject project)
        {
            WorkshopFiles.Save(Path.Combine(project.Folder, DetailsFile), project);
        }

        /// <param name="recycle">Sends a folder to the Recycle Bin.</param>
        public static void Delete(ModProject project, Action<string> recycle)
        {
            if (TestBench.HasRecord(project))
                throw new WorkshopException("This project is in the game for testing. Press Take out of the game first.");
            if (!File.Exists(Path.Combine(project.Folder, DetailsFile)))
                throw new WorkshopException("This project's folder isn't there any more:" + Environment.NewLine + project.Folder);
            recycle(project.Folder);
        }

        /// <summary>Only ever used on a folder that Create has just made.</summary>
        private static void RemoveUnfinished(string folder)
        {
            try
            {
                if (Directory.Exists(folder) && !File.Exists(Path.Combine(folder, DetailsFile)))
                    Directory.Delete(folder, true);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // It isn't listed without its details, so it does no harm.
            }
        }
    }
}
