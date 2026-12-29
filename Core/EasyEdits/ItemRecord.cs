using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// Knows where everything is in one type of item. What is the same for all of them is in here. For another type, make another class
    /// like WeaponRecord and ArmorRecord, and add it to the list in EasyEditsEngine.
    /// </summary>
    internal abstract class ItemRecord
    {
        public const string DamageTypes = "DMGT";
        private const uint NotForPlayers = 0x4;

        /// <summary>The four letters that a plugin has for it.</summary>
        public abstract string Type { get; }
        public abstract ItemType ItemType { get; }
        /// <summary>What it takes to make one.</summary>
        /// <param name="kind">What Kind says it is.</param>
        public abstract RecipeCost CostOf(string kind);

        protected abstract bool HasNumbers(PluginRecord record);
        public abstract ItemValues Read(PluginRecord record);
        /// <summary>Changes only what is different, so that everything else stays exactly as it was.</summary>
        protected abstract void ChangeNumbers(PluginRecord record, ItemValues before, ItemValues values);
        /// <summary>Such as Gun or Chest.</summary>
        public abstract string Kind(PluginRecord record);
        /// <summary>False for ones that players don't normally get.</summary>
        public abstract bool IsUsual(PluginRecord record);

        /// <summary>The number of its other sort of damage, or null.</summary>
        public virtual uint? ExtraType(PluginRecord record)
        {
            return null;
        }

        /// <summary>True if most of its damage is from an explosion, which has a record of its own.</summary>
        public virtual bool Explodes(PluginRecord record)
        {
            return false;
        }

        public bool CanEdit(PluginRecord record)
        {
            return (record.Flags & NotForPlayers) == 0 && NameOf(record) != null && HasNumbers(record);
        }

        public void Change(PluginRecord record, ItemValues values, string language)
        {
            ItemValues before = Read(record);
            if (values.Name != before.Name)
                NameOf(record).Data = PluginText.Encode(values.Name, language);
            ChangeNumbers(record, before, values);
        }

        /// <summary>The names of its variants come after its own, and it may not have one of its own.</summary>
        protected static PluginField NameOf(PluginRecord record)
        {
            return record.Fields.TakeWhile(f => f.Type != "OBTE").FirstOrDefault(f => f.Type == "FULL");
        }

        /// <summary>Puts the texts themselves in place of their numbers, as a plugin of the user's own has no text files.</summary>
        public static void PutTextsIn(PluginRecord record, TextTable texts)
        {
            PluginField name = NameOf(record);
            foreach (PluginField field in record.Fields.Where(f => (f.Type == "FULL" || f.Type == "DESC") && f.Data.Length == 4))
            {
                uint number = BitConverter.ToUInt32(field.Data, 0);
                byte[] text = number == 0 ? null : texts.Find(number, field.Type == "DESC" ? ".dlstrings" : ".strings");
                if (text == null && field == name)
                    throw new EasyEditsException("The name of an item could not be found in the game's text files.");
                field.Data = text ?? new byte[1];
            }
        }

        /// <summary>From the game's own name for it, such as dtEnergy or dtRadiationExposure.</summary>
        public static string DescribeDamage(string insideName)
        {
            string name = Regex.Replace(insideName ?? "", "^dt", "");
            return name == "" ? "Other" : name.StartsWith("Radiation") ? "Radiation" : name;
        }

        public static string InsideName(PluginRecord record)
        {
            PluginField name = record.Find("EDID");
            return name == null ? "" : PluginText.Decode(name.Data);
        }

        public static void SetInsideName(PluginRecord record, string name)
        {
            PluginField field = record.Find("EDID");
            if (field == null)
                record.Fields.Insert(0, field = new PluginField("EDID", null)); // It always comes first.
            field.Data = PluginText.Encode(name);
        }

        /// <summary>A copy of a field with a number in it changed. The old one may be shared with the record it was copied from.</summary>
        protected static byte[] With(byte[] data, int at, byte[] number)
        {
            data = (byte[])data.Clone();
            number.CopyTo(data, at);
            return data;
        }
    }
}
