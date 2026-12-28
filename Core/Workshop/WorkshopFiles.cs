using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace ModTether.Core.Workshop
{
    /// <summary>What the Workshop remembers between runs.</summary>
    internal class WorkshopSettings
    {
        /// <summary>From a tool's id to where the user said it is.</summary>
        public Dictionary<string, string> Tools { get; set; } = new Dictionary<string, string>();
        /// <summary>Null for the usual place.</summary>
        public string ProjectFolder { get; set; }
        public string LastAuthor { get; set; }
    }

    /// <summary>Reads and writes the Workshop's own files.</summary>
    internal static class WorkshopFiles
    {
        private static readonly JsonSerializerOptions Readable = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>Null if it isn't there or can't be understood.</summary>
        public static T Load<T>(string path) where T : class
        {
            if (!File.Exists(path))
                return null;
            string text = File.ReadAllText(path, Encoding.UTF8);
            try
            {
                return JsonSerializer.Deserialize<T>(text);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static void Save<T>(string path, T value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(value, Readable), Encoding.UTF8); // A side file first, so that a crash can't leave half of one.
            File.Copy(path + ".tmp", path, true);
            File.Delete(path + ".tmp");
        }
    }
}
