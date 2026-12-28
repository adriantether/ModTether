using System;
using System.Collections.Generic;

namespace ModTether.Core.LoadOrder
{
    /// <summary>What the start of a plugin's file says about it.</summary>
    public class PluginHeader
    {
        /// <summary>The plugins it is built on. They have to be loaded before it.</summary>
        public List<string> Masters { get; set; } = new List<string>();
        /// <summary>The game loads all of these before the ordinary ones.</summary>
        public bool IsMaster { get; set; }
        /// <summary>These share one place in the game's limit, so there can be thousands.</summary>
        public bool IsLight { get; set; }
    }

    /// <summary>One line of the load order.</summary>
    public class PluginEntry
    {
        public string Name { get; set; }
        public bool IsOn { get; set; }
        /// <summary>False if the list has it but the game folder doesn't.</summary>
        public bool IsThere { get; set; }
        public PluginHeader Header { get; set; } = new PluginHeader();
        /// <summary>True if the file has it, rather than only the game folder.</summary>
        internal bool IsListed { get; set; }

        public PluginEntry Copy()
        {
            return (PluginEntry)MemberwiseClone();
        }
    }

    public class PluginProblem
    {
        public string Text { get; set; }
        /// <summary>True if moving the plugin puts it right. Otherwise something is missing or switched off.</summary>
        public bool IsOrder { get; set; }
    }

    /// <summary>A problem to show the user in plain words.</summary>
    public class LoadOrderException : Exception
    {
        public LoadOrderException(string message, Exception inner = null) : base(message, inner) { }
    }

    public class PluginCount
    {
        public const int MostFull = 254;
        public const int MostLight = 4096;
        public int Full { get; set; }
        public int Light { get; set; }

        public bool IsTooMany
        {
            get { return Full > MostFull || Light > MostLight; }
        }
    }
}
