using System;
using System.Collections.Generic;

namespace ModTether.Core.Nexus
{
    /// <summary>A problem to show the user in plain words. It never has the key in it.</summary>
    public class NexusException : Exception
    {
        public NexusException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>Nexus says the key is wrong, or was cancelled.</summary>
    public class NexusKeyException : NexusException
    {
        public NexusKeyException() : base("Nexus Mods didn't accept that key. Check that you copied all of it, or make a new one.") { }
    }

    public class NexusUser
    {
        public string Name { get; internal set; }
        public bool IsPremium { get; internal set; }
        /// <summary>The user's number on the site. 0 if Nexus didn't say.</summary>
        public long Id { get; internal set; }
    }

    /// <summary>Lets a free account download one file. The site gives it when the user presses the Mod Manager Download button there, and it only works for a while.</summary>
    public class NexusTicket
    {
        public NexusTicket(string key, long expires)
        {
            Key = key;
            Expires = expires;
        }

        public string Key { get; }
        /// <summary>In seconds since 1970.</summary>
        public long Expires { get; }

        public bool HasRunOut
        {
            get { return DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= Expires; }
        }
    }

    /// <summary>How many times the app may still ask Nexus something. It's counted per account, so other programs that use it count too.</summary>
    public class NexusAllowance
    {
        public int LeftToday { get; internal set; }
        /// <summary>Null if Nexus didn't say.</summary>
        public int? DailyLimit { get; internal set; }
        /// <summary>Only matters once the ones for today are used up. Null if Nexus didn't say.</summary>
        public int? LeftThisHour { get; internal set; }

        /// <summary>How many can be used right now.</summary>
        public int LeftNow
        {
            get { return Math.Max(LeftToday, LeftThisHour ?? 0); }
        }

        /// <summary>Such as "1,998 of 2,000 left today".</summary>
        public string Describe()
        {
            if (LeftToday <= 0 && LeftThisHour != null)
                return "Used up for today, " + LeftThisHour.Value.ToString("N0") + " left this hour";
            return LeftToday.ToString("N0") + (DailyLimit == null ? "" : " of " + DailyLimit.Value.ToString("N0")) + " left today";
        }
    }

    public enum NexusPeriod { Day, Week, Month }

    /// <summary>The mods that had a new file since a certain time.</summary>
    public class NexusUpdatedList
    {
        /// <summary>When it was asked for, in UTC.</summary>
        public DateTime Fetched { get; internal set; }
        /// <summary>How far back it goes, in UTC.</summary>
        public DateTime Since { get; internal set; }
        /// <summary>From a mod's number to the time of its latest file, in UTC.</summary>
        public Dictionary<int, DateTime> LatestFile { get; } = new Dictionary<int, DateTime>();
    }

    public class NexusModInfo
    {
        public string Name { get; internal set; }
        public string Author { get; internal set; }
        /// <summary>The short description. It can have HTML in it.</summary>
        public string Summary { get; internal set; }
    }

    public class NexusFile
    {
        public long Id { get; internal set; }
        public string Name { get; internal set; }
        /// <summary>The name of the download, such as "Armorsmith Extended-2228-4-6-1700000000.7z".</summary>
        public string FileName { get; internal set; }
        public string Version { get; internal set; }
        public DateTime Uploaded { get; internal set; }
        /// <summary>False once the author has moved it to the old files, or taken it off.</summary>
        public bool IsCurrent { get; internal set; }
        /// <summary>In bytes. 0 if Nexus didn't say.</summary>
        public long Size { get; internal set; }
        /// <summary>What its author says about it. It can have codes in it.</summary>
        public string Description { get; internal set; }
        /// <summary>Main, Update, Optional, Miscellaneous, or Old.</summary>
        public string Kind { get; internal set; }
        /// <summary>The one that the author wants people to get first.</summary>
        public bool IsPrimary { get; internal set; }
    }

    public class NexusModFiles
    {
        public List<NexusFile> Files { get; } = new List<NexusFile>();
        /// <summary>From an old file's ID to the one that its author says replaces it.</summary>
        public Dictionary<long, long> ReplacedBy { get; } = new Dictionary<long, long>();
    }

    /// <summary>The parts of Nexus's answer that are used, under the names it gives them. It also sends the email address, which the app doesn't read.</summary>
    internal class NexusUserReply
    {
        public string name { get; set; }
        public bool is_premium { get; set; }
        public long? user_id { get; set; }
    }

    internal class NexusUpdatedReply
    {
        public int mod_id { get; set; }
        public long latest_file_update { get; set; }
    }

    internal class NexusModReply
    {
        public string name { get; set; }
        public string author { get; set; }
        public string summary { get; set; }
        public bool available { get; set; }
    }

    internal class NexusFilesReply
    {
        public List<NexusFileReply> files { get; set; }
        public List<NexusReplacedReply> file_updates { get; set; }
    }

    internal class NexusFileReply
    {
        public long file_id { get; set; }
        public string category_name { get; set; }
        public string name { get; set; }
        public string file_name { get; set; }
        public string version { get; set; }
        public long uploaded_timestamp { get; set; }
        public string description { get; set; }
        public bool? is_primary { get; set; }
        public long? size_in_bytes { get; set; }
        public long? size_kb { get; set; }
    }

    internal class NexusAddressReply
    {
        public string URI { get; set; }
    }

    internal class NexusReplacedReply
    {
        public long old_file_id { get; set; }
        public long new_file_id { get; set; }
    }
}
