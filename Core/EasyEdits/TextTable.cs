using System;
using System.Collections.Generic;
using System.IO;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// The texts of a plugin that keeps them in files of their own, one for each language: names in .strings, and longer ones in .dlstrings and
    /// .ilstrings. Those are in the Strings folder, or in one of the plugin's archives.
    /// </summary>
    internal class TextTable
    {
        private readonly IGameSource _game;
        private readonly string _plugin;
        private readonly Dictionary<string, Dictionary<uint, byte[]>> _files = new Dictionary<string, Dictionary<uint, byte[]>>();

        public TextTable(IGameSource game, string plugin)
        {
            _game = game;
            _plugin = Path.GetFileNameWithoutExtension(plugin);
        }

        /// <summary>The text with this number, as it is in the file, or null.</summary>
        /// <param name="ending">Where it should be.</param>
        public byte[] Find(uint number, string ending)
        {
            foreach (string kind in new[] { ending, ".strings", ".dlstrings", ".ilstrings" })
            {
                if (File(kind).TryGetValue(number, out byte[] text))
                    return text;
            }
            return null;
        }

        private Dictionary<uint, byte[]> File(string ending)
        {
            if (!_files.TryGetValue(ending, out Dictionary<uint, byte[]> file))
            {
                byte[] data = Get(_game.Language, ending) ?? (_game.Language == "en" ? null : Get("en", ending));
                _files[ending] = file = data == null ? new Dictionary<uint, byte[]>() : Read(data, ending != ".strings");
            }
            return file;
        }

        private byte[] Get(string language, string ending)
        {
            string name = "Strings/" + _plugin + "_" + language + ending;
            string loose = Path.Combine(_game.DataFolder, name.Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(loose))
                return System.IO.File.ReadAllBytes(loose);
            foreach (string archive in new[] { " - Main.ba2", " - Interface.ba2" })
            {
                string path = Path.Combine(_game.DataFolder, _plugin + archive);
                byte[] data = System.IO.File.Exists(path) ? _game.ReadArchived(path, name) : null;
                if (data != null)
                    return data;
            }
            return null;
        }

        /// <summary>It starts with how many there are and how long all the text is. Then for each its number and place, and then the text.</summary>
        /// <param name="hasLengths">True if each text has its length in front.</param>
        private static Dictionary<uint, byte[]> Read(byte[] data, bool hasLengths)
        {
            var texts = new Dictionary<uint, byte[]>();
            long count = data.Length < 8 ? 0 : BitConverter.ToUInt32(data, 0);
            long start = 8 + 8 * count;
            if (start > data.Length)
                throw new EasyEditsException("One of the game's text files is damaged.");
            for (int i = 0; i < count; i++)
            {
                long at = start + BitConverter.ToUInt32(data, 12 + 8 * i) + (hasLengths ? 4 : 0);
                if (at >= data.Length)
                    continue;
                int end = Array.IndexOf(data, (byte)0, (int)at);
                var text = new byte[(end < 0 ? data.Length : end) - at + 1]; // With a zero at the end, as in a plugin.
                Array.Copy(data, at, text, 0, text.Length - 1);
                texts[BitConverter.ToUInt32(data, 8 + 8 * i)] = text;
            }
            return texts;
        }
    }
}
