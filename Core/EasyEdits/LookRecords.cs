using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// The records behind what a piece of armour looks like. The armour itself (ARMO) has the model that lies on the ground, and a list of
    /// ARMA records with the models for wearing it. Each model can have a list of materials to use in place of its own (MSWP). Some armour has
    /// such a list in its templates (OBTS) too. The layouts are from the source code of FO4Edit.
    /// </summary>
    internal static class LookRecords
    {
        public const string Worn = "ARMA", Swap = "MSWP", Part = "OMOD";

        private const string Template = "OBTS";
        private const int PropertySize = 24, IncludeSize = 7;
        private const int MaterialSwaps = 13; // Which property of armour it is.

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

        /// <summary>Each model in a record, with the number of its list of materials, or null.</summary>
        public static IEnumerable<KeyValuePair<string, uint?>> Models(PluginRecord record)
        {
            foreach (string[] model in ModelsIn(record))
            {
                PluginField swap = Own(record).FirstOrDefault(f => f.Type == model[1] && f.Data.Length == 4);
                yield return new KeyValuePair<string, uint?>(PluginText.Decode(Own(record).First(f => f.Type == model[0]).Data), swap == null ? (uint?)null : Number(swap));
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
            foreach (PluginField template in record.Fields.Where(f => f.Type == Template))
            {
                foreach (int at in SwapsAt(template.Data))
                {
                    template.Data = (byte[])template.Data.Clone();
                    BitConverter.GetBytes(swap).CopyTo(template.Data, at);
                }
            }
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

        /// <summary>The parts that a template puts on it from the start.</summary>
        public static List<uint> PartsOf(PluginRecord armour)
        {
            var parts = new List<uint>();
            foreach (byte[] data in armour.Fields.Where(f => f.Type == Template).Select(f => f.Data))
            {
                int at = Lists(data, out int includes, out _);
                for (int i = 0; i < includes; i++)
                    parts.Add(BitConverter.ToUInt32(data, at + i * IncludeSize));
            }
            return parts.Distinct().ToList();
        }

        /// <summary>The lists of materials in its templates. The one that it normally has comes first.</summary>
        public static List<uint> TemplateSwaps(PluginRecord armour)
        {
            const int isDefault = 14;
            return armour.Fields.Where(f => f.Type == Template).Select(f => f.Data).OrderByDescending(d => d.Length > isDefault && d[isDefault] != 0)
                .SelectMany(d => SwapsAt(d).Select(at => BitConverter.ToUInt32(d, at))).Distinct().ToList();
        }

        /// <summary>Where a template has the numbers of lists of materials.</summary>
        private static List<int> SwapsAt(byte[] data)
        {
            int at = Lists(data, out int includes, out int properties) + includes * IncludeSize;
            return Properties(data, at, properties);
        }

        private static List<int> Properties(byte[] data, int at, int count)
        {
            return Enumerable.Range(0, count).Select(i => at + i * PropertySize).Where(p => BitConverter.ToUInt16(data, p + 8) == MaterialSwaps).Select(p => p + 12).ToList();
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

        /// <summary>True if a part from a workbench changes the materials, such as paint.</summary>
        public static bool IsPaint(PluginRecord part)
        {
            byte[] data = part.Find("DATA")?.Data;
            if (data == null || data.Length < 8)
                return false;
            long count = BitConverter.ToUInt32(data, 4); // They're the last thing in there.
            return count * PropertySize <= data.Length - 8 && Properties(data, data.Length - (int)count * PropertySize, (int)count).Count > 0;
        }

        // ---------------------------------------------------------------- moving to another plugin

        /// <summary>Changes every number of another record in this one.</summary>
        public static void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            foreach (PluginField field in record.Type == Worn ? record.Fields.Where(f => Numbers.Contains(f.Type) && f.Data.Length == 4)
                : Own(record).Where(f => (f.Type == "MODL" || GroundModels.Any(m => m[1] == f.Type)) && f.Data.Length == 4))
                field.Data = Number(field) == 0 ? field.Data : BitConverter.GetBytes(change(Number(field)));
            if (record.Type == Worn)
                return;
            foreach (PluginField template in record.Fields.Where(f => f.Type == Template))
            {
                foreach (int at in SwapsAt(template.Data))
                {
                    template.Data = (byte[])template.Data.Clone();
                    BitConverter.GetBytes(change(BitConverter.ToUInt32(template.Data, at))).CopyTo(template.Data, at);
                }
            }
        }

        /// <summary>The numbers of the records that were made just for this armour's looks.</summary>
        public static HashSet<uint> MadeFor(PluginFile mine, PluginRecord armour)
        {
            var worn = new HashSet<uint>(WornBy(armour));
            IEnumerable<PluginRecord> records = mine.Records(Worn).Where(r => worn.Contains(r.Id)).Concat(new[] { armour });
            return new HashSet<uint>(records.SelectMany(Models).Where(m => m.Value != null).Select(m => m.Value.Value).Concat(worn).Concat(TemplateSwaps(armour)).Where(mine.IsNew));
        }
    }
}
