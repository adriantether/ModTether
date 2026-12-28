using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core
{
    /// <summary>
    /// Works out where an unpacked mod's files belong. Authors pack mods in many ways: with a Data folder,
    /// without one, inside an extra folder, or as files for the main game folder.
    /// Paths going in are relative to the unpack folder, with forward slashes.
    /// </summary>
    public class ArchiveLayout
    {
        private static readonly HashSet<string> DataFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "meshes", "textures", "materials", "scripts", "sound", "music", "interface", "f4se", "mcm", "video",
            "strings", "vis", "lodsettings", "seq", "shadersfx", "tools", "programs", "aaf", "terrain", "lod",
            "geometries", "planetdata"
        };

        private static readonly string[] PluginTypes = { ".esp", ".esm", ".esl" };
        private static readonly string[] DataFileTypes = { ".esp", ".esm", ".esl", ".ba2" };
        private static readonly string[] ProgramTypes = { ".exe", ".dll", ".asi" };
        private static readonly string[] DocumentTypes =
        {
            ".txt", ".md", ".pdf", ".rtf", ".doc", ".docx", ".html", ".htm", ".url", ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        // DLLs that really do belong beside Fallout4.exe. Any other loose DLL is an F4SE plugin.
        private static readonly string[] GameFolderDlls =
        {
            "d3d11", "dxgi", "d3dcompiler", "d3d9", "dinput8", "winhttp", "version", "xinput", "x3daudio", "winmm",
            "binkw64", "steam_api64", "f4se_", "tbb", "enb", "nvngx"
        };

        private static readonly string[] GameSubfolders = { "enbseries", "reshade-shaders", "reshade-presets" };

        /// <summary>Unpacked path to path in the game folder.</summary>
        public Dictionary<string, string> Map { get; private set; } = new Dictionary<string, string>();

        /// <summary>Filled instead of Map when the archive holds several versions to choose between.</summary>
        public List<string> Choices { get; private set; } = new List<string>();

        public static bool IsPlugin(string path)
        {
            return PluginTypes.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>The part of the path before fomod/ModuleConfig.xml, or null if there is no installer.</summary>
        public static string FindFomodBase(IEnumerable<string> files)
        {
            const string config = "fomod/ModuleConfig.xml";
            string hit = files
                .Where(f => f.EndsWith(config, StringComparison.OrdinalIgnoreCase)
                    && (f.Length == config.Length || f[f.Length - config.Length - 1] == '/'))
                .OrderBy(f => f.Length)
                .FirstOrDefault();
            return hit == null ? null : hit.Substring(0, hit.Length - config.Length);
        }

        /// <summary>Returns null when nothing in the archive looks like a Fallout 4 mod.</summary>
        public static ArchiveLayout Analyse(IList<string> files)
        {
            return Analyse(files, "", "");
        }

        /// <param name="prefix">Folder to look in, "" or ending with a slash.</param>
        public static ArchiveLayout Analyse(IList<string> files, string prefix, string folderName)
        {
            var layout = new ArchiveLayout();
            List<string> inside = files
                .Where(f => f.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Select(f => f.Substring(prefix.Length))
                .ToList();
            List<string> loose = inside.Where(f => f.IndexOf('/') < 0).ToList();
            List<string> folders = inside
                .Where(f => f.IndexOf('/') > 0)
                .Select(f => f.Substring(0, f.IndexOf('/')))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(f => !f.Equals("fomod", StringComparison.OrdinalIgnoreCase))
                .ToList();

            bool hasPrograms = loose.Any(f => HasType(f, ProgramTypes));

            // 1. A Data folder: it lines up with the game's own. Programs beside it go beside Fallout4.exe.
            if (folders.Contains("Data", StringComparer.OrdinalIgnoreCase))
            {
                foreach (string file in inside)
                {
                    if (file.StartsWith("Data/", StringComparison.OrdinalIgnoreCase))
                        layout.Map[prefix + file] = "Data/" + file.Substring(5);
                    else if (hasPrograms && IsGameFolderFile(file))
                        layout.Map[prefix + file] = file;
                }
                return layout;
            }

            // 2. No Data folder, but its usual contents.
            if (folders.Any(DataFolders.Contains) || loose.Any(f => HasType(f, DataFileTypes)))
            {
                foreach (string file in inside)
                {
                    bool looseDocument = file.IndexOf('/') < 0 && HasType(file, DocumentTypes);
                    if (!looseDocument && !file.StartsWith("fomod/", StringComparison.OrdinalIgnoreCase))
                        layout.Map[prefix + file] = "Data/" + file;
                }
                return layout;
            }

            // 3. Loose programs: an F4SE plugin, or something like ENB for the game folder.
            if (hasPrograms)
            {
                bool f4sePlugin = folderName.Equals("Plugins", StringComparison.OrdinalIgnoreCase)
                    || (!loose.Any(f => HasType(f, new[] { ".exe", ".asi" })) && !loose.Any(IsGameFolderDll));
                foreach (string file in inside)
                {
                    if (f4sePlugin)
                        layout.Map[prefix + file] = "Data/F4SE/Plugins/" + file;
                    else if (!HasType(file, DocumentTypes) || file.IndexOf('/') > 0)
                        layout.Map[prefix + file] = file;
                }
                return layout;
            }

            // 4. Nothing here; look one folder further in.
            var usable = new List<KeyValuePair<string, ArchiveLayout>>();
            foreach (string folder in folders)
            {
                ArchiveLayout inner = Analyse(files, prefix + folder + "/", folder);
                if (inner != null)
                    usable.Add(new KeyValuePair<string, ArchiveLayout>(prefix + folder + "/", inner));
            }
            if (usable.Count == 0)
                return null;
            if (usable.Count == 1)
                return usable[0].Value;
            layout.Choices.AddRange(usable.Select(u => u.Key));
            return layout;
        }

        private static bool HasType(string file, string[] types)
        {
            return types.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase);
        }

        private static bool IsGameFolderDll(string file)
        {
            return HasType(file, new[] { ".dll" })
                && GameFolderDlls.Any(d => file.StartsWith(d, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsGameFolderFile(string file)
        {
            int slash = file.IndexOf('/');
            if (slash < 0)
                return HasType(file, ProgramTypes) || HasType(file, new[] { ".ini" });
            return GameSubfolders.Contains(file.Substring(0, slash), StringComparer.OrdinalIgnoreCase);
        }
    }
}
