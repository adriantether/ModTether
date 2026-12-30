using System;
using System.Collections.Generic;

namespace ModTether.Core.EasyEdits
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class EasyEditsException : Exception
    {
        public EasyEditsException(string message, Exception inner = null) : base(message, inner) { }
    }

    public enum ItemType
    {
        Weapon,
        /// <summary>Armour and clothing.</summary>
        Armour
    }

    /// <summary>The explosion of a grenade, mine or launcher. The distances are in the game's own units.</summary>
    public class ItemBlast
    {
        /// <summary>How many of the game's units there are to a metre, more or less.</summary>
        public const float UnitsPerMetre = 70;
        public const float FarthestReach = 200 * UnitsPerMetre;

        public int Damage { get; set; }
        /// <summary>Everything this close gets all of the damage.</summary>
        public float Full { get; set; }
        /// <summary>From there it gets less and less, up to here.</summary>
        public float Reach { get; set; }

        public bool IsSame(ItemBlast other)
        {
            return other != null && Damage == other.Damage && Full == other.Full && Reach == other.Reach;
        }
    }

    /// <summary>What the user can change about an item.</summary>
    public class ItemValues
    {
        public const int MostDamage = 65535, MostValue = 9999999, MostWeight = 9999, LongestName = 100;

        public string Name { get; set; }
        /// <summary>For a weapon, its damage from bullets and blows. For armour, how well it protects against those.</summary>
        public int Damage { get; set; }
        /// <summary>For a weapon, another sort of damage, such as energy, or null if it has none. For armour, its protection against energy.</summary>
        public int? Extra { get; set; }
        /// <summary>For armour, its protection against radiation. Null for a weapon.</summary>
        public int? Radiation { get; set; }
        public int Value { get; set; }
        public float Weight { get; set; }
        /// <summary>Null for something that doesn't explode, or where that does no damage by itself.</summary>
        public ItemBlast Blast { get; set; }
        /// <summary>Only for one that the user made: how often enemies, shops and loot have it in place of the original, out of 100. 0 for never.</summary>
        public int Chance { get; set; }

        public ItemValues Copy(string name)
        {
            var copy = (ItemValues)MemberwiseClone();
            copy.Name = name;
            return copy;
        }

        public bool IsSame(ItemValues other)
        {
            return HasSameItem(other) && Chance == other.Chance && (Blast == null ? other.Blast == null : Blast.IsSame(other.Blast));
        }

        /// <summary>The same, not counting the explosion and who else has it.</summary>
        internal bool HasSameItem(ItemValues other)
        {
            return Name == other.Name && Damage == other.Damage && Extra == other.Extra && Radiation == other.Radiation && Value == other.Value && Weight == other.Weight;
        }
    }

    /// <summary>A material that takes the place of another.</summary>
    public class ItemMaterial
    {
        /// <summary>Its place in the game's materials folder.</summary>
        public string Name { get; set; }
        /// <summary>For one that gets its colours from a strip of them: which ones, from 0 to 1. Null to leave that to the material.</summary>
        public float? Shade { get; set; }
    }

    /// <summary>A model that an item uses.</summary>
    public class ItemModel
    {
        /// <summary>Its place in the game's meshes folder.</summary>
        public string Name { get; set; }
        /// <summary>What it's for, such as On a man. Null for one that isn't worth showing.</summary>
        public string Use { get; set; }
        /// <summary>Other models that fit onto this one, such as the barrel and the grip of a gun.</summary>
        public IReadOnlyList<string> Attached { get; set; } = new string[0];
        /// <summary>True for how you see it yourself while you hold it. Many models have a finer one for that, with _1 after its name.</summary>
        public bool IsCloseUp { get; set; }
        /// <summary>True for something that's best looked at from the side, such as a gun.</summary>
        public bool IsSideOn { get; set; }
        /// <summary>The materials that the item has in place of the model's own.</summary>
        public Dictionary<string, ItemMaterial> Materials { get; set; }
    }

    public class EasyItem
    {
        public ItemType Type { get; set; }
        /// <summary>The name that modders know it by. Two items can look the same in the game, but never have the same one of these.</summary>
        public string InsideName { get; set; }
        /// <summary>Such as Gun, or Chest.</summary>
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
        /// <summary>True for something that explodes. If it has no Blast, all it does comes from an effect.</summary>
        public bool Explodes { get; set; }
        /// <summary>What else uses the same explosion, in words. If that's changed for one of them, it's changed for all.</summary>
        public IReadOnlyList<string> BlastSharedWith { get; set; } = new string[0];
        /// <summary>Upgrades that make it fire something else, with an explosion that isn't this one.</summary>
        public IReadOnlyList<string> BlastNotWith { get; set; } = new string[0];

        internal string Key;
        internal string BlastKey;
        internal bool IsItemChanged; // Apart from its explosion.
    }
}
