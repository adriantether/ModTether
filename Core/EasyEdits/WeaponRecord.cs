using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>Where everything is in a weapon.</summary>
    internal class WeaponRecord : ItemRecord
    {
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

        public override string Type
        {
            get { return "WEAP"; }
        }

        public override ItemType ItemType
        {
            get { return ItemType.Weapon; }
        }

        public override RecipeCost CostOf(string kind)
        {
            return new RecipeCost
            {
                Parts = new Dictionary<uint, uint> { { RecipeRecord.Steel, 4 }, { RecipeRecord.Screws, 2 }, { RecipeRecord.Adhesive, 2 } },
                Words = "4 steel, 2 screws and 2 adhesive"
            };
        }

        protected override bool HasNumbers(PluginRecord record)
        {
            PluginField data = record.Find("DNAM");
            return data != null && data.Data.Length >= SmallestData;
        }

        public override ItemValues Read(PluginRecord record)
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

        protected override void ChangeNumbers(PluginRecord record, ItemValues before, ItemValues values)
        {
            PluginField data = record.Find("DNAM");
            if (values.Damage != before.Damage)
                data.Data = With(data.Data, DamageAt, BitConverter.GetBytes((ushort)values.Damage));
            if (values.Value != before.Value)
                data.Data = With(data.Data, ValueAt, BitConverter.GetBytes((uint)values.Value));
            if (values.Weight != before.Weight)
                data.Data = With(data.Data, WeightAt, BitConverter.GetBytes(values.Weight));
            int extra = ExtraAt(record);
            if (extra >= 0 && values.Extra != null && values.Extra != before.Extra)
            {
                PluginField types = record.Find("DAMA");
                types.Data = With(types.Data, extra + 4, BitConverter.GetBytes((uint)values.Extra.Value));
            }
        }

        /// <summary>Where the largest of its other sorts of damage is, or -1. Almost all have one at most.</summary>
        private static int ExtraAt(PluginRecord record)
        {
            byte[] types = record.Find("DAMA")?.Data;
            return types == null || types.Length < 8 ? -1
                : Enumerable.Range(0, types.Length / 8).Select(i => i * 8).OrderByDescending(at => BitConverter.ToUInt32(types, at + 4)).First();
        }

        public override uint? ExtraType(PluginRecord record)
        {
            int at = ExtraAt(record);
            return at < 0 ? (uint?)null : BitConverter.ToUInt32(record.Find("DAMA").Data, at);
        }

        public override string Kind(PluginRecord record)
        {
            int kind = record.Find("DNAM").Data[KindAt];
            return kind < Kinds.Length ? Kinds[kind] : "Other";
        }

        public override bool Explodes(PluginRecord record)
        {
            return Kind(record) == "Grenade" || Kind(record) == "Mine" || Launcher.IsMatch(InsideName(record));
        }

        public override bool IsUsual(PluginRecord record)
        {
            return !Unusual.IsMatch(InsideName(record));
        }
    }
}
