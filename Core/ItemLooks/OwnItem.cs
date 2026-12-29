using System;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>An item that the user made, in a plugin that more can be added to.</summary>
    internal class OwnItem
    {
        public PluginRecord Record;
        /// <summary>The name that modders know it by.</summary>
        public string InsideName;
        /// <summary>The name that players see.</summary>
        public string Name;
        public string Language;
        private readonly PluginFile _plugin;

        public OwnItem(PluginFile plugin)
        {
            _plugin = plugin;
        }

        /// <summary>Adds a record for its looks.</summary>
        /// <param name="ending">What to put after the item's own inside name.</param>
        /// <returns>Its new number.</returns>
        public uint Add(PluginRecord record, string ending)
        {
            record.Id = _plugin.TakeNewId();
            ItemRecord.SetInsideName(record, InsideName + ending);
            _plugin.GroupFor(record.Type).Records.Add(record);
            return record.Id;
        }
    }
}
