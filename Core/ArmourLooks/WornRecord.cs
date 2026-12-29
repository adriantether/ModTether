using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.ArmourLooks
{
    /// <summary>What a piece of armour looks like on whoever wears it (ARMA). The armour itself only has the model that lies on the ground.</summary>
    internal static class WornRecord
    {
        public const string Type = "ARMA";

        // What you see of your own arms has the same textures as the rest, but isn't worth showing.
        public static readonly ModelFields[] Models =
        {
            new ModelFields("MOD2", "MO2S", "On a man"), new ModelFields("MOD3", "MO3S", "On a woman"), new ModelFields("MOD4", "MO4S", null), new ModelFields("MOD5", "MO5S", null)
        };

        /// <summary>The fields that are the number of another record.</summary>
        private static readonly string[] Numbers = { "RNAM", "MO2S", "MO3S", "MO4S", "MO5S", "NAM0", "NAM1", "NAM2", "NAM3", "MODL", "SNDD", "ONAM" };

        public static void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            foreach (PluginField field in record.Fields.Where(f => Numbers.Contains(f.Type) && f.Data.Length == 4))
                field.Data = PartList.ChangeAt(field.Data, new[] { 0 }, change);
        }

        private static IEnumerable<PluginField> FieldsIn(PluginRecord armour)
        {
            return ModelFields.Own(armour).Where(f => f.Type == "MODL" && f.Data.Length == 4);
        }

        /// <summary>The numbers of the ones that a piece of armour uses.</summary>
        public static List<uint> UsedBy(PluginRecord armour)
        {
            return FieldsIn(armour).Select(f => BitConverter.ToUInt32(f.Data, 0)).Distinct().ToList();
        }

        /// <summary>Changes which ones a piece of armour uses.</summary>
        public static void ChangeUsed(PluginRecord armour, Func<uint, uint> change)
        {
            foreach (PluginField field in FieldsIn(armour))
                field.Data = PartList.ChangeAt(field.Data, new[] { 0 }, change);
        }
    }
}
