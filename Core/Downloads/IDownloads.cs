using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Downloads
{
    /// <summary>
    /// Downloads files, a few at a time, and keeps track of them. The rest wait their turn. The forms only know this interface and the plain data it hands
    /// out, and get it from DownloadsFactory. It knows nothing about Nexus Mods or about mods: what it's lent is an IDownloadSource, which says where a file is.
    /// Make it and use it on the window's own thread. Changed comes on that thread too. What goes wrong with a download is in its Problem, so only Add throws.
    /// </summary>
    public interface IDownloads
    {
        /// <summary>All of them, the oldest first, until they're cleared.</summary>
        IReadOnlyList<Download> All { get; }

        /// <summary>Bytes in a second, as it went lately. Null until something has been downloaded.</summary>
        double? UsualSpeed { get; }

        /// <summary>Something about one of them changed, or there's one more or less. While one is running that's a few times in a second.</summary>
        event EventHandler Changed;

        /// <summary>One has arrived, and is in its folder.</summary>
        event EventHandler<DownloadEventArgs> Arrived;

        /// <summary>Puts a file in the queue, and starts it if there's room. If that file is in the queue already, it gives that one. Throws a DownloadException if it can't be downloaded.</summary>
        Download Add(DownloadRequest request);

        /// <summary>Stops it, and removes what had arrived.</summary>
        void Cancel(Download download);

        /// <summary>Puts one that failed or was cancelled back in the queue. After a lost connection it carries on from where it was.</summary>
        void Retry(Download download);

        /// <summary>Takes the ones that aren't busy or waiting off the list. The files stay.</summary>
        void ClearFinished();

        /// <summary>Cancels all of them, and is done when nothing is being written any more.</summary>
        Task StopAsync();
    }

    /// <summary>What the app lends to this.</summary>
    public interface IDownloadSource
    {
        /// <summary>Where the file is on the internet. Only asked when it's that one's turn, as such an address often only works for a while. If there's no address, throw a DownloadException that says why, or an IOException if it's only the connection, and then it's tried again.</summary>
        Task<Uri> FindAsync(DownloadRequest request, CancellationToken stop);
    }
}
