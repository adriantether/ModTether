using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.ArmourLooks;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Creatures
{
    /// <summary>
    /// What a creature looks like. Its skin is a piece of armour that it always wears (ARMO), with the models in ARMA records: one for each race that can
    /// have that skin. Many also have templates that put a list of materials over that, of which the game picks one each time. Robots are put together from
    /// parts instead, and those aren't done here.
    /// </summary>
    internal static class CreatureSkin
    {
        public const string Armour = "ARMO";
        public static readonly string[] Types = { Armour, WornRecord.Type, SwapRecord.Type };
        private const ushort MaterialSwaps = 5; // Which property of a creature it is.
        private const string Whole = "All of it";

        /// <summary>A skin, and those of its models that are for this race.</summary>
        private class Found
        {
            public FoundRecord Skin;
            public Dictionary<uint, FoundRecord> Worn;
        }

        private static Found Find(ItemPlugins creature, FoundRecord race)
        {
            uint id = CreatureRecord.Skin(creature.Item.Record);
            if (id == 0)
                id = CreatureRecord.Skin(race.Record) is uint skinOfRace && skinOfRace != 0 ? creature.Here(race, skinOfRace) : 0;
            FoundRecord skin = id == 0 ? null : creature.Find(Armour, id);
            if (skin == null)
                throw new CreaturesException(Parts);
            var worn = WornRecord.UsedBy(skin.Record).ToDictionary(u => u, u => creature.Find(WornRecord.Type, creature.Here(skin, u))).Where(w => w.Value != null && ModelOf(w.Value.Record) != null).ToList();
            string wanted = race.File.KeyOf(race.Plugin, race.Record.Id);
            var fitting = worn.Where(w => RacesOf(w.Value.Record).Any(r => w.Value.File.KeyOf(w.Value.Plugin, r) == wanted)).ToList();
            if (fitting.Count == 0)
                throw new CreaturesException(Parts);
            return new Found { Skin = skin, Worn = fitting.ToDictionary(w => w.Key, w => w.Value) };
        }

        private const string Parts = "It's put together from a lot of separate parts, as robots are, and those can't be painted here.";

        private static IEnumerable<uint> RacesOf(PluginRecord worn)
        {
            return worn.Fields.Where(f => (f.Type == "RNAM" || f.Type == "MODL") && f.Data.Length == 4).Select(f => BitConverter.ToUInt32(f.Data, 0));
        }

        /// <summary>The model for a man, or else the one for a woman. Creatures have the same for both.</summary>
        private static ModelFields ModelOf(PluginRecord worn)
        {
            return WornRecord.Models.FirstOrDefault(m => m.Use != null && m.IsIn(worn));
        }

        public static List<ItemModel> FindModels(ItemPlugins creature, FoundRecord race)
        {
            Found found = Find(creature, race);
            uint? over = Templates.SwapOf(creature.Item.Record, MaterialSwaps);
            var models = new List<ItemModel>();
            foreach (FoundRecord worn in found.Worn.Values)
            {
                ModelFields model = ModelOf(worn.Record);
                Dictionary<string, ItemMaterial> materials = creature.MaterialsOf(worn, model);
                if (over != null)
                    ItemPlugins.PutOver(materials, creature.Materials(new[] { over.Value }));
                models.Add(new ItemModel { Name = model.Name(worn.Record), Use = Whole, Materials = materials });
            }
            return models;
        }

        /// <summary>Gives the user's version of a creature a skin with other materials.</summary>
        /// <param name="creature">The game's version of it.</param>
        /// <param name="own">The user's, in a plugin that builds on everything that the game's does.</param>
        /// <param name="copy">Makes a copy of a record, with its texts in it.</param>
        public static void SetMaterials(ItemPlugins creature, FoundRecord race, OwnItem own, Dictionary<string, ItemMaterial> materials, Func<FoundRecord, PluginRecord> copy)
        {
            Found found = Find(creature, race);
            PluginRecord Move(FoundRecord from)
            {
                // Both build on the same plugins in the same order, or the numbers in it would mean something else.
                List<string> here = creature.Item.File.Masters.Concat(new[] { creature.Item.Plugin }).ToList();
                if (!from.File.Masters.Concat(new[] { from.Plugin }).Select((p, i) => i < here.Count && here[i].Equals(p, StringComparison.OrdinalIgnoreCase)).All(s => s))
                    throw new CreaturesException("Its looks come from another mod than its numbers, so it can't be painted here.");
                return copy(from);
            }
            uint swap = own.Add(SwapRecord.New(materials), "_Colour");
            var instead = new Dictionary<uint, uint>();
            foreach (KeyValuePair<uint, FoundRecord> worn in found.Worn)
            {
                PluginRecord mine = Move(worn.Value);
                foreach (ModelFields model in WornRecord.Models.Where(m => m.IsIn(mine)))
                    model.SetSwap(mine, swap);
                instead[worn.Key] = own.Add(mine, "_Body" + (instead.Count + 1));
            }
            PluginRecord skin = Move(found.Skin);
            WornRecord.ChangeUsed(skin, id => instead.TryGetValue(id, out uint now) ? now : id);
            CreatureRecord.SetSkin(own.Record, own.Add(skin, "_Skin"));
            // Whichever of its looks the game picks, it's this one.
            Templates.SetSwap(own.Record, MaterialSwaps, swap);
        }

        /// <summary>Gives the user's version the looks of the game's one again.</summary>
        public static void PutBack(PluginRecord own, PluginRecord game)
        {
            own.Fields.RemoveAll(f => f.Type == "WNAM");
            uint skin = CreatureRecord.Skin(game);
            if (skin != 0)
                CreatureRecord.SetSkin(own, skin);
            List<PluginField> templates = own.Fields.Where(f => f.Type == "OBTS").ToList(), before = game.Fields.Where(f => f.Type == "OBTS").ToList();
            for (int i = 0; i < templates.Count && i < before.Count; i++)
                templates[i].Data = before[i].Data;
        }

        /// <summary>The numbers of the records that were made just for the looks of a creature.</summary>
        public static HashSet<uint> MadeFor(PluginFile mine, PluginRecord creature)
        {
            var made = new HashSet<uint>();
            uint id = CreatureRecord.Skin(creature);
            PluginRecord skin = id != 0 && mine.IsNew(id) ? mine.Records(Armour).FirstOrDefault(r => r.Id == id) : null;
            if (skin == null)
                return made;
            made.Add(id);
            made.UnionWith(WornRecord.UsedBy(skin).Where(mine.IsNew));
            made.UnionWith(mine.Records(WornRecord.Type).Where(r => made.Contains(r.Id)).SelectMany(r => WornRecord.Models.Select(m => m.Swap(r))).Where(s => s != null && mine.IsNew(s.Value)).Select(s => s.Value));
            return made;
        }

        public static void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            if (record.Type == WornRecord.Type)
                WornRecord.Renumber(record, change);
            else if (record.Type == Armour)
                WornRecord.ChangeUsed(record, change);
            else if (record.Type == CreatureRecord.Type && CreatureRecord.Skin(record) != 0)
            {
                CreatureRecord.SetSkin(record, change(CreatureRecord.Skin(record)));
                Templates.Renumber(record, MaterialSwaps, change);
            }
        }
    }
}
