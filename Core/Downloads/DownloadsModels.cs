using System;
using System.Threading;

namespace ModTether.Core.Downloads
{
    /// <summary>A file can't be downloaded. The message is for the user.</summary>
    public class DownloadException : Exception
    {
        public DownloadException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>Which file to get, and where to put it.</summary>
    public class DownloadRequest
    {
        /// <summary>For whoever made the request, such as the number of a mod and of its file. The downloader itself only passes them on.</summary>
        public int ModId { get; set; }
        public long FileId { get; set; }
        /// <summary>What it's called in the list.</summary>
        public string Title { get; set; }
        public string FileName { get; set; }
        public string Folder { get; set; }
        /// <summary>In bytes, as far as it's known beforehand. Null if it isn't.</summary>
        public long? Size { get; set; }
    }

    public enum DownloadState { Waiting, Running, Done, Failed, Cancelled }

    /// <summary>One file in the queue, and how it's going.</summary>
    public class Download
    {
        internal Download(DownloadRequest request, string path)
        {
            Request = request;
            Path = path;
            Total = request.Size;
        }

        public DownloadRequest Request { get; }
        /// <summary>Where the file goes. It's only there once it's done.</summary>
        public string Path { get; }
        public DownloadState State { get; internal set; }
        /// <summary>In bytes.</summary>
        public long Received { get; internal set; }
        /// <summary>In bytes. Null if nobody has said yet.</summary>
        public long? Total { get; internal set; }
        /// <summary>Bytes in a second. 0 if nothing is coming.</summary>
        public double Speed { get; internal set; }
        /// <summary>What went wrong, or what it's waiting for. Null if there's nothing to say.</summary>
        public string Problem { get; internal set; }

        /// <summary>Waiting for its turn, or on its way.</summary>
        public bool IsActive
        {
            get { return State == DownloadState.Waiting || State == DownloadState.Running; }
        }

        public bool CanRetry
        {
            get { return (State == DownloadState.Failed || State == DownloadState.Cancelled) && Stop == null; }
        }

        /// <summary>Null if the size isn't known.</summary>
        public int? Percent
        {
            get { return State == DownloadState.Done ? 100 : Total > 0 ? (int)Math.Min(100, Received * 100 / Total.Value) : (int?)null; }
        }

        /// <summary>Null if there's no telling.</summary>
        public TimeSpan? TimeLeft
        {
            get { return State == DownloadState.Running && Total != null && Speed > 0 ? TimeSpan.FromSeconds(Math.Min(1e6, Math.Max(0, Total.Value - Received) / Speed)) : (TimeSpan?)null; }
        }

        /// <summary>Null when nobody is working on it.</summary>
        internal CancellationTokenSource Stop;
        /// <summary>What has arrived is good, so the rest can be added to it.</summary>
        internal bool CanCarryOn;
        /// <summary>The server's own mark for this version of the file, so that two halves of different ones never get joined.</summary>
        internal string Tag;
    }

    public class DownloadEventArgs : EventArgs
    {
        public DownloadEventArgs(Download download)
        {
            Download = download;
        }

        public Download Download { get; }
    }

    /// <summary>Sizes and times in words.</summary>
    public static class Amounts
    {
        public const long Megabyte = 1024 * 1024;

        public static string Size(double bytes)
        {
            return bytes < 1024 ? (long)bytes + " bytes" : bytes < Megabyte ? (bytes / 1024).ToString("N0") + " KB"
                : bytes < 1024 * Megabyte ? (bytes / Megabyte).ToString("N1") + " MB" : (bytes / Megabyte / 1024).ToString("N2") + " GB";
        }

        public static string Time(TimeSpan time)
        {
            return time.TotalSeconds < 60 ? Many(Math.Max(1, (int)time.TotalSeconds), "second") : time.TotalMinutes < 60 ? Many((int)Math.Round(time.TotalMinutes), "minute")
                : time.TotalHours < 24 ? Many((int)time.TotalHours, "hour") + (time.Minutes == 0 ? "" : " " + Many(time.Minutes, "minute")) : "more than a day";
        }

        private static string Many(int number, string what)
        {
            return number + " " + what + (number == 1 ? "" : "s");
        }
    }
}
