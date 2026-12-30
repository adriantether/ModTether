using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.Creatures
{
    /// <summary>The groups of facts that a creature can take from another one. Each is a bit in its flags, and a place in its list of who it takes them from.</summary>
    internal enum Shares
    {
        Looks = 0,
        Numbers = 1,
        Name = 7
    }

    /// <summary>Where everything is in a creature (NPC_) and in its race. The layout is from the source code of FO4Edit, and checked against the game's own files.</summary>
    internal static class CreatureRecord
    {
        public const string Type = "NPC_", Race = "RACE";
        public const uint Health = 0x2D4, Resistance = 0x2E3, EnergyResistance = 0x2EB, Damage = 0x2DF; // In the main game.

        private const string Basics = "ACBS", Properties = "PRPS";
        private const int FlagsAt = 0, LevelAt = 6, LowestAt = 8, HighestAt = 10, SharesAt = 14, SmallestBasics = 20;
        private const uint Essential = 0x2, Unique = 0x20, Protected = 0x800, FollowsPlayer = 0x80;
        // Those that belong to its name: whether it comes back, whether it can die, and such.
        private const uint WithName = Essential | 0x8 | Unique | 0x40 | Protected | 0x4000 | 0x10000 | 0x40000;

        public static bool IsWhole(PluginRecord record)
        {
            PluginField basics = record.Find(Basics);
            return basics != null && basics.Data.Length >= SmallestBasics;
        }

        /// <summary>True for the fields with the name, the level and the numbers.</summary>
        public static bool IsTyped(PluginField field)
        {
            return field.Type == Basics || field.Type == Properties || field.Type == "FULL" || field.Type == "SHRT";
        }

        private static uint Flags(PluginRecord record)
        {
            return BitConverter.ToUInt32(record.Find(Basics).Data, FlagsAt);
        }

        /// <summary>True for characters with a part in a quest.</summary>
        public static bool IsSomebody(PluginRecord record)
        {
            return (Flags(record) & (Essential | Unique)) != 0;
        }

        // ---------------------------------------------------------------- what it takes from another

        /// <summary>The number of the one that it takes these from, or 0 if they're its own.</summary>
        public static uint TakenFrom(PluginRecord record, Shares what)
        {
            if ((BitConverter.ToUInt16(record.Find(Basics).Data, SharesAt) & (1 << (int)what)) == 0)
                return 0;
            uint own = NumberAt(record.Find("TPTA"), (int)what * 4);
            return own != 0 ? own : NumberAt(record.Find("TPLT"), 0);
        }

        /// <summary>Gives it a name of its own, which starts as that of the one it took it from.</summary>
        /// <param name="name">That one's name.</param>
        public static void OwnName(PluginRecord record, PluginRecord from, byte[] name)
        {
            PluginField basics = record.Find(Basics);
            uint flags = (Flags(record) & ~WithName) | (Flags(from) & WithName);
            byte[] data = Put(basics.Data, FlagsAt, BitConverter.GetBytes(flags));
            int shares = BitConverter.ToUInt16(data, SharesAt) & ~(1 << (int)Shares.Name);
            basics.Data = Put(data, SharesAt, BitConverter.GetBytes((ushort)shares));
            record.Fields.RemoveAll(f => f.Type == "SHRT");
            SetName(record, name);
        }

        public static PluginField NameOf(PluginRecord record)
        {
            // Its templates can have names too, and those come before its own.
            int start = record.Fields.FindIndex(f => f.Type == "STOP");
            return record.Fields.Skip(start + 1).FirstOrDefault(f => f.Type == "FULL");
        }

        public static void SetName(PluginRecord record, byte[] name)
        {
            PluginField field = NameOf(record);
            if (field == null)
            {
                int at = record.Fields.FindIndex(f => f.Type == "DATA");
                record.Fields.Insert(at < 0 ? record.Fields.Count : at, field = new PluginField("FULL", null));
            }
            field.Data = name;
            foreach (PluginField brief in record.Fields.Where(f => f.Type == "SHRT"))
                brief.Data = name;
        }

        // ---------------------------------------------------------------- numbers

        public static bool GrowsWithPlayer(PluginRecord record)
        {
            return (Flags(record) & FollowsPlayer) != 0;
        }

        /// <summary>For one that grows with the player, this is the lowest it can be. The game has something else in the place for the level then.</summary>
        public static int Level(PluginRecord record)
        {
            byte[] data = record.Find(Basics).Data;
            return GrowsWithPlayer(record) ? BitConverter.ToUInt16(data, LowestAt) : BitConverter.ToInt16(data, LevelAt);
        }

        public static void SetLevel(PluginRecord record, int level)
        {
            PluginField basics = record.Find(Basics);
            basics.Data = Put(basics.Data, GrowsWithPlayer(record) ? LowestAt : LevelAt, BitConverter.GetBytes((ushort)level));
            int highest = BitConverter.ToUInt16(basics.Data, HighestAt);
            if (GrowsWithPlayer(record) && highest != 0 && highest < level)
                basics.Data = Put(basics.Data, HighestAt, BitConverter.GetBytes((ushort)level));
        }

        /// <summary>One of its numbers, such as its health. 0 if it doesn't say.</summary>
        /// <param name="id">What the plugin has for it.</param>
        public static float Number(PluginRecord record, uint id)
        {
            byte[] data = record.Find(Properties)?.Data ?? new byte[0];
            int at = PlaceOf(data, id);
            return at < 0 ? 0 : BitConverter.ToSingle(data, at + 4);
        }

        public static void SetNumber(PluginRecord record, uint id, float value)
        {
            PluginField numbers = record.Find(Properties) ?? throw new CreaturesException("This one has no numbers of its own.");
            int at = PlaceOf(numbers.Data, id);
            numbers.Data = at < 0 ? numbers.Data.Concat(BitConverter.GetBytes(id)).Concat(BitConverter.GetBytes(value)).ToArray() : Put(numbers.Data, at + 4, BitConverter.GetBytes(value));
        }

        public static bool HasNumbers(PluginRecord record)
        {
            return record.Find(Properties) != null;
        }

        private static int PlaceOf(byte[] data, uint id)
        {
            for (int at = 0; at + 8 <= data.Length; at += 8)
            {
                if (BitConverter.ToUInt32(data, at) == id)
                    return at;
            }
            return -1;
        }

        // ---------------------------------------------------------------- its skin

        /// <summary>The number of the skin of a creature or a race, or 0.</summary>
        public static uint Skin(PluginRecord record)
        {
            return NumberAt(record.Find("WNAM"), 0);
        }

        public static void SetSkin(PluginRecord record, uint skin)
        {
            PluginField field = record.Find("WNAM");
            if (field == null)
            {
                int at = record.Fields.FindLastIndex(f => f.Type == "RNAM" || f.Type == "SPLO" || f.Type == "SPCT" || f.Type == "DSTF" || f.Type == "DEST") + 1;
                record.Fields.Insert(at, field = new PluginField("WNAM", null));
            }
            field.Data = BitConverter.GetBytes(skin);
        }

        // ---------------------------------------------------------------- reading

        public static uint NumberAt(PluginField field, int at)
        {
            return field == null || field.Data.Length < at + 4 ? 0 : BitConverter.ToUInt32(field.Data, at);
        }

        public static IEnumerable<uint> NumbersIn(PluginField field)
        {
            return field == null ? new uint[0] : Enumerable.Range(0, field.Data.Length / 4).Select(i => BitConverter.ToUInt32(field.Data, i * 4));
        }

        /// <summary>A copy with something in it changed. The old one may be shared with the record it was copied from.</summary>
        private static byte[] Put(byte[] data, int at, byte[] value)
        {
            data = (byte[])data.Clone();
            value.CopyTo(data, at);
            return data;
        }
    }
}
