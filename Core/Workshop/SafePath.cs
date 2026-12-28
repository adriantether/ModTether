using System;
using System.IO;

namespace ModTether.Core.Workshop
{
    /// <summary>Works out where a file from a mod goes. The names in mods and archives come from other people, so they can't be trusted.</summary>
    internal static class SafePath
    {
        /// <param name="relative">With forward slashes.</param>
        public static string Inside(string folder, string relative)
        {
            string root = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
            // A colon would make a hidden stream of another file, or point to another drive.
            string path = relative.Contains(":") ? "" : Path.GetFullPath(Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase) || path.Length == root.Length)
                throw new WorkshopException("This mod has a file that would go outside the project, so it was stopped:" + Environment.NewLine + relative);
            return path;
        }
    }
}
