using System;
using System.Collections.Generic;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Drops
{
    /// <summary>
    /// Lets enemies, shops and loot have items that the user made. The game has no setting for that on an item. It has lists that it picks from each time,
    /// so this puts the user's item wherever the original is in one. Easy edits uses it, and gets it from DropsFactory.
    /// </summary>
    internal interface IDrops
    {
        /// <summary>The types of record to read from the game's plugins for this.</summary>
        IReadOnlyList<string> UsedTypes { get; }

        /// <summary>The ones of those that can end up in the user's own plugin.</summary>
        IReadOnlyList<string> OwnTypes { get; }

        /// <summary>Forgets what was read.</summary>
        void Clear();

        /// <summary>Takes what it needs from a plugin. Give it all of them, in the order that the game loads them.</summary>
        void Read(string plugin, PluginFile file);

        /// <summary>In how many lists something from the game is. Null if this can't be done at all.</summary>
        /// <param name="original">Its key.</param>
        /// <param name="fits">False for a list from a plugin that the user's one doesn't build on. Those stay as they are.</param>
        int? CountPlaces(string original, Func<FoundRecord, bool> fits);

        /// <summary>How often the user's item takes the place of the original, out of 100. 0 for never.</summary>
        int ChanceOf(PluginFile mine, PluginRecord item);

        /// <summary>Takes all of the user's items out of the lists, and says what was there. Do this before changing anything else, and then Put them back.</summary>
        List<Drop> Take(PluginFile mine);

        /// <summary>Puts items in the lists.</summary>
        void Put(PluginFile mine, IEnumerable<Drop> drops, Func<FoundRecord, bool> fits);

        /// <summary>True if there's something new in the user's lists that another tool put there. Call this after Take.</summary>
        bool HasOthers(PluginFile mine);
    }

    /// <summary>What the user wants for an item of their own.</summary>
    internal class Drop
    {
        public PluginRecord Item;
        /// <summary>The key of what it was copied from.</summary>
        public string Original;
        /// <summary>Out of 100.</summary>
        public int Chance;
    }
}
