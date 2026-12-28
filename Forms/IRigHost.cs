using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModTether.Core;

namespace ModTether.Forms
{
    /// <summary>What Rigs needs from the main window, which looks after the mods and modpacks.</summary>
    internal interface IRigHost
    {
        /// <summary>The name of the rig switched to last, or null. Remembered between runs.</summary>
        string ActiveRig { get; set; }

        /// <summary>By name. Empty if the game hasn't been found.</summary>
        List<Modpack> Packs { get; }

        /// <summary>How many of a pack's mods are installed, and how many it has.</summary>
        void CountMods(Modpack pack, out int installed, out int all);

        PackChange PlanChange(Modpack leave, Modpack join);

        /// <summary>Shows what a change would do to the mods, under a question. Cancel if it can't be done.</summary>
        DialogResult AskAboutMods(string question, string answers, PackChange change, MessageBoxButtons buttons);

        /// <summary>Carries out a change. Returns what was done, in words, including anything that didn't work.</summary>
        Task<string> ChangeModsAsync(PackChange change);
    }
}
