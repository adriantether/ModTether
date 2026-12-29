using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// The records behind what a piece of armour looks like. The armour itself (ARMO) has the model that lies on the ground, and a list of
    /// ARMA records with the models for wearing it. Each model can have a list of materials to use in place of its own (MSWP). Some armour has
    /// such a list in its templates (OBTS) too. Those also say which parts are on it (OMOD), and a part can bring a list of materials, a model, or
    /// both: all that you see of power armour is a part. The layouts are from the source code of FO4Edit.
    /// </summary>
    internal static class LookRecords
    {
        public const string Worn = "ARMA", Swap = "MSWP", Part = "OMOD";

        private const string Template = "OBTS";
        private const int PropertySize = 24, IncludeSize = 7;
        private const int HowAt = 4, PropertyAt = 8, ValueAt = 12; // In a property.
        private const byte MaterialSwaps = 13; // Which property of armour it is.
        private const byte Instead = 0, TakeAway = 1; // What it does with the ones so far. 2 adds to them.
        private const byte RecordNumber = 4, RecordNumberToo = 6;

        /// <summary>Each model, and the field with its list of materials.</summary>
        private static readonly string[][] GroundModels = { new[] { "MOD2", "MO2S" }, new[] { "MOD4", "MO4S" } };
        private static readonly string[][] WornModels = { new[] { "MOD2", "MO2S" }, new[] { "MOD3", "MO3S" }, new[] { "MOD4", "MO4S" }, new[] { "MOD5", "MO5S" } };

        /// <summary>The fields of an ARMA record that are the number of another record.</summary>
        private static readonly string[] Numbers = { "RNAM", "MO2S", "MO3S", "MO4S", "MO5S", "NAM0", "NAM1", "NAM2", "NAM3", "MODL", "SNDD", "ONAM" };

        private static IEnumerable<string[]> ModelsIn(PluginRecord record)
        {
            // An armour's own models come before those of its templates.
            return (record.Type == Worn ? WornModels : GroundModels).Where(m => Own(record).Any(f => f.Type == m[0]));
        }

        private static IEnumerable<PluginField> Own(PluginRecord record)
        {
            return record.Fields.TakeWhile(f => f.Type != "OBTE");
        }

        /// <summary>A model in a record.</summary>
        public class RecordModel
        {
            public string Name;
            /// <summary>The number of its list of materials, or null.</summary>
            public uint? Swap;
            public string Use;
        }

        /// <summary>What a model is for. What you see of your own arms has the same textures, but isn't worth showing.</summary>
        private static string UseOf(PluginRecord record, string[] model)
        {
            return record.Type != Worn ? "On the ground" : model[0] == "MOD2" ? "On a man" : model[0] == "MOD3" ? "On a woman" : null;
        }

        /// <summary>Each model in a record.</summary>
        public static IEnumerable<RecordModel> Models(PluginRecord record)
        {
            foreach (string[] model in ModelsIn(record))
            {
                PluginField swap = Own(record).FirstOrDefault(f => f.Type == model[1] && f.Data.Length == 4);
                yield return new RecordModel { Name = PluginText.Decode(Own(record).First(f => f.Type == model[0]).Data), Swap = swap == null ? (uint?)null : Number(swap), Use = UseOf(record, model) };
            }
        }

        private static uint Number(PluginField field)
        {
            return BitConverter.ToUInt32(field.Data, 0);
        }

        /// <summary>The ARMA records of a piece of armour.</summary>
        public static List<uint> WornBy(PluginRecord armour)
        {
            return Own(armour).Where(f => f.Type == "MODL" && f.Data.Length == 4).Select(Number).Distinct().ToList();
        }

        /// <summary>What a list of materials puts in place of what.</summary>
        public static Dictionary<string, ItemMaterial> ReadSwap(PluginRecord record)
        {
            var swaps = new Dictionary<string, ItemMaterial>(StringComparer.OrdinalIgnoreCase);
            string from = null;
            ItemMaterial to = null;
            foreach (PluginField field in record.Fields)
            {
                if (field.Type == "BNAM")
                {
                    from = PluginText.Decode(field.Data);
                    to = null;
                }
                else if (field.Type == "SNAM" && from != null)
                    swaps[from] = to = new ItemMaterial { Name = PluginText.Decode(field.Data) };
                else if (field.Type == "CNAM" && to != null && field.Data.Length == 4)
                    to.Shade = BitConverter.ToSingle(field.Data, 0);
            }
            return swaps;
        }

        public static PluginRecord NewSwap(uint id, string insideName, IEnumerable<KeyValuePair<string, ItemMaterial>> swaps)
        {
            var record = new PluginRecord { Type = Swap, Id = id, Version = PluginFile.CurrentVersion, Fields = new List<PluginField> { new PluginField("EDID", PluginText.Encode(insideName)) } };
            foreach (KeyValuePair<string, ItemMaterial> swap in swaps.OrderBy(s => s.Key, StringComparer.OrdinalIgnoreCase))
            {
                record.Fields.Add(new PluginField("BNAM", PluginText.Encode(swap.Key.Replace('/', '\\'))));
                record.Fields.Add(new PluginField("SNAM", PluginText.Encode(swap.Value.Name.Replace('/', '\\'))));
                if (swap.Value.Shade != null)
                    record.Fields.Add(new PluginField("CNAM", BitConverter.GetBytes(swap.Value.Shade.Value)));
            }
            return record;
        }

        /// <summary>Makes every model in a record use this list of materials.</summary>
        public static void UseSwap(PluginRecord record, uint swap)
        {
            foreach (string[] model in ModelsIn(record).ToList())
            {
                PluginField field = Own(record).FirstOrDefault(f => f.Type == model[1]);
                if (field == null)
                {
                    // It goes after the model's name and its details, and before its flags.
                    string start = model[0] == "MOD2" ? "MO2" : model[0] == "MOD3" ? "MO3" : model[0] == "MOD4" ? "MO4" : "MO5";
                    int at = record.Fields.FindIndex(f => f.Type == model[0]) + 1;
                    while (at < record.Fields.Count && (record.Fields[at].Type == start + "T" || record.Fields[at].Type == start + "C"))
                        at++;
                    record.Fields.Insert(at, field = new PluginField(model[1], null));
                }
                field.Data = BitConverter.GetBytes(swap);
            }
            if (record.Type == Worn)
                return;
            ChangeTemplates(record, SwapsAt, id => swap);
        }

        /// <summary>Makes a piece of armour use other ARMA records.</summary>
        public static void UseWorn(PluginRecord armour, Dictionary<uint, uint> instead)
        {
            foreach (PluginField field in Own(armour).Where(f => f.Type == "MODL" && f.Data.Length == 4))
            {
                if (instead.TryGetValue(Number(field), out uint now))
                    field.Data = BitConverter.GetBytes(now);
            }
        }

        // ---------------------------------------------------------------- templates

        /// <summary>The template that something normally has when it's made, or null if it has none.</summary>
        private static byte[] DefaultTemplate(PluginRecord armour)
        {
            const int isDefault = 14;
            List<byte[]> templates = armour.Fields.Where(f => f.Type == Template).Select(f => f.Data).ToList();
            return templates.Find(d => d.Length > isDefault && d[isDefault] != 0) ?? templates.FirstOrDefault();
        }

        /// <summary>The parts that are on it from the start.</summary>
        public static List<uint> PartsOf(PluginRecord armour)
        {
            byte[] data = DefaultTemplate(armour);
            return data == null ? new List<uint>() : PartsAt(data).Select(at => BitConverter.ToUInt32(data, at)).Distinct().ToList();
        }

        /// <summary>The list of materials in its normal template, or null.</summary>
        public static uint? TemplateSwap(PluginRecord armour)
        {
            byte[] data = DefaultTemplate(armour);
            return data == null ? null : SwapsAt(data).Select(at => (uint?)BitConverter.ToUInt32(data, at)).FirstOrDefault();
        }

        /// <summary>Puts other parts in place of its own, in every template.</summary>
        public static void UseParts(PluginRecord armour, Dictionary<uint, uint> instead)
        {
            ChangeTemplates(armour, PartsAt, id => instead.TryGetValue(id, out uint now) ? now : id);
        }

        private static void ChangeTemplates(PluginRecord armour, Func<byte[], List<int>> places, Func<uint, uint> change)
        {
            foreach (PluginField template in armour.Fields.Where(f => f.Type == Template))
                template.Data = ChangeAt(template.Data, places(template.Data), change);
        }

        private static byte[] ChangeAt(byte[] data, IEnumerable<int> places, Func<uint, uint> change)
        {
            data = (byte[])data.Clone();
            foreach (int at in places)
            {
                uint id = BitConverter.ToUInt32(data, at);
                BitConverter.GetBytes(id == 0 ? 0 : change(id)).CopyTo(data, at);
            }
            return data;
        }

        /// <summary>Where a template has the numbers of its parts.</summary>
        private static List<int> PartsAt(byte[] data)
        {
            int at = Lists(data, out int includes, out _);
            return Enumerable.Range(0, includes).Select(i => at + i * IncludeSize).ToList();
        }

        /// <summary>Where a template has the numbers of lists of materials.</summary>
        private static List<int> SwapsAt(byte[] data)
        {
            int at = Lists(data, out int includes, out int properties) + includes * IncludeSize;
            return Properties(data, at, properties).Where(p => BitConverter.ToUInt16(data, p + PropertyAt) == MaterialSwaps).Select(p => p + ValueAt).ToList();
        }

        /// <summary>Where each property starts.</summary>
        private static IEnumerable<int> Properties(byte[] data, int at, int count)
        {
            return Enumerable.Range(0, count).Select(i => at + i * PropertySize);
        }

        /// <summary>Where the list of parts starts. That of the properties comes right after.</summary>
        private static int Lists(byte[] data, out int includes, out int properties)
        {
            const int keywordsAt = 15;
            includes = properties = 0;
            if (data.Length <= keywordsAt)
                return 0;
            long parts = BitConverter.ToUInt32(data, 0), values = BitConverter.ToUInt32(data, 4);
            int at = keywordsAt + 1 + data[keywordsAt] * 4 + 2;
            if (at + parts * IncludeSize + values * PropertySize != data.Length)
                throw new EasyEditsException("This one's templates can't be read, so it can't be given a colour.");
            includes = (int)parts;
            properties = (int)values;
            return at;
        }

        // ---------------------------------------------------------------- parts (OMOD)

        /// <summary>The places in a part's details.</summary>
        private class PartPlaces
        {
            public readonly List<int> Numbers = new List<int>(); // Of other records, but for those of the properties.
            public readonly List<int> Parts = new List<int>();
            public readonly List<int> Properties = new List<int>();
        }

        private static PartPlaces PlacesIn(byte[] data)
        {
            const int attachAt = 16, slotsAt = 20;
            var places = new PartPlaces();
            bool Fits(long end) => end <= data.Length;
            if (Fits(slotsAt + 4))
            {
                long parts = BitConverter.ToUInt32(data, 0), properties = BitConverter.ToUInt32(data, 4), slots = BitConverter.ToUInt32(data, slotsAt);
                long at = slotsAt + 4 + slots * 4;
                if (Fits(at + 4))
                {
                    long start = at + 4 + BitConverter.ToUInt32(data, (int)at) * 8L; // A list that nothing uses any more.
                    if (start + parts * IncludeSize + properties * PropertySize == data.Length)
                    {
                        places.Numbers.Add(attachAt);
                        places.Numbers.AddRange(Enumerable.Range(0, (int)slots).Select(i => slotsAt + 4 + i * 4));
                        places.Parts.AddRange(Enumerable.Range(0, (int)parts).Select(i => (int)start + i * IncludeSize));
                        places.Properties.AddRange(Properties(data, (int)start + (int)parts * IncludeSize, (int)properties));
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

        /// <summary>The parts that a random one is picked from. Empty for a part of its own.</summary>
        public static List<uint> PickedFrom(PluginRecord part)
        {
            byte[] data = Details(part).Data;
            return PlacesIn(data).Parts.Select(at => BitConverter.ToUInt32(data, at)).ToList();
        }

        /// <summary>Does what a part does with lists of materials: it puts one in place of those so far, takes one away, or adds one.</summary>
        public static void Apply(PluginRecord part, List<uint> swaps)
        {
            byte[] data = Details(part).Data;
            foreach (int at in SwapsIn(data))
            {
                uint swap = BitConverter.ToUInt32(data, at + ValueAt);
                if (data[at + HowAt] == Instead)
                    swaps.Clear();
                swaps.Remove(swap);
                if (data[at + HowAt] != TakeAway)
                    swaps.Add(swap);
            }
        }

        private static IEnumerable<int> SwapsIn(byte[] part)
        {
            return PlacesIn(part).Properties.Where(p => BitConverter.ToUInt16(part, p + PropertyAt) == MaterialSwaps);
        }

        /// <summary>True if it brings a list of materials with it, such as paint.</summary>
        public static bool IsPaint(PluginRecord part)
        {
            byte[] data = Details(part).Data;
            return SwapsIn(data).Any(p => data[p + HowAt] != TakeAway);
        }

        /// <summary>
        /// Makes a part bring this list of materials, in place of any that it brings already. One without is given it the way that the body of a
        /// T-51 has it.
        /// </summary>
        public static void Paint(PluginRecord part, uint swap)
        {
            PluginField details = Details(part);
            byte[] data = details.Data;
            if (IsPaint(part))
            {
                details.Data = ChangeAt(data, SwapsIn(data).Where(p => data[p + HowAt] != TakeAway).Select(p => p + ValueAt), id => swap);
                return;
            }
            var property = new byte[PropertySize]; // They're the last thing in there.
            property[0] = RecordNumber;
            property[HowAt] = Instead;
            property[PropertyAt] = MaterialSwaps;
            BitConverter.GetBytes(swap).CopyTo(property, ValueAt);
            property[ValueAt + 4] = 1;
            data = data.Concat(property).ToArray();
            BitConverter.GetBytes(BitConverter.ToUInt32(data, 4) + 1).CopyTo(data, 4);
            details.Data = data;
        }

        private static void RenumberPart(PluginRecord part, Func<uint, uint> change)
        {
            PluginField details = Details(part);
            PartPlaces places = PlacesIn(details.Data);
            byte[] old = details.Data;
            // Of the kinds of value that a property can have, these two are the number of a record.
            details.Data = ChangeAt(old, places.Numbers.Concat(places.Parts).Concat(places.Properties.Where(p => old[p] == RecordNumber || old[p] == RecordNumberToo).Select(p => p + ValueAt)), change);
            foreach (PluginField field in part.Fields.Where(f => f.Type == "MNAM" || f.Type == "FNAM" || f.Type == "LNAM" || f.Type == "MODS"))
                field.Data = ChangeAt(field.Data, Enumerable.Range(0, field.Data.Length / 4).Select(i => i * 4), change);
        }

        // ---------------------------------------------------------------- moving to another plugin

        /// <summary>Changes every number of another record in this one.</summary>
        public static void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            if (record.Type == Part)
            {
                RenumberPart(record, change);
                return;
            }
            foreach (PluginField field in record.Type == Worn ? record.Fields.Where(f => Numbers.Contains(f.Type) && f.Data.Length == 4)
                : Own(record).Where(f => (f.Type == "MODL" || GroundModels.Any(m => m[1] == f.Type)) && f.Data.Length == 4))
                field.Data = Number(field) == 0 ? field.Data : BitConverter.GetBytes(change(Number(field)));
            if (record.Type == Worn)
                return;
            ChangeTemplates(record, d => SwapsAt(d).Concat(PartsAt(d)).ToList(), change);
        }

        /// <summary>The numbers of the records that were made just for this armour's looks.</summary>
        public static HashSet<uint> MadeFor(PluginFile mine, PluginRecord armour)
        {
            var used = new HashSet<uint>(WornBy(armour).Concat(PartsOf(armour)));
            var swaps = new List<uint?> { TemplateSwap(armour) };
            swaps.AddRange(mine.Records(Worn).Where(r => used.Contains(r.Id)).Concat(new[] { armour }).SelectMany(Models).Select(m => m.Swap));
            foreach (PluginRecord part in mine.Records(Part).Where(r => used.Contains(r.Id)))
            {
                var brings = new List<uint>();
                Apply(part, brings);
                swaps.AddRange(brings.Select(s => (uint?)s));
            }
            return new HashSet<uint>(swaps.Where(s => s != null).Select(s => s.Value).Concat(used).Where(mine.IsNew));
        }
    }
}
