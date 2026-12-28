using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core
{
    /// <summary>
    /// One of the game's ini files. Only the values that are changed are touched: the order, spacing, notes and anything
    /// the app doesn't know about stay just as they were.
    /// </summary>
    public class IniFile
    {
        private static readonly Encoding Strict = new UTF8Encoding(false, true);

        private Encoding _encoding = new UTF8Encoding(false);
        private string _saved = "";
        private string _text = "";

        public IniFile(string path)
        {
            FilePath = path;
            Reload();
        }

        public string FilePath { get; private set; }

        public string Name
        {
            get { return Path.GetFileName(FilePath); }
        }

        /// <summary>The whole file, with any changes that haven't been saved yet.</summary>
        public string Text
        {
            get { return _text; }
            set { _text = value ?? ""; }
        }

        public bool IsChanged
        {
            get { return _text != _saved; }
        }

        /// <summary>Reads the file again and forgets any changes.</summary>
        public void Reload()
        {
            _text = _saved = ReadText(out _encoding);
        }

        /// <summary>True if something else, such as the game or another mod manager, has written to the file since it was read.</summary>
        public bool ChangedOutside()
        {
            return ReadText(out _) != _saved;
        }

        /// <summary>The value as it is in the file that was last read or saved, or null if it isn't there.</summary>
        public string GetSaved(string section, string key)
        {
            return Find(_saved, section, key);
        }

        /// <summary>The value including unsaved changes, or null if it isn't there.</summary>
        public string Get(string section, string key)
        {
            return Find(_text, section, key);
        }

        public void Set(string section, string key, string value)
        {
            string newLine = _text.Contains("\n") && !_text.Contains("\r\n") ? "\n" : "\r\n";
            List<string> lines = Split(_text);
            int start = lines.FindIndex(l => IsHeading(l, section));
            if (start < 0)
            {
                if (lines.Count > 0 && lines[lines.Count - 1] == "")
                    lines.RemoveAt(lines.Count - 1); // The empty piece after the last line's ending.
                lines.Add("[" + section + "]");
                lines.Add(key + "=" + value);
                lines.Add("");
                _text = string.Join(newLine, lines);
                return;
            }

            int end = start + 1;
            while (end < lines.Count && !lines[end].TrimStart().StartsWith("["))
            {
                if (IsKey(lines[end], key))
                {
                    lines[end] = lines[end].Substring(0, lines[end].IndexOf('=') + 1) + value;
                    _text = string.Join(newLine, lines);
                    return;
                }
                end++;
            }
            while (end > start + 1 && lines[end - 1].Trim() == "")
                end--; // Goes straight after the section's last setting, not after the gap below it.
            lines.Insert(end, key + "=" + value);
            if (end == lines.Count - 1)
                lines.Add("");
            _text = string.Join(newLine, lines);
        }

        /// <summary>Writes the file, which keeps its encoding, and stays read-only if it was.</summary>
        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            bool locked = File.Exists(FilePath) && (File.GetAttributes(FilePath) & FileAttributes.ReadOnly) != 0;
            if (locked)
                File.SetAttributes(FilePath, File.GetAttributes(FilePath) & ~FileAttributes.ReadOnly);
            try
            {
                File.WriteAllText(FilePath, _text, _encoding);
                _saved = _text;
            }
            finally
            {
                if (locked)
                    File.SetAttributes(FilePath, File.GetAttributes(FilePath) | FileAttributes.ReadOnly);
            }
        }

        private string ReadText(out Encoding encoding)
        {
            encoding = new UTF8Encoding(false);
            if (!File.Exists(FilePath))
                return "";
            byte[] bytes = File.ReadAllBytes(FilePath);
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                encoding = new UTF8Encoding(true);
                return encoding.GetString(bytes, 3, bytes.Length - 3);
            }
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
            {
                encoding = Encoding.Unicode;
                return encoding.GetString(bytes, 2, bytes.Length - 2);
            }
            try
            {
                return Strict.GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                // Older Western text. This encoding keeps every byte as it was.
                encoding = Encoding.GetEncoding("iso-8859-1");
                return encoding.GetString(bytes);
            }
        }

        private static List<string> Split(string text)
        {
            return text.Length == 0 ? new List<string>() : text.Replace("\r\n", "\n").Split('\n').ToList();
        }

        private static string Find(string text, string section, string key)
        {
            // Like Windows itself, only the first section with this name counts, and the first line in it.
            string line = Split(text)
                .SkipWhile(l => !IsHeading(l, section)).Skip(1)
                .TakeWhile(l => !l.TrimStart().StartsWith("["))
                .FirstOrDefault(l => IsKey(l, key));
            if (line == null)
                return null;
            string value = line.Substring(line.IndexOf('=') + 1).Trim();
            return value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"' ? value.Substring(1, value.Length - 2) : value;
        }

        private static bool IsHeading(string line, string section)
        {
            line = line.Trim();
            return line.StartsWith("[") && line.EndsWith("]")
                && line.Substring(1, line.Length - 2).Trim().Equals(section, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsKey(string line, string key)
        {
            int equals = line.IndexOf('=');
            return equals > 0 && line.Substring(0, equals).Trim().Equals(key, StringComparison.OrdinalIgnoreCase);
        }
    }
}
