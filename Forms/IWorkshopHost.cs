using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ModTether.Core.Workshop;

namespace ModTether.Forms
{
    /// <summary>What the Workshop page needs from the main window.</summary>
    internal interface IWorkshopHost
    {
        /// <summary>The mods that a project can start as a copy of, by name.</summary>
        List<ModToCopy> ModsToCopy();

        /// <summary>
        /// Gets a mod's files ready, asks about its options if it has any, and hands it over to be copied. The files are only there until that
        /// is done. Null if the user cancels, or if it went wrong, which the user has then been told.
        /// </summary>
        Task<ModProject> CopyAsync(string modId, Func<IModSource, IProgress<int>, ModProject> copy);

        /// <summary>Opens a folder, program or web page.</summary>
        void OpenTarget(string target);
    }

    internal class ModToCopy
    {
        public string Id;
        public string Name;
        public string Version;
        public string Author;

        public override string ToString()
        {
            return Name + (string.IsNullOrEmpty(Version) ? "" : "  " + Version);
        }
    }
}
