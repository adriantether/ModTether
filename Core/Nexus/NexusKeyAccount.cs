using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ModTether.Core.Nexus
{
    /// <summary>
    /// Signs in with a personal API key. Nexus allows that while an app is being tested. Before other people use it, the app has to
    /// be registered: https://help.nexusmods.com/article/114-api-acceptable-use-policy
    /// </summary>
    internal class NexusKeyAccount : INexusAccount
    {
        private const string CheckAddress = "https://api.nexusmods.com/v1/users/validate.json";
        private const string ModAddress = "https://api.nexusmods.com/v1/games/fallout4/mods/";
        private const int LargestReply = 16 * 1024 * 1024; // A big mod's list of files comes with all of its change logs.
        private static readonly string[] CurrentKinds = { "MAIN", "UPDATE", "OPTIONAL", "MISCELLANEOUS" };
        private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private readonly HttpClient _client;
        private readonly KeyStore _store;
        private readonly RequestLog _log;
        private string _key; // Kept while signed in, as every request needs it.

        public NexusKeyAccount(HttpMessageHandler handler, KeyStore store, RequestLog log)
        {
            _store = store;
            _log = log;
            _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(20), MaxResponseContentBufferSize = LargestReply };
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
            _client.DefaultRequestHeaders.Add("Application-Name", "ModTether");
            _client.DefaultRequestHeaders.Add("Application-Version", version);
            _client.DefaultRequestHeaders.Add("User-Agent", "ModTether/" + version);
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public NexusUser User { get; private set; }

        public NexusAllowance Allowance { get; private set; }

        public int UsedLastDay
        {
            get { return _log.CountLastDay(DateTime.UtcNow); }
        }

        public bool HasSavedKey
        {
            get { return _store.Exists; }
        }

        public bool CanResume
        {
            get { return _store.Exists && !_store.IsSignedOut; }
        }

        public async Task<NexusUser> SignInAsync(string key, bool remember, CancellationToken stop)
        {
            key = (key ?? "").Trim();
            if (key == "")
                throw new NexusException("Paste your API key in first.");
            // Anything else can't be sent, and means that something other than a key was copied.
            if (key.Length < 20 || key.Length > 1000 || key.Any(c => c <= ' ' || c > '~'))
                throw new NexusException("That doesn't look like an API key. It is one long line of letters, numbers and signs, without spaces.");

            NexusUser user = await CheckAsync(key, stop);
            User = user;
            try
            {
                if (remember)
                    _store.Save(key);
                else
                    _store.Delete();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.ComponentModel.Win32Exception)
            {
                throw new NexusException("You're signed in as " + user.Name + ", but the key could not be " + (remember ? "remembered" : "removed from this PC") + "." + Environment.NewLine + ex.Message, ex);
            }
            return user;
        }

        public async Task<NexusUser> ResumeAsync(CancellationToken stop)
        {
            if (User != null)
                return User;
            string key = _store.Load();
            if (string.IsNullOrEmpty(key))
                throw new NexusException("The saved key can't be read. It only works for the Windows user who saved it. Paste your key in again.");
            try
            {
                User = await CheckAsync(key, stop);
            }
            catch (NexusKeyException)
            {
                _store.Delete(); // It was cancelled on the site, so it's no use any more.
                throw;
            }
            _store.IsSignedOut = false;
            return User;
        }

        public void SignOut()
        {
            User = null;
            _key = null;
            Allowance = null;
            if (_store.Exists)
                _store.IsSignedOut = true;
        }

        public void ForgetKey()
        {
            _store.Delete();
        }

        public void Sign(HttpRequestMessage request)
        {
            const string api = "api.nexusmods.com";
            if (_key != null && request.RequestUri.Scheme == Uri.UriSchemeHttps && request.RequestUri.Host == api)
                request.Headers.TryAddWithoutValidation("apikey", _key);
        }

        public void Count(HttpRequestMessage request, HttpResponseMessage reply)
        {
            _log.Add(DateTime.UtcNow);
            // Without a key, the numbers in it aren't about this account.
            if (_key != null && request.Headers.Contains("apikey"))
                ReadAllowance(reply);
        }

        public async Task<NexusUpdatedList> GetUpdatedAsync(NexusPeriod period, CancellationToken stop)
        {
            DateTime now = DateTime.UtcNow;
            string code = period == NexusPeriod.Day ? "1d" : period == NexusPeriod.Week ? "1w" : "1m";
            List<NexusUpdatedReply> reply = await AskAsync<List<NexusUpdatedReply>>(SignedInKey(), ModAddress + "updated.json?period=" + code, stop);
            if (reply == null)
                return null;
            // A little less than it says, in case Nexus counts a month as 28 days or its clock differs from this one.
            var list = new NexusUpdatedList { Fetched = now, Since = now.AddHours(period == NexusPeriod.Day ? -23 : period == NexusPeriod.Week ? -6.5 * 24 : -27 * 24) };
            foreach (NexusUpdatedReply mod in reply.Where(m => m != null))
                list.LatestFile[mod.mod_id] = FromStamp(mod.latest_file_update);
            return list;
        }

        public async Task<NexusModInfo> GetModAsync(int modId, CancellationToken stop)
        {
            NexusModReply reply = await AskAsync<NexusModReply>(SignedInKey(), ModAddress + modId + ".json", stop);
            return reply == null || !reply.available ? null : new NexusModInfo { Name = reply.name, Author = reply.author, Summary = reply.summary };
        }

        public async Task<NexusModFiles> GetFilesAsync(int modId, CancellationToken stop)
        {
            NexusFilesReply reply = await AskAsync<NexusFilesReply>(SignedInKey(), ModAddress + modId + "/files.json", stop);
            if (reply == null)
                return null;
            if (reply.files == null)
                throw NotUnderstood(null);
            var result = new NexusModFiles();
            result.Files.AddRange(reply.files.Where(f => f != null).Select(f => new NexusFile
            {
                Id = f.file_id,
                Name = f.name,
                FileName = f.file_name,
                Version = f.version,
                Uploaded = FromStamp(f.uploaded_timestamp),
                IsCurrent = CurrentKinds.Contains(f.category_name),
                Size = Math.Max(0, f.size_in_bytes ?? (f.size_kb ?? 0) * 1024),
                Description = f.description,
                Kind = !CurrentKinds.Contains(f.category_name) ? "Old" : f.category_name.Substring(0, 1) + f.category_name.Substring(1).ToLowerInvariant(),
                IsPrimary = f.is_primary == true
            }));
            foreach (NexusReplacedReply step in (reply.file_updates ?? new List<NexusReplacedReply>()).Where(u => u != null))
                result.ReplacedBy[step.old_file_id] = step.new_file_id;
            return result;
        }

        public async Task<Uri> GetDownloadAddressAsync(int modId, long fileId, NexusTicket ticket, CancellationToken stop)
        {
            string key = SignedInKey();
            bool isPremium = User != null && User.IsPremium;
            if (ticket != null && ticket.HasRunOut && isPremium)
                ticket = null; // It works without one too.
            if (ticket == null && !isPremium)
                throw new NexusException("With a free account, a download has to start on the Nexus page of the mod. Press Mod Manager Download there.");
            if (ticket != null && ticket.HasRunOut)
                throw new NexusException(TicketRanOut);
            string place = ModAddress + modId + "/files/" + fileId + "/download_link.json";
            List<NexusAddressReply> places = await AskAsync<List<NexusAddressReply>>(key, ticket == null ? place : place + "?key=" + Uri.EscapeDataString(ticket.Key) + "&expires=" + ticket.Expires, stop);
            if (places == null)
                throw new NexusException(isPremium ? "Nexus wouldn't give this file. It may have been taken off, or your account may not be a Premium one any more."
                    : "Nexus wouldn't give this file. It may have been taken off, or you may be logged in on the site with another account than here.");
            string first = places.Select(p => p?.URI).FirstOrDefault(p => !string.IsNullOrEmpty(p)); // The first is the one that the user prefers, as set on the site.
            return Uri.TryCreate(first, UriKind.Absolute, out Uri address) ? address : throw NotUnderstood(null);
        }

        private const string TicketMark = "/download_link.json?key=";
        private const string TicketRanOut = "The button's pass for this file has run out, as Nexus only lets it work for a while. Press Mod Manager Download on its Nexus page again, and it carries on here.";

        private static DateTime FromStamp(long seconds)
        {
            return Epoch.AddSeconds(Math.Max(0, Math.Min(seconds, uint.MaxValue)));
        }

        private string SignedInKey()
        {
            return _key ?? throw new NexusException("You're not connected to Nexus Mods. Log in first, with Settings > Nexus Mods account.");
        }

        private async Task<NexusUser> CheckAsync(string key, CancellationToken stop)
        {
            NexusUserReply user = await AskAsync<NexusUserReply>(key, CheckAddress, stop);
            if (string.IsNullOrEmpty(user?.name))
                throw NotUnderstood(null);
            _key = key;
            return new NexusUser { Name = user.name, IsPremium = user.is_premium, Id = user.user_id ?? 0 };
        }

        /// <summary>Sends one request. Null if there is nothing at that address, or it isn't for this user.</summary>
        private async Task<T> AskAsync<T>(string key, string address, CancellationToken stop) where T : class
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, address))
            {
                request.Headers.TryAddWithoutValidation("apikey", key);
                try
                {
                    using (HttpResponseMessage reply = await _client.SendAsync(request, stop))
                    {
                        _log.Add(DateTime.UtcNow);
                        ReadAllowance(reply);
                        // For a hidden mod it also says "forbidden", so that only means a bad key when the key is what was asked about.
                        if (reply.StatusCode == HttpStatusCode.Unauthorized || (reply.StatusCode == HttpStatusCode.Forbidden && address == CheckAddress))
                            throw new NexusKeyException();
                        if (address != CheckAddress && (reply.StatusCode == HttpStatusCode.Forbidden || reply.StatusCode == HttpStatusCode.NotFound))
                            return null;
                        if (address.Contains(TicketMark) && (reply.StatusCode == HttpStatusCode.BadRequest || reply.StatusCode == HttpStatusCode.Gone))
                            throw new NexusException(TicketRanOut);
                        if ((int)reply.StatusCode == 429)
                            throw new NexusException("Nexus Mods has had too many requests from this account for now. Try again in an hour.");
                        if (reply.StatusCode != HttpStatusCode.OK)
                            throw new NexusException("Nexus Mods has a problem at the moment (" + (int)reply.StatusCode + "). Your key may be fine. Try again later.");
                        try
                        {
                            return JsonSerializer.Deserialize<T>(await reply.Content.ReadAsStringAsync()) ?? throw NotUnderstood(null);
                        }
                        catch (Exception ex) when (!(ex is HttpRequestException) && !(ex is OperationCanceledException) && !(ex is NexusException))
                        {
                            throw NotUnderstood(ex);
                        }
                    }
                }
                catch (OperationCanceledException ex) when (!stop.IsCancellationRequested)
                {
                    throw new NexusException("Nexus Mods didn't answer in time. Try again in a moment.", ex);
                }
                catch (HttpRequestException ex)
                {
                    throw new NexusException("Nexus Mods can't be reached. Check your internet connection.", ex);
                }
            }
        }

        private static NexusException NotUnderstood(Exception ex)
        {
            return new NexusException("Nexus Mods sent an answer that the app doesn't understand.", ex);
        }

        /// <summary>Nexus says how many requests are left with every answer, so there is no need to count them here.</summary>
        private void ReadAllowance(HttpResponseMessage reply)
        {
            int? left = ReadNumber(reply, "x-rl-daily-remaining");
            if (left != null)
                Allowance = new NexusAllowance { LeftToday = left.Value, DailyLimit = ReadNumber(reply, "x-rl-daily-limit"), LeftThisHour = ReadNumber(reply, "x-rl-hourly-remaining") };
        }

        private static int? ReadNumber(HttpResponseMessage reply, string header)
        {
            return reply.Headers.TryGetValues(header, out var values) && int.TryParse(values.FirstOrDefault(), out int number) ? number : (int?)null;
        }
    }
}
