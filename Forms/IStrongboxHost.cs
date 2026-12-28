using System;
using System.Threading.Tasks;
using ModTether.Core;
using ModTether.Core.Backups;

namespace ModTether.Forms
{
    /// <summary>What the Strongbox page needs from the main window.</summary>
    internal interface IStrongboxHost
    {
        AppSettings Settings { get; }
        void SaveSettings();

        /// <summary>Null if the game hasn't been found.</summary>
        string GameFolder { get; }

        /// <summary>From StrongboxFactory, for the folders in use now.</summary>
        IStrongbox CreateStrongbox();

        /// <summary>True while mods are being installed or something else is going on.</summary>
        bool IsBusy { get; }

        /// <summary>Runs a job in the background, with the rest of the app held off until it ends. Problems are shown. Returns true if it finished.</summary>
        Task<bool> WorkAsync(string status, Func<string> job);

        /// <summary>Reads the mods afresh, after a restore changed the files.</summary>
        Task ReloadAsync();
    }
}
