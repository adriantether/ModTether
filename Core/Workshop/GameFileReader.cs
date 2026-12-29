using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Reads one of the game's files the way the game finds it: a loose file goes first, and otherwise it's in the archive of the last plugin that has
    /// it. An archive belongs to the plugin that its name starts with. The lists of what's in each are kept, as those take a moment to read.
    /// </summary>
    internal class GameFileReader
    {
        private readonly string _folder;
        private readonly List<string> _archives;
        private readonly Dictionary<string, Dictionary<string, ArchivedFile>> _lists = new Dictionary<string, Dictionary<string, ArchivedFile>>();

        /// <param name="folder">The game's Data folder.</param>
        /// <param name="plugins">The plugins that the game loads, first to last.</param>
        public GameFileReader(string folder, IEnumerable<string> plugins)
        {
            _folder = folder;
            List<string> all = Directory.GetFiles(folder, "*.ba2").OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase).ToList();
            _archives = plugins.Reverse().SelectMany(p => all.Where(a => Path.GetFileName(a).StartsWith(Path.GetFileNameWithoutExtension(p) + " - ", StringComparison.OrdinalIgnoreCase))).Distinct().ToList();
        }

        /// <summary>The file, or null if there isn't one.</summary>
        /// <param name="name">Its place in the Data folder, with forward slashes. Capitals don't matter.</param>
        public byte[] Read(string name)
        {
            string loose = SafePath.Inside(_folder, name);
            if (File.Exists(loose))
                return File.ReadAllBytes(loose);
            bool isTexture = name.StartsWith("textures/", StringComparison.OrdinalIgnoreCase);
            foreach (string archive in _archives.Where(a => MayHave(Path.GetFileNameWithoutExtension(a), isTexture)))
            {
                if (ListOf(archive).TryGetValue(name, out ArchivedFile file))
                    return ArchiveReader.Read(archive, file);
            }
            return null;
        }

        /// <summary>The names of all the files that Read can find in a folder and the ones inside it.</summary>
        /// <param name="ending">Such as .nif</param>
        public IEnumerable<string> List(string folder, string ending)
        {
            bool isTexture = folder.StartsWith("textures", StringComparison.OrdinalIgnoreCase);
            string loose = SafePath.Inside(_folder, folder);
            IEnumerable<string> names = !Directory.Exists(loose) ? new string[0]
                : Directory.EnumerateFiles(loose, "*" + ending, SearchOption.AllDirectories).Select(f => f.Substring(_folder.Length).TrimStart(Path.DirectorySeparatorChar).Replace(Path.DirectorySeparatorChar, '/'));
            return names.Concat(_archives.Where(a => MayHave(Path.GetFileNameWithoutExtension(a), isTexture)).SelectMany(a => ListOf(a).Keys)
                .Where(n => n.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase) && n.EndsWith(ending, StringComparison.OrdinalIgnoreCase))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>Saves looking through hundreds of thousands of sounds for a texture.</summary>
        private static bool MayHave(string archive, bool isTexture)
        {
            string kind = archive.Substring(archive.LastIndexOf(" - ", StringComparison.Ordinal) + 3);
            bool Starts(string word) => kind.StartsWith(word, StringComparison.OrdinalIgnoreCase);
            return isTexture == Starts("Textures") && !Starts("Voices") && !Starts("Sounds") && !Starts("Animations");
        }

        private Dictionary<string, ArchivedFile> ListOf(string archive)
        {
            if (!_lists.TryGetValue(archive, out Dictionary<string, ArchivedFile> list))
            {
                list = new Dictionary<string, ArchivedFile>(StringComparer.OrdinalIgnoreCase);
                try
                {
                    foreach (ArchivedFile file in ArchiveReader.List(archive))
                        list[file.Name] = file;
                }
                catch (WorkshopException)
                {
                    // The game can't use this one either, so the file comes from somewhere else.
                }
                _lists[archive] = list;
            }
            return list;
        }
    }
}
