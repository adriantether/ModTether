using System;
using System.Collections.Generic;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Explosions
{
    /// <summary>
    /// For leaving explosions out. Return this from ExplosionsFactory, and Easy edits works as if weapons had none: their boxes disappear, and a copy of a
    /// grenade shares the explosion of the original.
    /// </summary>
    internal class NoExplosions : IExplosions
    {
        public IReadOnlyList<string> UsedTypes { get; } = new string[0];
        public IReadOnlyList<string> OwnTypes { get; } = new string[0];

        public void Clear() { }

        public void Read(string plugin, PluginFile file, Func<string, TextTable> texts) { }

        public Explosion Find(FoundRecord weapon, FoundPlugin mine)
        {
            return null;
        }

        public Dictionary<string, string> UsersOf(string explosion)
        {
            return new Dictionary<string, string>();
        }

        public List<KeyValuePair<string, string>> PartsFor(FoundRecord weapon)
        {
            return new List<KeyValuePair<string, string>>();
        }

        public FoundRecord Latest(string explosion)
        {
            return null;
        }

        public HashSet<uint> MadeFor(PluginFile mine, PluginRecord weapon)
        {
            return new HashSet<uint>();
        }

        public void Renumber(PluginRecord record, Func<uint, uint> change) { }

        // Nobody asks for these when Find has nothing.
        public ExplosionCopy Copy(Explosion explosion, Func<FoundRecord, bool> fits)
        {
            throw new NotSupportedException();
        }

        public void Add(ExplosionCopy copy, PluginFile mine, PluginRecord weapon, uint copiedFrom, byte[] name, ItemBlast values)
        {
            throw new NotSupportedException();
        }

        public PluginRecord CopyOf(FoundRecord record)
        {
            throw new NotSupportedException();
        }

        public void Change(PluginRecord explosion, ItemBlast values)
        {
            throw new NotSupportedException();
        }
    }
}
