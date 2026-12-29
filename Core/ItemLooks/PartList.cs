using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.ItemLooks
{
    /// <summary>
    /// The two lists that both a template and a part have: the parts that go with it, and what it changes. This knows how large those are and what's in
    /// them, and changes the numbers of other records in there. The layouts are from the source code of FO4Edit.
    /// </summary>
    internal static class PartList
    {
        public const int PropertySize = 24, IncludeSize = 7;
        public const int HowAt = 4, PropertyAt = 8, ValueAt = 12; // In a property.
        public const byte Instead = 0, TakeAway = 1, Add = 2; // What it does with what there is so far.
        public const byte RecordNumber = 4, RecordNumberToo = 6; // Of the kinds of value, these are the number of a record.

        /// <summary>Where each part is.</summary>
        public static IEnumerable<int> Parts(int at, int count)
        {
            return Enumerable.Range(0, count).Select(i => at + i * IncludeSize);
        }

        /// <summary>Where each property starts.</summary>
        public static IEnumerable<int> Properties(int at, int count)
        {
            return Enumerable.Range(0, count).Select(i => at + i * PropertySize);
        }

        public static bool IsProperty(byte[] data, int at, ushort property)
        {
            return BitConverter.ToUInt16(data, at + PropertyAt) == property;
        }

        /// <summary>A copy with the numbers of other records at these places changed.</summary>
        public static byte[] ChangeAt(byte[] data, IEnumerable<int> places, Func<uint, uint> change)
        {
            data = (byte[])data.Clone();
            foreach (int at in places)
            {
                uint id = BitConverter.ToUInt32(data, at);
                BitConverter.GetBytes(id == 0 ? 0 : change(id)).CopyTo(data, at);
            }
            return data;
        }

        /// <summary>A property that has to do with a list of materials.</summary>
        public static byte[] NewSwap(byte how, ushort property, uint swap)
        {
            var data = new byte[PropertySize];
            data[0] = RecordNumber;
            data[HowAt] = how;
            BitConverter.GetBytes(property).CopyTo(data, PropertyAt);
            BitConverter.GetBytes(swap).CopyTo(data, ValueAt);
            data[ValueAt + 4] = 1; // As the game's own have.
            return data;
        }
    }
}
