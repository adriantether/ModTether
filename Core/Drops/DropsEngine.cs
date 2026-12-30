using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Drops
{
    /// <summary>
    /// For each item of the user's, there's a small new list with the original in it a few times, and theirs once. That takes the place of the original in
    /// the game's lists. So what it's for, from which level it's there, and how many there are stay as Bethesda made them. If two of the user's items came
    /// from the same original, one more list picks between those.
    /// </summary>
    internal class DropsEngine : IDrops
    {
        private const string Person = "NPC_";
        private const uint Unique = 0x20;
        private static readonly Regex Ours = new Regex("_(Drops|DropsMix)[0-9A-F]+$");
        // Names that Bethesda gave to lists for testing and trailers, and for the one special item of a shop or a quest.
        private static readonly Regex Special = new Regex("^(debug|test|qa)|_?DoNotPlace|Aspiration|Trailer|Player|OBSOLETE", RegexOptions.IgnoreCase);

        private readonly Dictionary<string, List<FoundRecord>> _lists = new Dictionary<string, List<FoundRecord>>(); // All versions of each. The last one counts.
        private readonly Dictionary<string, string> _worn = new Dictionary<string, string>(); // What each person wears. Characters with a name of their own are left out.
        private Dictionary<string, List<string>> _places; // For each thing, the lists that it's in.
        private HashSet<string> _outfits;
        private readonly ConditionalWeakTable<PluginFile, Queue<uint>> _unused = new ConditionalWeakTable<PluginFile, Queue<uint>>(); // The numbers of lists that were taken out.

        public IReadOnlyList<string> UsedTypes { get; } = new[] { ListRecord.Type, ListRecord.Outfit, Person };
        public IReadOnlyList<string> OwnTypes { get; } = new[] { ListRecord.Type, ListRecord.Outfit };

        public void Clear()
        {
            _lists.Clear();
            _worn.Clear();
            _places = null;
        }

        public void Read(string plugin, PluginFile file)
        {
            foreach (PluginRecord record in OwnTypes.SelectMany(file.Records))
            {
                string key = file.KeyOf(plugin, record.Id);
                if (!_lists.TryGetValue(key, out List<FoundRecord> versions))
                    _lists[key] = versions = new List<FoundRecord>();
                versions.Add(new FoundRecord { Plugin = plugin, File = file, Record = record });
            }
            foreach (PluginRecord person in file.Records(Person))
            {
                byte[] basics = person.Find("ACBS")?.Data, wears = person.Find("DOFT")?.Data;
                string key = file.KeyOf(plugin, person.Id);
                _worn.Remove(key);
                if (basics != null && basics.Length >= 4 && (BitConverter.ToUInt32(basics, 0) & Unique) == 0 && wears != null && wears.Length == 4)
                    _worn[key] = file.KeyOf(plugin, BitConverter.ToUInt32(wears, 0));
            }
            _places = null;
        }

        // ---------------------------------------------------------------- where things are

        private IEnumerable<string> PlacesOf(string item)
        {
            if (_places == null)
            {
                _places = new Dictionary<string, List<string>>();
                _outfits = new HashSet<string>(_worn.Values);
                foreach (KeyValuePair<string, List<FoundRecord>> list in _lists)
                {
                    FoundRecord found = list.Value.Last();
                    if (!IsForMany(list.Key, found.Record))
                        continue;
                    foreach (string key in ListRecord.Ids(found.Record).Select(i => found.File.KeyOf(found.Plugin, i)).Distinct())
                    {
                        if (!_places.TryGetValue(key, out List<string> places))
                            _places[key] = places = new List<string>();
                        places.Add(list.Key);
                    }
                }
            }
            return _places.TryGetValue(item, out List<string> all) ? all : new List<string>();
        }

        /// <summary>False for a list with one special item, and for what only a character with a name of their own wears.</summary>
        private bool IsForMany(string key, PluginRecord record)
        {
            return !ListRecord.IsSpecial(record) && !Special.IsMatch(ItemRecord.InsideName(record)) && (record.Type != ListRecord.Outfit || _outfits.Contains(key));
        }

        public int? CountPlaces(string original, Func<FoundRecord, bool> fits)
        {
            return PlacesOf(original).Count(p => fits(_lists[p].Last()));
        }

        // ---------------------------------------------------------------- the user's lists

        private static List<PluginRecord> OwnLists(PluginFile mine)
        {
            return mine.Records(ListRecord.Type).Where(r => mine.IsNew(r.Id) && Ours.IsMatch(ItemRecord.InsideName(r))).ToList();
        }

        public int ChanceOf(PluginFile mine, PluginRecord item)
        {
            PluginRecord list = OwnLists(mine).FirstOrDefault(l => ListRecord.Ids(l).Contains(item.Id));
            if (list == null)
                return 0;
            List<uint> ids = ListRecord.Ids(list).ToList();
            return ids.Count(i => i == item.Id) * 100 / ids.Count;
        }

        public List<Drop> Take(PluginFile mine)
        {
            Dictionary<uint, PluginRecord> own = OwnLists(mine).ToDictionary(l => l.Id);
            var drops = new List<Drop>();
            if (own.Count == 0)
                return drops;
            // What each of those is there instead of. One that picks between others has only those in it.
            uint Original(uint id)
            {
                for (int i = 0; i < 5 && own.TryGetValue(id, out PluginRecord list); i++)
                    id = ListRecord.Ids(list).Where(o => !mine.IsNew(o)).DefaultIfEmpty(ListRecord.Ids(list).FirstOrDefault()).First();
                return id;
            }
            foreach (PluginRecord item in mine.Groups.Where(g => g.Records != null && g.Type != ListRecord.Type).SelectMany(g => g.Records).Where(r => mine.IsNew(r.Id)))
            {
                PluginRecord list = own.Values.FirstOrDefault(l => ListRecord.Ids(l).Contains(item.Id));
                if (list != null)
                    drops.Add(new Drop { Item = item, Original = mine.KeyOf("", Original(list.Id)), Chance = ChanceOf(mine, item) });
            }
            foreach (PluginRecord record in OwnTypes.SelectMany(mine.Records).Where(r => !own.ContainsKey(r.Id) && ListRecord.Ids(r).Any(own.ContainsKey)))
                ListRecord.Change(record, Original);
            // What's now the same as in the game was only there for this.
            bool IsBack(PluginRecord record) => !mine.IsNew(record.Id) && _lists.TryGetValue(mine.KeyOf("", record.Id), out List<FoundRecord> versions) && versions.Any(v => IsSame(v.Record, record));
            foreach (PluginGroup group in mine.Groups.Where(g => g.Records != null && OwnTypes.Contains(g.Type)).ToList())
            {
                group.Records.RemoveAll(r => own.ContainsKey(r.Id) || IsBack(r));
                if (group.Records.Count == 0)
                    mine.Groups.Remove(group);
            }
            // These can be used again. Saved games don't have lists in them, only what came out.
            foreach (uint id in own.Keys.OrderBy(i => i))
                _unused.GetOrCreateValue(mine).Enqueue(id & 0xFFFFFF);
            return drops;
        }

        private static bool IsSame(PluginRecord one, PluginRecord other)
        {
            return one.Fields.Count == other.Fields.Count && one.Fields.Zip(other.Fields, (a, b) => a.Type == b.Type && a.Data.SequenceEqual(b.Data)).All(s => s);
        }

        public bool HasOthers(PluginFile mine)
        {
            return OwnTypes.SelectMany(mine.Records).Any(r => mine.IsNew(r.Id) || ListRecord.Ids(r).Any(mine.IsNew));
        }

        public void Put(PluginFile mine, IEnumerable<Drop> drops, Func<FoundRecord, bool> fits)
        {
            foreach (IGrouping<string, Drop> same in drops.Where(d => d.Chance > 0 && d.Original != null).GroupBy(d => d.Original))
            {
                var made = new Dictionary<string, uint>(); // The new list for each set of words.
                foreach (string place in PlacesOf(same.Key).Where(p => fits(_lists[p].Last())))
                {
                    FoundRecord game = _lists[place].Last();
                    PluginRecord record = mine.Records(game.Record.Type).FirstOrDefault(r => mine.KeyOf("", r.Id) == place);
                    if (record == null)
                    {
                        // The user's plugin starts with the same masters, so every number in the copy still means the same.
                        record = game.Record.Copy();
                        mine.GroupFor(record.Type).Records.Add(record);
                    }
                    byte[] words = ListRecord.WordsOf(record);
                    string kind = words == null ? "" : BitConverter.ToString(words);
                    ListRecord.Change(record, id =>
                    {
                        if (mine.KeyOf("", id) != same.Key)
                            return id;
                        if (!made.TryGetValue(kind, out uint list))
                            made[kind] = list = AddList(mine, same.ToList(), id, words);
                        return list;
                    });
                }
            }
        }

        /// <summary>Makes the new lists for some items with the same original.</summary>
        /// <returns>The number of the one to put in place of the original.</returns>
        private uint AddList(PluginFile mine, List<Drop> drops, uint original, byte[] words)
        {
            var lists = new List<uint>();
            foreach (Drop drop in drops)
            {
                int others = Math.Max(1, (int)Math.Round(100.0 / drop.Chance) - 1);
                lists.Add(Add(mine, drop, "_Drops", Enumerable.Repeat(original, others).Concat(new[] { drop.Item.Id }).ToList(), words));
            }
            return lists.Count == 1 ? lists[0] : Add(mine, drops[0], "_DropsMix", lists, words);
        }

        private uint Add(PluginFile mine, Drop drop, string ending, List<uint> ids, byte[] words)
        {
            Queue<uint> unused = _unused.GetOrCreateValue(mine);
            uint id = unused.Count > 0 ? (uint)mine.Masters.Count << 24 | unused.Dequeue() : mine.TakeNewId();
            mine.GroupFor(ListRecord.Type).Records.Add(ListRecord.New(ItemRecord.InsideName(drop.Item) + ending + (id & 0xFFF).ToString("X3"), id, ids, words));
            return id;
        }
    }
}
