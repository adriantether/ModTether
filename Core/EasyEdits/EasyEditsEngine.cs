using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// Finds each item in the last plugin that changes it, as that's the one the game uses, and keeps the user's own version in a plugin
    /// that goes after all of those. Nothing in the game's folder is ever written to.
    /// </summary>
    internal class EasyEditsEngine : IEasyEdits
    {
        private const string Mark = "Made with ModTether Easy edits"; // How to tell the plugin with the changes from the user's others.
        private const string Game = "Fallout4.esm";
        private static readonly ItemRecord[] Kinds = { new WeaponRecord(), new ArmorRecord() };
        private static readonly string[] Types = Kinds.Select(k => k.Type).Concat(new[] { ItemRecord.DamageTypes }).ToArray();
        private static readonly string[] OwnTypes = Kinds.Select(k => k.Type).Concat(new[] { RecipeRecord.Type, LookRecords.Worn, LookRecords.Swap, LookRecords.Part }).ToArray();
        private static readonly string[] LookTypes = { LookRecords.Worn, LookRecords.Swap, LookRecords.Part };
        // The names that new items get: the project, a number, and the name of what it was copied from.
        private static readonly Regex OwnName = new Regex("^[A-Za-z0-9]+_[0-9A-F]{3}_(.+)$");

        private readonly IGameSource _game;
        private readonly string _folder;
        private readonly string _name;
        private readonly string _author;
        private Dictionary<string, Source> _sources = new Dictionary<string, Source>();
        private readonly Dictionary<string, PluginFile> _lookFiles = new Dictionary<string, PluginFile>(StringComparer.OrdinalIgnoreCase);

        /// <summary>An item in the last plugin that changes it.</summary>
        private class Source
        {
            public string Plugin;
            public PluginFile File;
            public PluginRecord Record;
        }

        public EasyEditsEngine(IGameSource game, string folder, string name, string author)
        {
            _game = game;
            _folder = folder;
            _name = name;
            _author = author;
        }

        public List<string> Unread { get; private set; } = new List<string>();

        public string PluginName
        {
            get { return Path.GetFileName(FindOwn()); }
        }

        // ---------------------------------------------------------------- reading

        public List<EasyItem> Load()
        {
            var sources = new Dictionary<string, Source>();
            var damages = new Dictionary<string, string>();
            Unread = new List<string>();
            string own = PluginName;
            foreach (string plugin in _game.Plugins.Where(p => !p.Equals(own, StringComparison.OrdinalIgnoreCase)))
            {
                try
                {
                    ReadPlugin(plugin, sources, damages);
                }
                catch (Exception ex) when (ex is EasyEditsException || ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
                {
                    Unread.Add(plugin);
                }
            }
            if (sources.Count == 0)
                throw new EasyEditsException("No weapons or armour were found in the game's Data folder.");
            _sources = sources;

            var changed = new Dictionary<string, PluginRecord>();
            PluginFile mine = ReadOwn();
            foreach (PluginRecord record in mine == null ? new PluginRecord[0] : ItemsIn(mine))
                changed[KeyOf(mine, own, record.Id)] = record;
            List<EasyItem> items = sources.Select(s => Describe(s.Key, s.Value, changed, damages)).ToList();
            if (mine != null)
                items.AddRange(ItemsIn(mine).Where(r => mine.IsNew(r.Id) && KindOf(r).CanEdit(r)).Select(r => DescribeOwn(mine, own, r, items, damages)).ToList());
            return items.OrderBy(i => i.Now.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(i => i.InsideName, StringComparer.Ordinal).ToList();
        }

        private static ItemRecord KindOf(PluginRecord record)
        {
            return Kinds.First(k => k.Type == record.Type);
        }

        private static IEnumerable<PluginRecord> ItemsIn(PluginFile file)
        {
            return Kinds.SelectMany(k => file.Records(k.Type));
        }

        private void ReadPlugin(string plugin, Dictionary<string, Source> sources, Dictionary<string, string> damages)
        {
            PluginFile file = PluginFile.Read(Path.Combine(_game.DataFolder, plugin), Types, false);
            // What the main game has is looked up by number, and those only hold if it's the first master, as it is in every normal plugin.
            if (ItemsIn(file).Any() && !(file.Masters.FirstOrDefault() ?? plugin).Equals(Game, StringComparison.OrdinalIgnoreCase))
                throw new EasyEditsException("This plugin doesn't build on the main game.");
            foreach (PluginRecord record in file.Records(ItemRecord.DamageTypes))
                damages[KeyOf(file, plugin, record.Id)] = ItemRecord.DescribeDamage(ItemRecord.InsideName(record));
            var texts = new TextTable(_game, plugin);
            var found = new Dictionary<string, Source>(); // Kept apart until the whole plugin has been read.
            foreach (PluginRecord record in ItemsIn(file))
            {
                string key = KeyOf(file, plugin, record.Id);
                bool canEdit = KindOf(record).CanEdit(record);
                if (canEdit && file.IsLocalized)
                    ItemRecord.PutTextsIn(record, texts);
                found[key] = canEdit ? new Source { Plugin = plugin, File = file, Record = record } : null;
            }
            foreach (KeyValuePair<string, Source> item in found)
            {
                if (item.Value == null)
                    sources.Remove(item.Key); // A later plugin took it away from players.
                else
                    sources[item.Key] = item.Value;
            }
        }

        private EasyItem Describe(string key, Source source, Dictionary<string, PluginRecord> changed, Dictionary<string, string> damages)
        {
            ItemRecord type = KindOf(source.Record);
            uint? extra = type.ExtraType(source.Record);
            string extraName = type.ItemType == ItemType.Armour ? "Energy" : null;
            if (extra != null && !damages.TryGetValue(KeyOf(source.File, source.Plugin, extra.Value), out extraName))
                extraName = "Other";
            ItemValues before = type.Read(source.Record);
            bool isChanged = changed.TryGetValue(key, out PluginRecord mine) && type.CanEdit(mine);
            return new EasyItem
            {
                Key = key,
                Type = type.ItemType,
                InsideName = ItemRecord.InsideName(source.Record),
                Kind = type.Kind(source.Record),
                ExtraName = extraName,
                Before = before,
                Now = isChanged ? type.Read(mine) : before,
                IsChanged = isChanged,
                From = source.Plugin,
                FromName = PluginNames.Describe(source.Plugin),
                IsUsual = type.IsUsual(source.Record),
                Explodes = type.Explodes(source.Record)
            };
        }

        private EasyItem DescribeOwn(PluginFile mine, string own, PluginRecord record, List<EasyItem> others, Dictionary<string, string> damages)
        {
            EasyItem item = Describe(KeyOf(mine, own, record.Id), new Source { Plugin = own, File = mine, Record = record }, new Dictionary<string, PluginRecord>(), damages);
            Match name = OwnName.Match(item.InsideName);
            EasyItem original = name.Success ? others.FirstOrDefault(o => o.InsideName.Equals(name.Groups[1].Value, StringComparison.OrdinalIgnoreCase)) : null;
            item.IsOwn = item.IsChanged = item.IsUsual = true;
            item.FromName = "Made by you";
            item.CopyOf = original?.Before.Name;
            item.Before = original?.Before ?? item.Now;
            return item;
        }

        /// <summary>The same thing has a different number in each plugin, so this goes by the plugin that it was made in.</summary>
        private static string KeyOf(PluginFile file, string plugin, uint id)
        {
            int master = (int)(id >> 24);
            return (master < file.Masters.Count ? file.Masters[master] : plugin).ToLowerInvariant() + "|" + (id & 0xFFFFFF).ToString("X6");
        }

        // ---------------------------------------------------------------- the user's plugin

        private string FindOwn()
        {
            return !Directory.Exists(_folder) ? null : Directory.GetFiles(_folder, "*.esp").OrderBy(f => f, StringComparer.OrdinalIgnoreCase).FirstOrDefault(IsOurs);
        }

        private static bool IsOurs(string path)
        {
            try
            {
                PluginField about = PluginFile.Read(path, new string[0], false).Details.FirstOrDefault(f => f.Type == "SNAM");
                return about != null && PluginText.Decode(about.Data).StartsWith(Mark);
            }
            catch (Exception ex) when (ex is EasyEditsException || ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }

        private PluginFile ReadOwn()
        {
            string path = FindOwn();
            return path == null ? null : PluginFile.Read(path, OwnTypes, true);
        }

        private PluginFile NewOwn()
        {
            var file = new PluginFile();
            string author = PluginText.CanEncode(_author ?? "", "en") ? _author ?? "" : "";
            file.Details.Add(new PluginField("CNAM", PluginText.Encode(author == "" ? "DEFAULT" : author)));
            file.Details.Add(new PluginField("SNAM", PluginText.Encode(Mark)));
            return file;
        }

        /// <summary>A name that isn't used by another plugin, here or in the game. An earlier copy of this one doesn't count.</summary>
        private string NewPath()
        {
            string stem = new string(_name.Select(c => c < 128 && (char.IsLetterOrDigit(c) || " -_()'".IndexOf(c) >= 0) ? c : ' ').ToArray());
            stem = string.Join(" ", stem.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            stem = stem == "" ? "Easy edits" : stem;
            for (int i = 1; ; i++)
            {
                string name = stem + (i == 1 ? "" : i == 2 ? " - Easy edits" : " - Easy edits " + (i - 1)) + ".esp";
                string inGame = Path.Combine(_game.DataFolder, name);
                if (!File.Exists(Path.Combine(_folder, name)) && (!File.Exists(inGame) || IsOurs(inGame)))
                    return Path.Combine(_folder, name);
            }
        }

        // ---------------------------------------------------------------- changing

        public string Check(ItemValues values)
        {
            return string.IsNullOrWhiteSpace(values.Name) ? "Please type a name."
                : values.Name.Length > ItemValues.LongestName ? "Please choose a shorter name."
                : values.Name.Any(char.IsControl) || !PluginText.CanEncode(values.Name, _game.Language) ? "The game can't show one of the letters in that name. Please use ordinary ones."
                : new[] { values.Damage, values.Extra ?? 0, values.Radiation ?? 0 }.Any(n => n < 0 || n > ItemValues.MostDamage) ? (values.Radiation == null ? "Damage goes" : "Protection goes") + " from 0 to " + ItemValues.MostDamage.ToString("N0") + "."
                : values.Value < 0 || values.Value > ItemValues.MostValue ? "Value goes from 0 to " + ItemValues.MostValue.ToString("N0") + "."
                : !(values.Weight >= 0 && values.Weight <= ItemValues.MostWeight) ? "Weight goes from 0 to " + ItemValues.MostWeight.ToString("N0") + "." : null;
        }

        public void Save(EasyItem item, ItemValues values)
        {
            string problem = Check(values);
            if (problem != null)
                throw new EasyEditsException(problem);
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            string own = Path.GetFileName(path) ?? "";
            PluginRecord record = ItemsIn(mine).FirstOrDefault(r => KeyOf(mine, own, r.Id) == item.Key);
            if (record == null)
            {
                record = CopyFromGame(mine, item.Key);
                GroupOf(mine, record.Type).Records.Add(record);
            }
            KindOf(record).Change(record, values, _game.Language);
            Write(mine, path ?? NewPath(), item.Key, values);
            item.Now = values;
            item.IsChanged = true;
        }

        public string RecipeCost(EasyItem item)
        {
            return Kinds.First(k => k.ItemType == item.Type).CostOf(item.Kind).Words;
        }

        public EasyItem MakeOwn(EasyItem original, ItemValues values)
        {
            string problem = Check(values);
            if (problem != null)
                throw new EasyEditsException(problem);
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            string own = Path.GetFileName(path) ?? "";
            // One from another of the user's own starts from the game's again, so that neither needs the other.
            string from = original.IsOwn ? KeyOfOriginal(original) : original.Key;
            PluginRecord record = from != null ? CopyFromGame(mine, from) : Copy(ItemsIn(mine).FirstOrDefault(r => KeyOf(mine, own, r.Id) == original.Key));
            int game = mine.Masters.FindIndex(m => m.Equals(Game, StringComparison.OrdinalIgnoreCase));
            if (record == null || game < 0)
                throw new EasyEditsException("That one can't be copied.");

            record.Id = mine.TakeNewId();
            Match name = OwnName.Match(original.InsideName);
            string stem = new string(_name.Where(c => c < 128 && char.IsLetterOrDigit(c)).Take(30).ToArray());
            string inside = (stem == "" ? "ModTether" : stem) + "_" + (record.Id & 0xFFF).ToString("X3") + "_" + (original.IsOwn && name.Success ? name.Groups[1].Value : original.InsideName);
            ItemRecord.SetInsideName(record, inside);
            KindOf(record).Change(record, values, _game.Language);
            GroupOf(mine, record.Type).Records.Add(record);
            GroupOf(mine, RecipeRecord.Type).Records.Add(RecipeRecord.New(mine.TakeNewId(), game, record.Id, "co_" + inside, KindOf(record).CostOf(original.Kind).Parts));

            path = path ?? NewPath();
            string key = KeyOf(mine, Path.GetFileName(path), record.Id);
            Write(mine, path, key, values);
            return new EasyItem
            {
                Key = key,
                Type = original.Type,
                InsideName = inside,
                Kind = original.Kind,
                ExtraName = original.ExtraName,
                Before = original.Before,
                Now = values,
                IsChanged = true,
                IsOwn = true,
                CopyOf = original.IsOwn ? original.CopyOf : original.Before.Name,
                From = Path.GetFileName(path),
                FromName = "Made by you",
                IsUsual = true,
                Explodes = original.Explodes
            };
        }

        private static PluginGroup GroupOf(PluginFile file, string type)
        {
            PluginGroup group = file.Group(type);
            if (group == null)
                file.Groups.Add(group = PluginFile.NewGroup(type));
            return group;
        }

        /// <summary>A copy of an item as the game uses it now, that can go in the user's plugin.</summary>
        private PluginRecord CopyFromGame(PluginFile mine, string key)
        {
            if (!_sources.TryGetValue(key, out Source source))
                throw new EasyEditsException("That one isn't in the game any more.");
            // With the same masters in the same order, every number in the copy still means the same.
            AddMasters(mine, source.File.Masters.Concat(new[] { source.Plugin }).ToList());
            return Copy(source.Record);
        }

        /// <summary>For one that the user made: what it was copied from, or null if that's not known.</summary>
        private string KeyOfOriginal(EasyItem own)
        {
            Match name = OwnName.Match(own.InsideName);
            return !name.Success ? null : _sources.Where(s => KindOf(s.Value.Record).ItemType == own.Type && ItemRecord.InsideName(s.Value.Record).Equals(name.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
                .Select(s => s.Key).FirstOrDefault();
        }

        private static PluginRecord Copy(PluginRecord record)
        {
            return record == null ? null : new PluginRecord { Type = record.Type, Flags = record.Flags, Id = record.Id, Version = record.Version, Fields = record.Fields.Select(f => new PluginField(f.Type, f.Data)).ToList() };
        }

        private static void AddMasters(PluginFile mine, List<string> needed)
        {
            int same = Math.Min(mine.Masters.Count, needed.Count);
            if (!mine.Masters.Take(same).SequenceEqual(needed.Take(same), StringComparer.OrdinalIgnoreCase))
            {
                throw new EasyEditsException("This one comes from " + PluginNames.Describe(needed.Last()) + ", and you've already changed something from " + PluginNames.Describe(mine.Masters.Last())
                    + " in this project. Those two can't go together in one project yet. Make another project for this one.");
            }
            if (needed.Count <= mine.Masters.Count)
                return;
            // Numbers of new things start with how many masters there are, so those move along. That's only safe for the ones made here.
            List<PluginRecord> items = ItemsIn(mine).Where(r => mine.IsNew(r.Id)).ToList();
            List<PluginRecord> recipes = mine.Records(RecipeRecord.Type).Where(r => mine.IsNew(r.Id)).ToList();
            List<PluginRecord> looks = mine.Records(LookRecords.Worn).Concat(mine.Records(LookRecords.Swap)).Concat(mine.Records(LookRecords.Part)).ToList();
            var made = new HashSet<uint>(items.Where(i => i.Type == ArmorRecord.TypeName).SelectMany(i => LookRecords.MadeFor(mine, i)));
            if (mine.Groups.Any(g => g.Records == null) || looks.Any(l => !made.Contains(l.Id)) || !items.All(i => OwnName.IsMatch(ItemRecord.InsideName(i))) || !recipes.All(r => items.Any(i => i.Id == RecipeRecord.Makes(r))))
                throw new EasyEditsException("Something new was added to this plugin with another tool, so things from " + PluginNames.Describe(needed.Last()) + " can't be added to it here. Make another project for those.");
            uint first = (uint)needed.Count << 24;
            foreach (PluginRecord recipe in recipes)
                RecipeRecord.SetMakes(recipe, first | (RecipeRecord.Makes(recipe) & 0xFFFFFF));
            foreach (PluginRecord record in items.Where(i => i.Type == ArmorRecord.TypeName).Concat(looks.Where(l => l.Type != LookRecords.Swap)))
                LookRecords.Renumber(record, id => made.Contains(id) ? first | (id & 0xFFFFFF) : id);
            foreach (PluginRecord record in items.Concat(recipes).Concat(looks))
                record.Id = first | (record.Id & 0xFFFFFF);
            mine.Masters = needed;
        }

        public void Undo(EasyItem item)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn();
            if (mine != null)
            {
                PluginRecord gone = ItemsIn(mine).FirstOrDefault(r => r.Type == ArmorRecord.TypeName && KeyOf(mine, Path.GetFileName(path), r.Id) == item.Key);
                HashSet<uint> looks = item.IsOwn && gone != null ? LookRecords.MadeFor(mine, gone) : new HashSet<uint>();
                foreach (PluginGroup group in mine.Groups.Where(g => g.Records != null).ToList())
                {
                    // For one that the user made, its recipe and its looks go as well.
                    group.Records.RemoveAll(r => looks.Contains(r.Id) || KeyOf(mine, Path.GetFileName(path), r.Id) == item.Key
                        || (item.IsOwn && r.Type == RecipeRecord.Type && KeyOf(mine, Path.GetFileName(path), RecipeRecord.Makes(r)) == item.Key));
                    if (group.Records.Count == 0)
                        mine.Groups.Remove(group);
                }
                if (mine.Groups.Count == 0)
                    File.Delete(path);
                else
                    Write(mine, path, null, null);
            }
            item.Now = item.Before;
            item.IsChanged = false;
        }

        // ---------------------------------------------------------------- looks

        public string WhyNoColour(EasyItem item)
        {
            return item.Type != ItemType.Armour ? "A weapon is put together from parts, such as the barrel and the grip, and each has textures of its own. ModTether can't recolour those yet." : null;
        }

        public List<ItemModel> FindModels(EasyItem item)
        {
            string problem = WhyNoColour(item);
            if (problem != null)
                throw new EasyEditsException(problem);
            string key = item.IsOwn ? KeyOfOriginal(item) : item.Key;
            if (key == null || !_sources.TryGetValue(key, out Source source))
                throw new EasyEditsException("What this one was copied from isn't in the game any more.");
            var found = new LookFinder(this, source);
            List<PluginRecord> parts = found.Parts();
            if (parts.SelectMany(LookRecords.PickedFrom).Select(id => found.Find(LookRecords.Part, id)).Any(p => p != null && LookRecords.IsPaint(p.Record)))
                throw new EasyEditsException("The game picks a random paint for this one each time, so there's no one look to change.");
            // What the parts and the template bring goes over anything that the models have.
            var swaps = new List<uint>();
            foreach (PluginRecord part in parts)
                LookRecords.Apply(part, swaps);
            uint? template = LookRecords.TemplateSwap(source.Record);
            Dictionary<string, ItemMaterial> over = found.Materials(template == null ? swaps : swaps.Concat(new[] { template.Value }));
            var models = new List<ItemModel>();
            foreach (Found record in new[] { new Found { Record = source.Record, File = source.File, Plugin = source.Plugin } }.Concat(LookRecords.WornBy(source.Record).Select(id => found.Find(LookRecords.Worn, id))).Where(r => r != null))
            {
                foreach (LookRecords.RecordModel model in LookRecords.Models(record.Record))
                {
                    Dictionary<string, ItemMaterial> materials = model.Swap == null ? new Dictionary<string, ItemMaterial>(StringComparer.OrdinalIgnoreCase)
                        : found.Materials(new[] { found.Here(record, model.Swap.Value) });
                    foreach (KeyValuePair<string, ItemMaterial> material in over)
                        materials[material.Key] = material.Value;
                    models.Add(new ItemModel { Name = model.Name, Use = model.Use, Materials = materials });
                }
            }
            models.AddRange(parts.Select(LookRecords.ModelOf).Where(m => m != null).Select(m => new ItemModel { Name = m, Use = Whole, Materials = new Dictionary<string, ItemMaterial>(over, StringComparer.OrdinalIgnoreCase) }));
            // Show the best there is: a part, or else what it looks like when it's worn. On the ground is only for something that has nothing else.
            string ground = models.Where(m => m.Use != null).Select(m => m.Use).FirstOrDefault(u => u.StartsWith("On the"));
            foreach (ItemModel model in models.Where(m => m.Use != null && m.Use != Whole && (models.Any(o => o.Use == Whole) || (m.Use == ground && models.Any(o => o.Use != null && o.Use != ground)))).ToList())
                model.Use = null;
            return models;
        }

        private const string Whole = "The piece itself";

        public void SetMaterials(EasyItem own, Dictionary<string, ItemMaterial> materials)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn();
            PluginRecord record = mine == null || !own.IsOwn ? null : mine.Records(ArmorRecord.TypeName).FirstOrDefault(r => mine.IsNew(r.Id) && KeyOf(mine, Path.GetFileName(path), r.Id) == own.Key);
            string key = KeyOfOriginal(own);
            if (record == null || key == null || !_sources.TryGetValue(key, out Source source))
                throw new EasyEditsException("This one can't be given another colour.");
            if (LookRecords.MadeFor(mine, record).Count > 0)
                throw new EasyEditsException("This one has a colour of its own already.");
            var found = new LookFinder(this, source);
            uint swap = mine.TakeNewId();
            GroupOf(mine, LookRecords.Swap).Records.Add(LookRecords.NewSwap(swap, own.InsideName + "_Colour", materials));
            var instead = new Dictionary<uint, uint>();
            foreach (uint id in LookRecords.WornBy(source.Record))
            {
                Found worn = found.Find(LookRecords.Worn, id);
                if (worn == null)
                    continue;
                PluginRecord copy = Copy(worn.Record);
                LookRecords.Renumber(copy, n => found.Here(worn, n));
                LookRecords.UseSwap(copy, swap);
                copy.Id = instead[id] = mine.TakeNewId();
                ItemRecord.SetInsideName(copy, own.InsideName + "_Worn" + instead.Count);
                GroupOf(mine, LookRecords.Worn).Records.Add(copy);
            }
            LookRecords.UseWorn(record, instead);
            LookRecords.UseSwap(record, swap);
            LookRecords.UseParts(record, CopyParts(mine, found, own.InsideName, swap));
            Write(mine, path, own.Key, own.Now);
        }

        /// <summary>
        /// What a part brings goes over what the armour itself has, so the ones with paint need a copy with the user's instead. If there's no paint, but
        /// there is a part with a model, as on most power armour, that gets it.
        /// </summary>
        /// <returns>The number of each copy, by that of the part it's for.</returns>
        private Dictionary<uint, uint> CopyParts(PluginFile mine, LookFinder found, string insideName, uint swap)
        {
            var instead = new Dictionary<uint, uint>();
            List<PluginRecord> parts = found.Parts();
            List<PluginRecord> painted = parts.Where(LookRecords.IsPaint).ToList();
            foreach (PluginRecord part in painted.Count > 0 ? painted : parts.Where(p => LookRecords.ModelOf(p) != null).Take(1))
            {
                PluginRecord copy = Copy(part);
                LookRecords.Paint(copy, swap);
                copy.Id = instead[part.Id] = mine.TakeNewId();
                ItemRecord.SetInsideName(copy, insideName + "_Part" + instead.Count);
                GroupOf(mine, LookRecords.Part).Records.Add(copy);
            }
            return instead;
        }

        /// <summary>A record, and the plugin that it's in.</summary>
        private class Found
        {
            public string Plugin;
            public PluginFile File;
            public PluginRecord Record;
        }

        /// <summary>
        /// Looks up the records that an item uses, by the numbers it has for them. It only looks in the plugins that the item's own one builds on, as
        /// those are the ones that the user's plugin will have.
        /// </summary>
        private class LookFinder
        {
            private readonly EasyEditsEngine _engine;
            private readonly Source _item;
            private readonly List<string> _plugins;

            public LookFinder(EasyEditsEngine engine, Source item)
            {
                _engine = engine;
                _item = item;
                _plugins = item.File.Masters.Concat(new[] { item.Plugin }).ToList();
            }

            public Found Find(string type, uint id)
            {
                string key = KeyOf(_item.File, _item.Plugin, id);
                foreach (string plugin in Enumerable.Reverse(_plugins))
                {
                    PluginFile file = _engine.LookFile(plugin);
                    PluginRecord record = file.Records(type).FirstOrDefault(r => (r.Id & 0xFFFFFF) == (id & 0xFFFFFF) && KeyOf(file, plugin, r.Id) == key);
                    if (record != null)
                        return new Found { Plugin = plugin, File = file, Record = record };
                }
                return null;
            }

            /// <summary>
            /// The parts that are on it from the start. They're copies, with the numbers and texts that the user's plugin needs.
            /// </summary>
            public List<PluginRecord> Parts()
            {
                var parts = new List<PluginRecord>();
                foreach (uint id in LookRecords.PartsOf(_item.Record))
                {
                    Found part = Find(LookRecords.Part, id);
                    if (part == null)
                        continue;
                    PluginRecord copy = Copy(part.Record);
                    LookRecords.Renumber(copy, n => Here(part, n));
                    if (part.File.IsLocalized)
                        ItemRecord.PutTextsIn(copy, _engine.TextsOf(part.Plugin));
                    copy.Id = id;
                    parts.Add(copy);
                }
                return parts;
            }

            /// <summary>The number that the item's plugin has for something, from the one that another plugin has.</summary>
            public uint Here(Found from, uint id)
            {
                int master = (int)(id >> 24);
                string plugin = master < from.File.Masters.Count ? from.File.Masters[master] : from.Plugin;
                int here = _plugins.FindIndex(p => p.Equals(plugin, StringComparison.OrdinalIgnoreCase));
                if (here < 0)
                    throw new EasyEditsException("Its looks come from " + PluginNames.Describe(plugin) + ", which this one doesn't build on, so it can't be given a colour.");
                return (uint)here << 24 | (id & 0xFFFFFF);
            }

            public Dictionary<string, ItemMaterial> Materials(IEnumerable<uint> swaps)
            {
                var materials = new Dictionary<string, ItemMaterial>(StringComparer.OrdinalIgnoreCase);
                foreach (Found swap in swaps.Select(id => Find(LookRecords.Swap, id)).Where(s => s != null))
                {
                    foreach (KeyValuePair<string, ItemMaterial> material in LookRecords.ReadSwap(swap.Record))
                        materials[material.Key] = material.Value;
                }
                return materials;
            }
        }

        private readonly Dictionary<string, TextTable> _texts = new Dictionary<string, TextTable>(StringComparer.OrdinalIgnoreCase);

        private TextTable TextsOf(string plugin)
        {
            if (!_texts.TryGetValue(plugin, out TextTable texts))
                _texts[plugin] = texts = new TextTable(_game, plugin);
            return texts;
        }

        private PluginFile LookFile(string plugin)
        {
            if (!_lookFiles.TryGetValue(plugin, out PluginFile file))
                _lookFiles[plugin] = file = PluginFile.Read(Path.Combine(_game.DataFolder, plugin), LookTypes, false);
            return file;
        }

        // ---------------------------------------------------------------- writing

        /// <summary>Writes a new file beside the old one, reads that back to make sure it's right, and only then takes the old one's place.</summary>
        private void Write(PluginFile file, string path, string key, ItemValues values)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string unfinished = path + ".unfinished";
            try
            {
                file.Write(unfinished);
                PluginFile back = PluginFile.Read(unfinished, OwnTypes, true);
                PluginRecord record = key == null ? null : ItemsIn(back).FirstOrDefault(r => KeyOf(back, Path.GetFileName(path), r.Id) == key);
                if (!back.Masters.SequenceEqual(file.Masters) || !back.Ids().SequenceEqual(file.Ids()) || (key != null && (record == null || !KindOf(record).Read(record).IsSame(values))))
                    throw new EasyEditsException("The plugin didn't come out right, so your last change wasn't saved. What you had before is still there.");
                File.Delete(path);
                File.Move(unfinished, path);
            }
            finally
            {
                File.Delete(unfinished);
            }
        }
    }
}
