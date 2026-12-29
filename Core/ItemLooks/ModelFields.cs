using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.ItemLooks
{
    /// <summary>A model in a record, and the field after it with its list of other materials.</summary>
    internal class ModelFields
    {
        private readonly string _model, _swap;

        /// <summary>What it's for, or null if it isn't worth showing.</summary>
        public readonly string Use;

        /// <param name="model">The type of the field with the model's name, such as MOD2.</param>
        /// <param name="swap">That of the one with the list of materials, such as MO2S.</param>
        public ModelFields(string model, string swap, string use)
        {
            _model = model;
            _swap = swap;
            Use = use;
        }

        public bool IsSwap(PluginField field)
        {
            return field.Type == _swap && field.Data.Length == 4;
        }

        public bool IsIn(PluginRecord record)
        {
            return Own(record).Any(f => f.Type == _model);
        }

        /// <summary>The fields of an item itself. Those of its templates come after.</summary>
        public static IEnumerable<PluginField> Own(PluginRecord record)
        {
            bool isTemplate = false;
            foreach (PluginField field in record.Fields)
            {
                isTemplate |= field.Type == "OBTE";
                if (!isTemplate)
                    yield return field;
                isTemplate &= field.Type != "STOP";
            }
        }

        public string Name(PluginRecord record)
        {
            return PluginText.Decode(Own(record).First(f => f.Type == _model).Data);
        }

        /// <summary>The number of its list of materials, or null.</summary>
        public uint? Swap(PluginRecord record)
        {
            PluginField swap = Own(record).FirstOrDefault(IsSwap);
            return swap == null ? (uint?)null : BitConverter.ToUInt32(swap.Data, 0);
        }

        public void SetSwap(PluginRecord record, uint swap)
        {
            PluginField field = Own(record).FirstOrDefault(f => f.Type == _swap);
            if (field == null)
            {
                // It goes after the model's name and its details, and before its flags. Those are all named alike, such as MOD2, MO2T, MO2C, MO2S and MO2F.
                string start = _swap.Substring(0, 3);
                int at = record.Fields.IndexOf(Own(record).First(f => f.Type == _model)) + 1;
                while (at < record.Fields.Count && (record.Fields[at].Type == start + "T" || record.Fields[at].Type == start + "C"))
                    at++;
                record.Fields.Insert(at, field = new PluginField(_swap, null));
            }
            field.Data = BitConverter.GetBytes(swap);
        }
    }
}
