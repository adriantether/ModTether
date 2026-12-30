using System;
using System.Collections.Generic;

namespace ModTether.Core.Creatures
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class CreaturesException : Exception
    {
        public CreaturesException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>What the user can change about a creature. These are what the player meets: what its kind has is added in already.</summary>
    public class CreatureValues
    {
        public const int MostHealth = 1000000, MostNumber = 100000, MostLevel = 1000, LongestName = 100;

        public string Name { get; set; }
        public int Health { get; set; }
        /// <summary>From its claws, teeth and fists. Null for one that has none of those.</summary>
        public int? Damage { get; set; }
        /// <summary>How well it's protected against bullets and blows.</summary>
        public int Resistance { get; set; }
        /// <summary>How well it's protected against lasers and other energy.</summary>
        public int EnergyResistance { get; set; }
        public int Level { get; set; }

        public CreatureValues Copy(string name)
        {
            var copy = (CreatureValues)MemberwiseClone();
            copy.Name = name;
            return copy;
        }

        public bool IsSame(CreatureValues other)
        {
            return Name == other.Name && Health == other.Health && Damage == other.Damage && Resistance == other.Resistance && EnergyResistance == other.EnergyResistance && Level == other.Level;
        }
    }

    public class Creature
    {
        /// <summary>The name that modders know it by. Two can have the same name in the game, but never the same one of these.</summary>
        public string InsideName { get; set; }
        /// <summary>Such as Robot, or Feral ghoul.</summary>
        public string Kind { get; set; }
        /// <summary>As it is without the changes made here.</summary>
        public CreatureValues Before { get; set; }
        /// <summary>As it is with them.</summary>
        public CreatureValues Now { get; set; }
        /// <summary>True if its level goes up with the player's. Its own is then the lowest it can be.</summary>
        public bool GrowsWithPlayer { get; set; }
        public bool IsChanged { get; set; }
        /// <summary>True if it got other colours here.</summary>
        public bool IsPainted { get; set; }
        /// <summary>The plugin that decides what it's like now, leaving out the changes made here.</summary>
        public string From { get; set; }
        /// <summary>That in words, such as Far Harbor.</summary>
        public string FromName { get; set; }
        /// <summary>True for a new one that the user made. Before is then what it was copied from.</summary>
        public bool IsOwn { get; set; }
        /// <summary>For one that the user made, the name of what it was copied from. Null if that's not known.</summary>
        public string CopyOf { get; set; }
        /// <summary>False for ones that players don't normally meet, such as those left from testing the game.</summary>
        public bool IsUsual { get; set; }
        /// <summary>Others that take their numbers from this one, such as its legendary version. They have their own name and colours.</summary>
        public IReadOnlyList<string> AlsoFor { get; set; } = new string[0];

        internal string Key;
    }
}
