using System;
using System.Collections.Generic;

namespace ModTether.Core.NexusMods
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class NexusModsException : Exception
    {
        public NexusModsException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>What Nexus can sort by.</summary>
    public enum ModSort { Added, Updated, Downloads, Endorsements, Name }

    /// <summary>Which mods to look for.</summary>
    public class ModSearch
    {
        public const int PageSize = 50;

        /// <summary>Only mods that were added since then, in UTC. Null for no limit.</summary>
        public DateTime? From { get; set; }
        /// <summary>Only mods that were added before then, in UTC. Null for no limit.</summary>
        public DateTime? To { get; set; }
        public ModSort Sort { get; set; }
        /// <summary>True for the lowest or oldest first, or from A to Z.</summary>
        public bool IsUpwards { get; set; }
        /// <summary>How many to skip.</summary>
        public int Skip { get; set; }
    }

    public class ModPage
    {
        public List<NexusMod> Mods { get; } = new List<NexusMod>();
        /// <summary>How many there are on all the pages together.</summary>
        public int Total { get; internal set; }
    }

    /// <summary>What Nexus says about a mod.</summary>
    public class NexusMod
    {
        private const string Pages = "https://www.nexusmods.com/fallout4/mods/";

        public int Id { get; internal set; }
        public string Name { get; internal set; }
        /// <summary>The short description, without any codes in it.</summary>
        public string Summary { get; internal set; }
        public string Author { get; internal set; }
        public string Version { get; internal set; }
        public string Category { get; internal set; }
        public int Downloads { get; internal set; }
        public int Endorsements { get; internal set; }
        /// <summary>In UTC. Null if Nexus didn't say.</summary>
        public DateTime? Added { get; internal set; }
        public DateTime? Updated { get; internal set; }

        internal string Picture, SmallPicture;

        /// <summary>Where its files are, on the Nexus site.</summary>
        public string FilesPage
        {
            get { return Pages + Id + "?tab=files"; }
        }
    }

    // The parts of Nexus's answer that are used, under the names it gives them.

    internal class NexusReply
    {
        public NexusReplyData data { get; set; }
        public List<NexusReplyError> errors { get; set; }
    }

    internal class NexusReplyError
    {
        public string message { get; set; }
    }

    internal class NexusReplyData
    {
        public NexusReplyMods mods { get; set; }
    }

    internal class NexusReplyMods
    {
        public int totalCount { get; set; }
        public List<NexusReplyMod> nodes { get; set; }
    }

    internal class NexusReplyMod
    {
        public int modId { get; set; }
        public string name { get; set; }
        public string summary { get; set; }
        public string author { get; set; }
        public string version { get; set; }
        public int? downloads { get; set; }
        public int? endorsements { get; set; }
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
        public string pictureUrl { get; set; }
        public string thumbnailLargeUrl { get; set; }
        public string thumbnailUrl { get; set; }
        public bool? adultContent { get; set; }
        public NexusReplyCategory modCategory { get; set; }
    }

    internal class NexusReplyCategory
    {
        public string name { get; set; }
    }
}
