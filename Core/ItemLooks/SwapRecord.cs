using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>A list of materials to use in place of others (MSWP). The layout is from the source code of FO4Edit.</summary>
    internal static class SwapRecord
    {
        public const string Type = "MSWP";

        /// <summary>What it puts in place of what.</summary>
        public static Dictionary<string, ItemMaterial> Read(PluginRecord record)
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

        public static PluginRecord New(Dictionary<string, ItemMaterial> swaps)
        {
            var record = new PluginRecord { Type = Type, Version = PluginFile.CurrentVersion, Fields = new List<PluginField>() };
            foreach (KeyValuePair<string, ItemMaterial> swap in swaps.OrderBy(s => s.Key, StringComparer.OrdinalIgnoreCase))
            {
                record.Fields.Add(new PluginField("BNAM", PluginText.Encode(swap.Key.Replace('/', '\\'))));
                record.Fields.Add(new PluginField("SNAM", PluginText.Encode(swap.Value.Name.Replace('/', '\\'))));
                if (swap.Value.Shade != null)
                    record.Fields.Add(new PluginField("CNAM", BitConverter.GetBytes(swap.Value.Shade.Value)));
            }
            return record;
        }
    }
}
