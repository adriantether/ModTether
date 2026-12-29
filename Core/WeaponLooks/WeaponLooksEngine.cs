using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.WeaponLooks
{
    /// <summary>
    /// Weapons. Most are put together from parts, such as a receiver, a barrel and a grip, which each bring a model that fits onto the others. The weapon
    /// itself may have hardly any model at all. A paint job is a part too: it has no model, only a list of materials, and that goes for the whole weapon.
    /// The colours go in one of those, so they stay on when the user puts another barrel on at a workbench. Simple weapons, such as grenades, have no parts,
    /// and get the list of materials themselves.
    /// </summary>
    internal class WeaponLooksEngine : IItemLooks
    {
        private const ushort MaterialSwaps = 89; // Which property of a weapon it is.
        private const string Slots = "APPR";
        private const uint PaintSlot = 0x24A0D8; // The main game has this slot for paint, as ap_WeaponMaterial.
        private const string UpClose = "As you hold it", Whole = "As others see it";

        private static readonly ModelFields Model = new ModelFields("MODL", "MODS", null), CloseModel = new ModelFields("MOD4", "MO4S", null);
        private static readonly ModelFields[] Models = { Model, CloseModel };

        public string Type
        {
            get { return "WEAP"; }
        }

        public IReadOnlyList<string> UsedTypes { get; } = new[] { SwapRecord.Type, PartRecord.Type };

        public List<ItemModel> FindModels(ItemPlugins item)
        {
            PluginRecord weapon = item.Item.Record;
            if (!Model.IsIn(weapon))
                throw new EasyEditsException("It has no model, so there's nothing to give a colour.");
            List<PluginRecord> parts = item.Parts();
            Dictionary<string, ItemMaterial> materials = item.MaterialsOf(item.Item, Model);
            ItemPlugins.PutOver(materials, item.BroughtMaterials(parts, MaterialSwaps));
            List<string> onto = parts.Select(PartRecord.ModelOf).Where(m => m != null).ToList();
            ItemModel New(string name, string use, bool isClose) => new ItemModel { Name = name, Use = use, Attached = onto, IsCloseUp = isClose, IsSideOn = true, Materials = materials };
            return new List<ItemModel>
            {
                New((CloseModel.IsIn(weapon) ? CloseModel : Model).Name(weapon), UpClose, true),
                New(Model.Name(weapon), Whole, false)
            };
        }

        public void SetMaterials(ItemPlugins item, OwnItem own, Dictionary<string, ItemMaterial> materials)
        {
            uint swap = own.Add(SwapRecord.New(materials), "_Colour");
            bool hasParts = Templates.HasAny(own.Record);
            // A weapon that has other materials already would put those over the user's.
            foreach (ModelFields model in Models.Where(m => m.IsIn(own.Record) && (!hasParts || m.Swap(own.Record) != null)))
                model.SetSwap(own.Record, swap);
            if (!hasParts)
                return;
            Templates.SetSwap(own.Record, MaterialSwaps, swap);
            var instead = new Dictionary<uint, uint>();
            foreach (PluginRecord paint in item.Parts().Where(p => PartRecord.IsPaint(p, MaterialSwaps) || PartRecord.SlotOf(p) == PaintSlot))
            {
                PluginRecord copy = paint.Copy();
                PartRecord.Paint(copy, MaterialSwaps, swap, PartList.Add);
                instead[paint.Id] = own.Add(copy, "_Paint" + (instead.Count + 1));
            }
            if (instead.Count > 0)
                Templates.UseParts(own.Record, instead);
            else
            {
                PluginRecord paint = PartRecord.New(Type, PaintSlot, PluginText.Encode(own.Name + " paint", own.Language));
                PartRecord.Paint(paint, MaterialSwaps, swap, PartList.Add);
                Templates.AddPart(own.Record, own.Add(paint, "_Paint"));
                AddSlot(own.Record, PaintSlot);
            }
            Templates.SetUsual(own.Record); // Else it may come with other parts than the ones that were painted.
        }

        /// <summary>Gives a weapon a slot for a part, if it doesn't have that yet.</summary>
        private static void AddSlot(PluginRecord weapon, uint slot)
        {
            PluginField slots = weapon.Find(Slots);
            if (slots == null)
                weapon.Fields.Insert(weapon.Fields.FindIndex(f => f.Type == "OBTE"), slots = new PluginField(Slots, new byte[0]));
            if (!Enumerable.Range(0, slots.Data.Length / 4).Any(i => BitConverter.ToUInt32(slots.Data, i * 4) == slot))
                slots.Data = slots.Data.Concat(BitConverter.GetBytes(slot)).ToArray();
        }

        public HashSet<uint> MadeFor(PluginFile mine, PluginRecord own)
        {
            var parts = new HashSet<uint>(Templates.PartsOf(own));
            IEnumerable<uint?> swaps = Models.Select(m => m.Swap(own)).Concat(new[] { Templates.SwapOf(own, MaterialSwaps) });
            return new HashSet<uint>(swaps.Where(s => s != null).Select(s => s.Value)
                .Concat(ItemPlugins.SwapsOf(mine.Records(PartRecord.Type).Where(r => parts.Contains(r.Id)), MaterialSwaps)).Concat(parts).Where(mine.IsNew));
        }

        public void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            if (record.Type == PartRecord.Type)
                PartRecord.Renumber(record, change);
            else if (record.Type == Type)
            {
                foreach (PluginField field in ModelFields.Own(record).Where(f => Models.Any(m => m.IsSwap(f))))
                    field.Data = PartList.ChangeAt(field.Data, new[] { 0 }, change);
                Templates.Renumber(record, MaterialSwaps, change);
            }
        }
    }
}
