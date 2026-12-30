using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ModTether.Core.Creatures;
using ModTether.Core.EasyEdits;
using ModTether.Core.Looks;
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

        /// <summary>For changing weapons in a project. Null if the game hasn't been found, which the user has then been told.</summary>
        IEasyEdits EasyEdits(ModProject project);

        /// <summary>For changing creatures in a project. Null if the game hasn't been found, which the user has then been told.</summary>
        ICreatures Creatures(ModProject project);

        /// <summary>For giving armour, weapons and creatures a colour. Call this after EasyEdits or Creatures.</summary>
        ILooks Looks(ModProject project);

        /// <summary>For seeing a project's textures in 3D. Null if the game hasn't been found, which the user has then been told.</summary>
        LiveTools LiveTools(ModProject project);

        /// <summary>The add-ons and mods that a project is for, besides the main game, in words. This reads its files, so it can take a moment.</summary>
        List<string> AddOnsOf(ModProject project);

        /// <summary>True if this project's files are in the game now.</summary>
        bool IsInGame(ModProject project);

        /// <summary>False if the game is running, which the user has then been told.</summary>
        bool CanChangeGame();

        /// <summary>Files in the game that belong to mods installed after this project.</summary>
        ICollection<string> FilesOnTopOf(ModProject project);

        /// <summary>Installs a project as if it were a mod, in place of the last time if it's there already. False if it didn't happen.</summary>
        /// <param name="files">From each file's place in the game folder to where it is now.</param>
        /// <param name="installed">Done as part of it, once the files are in. If this fails, they're taken out again.</param>
        Task<bool> PutInGameAsync(ModProject project, Dictionary<string, string> files, Action installed);

        /// <summary>Uninstalls it, and puts back what it replaced. False if it didn't happen.</summary>
        Task<bool> TakeOutOfGameAsync(ModProject project);

        /// <summary>Where packed mods go: the user's mod folder. Null if that or 7-Zip isn't set up yet, which the user has then been told.</summary>
        string PackFolder();

        /// <summary>Packs a project, and puts it in the mod list. Returns the file, or null if it went wrong, which the user has then been told.</summary>
        /// <param name="pack">Does the packing, with what it's handed, and returns the file.</param>
        Task<string> PackAsync(ModProject project, Func<IModPacker, IProgress<int>, string> pack);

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
