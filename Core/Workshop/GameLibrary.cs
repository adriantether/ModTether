using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Fallout 4's own textures, models and so on, from the archives of the game and its add-ons, to start something new from. It only reads
    /// those. Creation Club items and other people's mods are left out, as they aren't there to be built on without asking.
    /// </summary>
    internal static class GameLibrary
    {
        private static readonly Regex Official = new Regex(@"^(Fallout4 - |DLC(Robot|workshop0\d|Coast|NukaWorld|UltraHighResolution)\b).*\.ba2$", RegexOptions.IgnoreCase);

        /// <summary>There can be hundreds of thousands, so each is kept as small as possible. Copy reads the rest again.</summary>
        public static List<ProjectFile> Load(string game, IProgress<int> progress)
        {
            string data = Path.Combine(game, "Data");
            List<string> archives = !Directory.Exists(data) ? new List<string>()
                : Directory.GetFiles(data, "*.ba2").Where(f => Official.IsMatch(Path.GetFileName(f))).OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
            if (archives.Count == 0)
                throw new WorkshopException("None of the game's own archives were found in its Data folder.");
            var files = new List<ProjectFile>();
            for (int i = 0; i < archives.Count; i++)
            {
                string archive = archives[i];
                try
                {
                    files.AddRange(ArchiveReader.List(archive).Select(f => new ProjectFile
                    {
                        Path = archive,
                        Name = f.Name,
                        Kind = FileKinds.Of(f.Name).Name,
                        Size = f.Size,
                        Place = FilePlace.InArchive
                    }));
                }
                catch (Exception ex) when (ex is WorkshopException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    files.Add(new ProjectFile { Path = archive, Name = Path.GetFileName(archive), Kind = "Archive", Place = FilePlace.Loose, Problem = "What's inside it can't be shown. " + ex.Message });
                }
                progress?.Report((i + 1) * 100 / archives.Count);
            }
            return files.OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Copies files into a project. One that the project has already is left alone. Returns how many were copied.</summary>
        public static int Copy(ModProject project, IEnumerable<ProjectFile> files, IProgress<int> progress)
        {
            var wanted = new List<ProjectFile>();
            foreach (IGrouping<string, ProjectFile> archive in files.Where(f => f.Place == FilePlace.InArchive).GroupBy(f => f.Path))
            {
                var names = new HashSet<string>(archive.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);
                wanted.AddRange(ArchiveReader.List(archive.Key).Where(f => names.Contains(f.Name))
                    .Select(f => new ProjectFile { Path = archive.Key, Name = f.Name, Place = FilePlace.InArchive, Archived = f }));
            }
            return ProjectFiles.TakeOut(project, wanted, progress);
        }
    }
}
