using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>Lists what is in a project, archives included, and takes files out of those.</summary>
    internal static class ProjectFiles
    {
        public static List<ProjectFile> Load(ModProject project)
        {
            var files = new List<ProjectFile>();
            string data = Path.Combine(project.GetModFolder(), "Data");
            foreach (string path in Directory.GetFiles(project.GetFolder(), "*", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            {
                if (path == Path.Combine(project.GetFolder(), ProjectStore.DetailsFile) || TestBench.IsRecord(project, path) || path.EndsWith(".unfinished"))
                    continue;
                string folder = IsIn(path, data) ? data : IsIn(path, project.GetModFolder()) ? project.GetModFolder() : project.GetFolder();
                var file = new ProjectFile
                {
                    Path = path,
                    Name = path.Substring(folder.Length + 1).Replace('\\', '/'),
                    Kind = FileKinds.Of(path).Name,
                    Size = new FileInfo(path).Length,
                    Place = folder == project.GetFolder() ? FilePlace.NotInMod : FilePlace.Loose
                };
                files.Add(file);
                if (folder == data && file.Name.EndsWith(".ba2", StringComparison.OrdinalIgnoreCase))
                    AddArchived(file, files);
            }
            var loose = new HashSet<string>(files.Where(f => f.Place == FilePlace.Loose).Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
            foreach (ProjectFile file in files.Where(f => f.Place == FilePlace.InArchive))
                file.IsReplaced = loose.Contains(file.Name);
            return files;
        }

        private static bool IsIn(string path, string folder)
        {
            return path.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
        }

        private static void AddArchived(ProjectFile archive, List<ProjectFile> files)
        {
            try
            {
                files.AddRange(ArchiveReader.List(archive.Path).OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).Select(f => new ProjectFile
                {
                    Path = archive.Path,
                    Name = f.Name,
                    Kind = FileKinds.Of(f.Name).Name,
                    Size = f.Size,
                    Place = FilePlace.InArchive,
                    Archived = f
                }).ToList());
            }
            catch (Exception ex) when (ex is WorkshopException || ex is IOException || ex is UnauthorizedAccessException)
            {
                archive.Problem = "What's inside it can't be shown. " + ex.Message; // The rest of the project still can.
            }
        }

        /// <summary>
        /// Puts copies of files from archives in the project's Data folder, where the game uses them in place of the ones in the archive. Files that
        /// are there already are left alone, as the user may have changed them. Returns how many were taken out.
        /// </summary>
        public static int TakeOut(ModProject project, IEnumerable<ProjectFile> files, IProgress<int> progress)
        {
            string data = Path.Combine(project.GetModFolder(), "Data");
            // Checked before anything is written.
            var plan = files.Where(f => f.Archived != null).Select(f => new { File = f, Target = SafePath.Inside(data, f.Name) }).ToList();
            int done = 0, taken = 0;
            foreach (var item in plan)
            {
                if (!File.Exists(item.Target))
                {
                    ArchiveReader.Extract(item.File.Path, item.File.Archived, item.Target);
                    taken++;
                }
                progress?.Report(++done * 100 / plan.Count);
            }
            return taken;
        }
    }
}
