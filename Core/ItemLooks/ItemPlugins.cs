using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>A record, and the plugin that it's in.</summary>
    internal class FoundRecord
    {
        public string Plugin;
        public PluginFile File;
        public PluginRecord Record;
    }

    /// <summary>
    /// An item from the game or a mod, and the plugins that its own one builds on. It looks up the records that the item uses, by the numbers it has for
    /// them. It doesn't look in any other plugins, as those are the ones that the user's plugin will have.
    /// </summary>
    internal class ItemPlugins
    {
        private readonly Func<string, PluginFile> _open;
        private readonly Func<string, TextTable> _texts;
        private readonly List<string> _plugins;

        public FoundRecord Item { get; }

        /// <param name="open">Reads a plugin, with the types that looks are in.</param>
        /// <param name="texts">The texts of a plugin that keeps them in files of their own.</param>
        public ItemPlugins(FoundRecord item, Func<string, PluginFile> open, Func<string, TextTable> texts)
        {
            Item = item;
            _open = open;
            _texts = texts;
            _plugins = item.File.Masters.Concat(new[] { item.Plugin }).ToList();
        }

        /// <summary>The same thing has a different number in each plugin, so this goes by the plugin that it was made in.</summary>
        private static string KeyOf(PluginFile file, string plugin, uint id)
        {
            int master = (int)(id >> 24);
            return (master < file.Masters.Count ? file.Masters[master] : plugin).ToLowerInvariant() + "|" + (id & 0xFFFFFF).ToString("X6");
        }

        /// <summary>The last version of a record, or null if there's none.</summary>
        public FoundRecord Find(string type, uint id)
        {
            string key = KeyOf(Item.File, Item.Plugin, id);
            foreach (string plugin in Enumerable.Reverse(_plugins))
            {
                PluginFile file = _open(plugin);
                PluginRecord record = file.Records(type).FirstOrDefault(r => (r.Id & 0xFFFFFF) == (id & 0xFFFFFF) && KeyOf(file, plugin, r.Id) == key);
                if (record != null)
                    return new FoundRecord { Plugin = plugin, File = file, Record = record };
            }
            return null;
        }

        /// <summary>The parts that are on it from the start. They're copies, with the numbers and texts that the user's plugin needs.</summary>
        public List<PluginRecord> Parts()
        {
            var parts = new List<PluginRecord>();
            foreach (uint id in Templates.PartsOf(Item.Record))
            {
                FoundRecord part = Find(PartRecord.Type, id);
                if (part == null)
                    continue;
                PluginRecord copy = part.Record.Copy();
                PartRecord.Renumber(copy, n => Here(part, n));
                if (part.File.IsLocalized)
                    ItemRecord.PutTextsIn(copy, _texts(part.Plugin));
                copy.Id = id;
                parts.Add(copy);
            }
            return parts;
        }

        /// <summary>The number that the item's plugin has for something, from the one that another plugin has.</summary>
        public uint Here(FoundRecord from, uint id)
        {
            int master = (int)(id >> 24);
            string plugin = master < from.File.Masters.Count ? from.File.Masters[master] : from.Plugin;
            int here = _plugins.FindIndex(p => p.Equals(plugin, StringComparison.OrdinalIgnoreCase));
            if (here < 0)
                throw new EasyEditsException("Its looks come from " + PluginNames.Describe(plugin) + ", which this one doesn't build on, so it can't be given a colour.");
            return (uint)here << 24 | (id & 0xFFFFFF);
        }

        /// <summary>What these lists put in place of what. A later one goes over those before it.</summary>
        public Dictionary<string, ItemMaterial> Materials(IEnumerable<uint> swaps)
        {
            var materials = new Dictionary<string, ItemMaterial>(StringComparer.OrdinalIgnoreCase);
            foreach (FoundRecord swap in swaps.Select(id => Find(SwapRecord.Type, id)).Where(s => s != null))
                PutOver(materials, SwapRecord.Read(swap.Record));
            return materials;
        }

        /// <summary>The materials that a model in a record has in place of its own.</summary>
        public Dictionary<string, ItemMaterial> MaterialsOf(FoundRecord record, ModelFields model)
        {
            uint? swap = model.Swap(record.Record);
            return Materials(swap == null ? new uint[0] : new[] { Here(record, swap.Value) });
        }

        /// <summary>What the parts and the template bring. It goes over anything that the models have themselves.</summary>
        /// <param name="property">The number that this type of item has for a list of materials.</param>
        public Dictionary<string, ItemMaterial> BroughtMaterials(List<PluginRecord> parts, ushort property)
        {
            if (parts.SelectMany(PartRecord.PickedFrom).Select(id => Find(PartRecord.Type, id)).Any(p => p != null && PartRecord.IsPaint(p.Record, property)))
                throw new EasyEditsException("The game picks a random paint for this one each time, so there's no one look to change.");
            var swaps = new List<uint>();
            foreach (PluginRecord part in parts)
                PartRecord.Apply(part, property, swaps);
            uint? template = Templates.SwapOf(Item.Record, property);
            return Materials(template == null ? swaps : swaps.Concat(new[] { template.Value }));
        }

        public static void PutOver(Dictionary<string, ItemMaterial> materials, Dictionary<string, ItemMaterial> over)
        {
            foreach (KeyValuePair<string, ItemMaterial> material in over)
                materials[material.Key] = material.Value;
        }

        /// <summary>The numbers of the lists of materials that some of these parts bring.</summary>
        public static IEnumerable<uint> SwapsOf(IEnumerable<PluginRecord> parts, ushort property)
        {
            foreach (PluginRecord part in parts)
            {
                var brings = new List<uint>();
                PartRecord.Apply(part, property, brings);
                foreach (uint swap in brings)
                    yield return swap;
            }
        }
    }
}
