using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ModTether.Core.EasyEdits
{
    /// <summary>
    /// Finds each weapon in the last plugin that changes it, as that's the one the game uses, and keeps the user's own version in a plugin
    /// that goes after all of those. Nothing in the game's folder is ever written to.
    /// </summary>
    internal class EasyEditsEngine : IEasyEdits
    {
        private const string Mark = "Made with ModTether Easy edits"; // How to tell the plugin with the changes from the user's others.
        private static readonly string[] Types = { WeaponRecord.Type, WeaponRecord.DamageTypes };
        private static readonly string[] OwnTypes = { WeaponRecord.Type, RecipeRecord.Type };
        // The names that new weapons get: the project, a number, and the name of what it was copied from.
        private static readonly Regex OwnName = new Regex("^[A-Za-z0-9]+_[0-9A-F]{3}_(.+)$");

        private readonly IGameSource _game;
        private readonly string _folder;
        private readonly string _name;
        private readonly string _author;
        private Dictionary<string, Source> _sources = new Dictionary<string, Source>();

        /// <summary>A weapon in the last plugin that changes it.</summary>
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
                throw new EasyEditsException("No weapons were found in the game's Data folder.");
            _sources = sources;

            var changed = new Dictionary<string, PluginRecord>();
            PluginFile mine = ReadOwn();
            foreach (PluginRecord record in mine?.Records(WeaponRecord.Type) ?? new PluginRecord[0])
                changed[KeyOf(mine, own, record.Id)] = record;
            List<EasyItem> items = sources.Select(s => Describe(s.Key, s.Value, changed, damages)).ToList();
            if (mine != null)
                items.AddRange(mine.Records(WeaponRecord.Type).Where(r => mine.IsNew(r.Id) && WeaponRecord.CanEdit(r)).Select(r => DescribeOwn(mine, own, r, items, damages)).ToList());
            return items.OrderBy(i => i.Now.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(i => i.InsideName, StringComparer.Ordinal).ToList();
        }

        private void ReadPlugin(string plugin, Dictionary<string, Source> sources, Dictionary<string, string> damages)
        {
            PluginFile file = PluginFile.Read(Path.Combine(_game.DataFolder, plugin), Types, false);
            foreach (PluginRecord record in file.Records(WeaponRecord.DamageTypes))
                damages[KeyOf(file, plugin, record.Id)] = WeaponRecord.DescribeDamage(WeaponRecord.InsideName(record));
            var texts = new TextTable(_game, plugin);
            var found = new Dictionary<string, Source>(); // Kept apart until the whole plugin has been read.
            foreach (PluginRecord record in file.Records(WeaponRecord.Type))
            {
                string key = KeyOf(file, plugin, record.Id);
                bool canEdit = WeaponRecord.CanEdit(record);
                if (canEdit && file.IsLocalized)
                    WeaponRecord.PutTextsIn(record, texts);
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
            uint? extra = WeaponRecord.ExtraType(source.Record);
            string extraName = null;
            if (extra != null && !damages.TryGetValue(KeyOf(source.File, source.Plugin, extra.Value), out extraName))
                extraName = "Other";
            ItemValues before = WeaponRecord.Read(source.Record);
            bool isChanged = changed.TryGetValue(key, out PluginRecord mine) && WeaponRecord.CanEdit(mine);
            return new EasyItem
            {
                Key = key,
                InsideName = WeaponRecord.InsideName(source.Record),
                Kind = WeaponRecord.Kind(source.Record),
                ExtraName = extraName,
                Before = before,
                Now = isChanged ? WeaponRecord.Read(mine) : before,
                IsChanged = isChanged,
                From = source.Plugin,
                FromName = PluginNames.Describe(source.Plugin),
                IsUsual = WeaponRecord.IsUsual(source.Record),
                Explodes = WeaponRecord.Explodes(source.Record)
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
                : values.Damage < 0 || values.Damage > ItemValues.MostDamage || values.Extra < 0 || values.Extra > ItemValues.MostDamage ? "Damage goes from 0 to " + ItemValues.MostDamage.ToString("N0") + "."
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
            PluginRecord record = mine.Records(WeaponRecord.Type).FirstOrDefault(r => KeyOf(mine, own, r.Id) == item.Key);
            if (record == null)
            {
                record = CopyFromGame(mine, item);
                GroupOf(mine, WeaponRecord.Type).Records.Add(record);
            }
            WeaponRecord.Change(record, values, _game.Language);
            Write(mine, path ?? NewPath(), item.Key, values);
            item.Now = values;
            item.IsChanged = true;
        }

        public string RecipeCost
        {
            get { return RecipeRecord.Cost; }
        }

        public EasyItem MakeOwn(EasyItem original, ItemValues values)
        {
            string problem = Check(values);
            if (problem != null)
                throw new EasyEditsException(problem);
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            string own = Path.GetFileName(path) ?? "";
            PluginRecord record = original.IsOwn ? Copy(mine.Records(WeaponRecord.Type).FirstOrDefault(r => KeyOf(mine, own, r.Id) == original.Key)) : CopyFromGame(mine, original);
            int game = mine.Masters.FindIndex(m => m.Equals("Fallout4.esm", StringComparison.OrdinalIgnoreCase));
            if (record == null || game < 0)
                throw new EasyEditsException("That weapon can't be copied.");

            record.Id = mine.TakeNewId();
            Match name = OwnName.Match(original.InsideName);
            string stem = new string(_name.Where(c => c < 128 && char.IsLetterOrDigit(c)).Take(30).ToArray());
            string inside = (stem == "" ? "ModTether" : stem) + "_" + (record.Id & 0xFFF).ToString("X3") + "_" + (original.IsOwn && name.Success ? name.Groups[1].Value : original.InsideName);
            WeaponRecord.SetInsideName(record, inside);
            WeaponRecord.Change(record, values, _game.Language);
            GroupOf(mine, WeaponRecord.Type).Records.Add(record);
            GroupOf(mine, RecipeRecord.Type).Records.Add(RecipeRecord.New(mine.TakeNewId(), game, record.Id, "co_" + inside));

            path = path ?? NewPath();
            string key = KeyOf(mine, Path.GetFileName(path), record.Id);
            Write(mine, path, key, values);
            return new EasyItem
            {
                Key = key,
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

        /// <summary>A copy of a weapon as the game uses it now, that can go in the user's plugin.</summary>
        private PluginRecord CopyFromGame(PluginFile mine, EasyItem item)
        {
            if (!_sources.TryGetValue(item.Key, out Source source))
                throw new EasyEditsException("That weapon isn't in the game any more.");
            // With the same masters in the same order, every number in the copy still means the same.
            AddMasters(mine, source.File.Masters.Concat(new[] { source.Plugin }).ToList());
            return Copy(source.Record);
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
            List<PluginRecord> weapons = mine.Records(WeaponRecord.Type).Where(r => mine.IsNew(r.Id)).ToList();
            List<PluginRecord> recipes = mine.Records(RecipeRecord.Type).Where(r => mine.IsNew(r.Id)).ToList();
            if (mine.Groups.Any(g => g.Records == null) || !weapons.All(w => OwnName.IsMatch(WeaponRecord.InsideName(w))) || !recipes.All(r => weapons.Any(w => w.Id == RecipeRecord.Makes(r))))
                throw new EasyEditsException("Something new was added to this plugin with another tool, so weapons from " + PluginNames.Describe(needed.Last()) + " can't be added to it here. Make another project for those.");
            uint first = (uint)needed.Count << 24;
            foreach (PluginRecord recipe in recipes)
                RecipeRecord.SetMakes(recipe, first | (RecipeRecord.Makes(recipe) & 0xFFFFFF));
            foreach (PluginRecord record in weapons.Concat(recipes))
                record.Id = first | (record.Id & 0xFFFFFF);
            mine.Masters = needed;
        }

        public void Undo(EasyItem item)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn();
            if (mine != null)
            {
                foreach (PluginGroup group in mine.Groups.Where(g => g.Records != null).ToList())
                {
                    // For one that the user made, its recipe goes as well.
                    group.Records.RemoveAll(r => KeyOf(mine, Path.GetFileName(path), r.Id) == item.Key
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

        /// <summary>Writes a new file beside the old one, reads that back to make sure it's right, and only then takes the old one's place.</summary>
        private void Write(PluginFile file, string path, string key, ItemValues values)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string unfinished = path + ".unfinished";
            try
            {
                file.Write(unfinished);
                PluginFile back = PluginFile.Read(unfinished, OwnTypes, true);
                PluginRecord record = key == null ? null : back.Records(WeaponRecord.Type).FirstOrDefault(r => KeyOf(back, Path.GetFileName(path), r.Id) == key);
                if (!back.Masters.SequenceEqual(file.Masters) || !back.Ids().SequenceEqual(file.Ids()) || (key != null && (record == null || !WeaponRecord.Read(record).IsSame(values))))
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
