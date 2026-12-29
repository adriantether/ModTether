using System;

namespace ModTether.Core.EasyEdits
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class EasyEditsException : Exception
    {
        public EasyEditsException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>What the user can change about an item.</summary>
    public class ItemValues
    {
        public const int MostDamage = 65535, MostValue = 9999999, MostWeight = 9999, LongestName = 100;

        public string Name { get; set; }
        /// <summary>From bullets and blows.</summary>
        public int Damage { get; set; }
        /// <summary>Another sort of damage, such as energy. Null if the item has none.</summary>
        public int? Extra { get; set; }
        public int Value { get; set; }
        public float Weight { get; set; }

        public bool IsSame(ItemValues other)
        {
            return Name == other.Name && Damage == other.Damage && Extra == other.Extra && Value == other.Value && Weight == other.Weight;
        }
    }

    public class EasyItem
    {
        /// <summary>The name that modders know it by. Two items can look the same in the game, but never have the same one of these.</summary>
        public string InsideName { get; set; }
        /// <summary>Such as Gun or Grenade.</summary>
        public string Kind { get; set; }
        /// <summary>What sort of damage Extra is, such as Energy. Null if there's none.</summary>
        public string ExtraName { get; set; }
        /// <summary>As it is without the changes made here.</summary>
        public ItemValues Before { get; set; }
        /// <summary>As it is with them.</summary>
        public ItemValues Now { get; set; }
        public bool IsChanged { get; set; }
        /// <summary>The plugin that decides what it's like now, leaving out the changes made here.</summary>
        public string From { get; set; }
        /// <summary>That in words, such as Far Harbor.</summary>
        public string FromName { get; set; }
        /// <summary>True for a new one that the user made. Before is then what it was copied from.</summary>
        public bool IsOwn { get; set; }
        /// <summary>For one that the user made, the name of what it was copied from. Null if that's not known.</summary>
        public string CopyOf { get; set; }
        /// <summary>False for ones that players don't normally get, such as those left from testing the game.</summary>
        public bool IsUsual { get; set; }
        /// <summary>True for something that explodes. The explosion's damage is kept somewhere else, and isn't changed here.</summary>
        public bool Explodes { get; set; }

        internal string Key;
    }
}
