using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>
    /// A part that can go on an item (OMOD), such as a barrel, a helmet's lamp or a coat of paint. It can bring a model, a list of materials, or both.
    /// </summary>
    internal static class PartRecord
    {
        public const string Type = "OMOD";
        private const int PropertyCountAt = 4, SlotAt = 16, SlotsAt = 20;

        /// <summary>The places in a part's details.</summary>
        private class Places
        {
            public readonly List<int> Numbers = new List<int>(); // Of other records, but for those of the properties.
            public List<int> Parts;
            public List<int> Properties;
        }

        private static Places PlacesIn(byte[] data)
        {
            bool Fits(long end) => end <= data.Length;
            if (Fits(SlotsAt + 4))
            {
                long parts = BitConverter.ToUInt32(data, 0), properties = BitConverter.ToUInt32(data, PropertyCountAt), slots = BitConverter.ToUInt32(data, SlotsAt);
                long at = SlotsAt + 4 + slots * 4;
                if (Fits(at + 4))
                {
                    long start = at + 4 + BitConverter.ToUInt32(data, (int)at) * 8L; // A list that nothing uses any more.
                    if (start + parts * PartList.IncludeSize + properties * PartList.PropertySize == data.Length)
                    {
                        var places = new Places
                        {
                            Parts = PartList.Parts((int)start, (int)parts).ToList(),
                            Properties = PartList.Properties((int)start + (int)parts * PartList.IncludeSize, (int)properties).ToList()
                        };
                        places.Numbers.Add(SlotAt);
                        places.Numbers.AddRange(Enumerable.Range(0, (int)slots).Select(i => SlotsAt + 4 + i * 4));
                        return places;
                    }
                }
            }
            throw new EasyEditsException("One of the parts on this one can't be read, so it can't be given a colour.");
        }

        private static PluginField Details(PluginRecord part)
        {
            return part.Find("DATA") ?? throw new EasyEditsException("One of the parts on this one is damaged.");
        }

        /// <summary>The model that a part adds, or null.</summary>
        public static string ModelOf(PluginRecord part)
        {
            PluginField model = part.Find("MODL");
            return model == null ? null : PluginText.Decode(model.Data);
        }

        /// <summary>The number of the slot that it goes in.</summary>
        public static uint SlotOf(PluginRecord part)
        {
            byte[] data = Details(part).Data;
            PlacesIn(data);
            return BitConverter.ToUInt32(data, SlotAt);
        }

        /// <summary>The parts that a random one is picked from. Empty for a part of its own.</summary>
        public static List<uint> PickedFrom(PluginRecord part)
        {
            byte[] data = Details(part).Data;
            return PlacesIn(data).Parts.Select(at => BitConverter.ToUInt32(data, at)).ToList();
        }

        /// <summary>Does what a part does with lists of materials: it puts one in place of those so far, takes one away, or adds one.</summary>
        /// <param name="property">The number that this type of item has for that.</param>
        public static void Apply(PluginRecord part, ushort property, List<uint> swaps)
        {
            byte[] data = Details(part).Data;
            foreach (int at in SwapsIn(data, property))
            {
                uint swap = BitConverter.ToUInt32(data, at + PartList.ValueAt);
                if (data[at + PartList.HowAt] == PartList.Instead)
                    swaps.Clear();
                swaps.Remove(swap);
                if (data[at + PartList.HowAt] != PartList.TakeAway)
                    swaps.Add(swap);
            }
        }

        private static List<int> SwapsIn(byte[] data, ushort property)
        {
            return PlacesIn(data).Properties.Where(p => PartList.IsProperty(data, p, property)).ToList();
        }

        /// <summary>The number of the record that a part puts in a property of the item, or 0. A part that can't be read counts as not having it.</summary>
        public static uint RecordIn(PluginRecord part, ushort property)
        {
            byte[] data = part.Find("DATA")?.Data;
            if (data == null)
                return 0;
            try
            {
                int at = PlacesIn(data).Properties.Where(p => (data[p] == PartList.RecordNumber || data[p] == PartList.RecordNumberToo) && PartList.IsProperty(data, p, property)).DefaultIfEmpty(-1).Last();
                return at < 0 ? 0 : BitConverter.ToUInt32(data, at + PartList.ValueAt);
            }
            catch (EasyEditsException)
            {
                return 0;
            }
        }

        /// <summary>True if it brings a list of materials with it, such as paint.</summary>
        public static bool IsPaint(PluginRecord part, ushort property)
        {
            byte[] data = Details(part).Data;
            return SwapsIn(data, property).Any(p => data[p + PartList.HowAt] != PartList.TakeAway);
        }

        /// <summary>Makes a part bring this list of materials, in place of any that it brings already.</summary>
        /// <param name="how">For one without: what to do with those that the item has already.</param>
        public static void Paint(PluginRecord part, ushort property, uint swap, byte how)
        {
            PluginField details = Details(part);
            byte[] data = details.Data;
            if (IsPaint(part, property))
            {
                details.Data = PartList.ChangeAt(data, SwapsIn(data, property).Where(p => data[p + PartList.HowAt] != PartList.TakeAway).Select(p => p + PartList.ValueAt), id => swap);
                return;
            }
            data = data.Concat(PartList.NewSwap(how, property, swap)).ToArray(); // They're the last thing in there.
            BitConverter.GetBytes(BitConverter.ToUInt32(data, PropertyCountAt) + 1).CopyTo(data, PropertyCountAt);
            details.Data = data;
        }

        /// <summary>A new part without a model, that doesn't do anything yet.</summary>
        /// <param name="itemType">The type of item that it's for, as WEAP is for a weapon.</param>
        /// <param name="slot">The number of the slot that it goes in.</param>
        public static PluginRecord New(string itemType, uint slot, byte[] name)
        {
            const int typeAt = 10, size = SlotsAt + 8; // With both lists after the slot empty.
            var data = new byte[size];
            for (int i = 0; i < itemType.Length; i++)
                data[typeAt + i] = (byte)itemType[i];
            BitConverter.GetBytes(slot).CopyTo(data, SlotAt);
            return new PluginRecord
            {
                Type = Type,
                Version = PluginFile.CurrentVersion,
                Fields = new List<PluginField> { new PluginField("FULL", name), new PluginField("DESC", new byte[1]), new PluginField("DATA", data) }
            };
        }

        public static void Renumber(PluginRecord part, Func<uint, uint> change)
        {
            PluginField details = Details(part);
            byte[] data = details.Data;
            Places places = PlacesIn(data);
            IEnumerable<int> values = places.Properties.Where(p => data[p] == PartList.RecordNumber || data[p] == PartList.RecordNumberToo).Select(p => p + PartList.ValueAt);
            details.Data = PartList.ChangeAt(data, places.Numbers.Concat(places.Parts).Concat(values), change);
            foreach (PluginField field in part.Fields.Where(f => f.Type == "MNAM" || f.Type == "FNAM" || f.Type == "LNAM" || f.Type == "MODS"))
                field.Data = PartList.ChangeAt(field.Data, Enumerable.Range(0, field.Data.Length / 4).Select(i => i * 4), change);
        }
    }
}
