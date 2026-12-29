using System;
using System.IO;

namespace ModTether.Core.Looks
{
    /// <summary>The game's files name each other in several ways: with either slash, any capitals, and with or without the folder that they're all in.</summary>
    internal static class GameNames
    {
        /// <summary>The name below a folder such as materials, in small letters, with forward slashes.</summary>
        public static string Below(string folder, string name)
        {
            name = (name ?? "").Trim().Replace('\\', '/').ToLowerInvariant();
            int at = ("/" + name).LastIndexOf("/" + folder + "/", StringComparison.Ordinal);
            return (at < 0 ? name : name.Substring(at + folder.Length + 1)).TrimStart('/');
        }

        /// <summary>For the name of a file: just plain letters and numbers.</summary>
        public static string Stem(string name)
        {
            string stem = "";
            foreach (char c in Path.GetFileNameWithoutExtension(name))
                stem += c < 128 && char.IsLetterOrDigit(c) ? c : '_';
            return stem == "" ? "part" : stem.Length > 60 ? stem.Substring(0, 60) : stem;
        }
    }
}
