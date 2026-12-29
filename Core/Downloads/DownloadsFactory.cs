using System;
using System.Net.Http;

namespace ModTether.Core.Downloads
{
    /// <summary>The one place that decides how files are downloaded. To do that another way, return your own IDownloads here.</summary>
    public static class DownloadsFactory
    {
        public static IDownloads Create(IDownloadSource source)
        {
            return Create(source, new HttpClientHandler(), TimeSpan.FromSeconds(60), TimeSpan.FromSeconds(3));
        }

        /// <summary>For tests, with a pretend internet and less patience.</summary>
        internal static IDownloads Create(IDownloadSource source, HttpMessageHandler handler, TimeSpan longestSilence, TimeSpan firstWait)
        {
            return new DownloadsEngine(source, new Transfer(handler, longestSilence), firstWait);
        }
    }
}
