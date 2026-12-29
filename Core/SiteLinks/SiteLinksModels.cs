using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.SiteLinks
{
    /// <summary>The message is for the user.</summary>
    public class SiteLinksException : Exception
    {
        public SiteLinksException(string message, Exception inner = null) : base(message, inner) { }
    }

    public enum LinkOwner { Nobody, ThisApp, OtherProgram }

    /// <summary>What became of a link that the app was started with.</summary>
    public enum HandOver
    {
        /// <summary>No other ModTether is open, so this one has to deal with it.</summary>
        NobodyThere,
        /// <summary>The ModTether that was open already has it.</summary>
        Taken,
        /// <summary>It's for another game, and went to the program that had these links before.</summary>
        PassedOn,
        /// <summary>It's not for a file of a Fallout 4 mod, and there's no other program for it.</summary>
        NotForUs,
        /// <summary>A ModTether that runs as administrator is open, and Windows doesn't let this one talk to it.</summary>
        NotAllowed
    }

    /// <summary>One link, such as nxm://fallout4/mods/123/files/456?key=abc&amp;expires=1700000000&amp;user_id=789. Any web page can make one, so nothing in it is trusted.</summary>
    public class SiteLink
    {
        public const string Scheme = "nxm";
        /// <summary>Not for a mod, but to see if links get here.</summary>
        internal const string Test = Scheme + "://" + Game + "/test";
        private const string Game = "fallout4";
        private static readonly Regex Safe = new Regex(@"^nxm://[A-Za-z0-9._~/?&=%:+\-]{1,1000}\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex Shape = new Regex(@"^nxm://" + Game + @"/mods/([1-9][0-9]{0,8})/files/([1-9][0-9]{0,11})/?(\?(.*))?\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private SiteLink() { }

        public int ModId { get; private set; }
        public long FileId { get; private set; }
        /// <summary>The pass for this one file, which the site gives when its button is pressed. Null if there is none.</summary>
        public string Key { get; private set; }
        /// <summary>When the pass stops working, in seconds since 1970.</summary>
        public long Expires { get; private set; }
        /// <summary>Who was logged in on the site. 0 if it doesn't say.</summary>
        public long UserId { get; private set; }

        /// <summary>True for any link of this kind, also for other games, as long as there's nothing in it that a program could stumble over.</summary>
        public static bool IsLink(string text)
        {
            return text != null && Safe.IsMatch(text);
        }

        internal static bool IsTest(string text)
        {
            return text != null && string.Equals(text.TrimEnd('/'), Test, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>It's for a mod of this game, whether or not it can be read, so another program has nothing to do with it.</summary>
        internal static bool IsForMod(string text)
        {
            return text.StartsWith(Scheme + "://" + Game + "/mods/", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Null if it isn't for a file of a Fallout 4 mod.</summary>
        public static SiteLink Read(string text)
        {
            Match match = IsLink(text) ? Shape.Match(text) : Match.Empty;
            if (!match.Success)
                return null;
            string key = Part(match.Groups[4].Value, "key");
            long expires = Number(Part(match.Groups[4].Value, "expires"));
            bool hasPass = key != null && expires > 0 && Regex.IsMatch(key, @"^[A-Za-z0-9_\-]{1,200}\z");
            return new SiteLink
            {
                ModId = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture),
                FileId = long.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture),
                Key = hasPass ? key : null,
                Expires = hasPass ? expires : 0,
                UserId = Number(Part(match.Groups[4].Value, "user_id"))
            };
        }

        private static string Part(string query, string name)
        {
            return query.Split('&').Select(p => p.Split(new[] { '=' }, 2)).Where(p => p.Length == 2 && p[0] == name).Select(p => Uri.UnescapeDataString(p[1])).FirstOrDefault();
        }

        private static long Number(string text)
        {
            return long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out long number) ? number : 0;
        }
    }

    public class SiteLinkEventArgs : EventArgs
    {
        public SiteLinkEventArgs(SiteLink link)
        {
            Link = link;
        }

        public SiteLink Link { get; }
    }
}
