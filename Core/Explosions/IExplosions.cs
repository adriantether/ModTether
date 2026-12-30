using System;
using System.Collections.Generic;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Explosions
{
    /// <summary>
    /// Knows how the explosion of a weapon is kept in a plugin. A weapon doesn't have that itself: it fires or throws something (a shot, in here), or its
    /// ammo says what that is, and the shot has the explosion. So several weapons can share one. Easy edits uses this for grenades, mines and launchers,
    /// and gets it from ExplosionsFactory. It knows nothing about names, prices or recipes.
    /// </summary>
    internal interface IExplosions
    {
        /// <summary>The types of record to read from the game's plugins for this, next to the weapons.</summary>
        IReadOnlyList<string> UsedTypes { get; }

        /// <summary>The ones of those that can end up in the user's own plugin.</summary>
        IReadOnlyList<string> OwnTypes { get; }

        /// <summary>Forgets what was read.</summary>
        void Clear();

        /// <summary>Takes what it needs from a plugin. Give it all of them, in the order that the game loads them.</summary>
        /// <param name="texts">For a plugin that keeps its texts in files of their own.</param>
        void Read(string plugin, PluginFile file, Func<string, TextTable> texts);

        /// <summary>The explosion of a weapon, or null if it has none that does damage.</summary>
        /// <param name="mine">The user's plugin, if what's in there counts too. Else null.</param>
        Explosion Find(FoundRecord weapon, FoundPlugin mine);

        /// <summary>The weapons that use the same explosion, as the game has it. By their keys, with the names that modders know them by.</summary>
        Dictionary<string, string> UsersOf(string explosion);

        /// <summary>Parts for a weapon that make it fire something else that explodes: the name of each, and the key of its explosion.</summary>
        List<KeyValuePair<string, string>> PartsFor(FoundRecord weapon);

        /// <summary>Copies of what a new weapon needs for an explosion of its own. They don't have their new numbers yet.</summary>
        /// <param name="fits">False for a version from a plugin that the user's one can't build on. Then it takes an earlier one.</param>
        ExplosionCopy Copy(Explosion explosion, Func<FoundRecord, bool> fits);

        /// <summary>Puts those in the user's plugin, and makes the weapon use them.</summary>
        void Add(ExplosionCopy copy, PluginFile mine, PluginRecord weapon, uint copiedFrom, byte[] name, ItemBlast values);

        /// <summary>The game's version of an explosion, to change in the user's plugin.</summary>
        FoundRecord Latest(string explosion);

        /// <summary>A copy of one, with its texts in it.</summary>
        PluginRecord CopyOf(FoundRecord record);

        void Change(PluginRecord explosion, ItemBlast values);

        /// <summary>The numbers of the records that were made just for the explosion of a weapon that the user made.</summary>
        HashSet<uint> MadeFor(PluginFile mine, PluginRecord weapon);

        /// <summary>Changes the numbers of shots and explosions, in a weapon or in one of OwnTypes.</summary>
        void Renumber(PluginRecord record, Func<uint, uint> change);
    }

    /// <summary>A plugin and its file name.</summary>
    internal class FoundPlugin
    {
        public string Name;
        public PluginFile File;
    }

    /// <summary>What a weapon fires, and the explosion that it makes.</summary>
    internal class Explosion
    {
        public ItemBlast Values;
        /// <summary>The same for everything that uses this explosion.</summary>
        public string Key;
        public string ShotKey;
        public FoundRecord Shot;
        public FoundRecord Record;
    }

    internal class ExplosionCopy
    {
        public PluginRecord Shot;
        public PluginRecord Record;
        /// <summary>Where the two came from.</summary>
        public FoundRecord[] From;
    }
}
