using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>A kind of file to choose in a drop-down, with how many there are.</summary>
    internal class KindChoice
    {
        public string Name;
        public int Count;

        /// <summary>One for each kind. There's one for all textures, and one for each sort, such as "Texture: colour".</summary>
        public static IEnumerable<KindChoice> For(List<ProjectFile> files)
        {
            return files.Select(f => f.Kind).Concat(files.Where(f => f.Kind.Contains(": ")).Select(f => f.Kind.Substring(0, f.Kind.IndexOf(": "))))
                .GroupBy(k => k).OrderBy(g => g.Key).Select(g => new KindChoice { Name = g.Key, Count = g.Count() });
        }

        public static bool Fits(ProjectFile file, string kind)
        {
            return file.Kind == kind || file.Kind.StartsWith(kind + ": ", StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return Name + " (" + Count.ToString("N0") + ")";
        }
    }
}
