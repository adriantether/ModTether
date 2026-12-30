using System;
using System.Collections.Generic;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Drops
{
    /// <summary>For leaving this out. Return this from DropsFactory, and the box for it is gone from Easy edits.</summary>
    internal class NoDrops : IDrops
    {
        public IReadOnlyList<string> UsedTypes { get; } = new string[0];
        public IReadOnlyList<string> OwnTypes { get; } = new string[0];

        public void Clear() { }

        public void Read(string plugin, PluginFile file) { }

        public int? CountPlaces(string original, Func<FoundRecord, bool> fits)
        {
            return null;
        }

        public int ChanceOf(PluginFile mine, PluginRecord item)
        {
            return 0;
        }

        public List<Drop> Take(PluginFile mine)
        {
            return new List<Drop>();
        }

        public void Put(PluginFile mine, IEnumerable<Drop> drops, Func<FoundRecord, bool> fits) { }

        public bool HasOthers(PluginFile mine)
        {
            return false;
        }
    }
}
