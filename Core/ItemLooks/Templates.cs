using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>The templates of an item (OBTS): which parts are on it when the game makes one, and what else is different about it.</summary>
    internal static class Templates
    {
        private const string Type = "OBTS";
        private const int DefaultAt = 14, KeywordsAt = 15;

        private static List<PluginField> All(PluginRecord item)
        {
            return item.Fields.Where(f => f.Type == Type).ToList();
        }

        public static bool HasAny(PluginRecord item)
        {
            return All(item).Count > 0;
        }

        /// <summary>The one that it normally has when it's made, or null if it has none.</summary>
        private static byte[] Usual(PluginRecord item)
        {
            List<byte[]> templates = All(item).Select(f => f.Data).ToList();
            return templates.Find(IsUsual) ?? templates.FirstOrDefault();
        }

        private static bool IsUsual(byte[] data)
        {
            return data.Length > DefaultAt && data[DefaultAt] != 0;
        }

        /// <summary>Some items get any of their templates. This makes it always the first.</summary>
        public static void SetUsual(PluginRecord item)
        {
            PluginField first = All(item).FirstOrDefault();
            if (first == null || All(item).Any(f => IsUsual(f.Data)) || first.Data.Length <= DefaultAt)
                return;
            first.Data = (byte[])first.Data.Clone();
            first.Data[DefaultAt] = 1;
        }

        /// <summary>The parts that are on it from the start.</summary>
        public static List<uint> PartsOf(PluginRecord item)
        {
            byte[] data = Usual(item);
            return data == null ? new List<uint>() : PartsAt(data).Select(at => BitConverter.ToUInt32(data, at)).Distinct().ToList();
        }

        /// <summary>The list of materials in its normal template, or null.</summary>
        /// <param name="property">The number that this type of item has for that.</param>
        public static uint? SwapOf(PluginRecord item, ushort property)
        {
            byte[] data = Usual(item);
            return data == null ? null : SwapsAt(data, property).Select(at => (uint?)BitConverter.ToUInt32(data, at)).FirstOrDefault();
        }

        /// <summary>Puts this list of materials in place of any others in the templates.</summary>
        public static void SetSwap(PluginRecord item, ushort property, uint swap)
        {
            Change(item, d => SwapsAt(d, property), id => swap);
        }

        /// <summary>Puts other parts in place of its own, in every template.</summary>
        public static void UseParts(PluginRecord item, Dictionary<uint, uint> instead)
        {
            Change(item, PartsAt, id => instead.TryGetValue(id, out uint now) ? now : id);
        }

        /// <summary>Puts one more part in every template.</summary>
        public static void AddPart(PluginRecord item, uint part)
        {
            foreach (PluginField template in All(item))
            {
                byte[] data = template.Data;
                int at = Lists(data, out int parts, out _) + parts * PartList.IncludeSize;
                // Its number, and then what all the game's own have after that.
                template.Data = data.Take(at).Concat(BitConverter.GetBytes(part)).Concat(new byte[] { 0, 0, 1 }).Concat(data.Skip(at)).ToArray();
                BitConverter.GetBytes(parts + 1).CopyTo(template.Data, 0);
            }
        }

        public static void Renumber(PluginRecord item, ushort property, Func<uint, uint> change)
        {
            Change(item, d => SwapsAt(d, property).Concat(PartsAt(d)).ToList(), change);
        }

        private static void Change(PluginRecord item, Func<byte[], List<int>> places, Func<uint, uint> change)
        {
            foreach (PluginField template in All(item))
                template.Data = PartList.ChangeAt(template.Data, places(template.Data), change);
        }

        /// <summary>Where a template has the numbers of its parts.</summary>
        private static List<int> PartsAt(byte[] data)
        {
            int at = Lists(data, out int parts, out _);
            return PartList.Parts(at, parts).ToList();
        }

        /// <summary>Where a template has the numbers of lists of materials.</summary>
        private static List<int> SwapsAt(byte[] data, ushort property)
        {
            int at = Lists(data, out int parts, out int properties) + parts * PartList.IncludeSize;
            return PartList.Properties(at, properties).Where(p => PartList.IsProperty(data, p, property)).Select(p => p + PartList.ValueAt).ToList();
        }

        /// <summary>Where the list of parts starts. That of the properties comes right after.</summary>
        private static int Lists(byte[] data, out int partCount, out int propertyCount)
        {
            partCount = propertyCount = 0;
            if (data.Length <= KeywordsAt)
                return 0;
            long parts = BitConverter.ToUInt32(data, 0), properties = BitConverter.ToUInt32(data, 4);
            int at = KeywordsAt + 1 + data[KeywordsAt] * 4 + 2;
            if (at + parts * PartList.IncludeSize + properties * PartList.PropertySize != data.Length)
                throw new EasyEditsException("This one's templates can't be read, so it can't be given a colour.");
            partCount = (int)parts;
            propertyCount = (int)properties;
            return at;
        }
    }
}
