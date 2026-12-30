using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;

namespace ModTether.Core.Drops
{
    /// <summary>Where everything is in a list that the game picks from (LVLI), and in what somebody wears (OTFT). The layout is from the source code of FO4Edit.</summary>
    internal static class ListRecord
    {
        public const string Type = "LVLI", Outfit = "OTFT";
        private const string Entry = "LVLO", Clothes = "INAM", Count = "LLCT", Words = "LLKC";
        private const int IdAt = 4, EntrySize = 12;
        private const byte AnyLevel = 0x1, EachOne = 0x2; // It picks again for each, and from everything up to the player's level.

        /// <summary>Everything in it, by number. The same thing can be in there more than once.</summary>
        public static IEnumerable<uint> Ids(PluginRecord record)
        {
            return Places(record).Select(p => BitConverter.ToUInt32(p.Key.Data, p.Value));
        }

        private static IEnumerable<KeyValuePair<PluginField, int>> Places(PluginRecord record)
        {
            foreach (PluginField field in record.Fields)
            {
                if (field.Type == Entry && field.Data.Length >= EntrySize && record.Type == Type)
                    yield return new KeyValuePair<PluginField, int>(field, IdAt);
                else if (field.Type == Clothes && record.Type == Outfit)
                {
                    for (int at = 0; at + 4 <= field.Data.Length; at += 4)
                        yield return new KeyValuePair<PluginField, int>(field, at);
                }
            }
        }

        /// <summary>Puts other things in the same places, at the same level and in the same numbers.</summary>
        public static void Change(PluginRecord record, Func<uint, uint> change)
        {
            foreach (PluginField field in Places(record).Select(p => p.Key).Distinct().ToList())
                field.Data = (byte[])field.Data.Clone(); // The old one may be shared with the record it was copied from.
            foreach (KeyValuePair<PluginField, int> place in Places(record).ToList())
                BitConverter.GetBytes(change(BitConverter.ToUInt32(place.Key.Data, place.Value))).CopyTo(place.Key.Data, place.Value);
        }

        /// <summary>True for one that gives what comes out a name of its own. Those are for one special item, such as a reward.</summary>
        public static bool IsSpecial(PluginRecord record)
        {
            return record.Fields.Any(f => f.Type == "ONAM");
        }

        /// <summary>The words that decide which version of a gun comes out, such as one with a scope. Null if there are none.</summary>
        public static byte[] WordsOf(PluginRecord record)
        {
            return record.Find(Words)?.Data;
        }

        /// <summary>A new list that gives one of these each time.</summary>
        /// <param name="words">What WordsOf the list around it has, so that the same versions come out.</param>
        public static PluginRecord New(string name, uint id, IReadOnlyCollection<uint> ids, byte[] words)
        {
            var record = new PluginRecord { Type = Type, Id = id, Version = PluginFile.CurrentVersion, Fields = new List<PluginField>() };
            record.Fields.Add(new PluginField("EDID", PluginText.Encode(name)));
            record.Fields.Add(new PluginField("OBND", new byte[12]));
            record.Fields.Add(new PluginField("LVLD", new byte[1]));
            record.Fields.Add(new PluginField("LVLM", new byte[1]));
            record.Fields.Add(new PluginField("LVLF", new[] { (byte)(AnyLevel | EachOne) }));
            record.Fields.Add(new PluginField(Count, new[] { (byte)ids.Count }));
            foreach (uint item in ids)
            {
                var entry = new byte[EntrySize];
                entry[0] = 1; // From level 1.
                BitConverter.GetBytes(item).CopyTo(entry, IdAt);
                entry[8] = 1; // One of it.
                record.Fields.Add(new PluginField(Entry, entry));
            }
            if (words != null)
                record.Fields.Add(new PluginField(Words, words));
            return record;
        }
    }
}
