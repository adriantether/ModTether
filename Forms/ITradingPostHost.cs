using ModTether.Core.NexusMods;

namespace ModTether.Forms
{
    /// <summary>What the Trading Post page needs from the main window.</summary>
    internal interface ITradingPostHost
    {
        /// <summary>Installed, Downloaded, Downloading, or empty for a mod that isn't on this PC.</summary>
        string WhereIs(NexusMod mod);

        /// <summary>The same as a sentence, with the version, or null for a mod that isn't on this PC.</summary>
        string DescribeOwned(NexusMod mod);

        /// <summary>How many requests were used, and how many are left if that's known. In words.</summary>
        string DescribeUse();

        /// <summary>Call this after asking Nexus something, so that the numbers in the main window are right.</summary>
        void ShowUse();

        /// <summary>Why mods can't be downloaded here, or null if they can.</summary>
        string WhyNoDownload();

        /// <summary>What's good to know before downloading, or null if there's nothing special.</summary>
        string DownloadNote();

        /// <summary>Shows the files of a mod, and downloads the ones that the user picks.</summary>
        void ChooseDownload(NexusMod mod);

        void OpenDownloads();

        /// <summary>Opens a web page.</summary>
        void OpenPage(string address);
    }
}
