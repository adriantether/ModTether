using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>Where everything is in a piece of armour or clothing. The places are from the source code of FO4Edit.</summary>
    internal class ArmorRecord : ItemRecord
    {
        public const string TypeName = "ARMO", PowerArmourKind = "Power armour";
        private const int ValueAt = 0, WeightAt = 4, DataSize = 12; // In DATA. After those comes how much power armour can take.
        private const int RatingAt = 0, RatingSize = 2; // In FNAM.

        // From the main game, which is always the first master.
        private const uint Energy = 0x60A81, Radiation = 0x60A85, PowerArmour = 0x4D8A1, SuperMutant = 0x1A009, Dogmeat = 0x1D698;

        // What creatures have for a body, and names that Bethesda gave to things for testing.
        private static readonly Regex Unusual = new Regex(@"^(dlc\d\d_?)?(test|skin|aaa_)|obsolete|donotuse|naked", RegexOptions.IgnoreCase);

        public override string Type
        {
            get { return TypeName; }
        }

        public override ItemType ItemType
        {
            get { return ItemType.Armour; }
        }

        public override RecipeCost CostOf(string kind)
        {
            return kind == PowerArmourKind ? new RecipeCost
            {
                Parts = new Dictionary<uint, uint> { { RecipeRecord.Steel, 8 }, { RecipeRecord.Screws, 4 }, { RecipeRecord.Adhesive, 4 } },
                Words = "8 steel, 4 screws and 4 adhesive"
            }
            : new RecipeCost
            {
                Parts = new Dictionary<uint, uint> { { RecipeRecord.Cloth, 4 }, { RecipeRecord.Leather, 2 }, { RecipeRecord.Adhesive, 2 } },
                Words = "4 cloth, 2 leather and 2 adhesive"
            };
        }

        protected override bool HasNumbers(PluginRecord record)
        {
            return record.Find("DATA")?.Data.Length >= DataSize && record.Find("FNAM")?.Data.Length >= RatingSize;
        }

        public override ItemValues Read(PluginRecord record)
        {
            byte[] data = record.Find("DATA").Data;
            return new ItemValues
            {
                Name = PluginText.Decode(NameOf(record).Data),
                Damage = BitConverter.ToUInt16(record.Find("FNAM").Data, RatingAt),
                Extra = Against(record, Energy),
                Radiation = Against(record, Radiation),
                Value = BitConverter.ToInt32(data, ValueAt),
                Weight = BitConverter.ToSingle(data, WeightAt)
            };
        }

        protected override void ChangeNumbers(PluginRecord record, ItemValues before, ItemValues values)
        {
            PluginField data = record.Find("DATA"), rating = record.Find("FNAM");
            if (values.Damage != before.Damage)
                rating.Data = With(rating.Data, RatingAt, BitConverter.GetBytes((ushort)values.Damage));
            if (values.Value != before.Value)
                data.Data = With(data.Data, ValueAt, BitConverter.GetBytes(values.Value));
            if (values.Weight != before.Weight)
                data.Data = With(data.Data, WeightAt, BitConverter.GetBytes(values.Weight));
            if (values.Extra != null && values.Extra != before.Extra)
                SetAgainst(record, Energy, values.Extra.Value);
            if (values.Radiation != null && values.Radiation != before.Radiation)
                SetAgainst(record, Radiation, values.Radiation.Value);
        }

        // ---------------------------------------------------------------- energy and radiation: a list with a number for each sort

        private static int FindSort(byte[] sorts, uint sort)
        {
            for (int at = 0; sorts != null && at + 8 <= sorts.Length; at += 8)
            {
                if (BitConverter.ToUInt32(sorts, at) == sort)
                    return at;
            }
            return -1;
        }

        private static int Against(PluginRecord record, uint sort)
        {
            byte[] sorts = record.Find("DAMA")?.Data;
            int at = FindSort(sorts, sort);
            return at < 0 ? 0 : (int)Math.Min(BitConverter.ToUInt32(sorts, at + 4), int.MaxValue);
        }

        /// <summary>Unlike a weapon, anything can be given protection that it didn't have.</summary>
        private static void SetAgainst(PluginRecord record, uint sort, int amount)
        {
            PluginField field = record.Find("DAMA");
            if (field == null)
                record.Fields.Insert(record.Fields.FindIndex(f => f.Type == "FNAM") + 1, field = new PluginField("DAMA", new byte[0])); // Its place in the game's own.
            int at = FindSort(field.Data, sort);
            field.Data = at >= 0 ? With(field.Data, at + 4, BitConverter.GetBytes((uint)amount))
                : field.Data.Concat(BitConverter.GetBytes(sort)).Concat(BitConverter.GetBytes((uint)amount)).ToArray();
        }

        // ---------------------------------------------------------------- what sort of thing it is

        public override string Kind(PluginRecord record)
        {
            byte[] words = record.Find("KWDA")?.Data ?? new byte[0];
            if (Enumerable.Range(0, words.Length / 4).Any(i => BitConverter.ToUInt32(words, i * 4) == PowerArmour))
                return PowerArmourKind;
            byte[] race = record.Find("RNAM")?.Data;
            uint wearer = race == null || race.Length < 4 ? 0 : BitConverter.ToUInt32(race, 0);
            if (wearer == Dogmeat || InsideName(record).IndexOf("ClothesDog", StringComparison.OrdinalIgnoreCase) >= 0)
                return "For a dog";
            if (wearer == SuperMutant)
                return "Super mutant";
            byte[] covers = record.Find("BOD2")?.Data;
            uint parts = covers == null || covers.Length < 4 ? 0 : BitConverter.ToUInt32(covers, 0);
            bool Covers(params int[] slots) => slots.Any(s => (parts >> (s - 30) & 1) != 0); // They are numbered from 30.
            return Covers(33) ? (Covers(41, 42, 43, 44, 45) ? "Outfit" : "Under armour")
                : Covers(41) ? (Covers(42, 43, 44, 45) ? "Body armour" : "Chest")
                : Covers(42, 43) ? "Arm"
                : Covers(44, 45) ? "Leg"
                : Covers(30, 31, 46) ? "Head"
                : Covers(47) ? "Glasses"
                : Covers(48, 49, 50) ? "Face or neck"
                : Covers(51) ? "Ring" : "Other";
        }

        public override bool IsUsual(PluginRecord record)
        {
            return !Unusual.IsMatch(InsideName(record));
        }
    }
}
