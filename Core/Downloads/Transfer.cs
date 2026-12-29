using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Downloads
{
    /// <summary>It's worth trying again.</summary>
    internal class ConnectionLostException : Exception
    {
        public ConnectionLostException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>The file isn't at that address, or not any more.</summary>
    internal class AddressGoneException : Exception
    {
        public AddressGoneException(string message) : base(message) { }
    }

    /// <summary>Copies one file from the internet to the disk. If a part of it is there already, it asks for the rest.</summary>
    internal class Transfer
    {
        /// <summary>A copy that's on its way. It's written in the background, and can be looked at from the window's thread.</summary>
        internal class Copy
        {
            private long _received, _total = -1;
            private volatile bool _canCarryOn, _hasStarted;
            private volatile string _tag;

            public Task Work;

            public long Received
            {
                get { return Interlocked.Read(ref _received); }
                set { Interlocked.Exchange(ref _received, value); }
            }

            /// <summary>Null until the server has said.</summary>
            public long? Total
            {
                get { long total = Interlocked.Read(ref _total); return total < 0 ? (long?)null : total; }
                set { Interlocked.Exchange(ref _total, value ?? -1); }
            }

            public bool CanCarryOn { get { return _canCarryOn; } set { _canCarryOn = value; } }
            public bool HasStarted { get { return _hasStarted; } set { _hasStarted = value; } }
            public string Tag { get { return _tag; } set { _tag = value; } }
        }

        private readonly HttpClient _client;
        private readonly TimeSpan _longestSilence;

        public Transfer(HttpMessageHandler handler, TimeSpan longestSilence)
        {
            _longestSilence = longestSilence;
            _client = new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan }; // A big file can take hours. Silence is what counts.
            _client.DefaultRequestHeaders.Add("User-Agent", "ModTether/" + Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
        }

        public Copy Start(Download download, Uri address, string part, CancellationToken stop)
        {
            if (address == null || address.Scheme != Uri.UriSchemeHttps)
                throw new DownloadException("The address of the file isn't a safe one, so it wasn't downloaded.");
            var copy = new Copy { Tag = download.Tag, CanCarryOn = download.CanCarryOn, Total = download.CanCarryOn ? download.Total : null };
            long have = download.CanCarryOn && File.Exists(part) ? new FileInfo(part).Length : 0;
            copy.Received = have;
            copy.Work = Task.Run(() => CopyAsync(copy, address, part, have, stop));
            return copy;
        }

        private async Task CopyAsync(Copy copy, Uri address, string part, long have, CancellationToken stop)
        {
            using (var silence = CancellationTokenSource.CreateLinkedTokenSource(stop))
            using (var request = new HttpRequestMessage(HttpMethod.Get, address))
            {
                if (have > 0)
                {
                    request.Headers.Range = new RangeHeaderValue(have, null);
                    if (copy.Tag != null)
                        request.Headers.TryAddWithoutValidation("If-Range", copy.Tag); // If the file changed in the meantime, this gives all of the new one.
                }
                try
                {
                    silence.CancelAfter(_longestSilence);
                    using (HttpResponseMessage response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, silence.Token))
                    {
                        have = CheckAnswer(copy, response, have);
                        CheckRoom(part, copy.Total - have);
                        using (Stream from = await response.Content.ReadAsStreamAsync())
                        using (silence.Token.Register(from.Dispose)) // Not every kind of stream listens to the token.
                        using (FileStream to = Open(part, have > 0))
                            await CopyAsync(copy, from, to, silence);
                    }
                }
                catch (Exception ex) when (!(ex is DownloadException) && !(ex is AddressGoneException) && !(ex is ConnectionLostException))
                {
                    stop.ThrowIfCancellationRequested();
                    throw new ConnectionLostException(ex.Message, ex);
                }
            }
            if (copy.Total != null && copy.Received < copy.Total)
                throw new ConnectionLostException("It stopped halfway.");
        }

        /// <summary>Gives how much of what's there already can be kept.</summary>
        private static long CheckAnswer(Copy copy, HttpResponseMessage response, long have)
        {
            HttpStatusCode code = response.StatusCode;
            if (code == HttpStatusCode.PartialContent)
            {
                ContentRangeHeaderValue range = response.Content.Headers.ContentRange;
                if (have > 0 && range?.From == have && range.Length != null && (copy.Total == null || range.Length == copy.Total))
                {
                    copy.Total = range.Length;
                    return have;
                }
            }
            if (code == HttpStatusCode.PartialContent || code == HttpStatusCode.RequestedRangeNotSatisfiable)
            {
                copy.CanCarryOn = false; // The two parts don't fit together, so start again.
                copy.Received = 0;
                throw new ConnectionLostException("The rest of the file didn't fit.");
            }
            if (code != HttpStatusCode.OK)
            {
                if ((int)code >= 500 || (int)code == 429 || code == HttpStatusCode.RequestTimeout)
                    throw new ConnectionLostException("The server is busy (" + (int)code + ").");
                throw new AddressGoneException("The file isn't there any more, or can't be downloaded at the moment (" + (int)code + ").");
            }
            if (response.Content.Headers.ContentType?.MediaType == "text/html")
                throw new AddressGoneException("A web page came instead of the file.");
            copy.CanCarryOn = false;
            copy.Received = 0;
            copy.Total = response.Content.Headers.ContentLength;
            EntityTagHeaderValue tag = response.Headers.ETag;
            copy.Tag = tag == null || tag.IsWeak ? null : tag.Tag;
            return 0;
        }

        private static void CheckRoom(string part, long? needed)
        {
            long free;
            try
            {
                free = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(part))).AvailableFreeSpace;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException)
            {
                return; // Such as a folder on another PC, which doesn't say.
            }
            if (needed > free)
                throw new DownloadException("There's not enough room on the drive with your mod folder. This needs another " + Amounts.Size(needed.Value) + ", and " + Amounts.Size(free) + " is free.");
        }

        private static FileStream Open(string part, bool isMore)
        {
            try
            {
                return new FileStream(part, isMore ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.Read);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw NotSaved(ex);
            }
        }

        private async Task CopyAsync(Copy copy, Stream from, FileStream to, CancellationTokenSource silence)
        {
            var bytes = new byte[64 * 1024];
            copy.CanCarryOn = copy.Total != null; // Without the size, there's no telling if the rest belongs to it.
            copy.HasStarted = true;
            while (true)
            {
                silence.CancelAfter(_longestSilence);
                int count = await from.ReadAsync(bytes, 0, bytes.Length, silence.Token);
                if (count == 0)
                    break;
                try
                {
                    to.Write(bytes, 0, count);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    copy.CanCarryOn = false;
                    throw NotSaved(ex);
                }
                copy.Received += count;
            }
            try
            {
                to.Flush();
            }
            catch (IOException ex)
            {
                copy.CanCarryOn = false;
                throw NotSaved(ex);
            }
        }

        private static DownloadException NotSaved(Exception ex)
        {
            return new DownloadException("It can't be saved in your mod folder. " + ex.Message, ex);
        }
    }
}
