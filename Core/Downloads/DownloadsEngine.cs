using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Downloads
{
    /// <summary>The queue. It runs on the window's own thread, and only the copying itself (in Transfer) is done in the background, so nothing here needs a lock.</summary>
    internal class DownloadsEngine : IDownloads
    {
        private const int MostAtOnce = 2;
        private const int MostTries = 5; // One after another without anything arriving.
        private const string Unfinished = ".part"; // Not a name that the mod list looks at.
        private static readonly string[] Kinds = { ".7z", ".zip", ".rar" };
        private static readonly byte[][] Starts = { new byte[] { 0x37, 0x7A, 0xBC, 0xAF }, new byte[] { 0x50, 0x4B }, new byte[] { 0x52, 0x61, 0x72, 0x21 } };

        private readonly IDownloadSource _source;
        private readonly Transfer _transfer;
        private readonly TimeSpan _firstWait;
        private readonly List<Download> _all = new List<Download>();
        private readonly List<Task> _running = new List<Task>();

        public DownloadsEngine(IDownloadSource source, Transfer transfer, TimeSpan firstWait)
        {
            _source = source;
            _transfer = transfer;
            _firstWait = firstWait;
        }

        public event EventHandler Changed;
        public event EventHandler<DownloadEventArgs> Arrived;

        public IReadOnlyList<Download> All
        {
            get { return _all; }
        }

        public double? UsualSpeed { get; private set; }

        public Download Add(DownloadRequest request)
        {
            string path = PathFor(request);
            Download same = _all.FirstOrDefault(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));
            if (same != null && same.IsActive)
                return same;
            if (same != null && same.CanRetry)
            {
                Retry(same);
                return same;
            }
            if (same != null)
                _all.Remove(same); // It was done before, and is wanted once more.
            var download = new Download(request, path);
            _all.Add(download);
            StartNext();
            return download;
        }

        /// <summary>The name comes from the internet, so it may only be a name, and of a kind that can't be run.</summary>
        private static string PathFor(DownloadRequest request)
        {
            string name = (request.FileName ?? "").Trim();
            if (name == "" || name.StartsWith(".") || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.IndexOfAny(new[] { '/', '\\', ':' }) >= 0)
                throw new DownloadException("The name of this file isn't one that can be saved.");
            if (!Kinds.Contains(Path.GetExtension(name).ToLowerInvariant()))
                throw new DownloadException("This file isn't a .7z, .zip or .rar, so ModTether can't install it. You can still get it from its Nexus page.");
            if (string.IsNullOrEmpty(request.Folder) || !Directory.Exists(request.Folder))
                throw new DownloadException("The folder for the download isn't there: " + request.Folder);
            return Path.Combine(request.Folder, name);
        }

        public void Cancel(Download download)
        {
            if (!download.IsActive)
                return;
            download.State = DownloadState.Cancelled;
            download.Problem = null;
            download.Speed = 0;
            download.CanCarryOn = false;
            download.Stop?.Cancel(); // Whoever is working on it tidies up.
            Tell();
        }

        public void Retry(Download download)
        {
            if (!download.CanRetry)
                return;
            download.State = DownloadState.Waiting;
            download.Problem = null;
            if (!download.CanCarryOn)
                download.Received = 0;
            StartNext();
        }

        public void ClearFinished()
        {
            foreach (Download download in _all.Where(d => !d.IsActive && d.Stop == null))
                TryDelete(download.Path + Unfinished);
            _all.RemoveAll(d => !d.IsActive && d.Stop == null);
            Tell();
        }

        public async Task StopAsync()
        {
            foreach (Download download in _all.Where(d => d.IsActive).ToList())
                Cancel(download);
            await Task.WhenAll(_running.ToArray());
        }

        private void Tell()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }

        private void StartNext()
        {
            foreach (Download download in _all.Where(d => d.State == DownloadState.Waiting && d.Stop == null).Take(Math.Max(0, MostAtOnce - _all.Count(d => d.Stop != null))).ToList())
            {
                download.State = DownloadState.Running;
                download.Stop = new CancellationTokenSource();
                Task run = RunAsync(download);
                _running.RemoveAll(t => t.IsCompleted);
                _running.Add(run);
            }
            Tell();
        }

        private async Task RunAsync(Download download)
        {
            string part = download.Path + Unfinished;
            try
            {
                if (!download.CanCarryOn)
                    TryDelete(part);
                await FetchAsync(download, part, download.Stop.Token);
                await Task.Run(() => Finish(download, part));
                download.State = DownloadState.Done;
                download.Received = download.Total ?? download.Received;
            }
            catch (Exception) when (download.Stop.IsCancellationRequested)
            {
                download.State = DownloadState.Cancelled;
            }
            catch (Exception ex)
            {
                download.State = DownloadState.Failed;
                download.Problem = ex is DownloadException ? ex.Message : "Something went wrong with this download. " + ex.Message;
            }
            download.Speed = 0;
            if (download.State != DownloadState.Failed || !download.CanCarryOn)
                await Task.Run(() => TryDelete(part));
            download.Stop.Dispose();
            download.Stop = null;
            StartNext();
            if (download.State == DownloadState.Done)
                Arrived?.Invoke(this, new DownloadEventArgs(download));
        }

        /// <summary>Keeps going until all of it is there. A slow or shaky connection gets as long as it needs, as long as something arrives in between.</summary>
        private async Task FetchAsync(Download download, string part, CancellationToken stop)
        {
            Uri address = null;
            int tries = 0, renewed = 0;
            while (!download.CanCarryOn || download.Received != download.Total) // It could be that only moving it failed.
            {
                long before = download.Received;
                try
                {
                    if (address == null)
                        address = await FindAsync(download.Request, stop);
                    await FollowAsync(download, _transfer.Start(download, address, part, stop));
                    return;
                }
                catch (AddressGoneException ex)
                {
                    if (download.Received > before)
                        renewed = 0;
                    if (++renewed > 2)
                        throw new DownloadException(ex.Message, ex);
                    address = null; // It may be too old by now, so ask for a new one.
                }
                catch (ConnectionLostException ex)
                {
                    if (download.Received > before)
                        tries = 0;
                    if (++tries > MostTries)
                        throw new DownloadException(download.CanCarryOn ? "The connection was lost. Try again carries on from where it was." : "The connection was lost.", ex);
                    download.Speed = 0;
                    download.Problem = "The connection was lost. Trying again...";
                    Tell();
                    await Task.Delay(TimeSpan.FromTicks(_firstWait.Ticks * tries), stop);
                    download.Problem = null;
                }
            }
        }

        private async Task<Uri> FindAsync(DownloadRequest request, CancellationToken stop)
        {
            try
            {
                return await _source.FindAsync(request, stop);
            }
            catch (IOException ex)
            {
                throw new ConnectionLostException(ex.Message, ex);
            }
        }

        /// <summary>Looks a few times in a second how far the copying is.</summary>
        private async Task FollowAsync(Download download, Transfer.Copy copy)
        {
            const int step = 250;
            const int window = 5000; // The speed is over the last few seconds, or it would jump about.
            var seen = new Queue<KeyValuePair<DateTime, long>>();
            while (true)
            {
                Task first = await Task.WhenAny(copy.Work, Task.Delay(step));
                download.Received = copy.Received;
                download.Total = copy.Total ?? download.Total;
                download.CanCarryOn = copy.CanCarryOn && download.State == DownloadState.Running;
                download.Tag = copy.Tag;
                if (first == copy.Work)
                    break;
                DateTime now = DateTime.UtcNow;
                seen.Enqueue(new KeyValuePair<DateTime, long>(now, copy.Received));
                while (seen.Count > 2 && (now - seen.Peek().Key).TotalMilliseconds > window)
                    seen.Dequeue();
                double seconds = (now - seen.Peek().Key).TotalSeconds;
                if (seconds > 0.5 && copy.HasStarted && download.State == DownloadState.Running)
                {
                    download.Speed = Math.Max(0, copy.Received - seen.Peek().Value) / seconds;
                    if (download.Speed > 0)
                        UsualSpeed = _all.Sum(d => d.Speed);
                }
                Tell();
            }
            await copy.Work;
        }

        private static void Finish(Download download, string part)
        {
            var start = new byte[4];
            using (var file = new FileStream(part, FileMode.Open, FileAccess.Read))
                for (int i = 0; i < start.Length; i++)
                    start[i] = (byte)Math.Max(0, file.ReadByte()); // Below zero is the end of the file.
            if (!Starts.Any(s => start.Take(s.Length).SequenceEqual(s)))
            {
                download.CanCarryOn = false;
                throw new DownloadException("What arrived isn't a .7z, .zip or .rar file, so it was thrown away. Try again, or get it from its Nexus page.");
            }
            try
            {
                if (File.Exists(download.Path))
                    File.Replace(part, download.Path, null);
                else
                    File.Move(part, download.Path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new DownloadException("It has arrived, but can't be put in your mod folder. " + ex.Message, ex);
            }
        }

        private static void TryDelete(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // It's left over, but it does no harm.
        }
    }
}
