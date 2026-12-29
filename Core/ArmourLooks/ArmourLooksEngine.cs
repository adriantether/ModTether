using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.ArmourLooks
{
    /// <summary>
    /// Armour and clothing. It has a model that lies on the ground, and a list of ARMA records with the models for wearing it. Each model can have a list
    /// of materials to use in place of its own. Some armour has such a list in its templates too. Those also say which parts are on it, and a part can
    /// bring a list of materials, a model, or both: all that you see of power armour is a part.
    /// </summary>
    internal class ArmourLooksEngine : IItemLooks
    {
        private const ushort MaterialSwaps = 13; // Which property of armour it is.
        private const string Whole = "The piece itself", Ground = "On the ground";
        private static readonly ModelFields[] GroundModels = { new ModelFields("MOD2", "MO2S", Ground), new ModelFields("MOD4", "MO4S", Ground) };

        public string Type
        {
            get { return ArmorRecord.TypeName; }
        }

        public IReadOnlyList<string> UsedTypes { get; } = new[] { WornRecord.Type, SwapRecord.Type, PartRecord.Type };

        public List<ItemModel> FindModels(ItemPlugins item)
        {
            List<PluginRecord> parts = item.Parts();
            Dictionary<string, ItemMaterial> over = item.BroughtMaterials(parts, MaterialSwaps);
            var models = new List<ItemModel>();
            void Add(FoundRecord record, ModelFields[] kinds)
            {
                foreach (ModelFields model in kinds.Where(k => k.IsIn(record.Record)))
                {
                    Dictionary<string, ItemMaterial> materials = item.MaterialsOf(record, model);
                    ItemPlugins.PutOver(materials, over);
                    models.Add(new ItemModel { Name = model.Name(record.Record), Use = model.Use, Materials = materials });
                }
            }
            Add(item.Item, GroundModels);
            foreach (FoundRecord worn in WornRecord.UsedBy(item.Item.Record).Select(id => item.Find(WornRecord.Type, id)).Where(r => r != null))
                Add(worn, WornRecord.Models);
            models.AddRange(parts.Select(PartRecord.ModelOf).Where(m => m != null).Select(m => new ItemModel { Name = m, Use = Whole, Materials = new Dictionary<string, ItemMaterial>(over, StringComparer.OrdinalIgnoreCase) }));
            // Show the best there is: a part, or else what it looks like when it's worn. On the ground is only for something that has nothing else.
            bool hasWhole = models.Any(m => m.Use == Whole), hasWorn = models.Any(m => m.Use != null && m.Use != Ground);
            foreach (ItemModel model in models.Where(m => hasWhole ? m.Use != Whole : hasWorn && m.Use == Ground))
                model.Use = null;
            return models;
        }

        public void SetMaterials(ItemPlugins item, OwnItem own, Dictionary<string, ItemMaterial> materials)
        {
            uint swap = own.Add(SwapRecord.New(materials), "_Colour");
            var instead = new Dictionary<uint, uint>();
            foreach (uint id in WornRecord.UsedBy(item.Item.Record))
            {
                FoundRecord worn = item.Find(WornRecord.Type, id);
                if (worn == null)
                    continue;
                PluginRecord copy = worn.Record.Copy();
                WornRecord.Renumber(copy, n => item.Here(worn, n));
                foreach (ModelFields model in WornRecord.Models.Where(m => m.IsIn(copy)))
                    model.SetSwap(copy, swap);
                instead[id] = own.Add(copy, "_Worn" + (instead.Count + 1));
            }
            WornRecord.ChangeUsed(own.Record, id => instead.TryGetValue(id, out uint now) ? now : id);
            foreach (ModelFields model in GroundModels.Where(m => m.IsIn(own.Record)))
                model.SetSwap(own.Record, swap);
            Templates.SetSwap(own.Record, MaterialSwaps, swap);
            Templates.UseParts(own.Record, CopyParts(item.Parts(), own, swap));
        }

        /// <summary>
        /// What a part brings goes over what the armour itself has, so the ones with paint need a copy with the user's instead. If there's no paint, but
        /// there is a part with a model, as on most power armour, that gets it, the way that the body of a T-51 has it.
        /// </summary>
        /// <returns>The number of each copy, by that of the part it's for.</returns>
        private static Dictionary<uint, uint> CopyParts(List<PluginRecord> parts, OwnItem own, uint swap)
        {
            var instead = new Dictionary<uint, uint>();
            List<PluginRecord> painted = parts.Where(p => PartRecord.IsPaint(p, MaterialSwaps)).ToList();
            foreach (PluginRecord part in painted.Count > 0 ? painted : parts.Where(p => PartRecord.ModelOf(p) != null).Take(1))
            {
                PluginRecord copy = part.Copy();
                PartRecord.Paint(copy, MaterialSwaps, swap, PartList.Instead);
                instead[part.Id] = own.Add(copy, "_Part" + (instead.Count + 1));
            }
            return instead;
        }

        public HashSet<uint> MadeFor(PluginFile mine, PluginRecord own)
        {
            var used = new HashSet<uint>(WornRecord.UsedBy(own).Concat(Templates.PartsOf(own)));
            var swaps = new List<uint?> { Templates.SwapOf(own, MaterialSwaps) };
            swaps.AddRange(GroundModels.Select(m => m.Swap(own)));
            swaps.AddRange(mine.Records(WornRecord.Type).Where(r => used.Contains(r.Id)).SelectMany(r => WornRecord.Models.Select(m => m.Swap(r))));
            return new HashSet<uint>(swaps.Where(s => s != null).Select(s => s.Value)
                .Concat(ItemPlugins.SwapsOf(mine.Records(PartRecord.Type).Where(r => used.Contains(r.Id)), MaterialSwaps)).Concat(used).Where(mine.IsNew));
        }

        public void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            if (record.Type == PartRecord.Type)
                PartRecord.Renumber(record, change);
            else if (record.Type == WornRecord.Type)
                WornRecord.Renumber(record, change);
            else if (record.Type == Type)
            {
                WornRecord.ChangeUsed(record, change);
                foreach (PluginField field in ModelFields.Own(record).Where(f => GroundModels.Any(m => m.IsSwap(f))))
                    field.Data = PartList.ChangeAt(field.Data, new[] { 0 }, change);
                Templates.Renumber(record, MaterialSwaps, change);
            }
        }
    }
}
