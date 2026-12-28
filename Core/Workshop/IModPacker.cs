using System;
using System.Collections.Generic;

namespace ModTether.Core.Workshop
{
    /// <summary>Makes archives. The app lends one to the Workshop, which only knows this much about it.</summary>
    public interface IModPacker
    {
        /// <summary>Adds files to an archive, and makes it if it isn't there.</summary>
        /// <param name="folder">Where the files are.</param>
        /// <param name="files">Their places in that folder, with forward slashes. They keep those in the archive.</param>
        /// <param name="percent">Told the percentage that is done, or null.</param>
        void Add(string archive, string folder, IReadOnlyCollection<string> files, Action<int> percent);
    }
}
