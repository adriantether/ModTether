using System.Threading;
using System.Threading.Tasks;
using ModTether.Core.Nexus;

namespace ModTether.Forms
{
    /// <summary>What the Downloads page, and the window to choose a file in, need from the main window.</summary>
    internal interface IDownloadsHost
    {
        /// <summary>How many megabytes a download can be before the user is asked first. Null for no question.</summary>
        int? WarnAbove { get; set; }

        /// <summary>The files on a mod's page. Null if the page is hidden or was removed.</summary>
        Task<NexusModFiles> FindFilesAsync(int modId, CancellationToken stop);

        /// <summary>True if the file is in the mod folder.</summary>
        bool IsHere(NexusFile file);

        /// <summary>How long that many bytes will take, in words, going by what was downloaded before. Null if there's no telling.</summary>
        string GuessTime(long bytes);

        /// <summary>True for a free account, where each download has to be started on the site.</summary>
        bool NeedsSite { get; }

        /// <summary>True if the Mod Manager Download buttons on the site come to this app. Setting it tells the user if that doesn't work.</summary>
        bool TakesLinks { get; set; }

        /// <summary>Checks if a link gets here, and tells the user.</summary>
        void TestLinks();

        /// <summary>Which program gets them now, in a sentence.</summary>
        string DescribeLinks();

        /// <summary>The files of a mod, on the site.</summary>
        void OpenModPage(int modId);

        void OpenPage(string address);

        void OpenModFolder();

        void OpenTradingPost();
    }
}
