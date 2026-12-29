using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.NexusMods
{
    /// <summary>
    /// Asks Nexus's own search: https://graphql.nexusmods.com. It needs no key for what everybody can see on the site, but with one it counts for the user's own account. Mods for adults are left out.
    /// </summary>
    internal class NexusModsEngine : INexusMods
    {
        private const string Address = "https://api.nexusmods.com/v2/graphql";
        private const string Site = "nexusmods.com";
        private const int LargestReply = 16 * 1024 * 1024;
        private static readonly TimeSpan LongestSilence = TimeSpan.FromSeconds(30);
        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly Dictionary<ModSort, string> Sorts = new Dictionary<ModSort, string>
        {
            { ModSort.Name, "name" }, { ModSort.Added, "createdAt" }, { ModSort.Updated, "updatedAt" }, { ModSort.Downloads, "downloads" }, { ModSort.Endorsements, "endorsements" }
        };

        private readonly INexusPass _pass;
        private readonly HttpClient _client;

        public NexusModsEngine(INexusPass pass, HttpMessageHandler handler)
        {
            _pass = pass;
            _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30), MaxResponseContentBufferSize = LargestReply };
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            _client.DefaultRequestHeaders.Add("Application-Name", "ModTether"); // Nexus wants to know which app it is.
            _client.DefaultRequestHeaders.Add("Application-Version", version);
            _client.DefaultRequestHeaders.Add("User-Agent", "ModTether/" + version);
        }

        /// <summary>There's nothing in here that the user typed, only numbers, so nothing has to be made safe.</summary>
        private static string QueryFor(ModSearch search)
        {
            var times = new List<string>();
            if (search.From != null)
                times.Add("{value:\"" + Stamp(search.From.Value) + "\", op:GTE}");
            if (search.To != null)
                times.Add("{value:\"" + Stamp(search.To.Value) + "\", op:LTE}");
            string filter = "gameDomainName:[{value:\"fallout4\"}], adultContent:[{value:false}]" + (times.Count == 0 ? "" : ", createdAt:[" + string.Join(", ", times) + "]");
            return "{ mods(filter:{" + filter + "}, sort:[{" + Sorts[search.Sort] + ":{direction:" + (search.IsUpwards ? "ASC" : "DESC") + "}}], count:" + ModSearch.PageSize + ", offset:" + Math.Max(0, search.Skip)
                + ") { totalCount nodes { modId name summary author version downloads endorsements createdAt updatedAt pictureUrl thumbnailLargeUrl thumbnailUrl adultContent modCategory { name } } } }";
        }

        private static string Stamp(DateTime utc)
        {
            return ((long)(utc - Epoch).TotalSeconds).ToString(CultureInfo.InvariantCulture);
        }

        public async Task<ModPage> FindAsync(ModSearch search, CancellationToken stop)
        {
            string body = "{\"query\":" + JsonSerializer.Serialize(QueryFor(search)) + "}";
            using (var request = new HttpRequestMessage(HttpMethod.Post, Address) { Content = new StringContent(body, Encoding.UTF8, "application/json") })
            {
                _pass.Sign(request);
                NexusReply reply;
                using (HttpResponseMessage response = await SendAsync(request, stop))
                {
                    _pass.Count(request, response);
                    reply = Read(await response.Content.ReadAsStringAsync(), response.StatusCode);
                }
                NexusReplyMods mods = reply.data?.mods;
                if (mods?.nodes == null)
                    throw new NexusModsException("Nexus Mods couldn't answer that." + (reply.errors?.Count > 0 ? Environment.NewLine + "It said: " + reply.errors[0]?.message : ""));
                var page = new ModPage { Total = mods.totalCount };
                page.Mods.AddRange(mods.nodes.Where(m => m != null && m.adultContent != true).Select(Describe));
                return page;
            }
        }

        private static NexusReply Read(string text, HttpStatusCode code)
        {
            NexusReply reply = null;
            try
            {
                reply = JsonSerializer.Deserialize<NexusReply>(text);
            }
            catch (Exception ex) when (ex is JsonException || ex is ArgumentException || ex is InvalidOperationException) { } // It may be a web page that says what's wrong.
            // With a mistake in the question, it can say what that is under any of these.
            if (reply?.data != null || reply?.errors != null)
                return reply;
            throw new NexusModsException(code == HttpStatusCode.Unauthorized ? "Nexus Mods doesn't accept your key any more. Look in Settings > Nexus Mods account."
                : (int)code == 429 ? "Nexus Mods has had too many requests for now. Try again in an hour."
                : code == HttpStatusCode.OK ? "Nexus Mods sent an answer that ModTether doesn't understand."
                : "Nexus Mods has a problem at the moment (" + (int)code + "). Try again later.");
        }

        private static NexusMod Describe(NexusReplyMod mod)
        {
            return new NexusMod
            {
                Id = mod.modId,
                Name = Clean(mod.name),
                Summary = Clean(mod.summary),
                Author = Clean(mod.author),
                Version = Clean(mod.version),
                Category = Clean(mod.modCategory?.name),
                Downloads = mod.downloads ?? 0,
                Endorsements = mod.endorsements ?? 0,
                Added = ReadTime(mod.createdAt),
                Updated = ReadTime(mod.updatedAt),
                Picture = mod.pictureUrl,
                SmallPicture = string.IsNullOrWhiteSpace(mod.thumbnailLargeUrl) ? mod.thumbnailUrl : mod.thumbnailLargeUrl
            };
        }

        /// <summary>The site's texts can have codes in them, such as br between angle brackets.</summary>
        private static string Clean(string text)
        {
            text = Regex.Replace(text ?? "", @"<[^<>]{1,200}>|\[/?[a-zA-Z*]{1,10}(=[^\[\]]{0,200})?\]", " ");
            return Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        }

        private static DateTime? ReadTime(string text)
        {
            return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime time) ? time : (DateTime?)null;
        }

        public async Task<byte[]> GetPictureAsync(NexusMod mod, IProgress<int> percent, CancellationToken stop)
        {
            string[] places = new[] { mod.SmallPicture, mod.Picture }.Where(p => !string.IsNullOrWhiteSpace(p)).ToArray();
            for (int i = 0; i < places.Length; i++)
                try
                {
                    return await GetPictureAsync(places[i], percent, stop);
                }
                catch (NexusModsException ex) when (i < places.Length - 1 && ex.InnerException == null) { } // This one isn't there, so try the full one. With a cause, it's the connection.
            return null;
        }

        private async Task<byte[]> GetPictureAsync(string place, IProgress<int> percent, CancellationToken stop)
        {
            const int mostSteps = 3;
            Uri address = PictureAddress(null, place);
            for (int step = 0; step < mostSteps; step++)
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, address))
                {
                    // Nexus keeps newer kinds as well, which Windows can't always read.
                    request.Headers.TryAddWithoutValidation("Accept", "image/png, image/jpeg, image/gif, image/*;q=0.5");
                    using (HttpResponseMessage response = await SendAsync(request, stop, HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (response.StatusCode == HttpStatusCode.OK)
                            return await ReadAllAsync(response.Content, percent, stop);
                        if (response.Headers.Location == null)
                            throw new NexusModsException("Nexus didn't give the picture (" + (int)response.StatusCode + ").");
                        address = PictureAddress(address, response.Headers.Location.OriginalString);
                    }
                }
            }
            throw new NexusModsException("The picture isn't where Nexus says it is.");
        }

        /// <summary>However long it takes, as long as something keeps coming.</summary>
        private static async Task<byte[]> ReadAllAsync(HttpContent content, IProgress<int> percent, CancellationToken stop)
        {
            long total = content.Headers.ContentLength ?? 0;
            var part = new byte[16 * 1024];
            int told = -1;
            using (var silence = CancellationTokenSource.CreateLinkedTokenSource(stop))
            using (Stream from = await content.ReadAsStreamAsync())
            using (silence.Token.Register(from.Dispose)) // Not every kind of stream listens to the token.
            using (var all = new MemoryStream())
            {
                try
                {
                    while (true)
                    {
                        silence.CancelAfter(LongestSilence);
                        int count = await from.ReadAsync(part, 0, part.Length, silence.Token);
                        if (count == 0)
                            break;
                        all.Write(part, 0, count);
                        if (all.Length > LargestReply)
                            throw new NexusModsException("The picture is too big to show.");
                        int now = total <= 0 ? -1 : (int)Math.Min(100, all.Length * 100 / total);
                        if (now > told)
                            percent?.Report(told = now);
                    }
                }
                catch (Exception ex) when (!(ex is NexusModsException))
                {
                    stop.ThrowIfCancellationRequested();
                    throw new NexusModsException("The picture stopped coming. To try again, click another mod and come back to this one.", ex);
                }
                if (all.Length < total)
                    throw new NexusModsException("The picture stopped coming. To try again, click another mod and come back to this one.", new EndOfStreamException());
                return all.ToArray();
            }
        }

        /// <summary>Only from Nexus itself, and only over a safe connection, whatever the answer says.</summary>
        private static Uri PictureAddress(Uri from, string text)
        {
            text = text.Trim();
            if (text.StartsWith("//"))
                text = "https:" + text;
            if (!(from == null ? Uri.TryCreate(text, UriKind.Absolute, out Uri address) : Uri.TryCreate(from, text, out address)) || (address.Scheme != Uri.UriSchemeHttps && address.Scheme != Uri.UriSchemeHttp))
                throw new NexusModsException("The address of the picture isn't right.");
            if (address.Scheme == Uri.UriSchemeHttp)
                address = new UriBuilder(address) { Scheme = Uri.UriSchemeHttps, Port = -1 }.Uri;
            if (!address.Host.EndsWith("." + Site, StringComparison.OrdinalIgnoreCase))
                throw new NexusModsException("The picture is on another site, " + address.Host + ".");
            return address;
        }

        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken stop, HttpCompletionOption until = HttpCompletionOption.ResponseContentRead)
        {
            try
            {
                return await _client.SendAsync(request, until, stop);
            }
            catch (OperationCanceledException ex) when (!stop.IsCancellationRequested)
            {
                throw new NexusModsException("Nexus Mods didn't answer in time. Try again in a moment.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new NexusModsException("Nexus Mods can't be reached. Check your internet connection.", ex);
            }
        }
    }
}
