using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ModTether.Core.LoadOrder
{
    /// <summary>Reads the start of plugin files, and remembers it for as long as a file doesn't change.</summary>
    internal static class PluginReader
    {
        private const uint MasterFlag = 0x1;
        private const uint LightFlag = 0x200;

        private static readonly ConcurrentDictionary<string, KeyValuePair<string, PluginHeader>> Known =
            new ConcurrentDictionary<string, KeyValuePair<string, PluginHeader>>(StringComparer.OrdinalIgnoreCase);

        private static readonly string[] Official =
        {
            "Fallout4.esm", "DLCRobot.esm", "DLCworkshop01.esm", "DLCworkshop02.esm", "DLCworkshop03.esm",
            "DLCCoast.esm", "DLCNukaWorld.esm", "DLCUltraHighResolution.esm"
        };

        /// <summary>The game's own plugins, and Creation Club content (ccXXXfo4001-name.esl). The game places these itself.</summary>
        public static bool IsOfficial(string name)
        {
            return Official.Contains(name, StringComparer.OrdinalIgnoreCase) || Regex.IsMatch(name, @"^cc[a-z]{3}fo4\d+", RegexOptions.IgnoreCase);
        }

        /// <summary>The official ones that the game loads, in its own order: the game, its add-ons, and then the Creation Club list in the game's folder.</summary>
        public static List<string> OfficialIn(string gameFolder)
        {
            string list = Path.Combine(gameFolder, "Fallout4.ccc");
            IEnumerable<string> club = File.Exists(list) ? File.ReadAllLines(list).Select(l => l.Trim()).Where(l => l != "") : Enumerable.Empty<string>();
            return Official.Concat(club).Distinct(StringComparer.OrdinalIgnoreCase).Where(p => File.Exists(Path.Combine(gameFolder, "Data", p))).ToList();
        }

        public static bool IsPlugin(string name)
        {
            return new[] { ".esp", ".esm", ".esl" }.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>A file that is missing or can't be read counts as an ordinary plugin that needs nothing.</summary>
        public static PluginHeader Read(string path)
        {
            string type = Path.GetExtension(path).ToLowerInvariant();
            var header = new PluginHeader { IsMaster = type != ".esp", IsLight = type == ".esl" };
            try
            {
                var file = new FileInfo(path);
                if (!file.Exists)
                    return header;
                string stamp = file.Length + " " + file.LastWriteTimeUtc.Ticks;
                if (Known.TryGetValue(path, out KeyValuePair<string, PluginHeader> known) && known.Key == stamp)
                    return known.Value;
                ReadStart(path, header);
                Known[path] = new KeyValuePair<string, PluginHeader>(stamp, header);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return header;
        }

        /// <summary>A plugin starts with a TES4 record. Its flags come first, and each MAST field in it names a plugin it is built on.</summary>
        private static void ReadStart(string path, PluginHeader header)
        {
            using (var reader = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
            {
                long length = reader.BaseStream.Length;
                if (length < 24 || Tag(reader) != "TES4")
                    return;
                long end = Math.Min(length, 24 + (long)reader.ReadUInt32());
                uint flags = reader.ReadUInt32();
                header.IsMaster |= (flags & MasterFlag) != 0;
                header.IsLight |= (flags & LightFlag) != 0;
                reader.BaseStream.Position = 24;
                while (reader.BaseStream.Position + 6 <= end)
                {
                    string tag = Tag(reader);
                    int size = reader.ReadUInt16();
                    if (reader.BaseStream.Position + size > end)
                        break;
                    byte[] data = reader.ReadBytes(size);
                    if (tag == "MAST")
                        header.Masters.Add(Encoding.GetEncoding(28591).GetString(data).TrimEnd('\0'));
                }
            }
        }

        private static string Tag(BinaryReader reader)
        {
            return Encoding.ASCII.GetString(reader.ReadBytes(4));
        }
    }
}
