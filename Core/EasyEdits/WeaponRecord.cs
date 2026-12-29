using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>Knows where everything is in a weapon. For another type of item, make another one of these.</summary>
    internal static class WeaponRecord
    {
        public const string Type = "WEAP";
        public const string DamageTypes = "DMGT";

        private const uint NotForPlayers = 0x4;
        // Places in the DNAM field, from the source code of FO4Edit.
        private const int KindAt = 54, WeightAt = 59, ValueAt = 63, DamageAt = 67, SmallestData = 69;

        private static readonly string[] Kinds =
        {
            "Fist", "One hand", "One hand", "One hand", "One hand", "Two hands", "Two hands", "Bow", "Staff", "Gun", "Grenade", "Mine"
        };

        // Names that Bethesda gave to things for testing, for traps and for creatures.
        private static readonly Regex Unusual = new Regex(@"^(dlc\d\d_?)?(test|aaa_|vrworkshopshared|workshop|unarmed)|obsolete|donotuse|nonplayable|_fake$|turret|^ms02|npc", RegexOptions.IgnoreCase);

        // Guns that fire something that blows up.
        private static readonly Regex Launcher = new Regex(@"fatman|missilelauncher|grenadelauncher|broadsider", RegexOptions.IgnoreCase);

        public static bool CanEdit(PluginRecord record)
        {
            PluginField data = record.Find("DNAM");
            return (record.Flags & NotForPlayers) == 0 && NameOf(record) != null && data != null && data.Data.Length >= SmallestData;
        }

        /// <summary>The names of its variants come after its own, and it may not have one of its own.</summary>
        private static PluginField NameOf(PluginRecord record)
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
                    throw new EasyEditsException("The name of this weapon could not be found in the game's text files.");
                field.Data = text ?? new byte[1];
            }
        }

        public static ItemValues Read(PluginRecord record)
        {
            byte[] data = record.Find("DNAM").Data;
            int extra = ExtraAt(record);
            return new ItemValues
            {
                Name = PluginText.Decode(NameOf(record).Data),
                Damage = BitConverter.ToUInt16(data, DamageAt),
                Extra = extra < 0 ? (int?)null : (int)Math.Min(BitConverter.ToUInt32(record.Find("DAMA").Data, extra + 4), int.MaxValue),
                Value = (int)Math.Min(BitConverter.ToUInt32(data, ValueAt), int.MaxValue),
                Weight = BitConverter.ToSingle(data, WeightAt)
            };
        }

        /// <summary>Changes only what is different, so that everything else stays exactly as it was.</summary>
        public static void Change(PluginRecord record, ItemValues values, string language)
        {
            ItemValues before = Read(record);
            byte[] data = (byte[])record.Find("DNAM").Data.Clone();
            if (values.Name != before.Name)
                NameOf(record).Data = PluginText.Encode(values.Name, language);
            if (values.Damage != before.Damage)
                BitConverter.GetBytes((ushort)values.Damage).CopyTo(data, DamageAt);
            if (values.Value != before.Value)
                BitConverter.GetBytes((uint)values.Value).CopyTo(data, ValueAt);
            if (values.Weight != before.Weight)
                BitConverter.GetBytes(values.Weight).CopyTo(data, WeightAt);
            record.Find("DNAM").Data = data;
            int extra = ExtraAt(record);
            if (extra >= 0 && values.Extra != null && values.Extra != before.Extra)
            {
                byte[] types = (byte[])record.Find("DAMA").Data.Clone();
                BitConverter.GetBytes((uint)values.Extra.Value).CopyTo(types, extra + 4);
                record.Find("DAMA").Data = types;
            }
        }

        /// <summary>Where the largest of its other sorts of damage is, or -1. Almost all have one at most.</summary>
        private static int ExtraAt(PluginRecord record)
        {
            byte[] types = record.Find("DAMA")?.Data;
            return types == null || types.Length < 8 ? -1
                : Enumerable.Range(0, types.Length / 8).Select(i => i * 8).OrderByDescending(at => BitConverter.ToUInt32(types, at + 4)).First();
        }

        /// <summary>The number of that sort of damage, or null.</summary>
        public static uint? ExtraType(PluginRecord record)
        {
            int at = ExtraAt(record);
            return at < 0 ? (uint?)null : BitConverter.ToUInt32(record.Find("DAMA").Data, at);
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

        public static string Kind(PluginRecord record)
        {
            int kind = record.Find("DNAM").Data[KindAt];
            return kind < Kinds.Length ? Kinds[kind] : "Other";
        }

        /// <summary>True if most of its damage is from an explosion, which has a record of its own.</summary>
        public static bool Explodes(PluginRecord record)
        {
            return Kind(record) == "Grenade" || Kind(record) == "Mine" || Launcher.IsMatch(InsideName(record));
        }

        public static bool IsUsual(PluginRecord record)
        {
            return !Unusual.IsMatch(InsideName(record));
        }
    }
}
