using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core
{
    /// <summary>
    /// The game's own list of active plugins, %LOCALAPPDATA%\Fallout4\plugins.txt.
    /// A line starting with * is switched on.
    /// </summary>
    public class PluginList : LoadOrder.IPluginFile
    {
        private static readonly Encoding FileEncoding = Encoding.GetEncoding(28591); // Keeps every byte as it was.
        private readonly string _path;

        public PluginList(string path)
        {
            _path = path;
        }

        public static string DefaultPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Fallout4", "plugins.txt");
        }

        public List<string> ReadLines()
        {
            return File.Exists(_path)
                ? File.ReadAllLines(_path, FileEncoding).ToList()
                : new List<string>();
        }

        private static bool Matches(string line, string plugin)
        {
            return line.Trim().TrimStart('*').Equals(plugin, StringComparison.OrdinalIgnoreCase);
        }

        public bool IsActive(string plugin)
        {
            return ReadLines().Any(l => l.TrimStart().StartsWith("*") && Matches(l, plugin));
        }

        public HashSet<string> ActivePlugins()
        {
            return new HashSet<string>(
                ReadLines().Select(l => l.Trim()).Where(l => l.StartsWith("*")).Select(l => l.TrimStart('*')),
                StringComparer.OrdinalIgnoreCase);
        }

        public void Activate(IEnumerable<string> plugins)
        {
            List<string> lines = ReadLines();
            foreach (string plugin in plugins)
            {
                int at = lines.FindIndex(l => Matches(l, plugin));
                if (at >= 0)
                {
                    lines[at] = "*" + plugin;
                    continue;
                }

                // Master files have to come before ordinary plugins.
                int firstEsp = lines.FindIndex(l => l.TrimEnd().EndsWith(".esp", StringComparison.OrdinalIgnoreCase));
                if (plugin.EndsWith(".esp", StringComparison.OrdinalIgnoreCase) || firstEsp < 0)
                    lines.Add("*" + plugin);
                else
                    lines.Insert(firstEsp, "*" + plugin);
            }
            WriteLines(lines);
        }

        public void Remove(IEnumerable<string> plugins)
        {
            List<string> lines = ReadLines();
            int before = lines.Count;
            foreach (string plugin in plugins)
                lines.RemoveAll(l => Matches(l, plugin));
            if (lines.Count != before)
                WriteLines(lines);
        }

        /// <summary>Writes the whole list. The very first time, a copy is kept of the one from before this app.</summary>
        public void WriteLines(List<string> lines)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            if (!File.Exists(_path))
            {
                File.WriteAllLines(_path, lines, FileEncoding);
                return;
            }

            if (!File.Exists(_path + ".before-mod-manager"))
                File.Copy(_path, _path + ".before-mod-manager");

            // Some people mark this file read-only to stop the launcher changing it; leave it that way.
            FileAttributes attributes = File.GetAttributes(_path);
            File.SetAttributes(_path, attributes & ~FileAttributes.ReadOnly);
            try
            {
                File.WriteAllLines(_path, lines, FileEncoding);
            }
            finally
            {
                File.SetAttributes(_path, attributes);
            }
        }
    }
}
