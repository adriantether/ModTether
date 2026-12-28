using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ModTether.Core
{
    /// <summary>
    /// Fallout 4 ignores loose textures, meshes and scripts until two lines are set in
    /// Documents\My Games\Fallout4\Fallout4Custom.ini. The menu calls this Show mods' textures and models in the game.
    /// </summary>
    public static class LooseFiles
    {
        public static string DefaultPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "My Games", "Fallout4", "Fallout4Custom.ini");
        }

        public static bool IsEnabled(string iniPath)
        {
            if (!File.Exists(iniPath))
                return false;
            List<string> section = ArchiveSection(File.ReadAllLines(iniPath).ToList(), out _);
            return section.Any(l => IsSetting(l, "bInvalidateOlderFiles") && ValueOf(l) == "1")
                && section.Any(l => IsSetting(l, "sResourceDataDirsFinal") && ValueOf(l) == "");
        }

        public static void Enable(string iniPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(iniPath));
            List<string> lines = File.Exists(iniPath) ? File.ReadAllLines(iniPath).ToList() : new List<string>();
            if (File.Exists(iniPath) && !File.Exists(iniPath + ".before-mod-manager"))
                File.Copy(iniPath, iniPath + ".before-mod-manager");

            int start;
            List<string> section = ArchiveSection(lines, out start);
            if (start < 0)
            {
                if (lines.Count > 0 && lines[lines.Count - 1].Trim() != "")
                    lines.Add("");
                lines.Add("[Archive]");
                start = lines.Count - 1;
            }
            else
            {
                lines.RemoveRange(start + 1, section.Count);
                section.RemoveAll(l => IsSetting(l, "bInvalidateOlderFiles") || IsSetting(l, "sResourceDataDirsFinal"));
                lines.InsertRange(start + 1, section);
            }
            lines.Insert(start + 1, "bInvalidateOlderFiles=1");
            lines.Insert(start + 2, "sResourceDataDirsFinal=");
            File.WriteAllLines(iniPath, lines);
        }

        private static List<string> ArchiveSection(List<string> lines, out int start)
        {
            start = lines.FindIndex(l => l.Trim().Equals("[Archive]", StringComparison.OrdinalIgnoreCase));
            return start < 0
                ? new List<string>()
                : lines.Skip(start + 1).TakeWhile(l => !l.TrimStart().StartsWith("[")).ToList();
        }

        private static bool IsSetting(string line, string name)
        {
            int equals = line.IndexOf('=');
            return equals > 0 && line.Substring(0, equals).Trim().Equals(name, StringComparison.OrdinalIgnoreCase);
        }

        private static string ValueOf(string line)
        {
            return line.Substring(line.IndexOf('=') + 1).Trim();
        }
    }
}
