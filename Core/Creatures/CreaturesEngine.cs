using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Creatures
{
    /// <summary>
    /// Finds each creature in the last plugin that changes it, as that's the one the game uses. Many take their numbers from another one, so only those with
    /// numbers of their own are listed: a change to one of them goes for all that take after it. Reading and writing plugins is shared with Easy edits.
    /// </summary>
    internal class CreaturesEngine : ICreatures
    {
        private const string Mark = "Made with ModTether Creatures"; // How to tell the plugin with the changes from the user's others.
        private const string Game = "Fallout4.esm", Weapon = "WEAP";
        private const int WeaponDamageAt = 67; // In a weapon's DNAM.
        private static readonly string[] Types = { CreatureRecord.Type, CreatureRecord.Race, Weapon };
        private static readonly string[] OwnTypes = new[] { CreatureRecord.Type }.Concat(CreatureSkin.Types).ToArray();
        private static readonly Regex OwnName = new Regex("^[A-Za-z0-9]+_[0-9A-F]{3}_(.+)$");
        // Names that Bethesda gave to things for testing, for trailers and for sounds.
        private static readonly Regex Unusual = new Regex("^(dlc\\d\\d_?)?(audiotemplate|test|aaa|trailer|vrworkshopshared|unarmedweapon|anim)|corpse|obsolete|donotuse|noaggro|noscale|speaker|dummy|^relaytower", RegexOptions.IgnoreCase);

        // What a race says it is, by the number of the word for it in the main game. The first that fits is used. People aren't in here, so those are left out.
        private static readonly KeyValuePair<uint, string>[] Kinds =
        {
            Kind(0x13794, null), Kind(0x6E5A5, null), // People, and Dogmeat.
            Kind(0xB2BF3, "Turret"), Kind(0x2CB73, "Robot"), Kind(0x10C3CE, "Synth"), Kind(0x14F6A5, "Super mutant"), Kind(0x6D7B6, "Super mutant"), Kind(0x6B4F2, "Feral ghoul"),
            Kind(0x2866C, "Insect"), Kind(0x13798, "Animal"), Kind(0x13795, "Monster")
        };

        private static KeyValuePair<uint, string> Kind(uint word, string name)
        {
            return new KeyValuePair<uint, string>(word, name);
        }

        private readonly IGameSource _game;
        private readonly string _folder;
        private readonly string _name;
        private readonly string _author;
        private Dictionary<string, FoundRecord> _creatures = new Dictionary<string, FoundRecord>();
        private Dictionary<string, FoundRecord> _races = new Dictionary<string, FoundRecord>();
        private Dictionary<string, int> _weapons = new Dictionary<string, int>(); // The damage of each.
        private readonly Dictionary<string, PluginFile> _lookFiles = new Dictionary<string, PluginFile>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, TextTable> _texts = new Dictionary<string, TextTable>(StringComparer.OrdinalIgnoreCase);
        private List<string> _masters = new List<string>(); // What the project builds on so far, its other plugins included.

        public CreaturesEngine(IGameSource game, string folder, string name, string author)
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

        public List<Creature> Load()
        {
            _creatures = new Dictionary<string, FoundRecord>();
            _races = new Dictionary<string, FoundRecord>();
            _weapons = new Dictionary<string, int>();
            Unread = new List<string>();
            string own = PluginName;
            foreach (string plugin in _game.Plugins.Where(p => !p.Equals(own, StringComparison.OrdinalIgnoreCase)))
            {
                try
                {
                    ReadPlugin(plugin);
                }
                catch (Exception ex) when (ex is EasyEditsException || ex is CreaturesException || ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
                {
                    Unread.Add(plugin);
                }
            }
            if (_creatures.Count == 0)
                throw new CreaturesException("No creatures were found in the game's Data folder.");
            PluginFile mine = ReadOwn();
            FindMasters();
            var changed = new Dictionary<string, PluginRecord>();
            foreach (PluginRecord record in mine == null ? new PluginRecord[0] : mine.Records(CreatureRecord.Type))
                changed[mine.KeyOf(own, record.Id)] = record;
            List<Creature> creatures = _creatures.Select(c => Describe(c.Key, c.Value, changed.TryGetValue(c.Key, out PluginRecord now) ? now : null, mine, own)).Where(c => c != null).ToList();
            FindFollowers(creatures);
            if (mine != null)
                creatures.AddRange(mine.Records(CreatureRecord.Type).Where(r => mine.IsNew(r.Id)).Select(r => DescribeOwn(mine, own, r, creatures)).Where(c => c != null).ToList());
            return creatures.OrderBy(c => c.Now.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(c => c.Now.Level).ThenBy(c => c.InsideName, StringComparer.Ordinal).ToList();
        }

        private void ReadPlugin(string plugin)
        {
            PluginFile file = PluginFile.Read(Path.Combine(_game.DataFolder, plugin), Types, false);
            // What the main game has is looked up by number, and those only hold if it's the first master, as it is in every normal plugin.
            if (file.Records(CreatureRecord.Type).Any() && !(file.Masters.FirstOrDefault() ?? plugin).Equals(Game, StringComparison.OrdinalIgnoreCase))
                throw new CreaturesException("This plugin doesn't build on the main game.");
            foreach (PluginRecord record in file.Records(Weapon))
            {
                byte[] data = record.Find("DNAM")?.Data;
                if (data != null && data.Length >= WeaponDamageAt + 2)
                    _weapons[file.KeyOf(plugin, record.Id)] = BitConverter.ToUInt16(data, WeaponDamageAt);
            }
            foreach (PluginRecord record in file.Records(CreatureRecord.Race))
                _races[file.KeyOf(plugin, record.Id)] = new FoundRecord { Plugin = plugin, File = file, Record = record };
            foreach (PluginRecord record in file.Records(CreatureRecord.Type).Where(CreatureRecord.IsWhole))
                _creatures[file.KeyOf(plugin, record.Id)] = new FoundRecord { Plugin = plugin, File = file, Record = record };
        }

        /// <summary>The one that a creature takes something from, which may be itself. Null if the game picks one from a list each time.</summary>
        private FoundRecord Holder(FoundRecord creature, Shares what)
        {
            for (int i = 0; i < 20 && creature != null; i++) // In a damaged mod they could go round in a circle.
            {
                uint from = CreatureRecord.TakenFrom(creature.Record, what);
                if (from == 0)
                    return creature;
                creature = _creatures.TryGetValue(creature.File.KeyOf(creature.Plugin, from), out FoundRecord next) ? next : null;
            }
            return null;
        }

        private FoundRecord RaceOf(FoundRecord creature)
        {
            FoundRecord holder = Holder(creature, Shares.Looks);
            uint id = holder == null ? 0 : CreatureRecord.NumberAt(holder.Record.Find("RNAM"), 0);
            return id != 0 && _races.TryGetValue(holder.File.KeyOf(holder.Plugin, id), out FoundRecord race) ? race : null;
        }

        private static string KindOf(FoundRecord race)
        {
            var words = new HashSet<string>(CreatureRecord.NumbersIn(race.Record.Find("KWDA")).Select(id => race.File.KeyOf(race.Plugin, id)));
            return Kinds.Where(k => words.Contains(MainKey(k.Key))).Select(k => k.Value).FirstOrDefault();
        }

        private static string MainKey(uint id)
        {
            return Game.ToLowerInvariant() + "|" + id.ToString("X6");
        }

        private static byte[] NameIn(FoundRecord creature, Func<string, TextTable> texts)
        {
            byte[] name = CreatureRecord.NameOf(creature.Record)?.Data;
            return name == null || !creature.File.IsLocalized || name.Length != 4 ? name : texts(creature.Plugin).Find(BitConverter.ToUInt32(name, 0), ".strings");
        }

        /// <summary>What the player meets: a creature's own numbers, on top of what its race has.</summary>
        /// <param name="named">Where its name is.</param>
        private CreatureValues Read(FoundRecord creature, FoundRecord race, FoundRecord named)
        {
            int Total(uint id) => (int)Math.Round(CreatureRecord.Number(creature.Record, id) + FromRace(race, id));
            return new CreatureValues
            {
                Name = PluginText.Decode(NameIn(named, TextsOf) ?? new byte[1]),
                Health = Total(CreatureRecord.Health),
                Damage = Fists(race) == null ? (int?)null : Total(CreatureRecord.Damage),
                Resistance = Total(CreatureRecord.Resistance),
                EnergyResistance = Total(CreatureRecord.EnergyResistance),
                Level = CreatureRecord.Level(creature.Record)
            };
        }

        private float FromRace(FoundRecord race, uint id)
        {
            // The main game always comes first in the list of masters, so its numbers are the same everywhere.
            return CreatureRecord.Number(race.Record, id) + (id == CreatureRecord.Damage ? Fists(race) ?? 0 : 0);
        }

        /// <summary>The damage of the claws, teeth or fists that a race has, or null if it has none.</summary>
        private int? Fists(FoundRecord race)
        {
            uint id = CreatureRecord.NumberAt(race.Record.Find("UNWP"), 0);
            return id != 0 && _weapons.TryGetValue(race.File.KeyOf(race.Plugin, id), out int damage) ? damage : (int?)null;
        }

        /// <summary>Null for one that isn't for this: people, quest characters, and those without numbers of their own.</summary>
        /// <param name="now">The user's version, or null.</param>
        private Creature Describe(string key, FoundRecord found, PluginRecord now, PluginFile mine, string own)
        {
            FoundRecord race = RaceOf(found), named = Holder(found, Shares.Name);
            string kind = race == null ? null : KindOf(race);
            if (kind == null || named == null || CreatureRecord.TakenFrom(found.Record, Shares.Numbers) != 0 || !CreatureRecord.HasNumbers(found.Record) || CreatureRecord.IsSomebody(named.Record)
                || CreatureRecord.NameOf(named.Record) == null)
                return null;
            CreatureValues before = Read(found, race, named);
            if (before.Name.Trim() == "" || before.Health < 1)
                return null;
            string inside = ItemRecord.InsideName(found.Record);
            FoundRecord mineNow = now == null ? null : new FoundRecord { Plugin = own, File = mine, Record = now };
            return new Creature
            {
                Key = key,
                InsideName = inside,
                Kind = kind,
                Before = before,
                Now = now == null ? before : Read(mineNow, race, Named(mineNow)),
                GrowsWithPlayer = CreatureRecord.GrowsWithPlayer(found.Record),
                IsChanged = now != null,
                IsPainted = now != null && CreatureSkin.MadeFor(mine, now).Count > 0,
                From = found.Plugin,
                FromName = PluginNames.Describe(found.Plugin),
                IsUsual = !Unusual.IsMatch(inside)
            };
        }

        /// <summary>Where the user's version of a creature has its name: in itself, or in one from the game.</summary>
        private FoundRecord Named(FoundRecord mine)
        {
            return CreatureRecord.TakenFrom(mine.Record, Shares.Name) == 0 ? mine : Holder(mine, Shares.Name) ?? mine;
        }

        private Creature DescribeOwn(PluginFile mine, string own, PluginRecord record, List<Creature> others)
        {
            var found = new FoundRecord { Plugin = own, File = mine, Record = record };
            FoundRecord race = RaceOf(found);
            Match name = OwnName.Match(ItemRecord.InsideName(record));
            Creature original = name.Success ? others.FirstOrDefault(o => o.InsideName.Equals(name.Groups[1].Value, StringComparison.OrdinalIgnoreCase)) : null;
            if (race == null || !CreatureRecord.IsWhole(record))
                return null;
            CreatureValues now = Read(found, race, Named(found));
            return new Creature
            {
                Key = mine.KeyOf(own, record.Id),
                InsideName = ItemRecord.InsideName(record),
                Kind = KindOf(race) ?? "Monster",
                Before = original?.Before ?? now,
                Now = now,
                GrowsWithPlayer = CreatureRecord.GrowsWithPlayer(record),
                IsChanged = true,
                IsPainted = CreatureSkin.MadeFor(mine, record).Count > 0,
                From = own,
                FromName = "Made by you",
                IsOwn = true,
                CopyOf = original?.Before.Name,
                IsUsual = true
            };
        }

        /// <summary>Says for each creature which others take their numbers from it.</summary>
        private void FindFollowers(List<Creature> creatures)
        {
            var names = new Dictionary<string, HashSet<string>>();
            foreach (FoundRecord follower in _creatures.Values.Where(c => CreatureRecord.TakenFrom(c.Record, Shares.Numbers) != 0 && !Unusual.IsMatch(ItemRecord.InsideName(c.Record))))
            {
                FoundRecord holder = Holder(follower, Shares.Numbers), named = Holder(follower, Shares.Name);
                byte[] name = holder == null || named == null ? null : NameIn(named, TextsOf);
                if (name == null)
                    continue;
                string key = holder.File.KeyOf(holder.Plugin, holder.Record.Id);
                if (!names.TryGetValue(key, out HashSet<string> all))
                    names[key] = all = new HashSet<string>();
                all.Add(PluginText.Decode(name).Trim());
            }
            foreach (Creature creature in creatures.Where(c => names.ContainsKey(c.Key)))
                creature.AlsoFor = names[creature.Key].Where(n => n != "" && n != creature.Before.Name).OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToArray();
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
            for (int i = 1; ; i++)
            {
                string name = (stem == "" ? "" : stem + " - ") + "Creatures" + (i == 1 ? "" : " " + i) + ".esp", inGame = Path.Combine(_game.DataFolder, name);
                if (!File.Exists(Path.Combine(_folder, name)) && (!File.Exists(inGame) || IsOurs(inGame)))
                    return Path.Combine(_folder, name);
            }
        }

        /// <summary>Every plugin in the project counts, as anybody who uses the mod needs what any of them builds on.</summary>
        private void FindMasters()
        {
            _masters = new List<string>();
            foreach (string path in Directory.Exists(_folder) ? Directory.GetFiles(_folder, "*.esp") : new string[0])
            {
                try
                {
                    List<string> masters = PluginFile.Read(path, new string[0], false).Masters;
                    if (masters.Count > _masters.Count)
                        _masters = masters;
                }
                catch (Exception ex) when (ex is EasyEditsException || ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Then the rest decides.
                }
            }
        }

        // ---------------------------------------------------------------- changing

        public string Check(CreatureValues values)
        {
            return string.IsNullOrWhiteSpace(values.Name) ? "Please type a name."
                : values.Name.Length > CreatureValues.LongestName ? "Please choose a shorter name."
                : values.Name.Any(char.IsControl) || !PluginText.CanEncode(values.Name, _game.Language) ? "The game can't show one of the letters in that name. Please use ordinary ones."
                : values.Health < 1 || values.Health > CreatureValues.MostHealth ? "Health goes from 1 to " + CreatureValues.MostHealth.ToString("N0") + "."
                : (values.Damage ?? 0) < 0 || (values.Damage ?? 0) > CreatureValues.MostNumber ? "Damage goes from 0 to " + CreatureValues.MostNumber.ToString("N0") + "."
                : new[] { values.Resistance, values.EnergyResistance }.Any(n => n < 0 || n > CreatureValues.MostNumber) ? "Protection goes from 0 to " + CreatureValues.MostNumber.ToString("N0") + "."
                : values.Level < 1 || values.Level > CreatureValues.MostLevel ? "Level goes from 1 to " + CreatureValues.MostLevel.ToString("N0") + "." : null;
        }

        private void CheckAll(CreatureValues values)
        {
            string problem = Check(values);
            if (problem != null)
                throw new CreaturesException(problem);
        }

        public void Save(Creature creature, CreatureValues values)
        {
            CheckAll(values);
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            PluginRecord record = TakeIn(mine, path, creature);
            Change(mine, Path.GetFileName(path) ?? "", record, creature.Now, values);
            Finish(mine, path, creature, record, values);
        }

        /// <summary>The user's version of a creature. If there's none yet, it starts as a copy of the game's.</summary>
        private PluginRecord TakeIn(PluginFile mine, string path, Creature creature)
        {
            PluginRecord record = mine.Records(CreatureRecord.Type).FirstOrDefault(r => mine.KeyOf(Path.GetFileName(path) ?? "", r.Id) == creature.Key);
            if (record != null)
                return record;
            FoundRecord game = InGame(creature.Key);
            AddMasters(mine, Needs(game));
            mine.GroupFor(CreatureRecord.Type).Records.Add(record = CopyOf(game));
            return record;
        }

        /// <summary>Writes it, unless there's nothing different about it any more. Then it goes.</summary>
        private void Finish(PluginFile mine, string path, Creature creature, PluginRecord record, CreatureValues values)
        {
            bool isBack = !creature.IsOwn && values.IsSame(creature.Before) && IsSame(record, CopyOf(InGame(creature.Key)));
            if (isBack)
                TakeOut(mine, r => r == record);
            Write(mine, path ?? NewPath(), creature.Key, values);
            creature.Now = values;
            creature.IsPainted = !isBack && CreatureSkin.MadeFor(mine, record).Count > 0;
            creature.IsChanged = !isBack;
        }

        /// <summary>True if everything apart from what the user can type is the same. Another tool may have changed something else in it, and that has to stay.</summary>
        private static bool IsSame(PluginRecord mine, PluginRecord game)
        {
            List<PluginField> one = mine.Fields.Where(f => !CreatureRecord.IsTyped(f)).ToList(), other = game.Fields.Where(f => !CreatureRecord.IsTyped(f)).ToList();
            return one.Count == other.Count && one.Zip(other, (a, b) => a.Type == b.Type && a.Data.SequenceEqual(b.Data)).All(s => s);
        }

        private FoundRecord InGame(string key)
        {
            return key != null && _creatures.TryGetValue(key, out FoundRecord found) ? found : throw new CreaturesException("That one isn't in the game any more.");
        }

        /// <summary>Changes only what is different, so that everything else stays exactly as it was.</summary>
        private void Change(PluginFile mine, string own, PluginRecord record, CreatureValues before, CreatureValues values)
        {
            var found = new FoundRecord { Plugin = own, File = mine, Record = record };
            FoundRecord race = RaceOf(found) ?? throw new CreaturesException("Its kind isn't in the game any more.");
            if (values.Name != before.Name)
            {
                byte[] name = PluginText.Encode(values.Name, _game.Language);
                if (CreatureRecord.TakenFrom(record, Shares.Name) != 0)
                    CreatureRecord.OwnName(record, Named(found).Record, name);
                else
                    CreatureRecord.SetName(record, name);
            }
            void Set(uint id, int old, int now)
            {
                if (now != old)
                    CreatureRecord.SetNumber(record, id, now - FromRace(race, id));
            }
            Set(CreatureRecord.Health, before.Health, values.Health);
            Set(CreatureRecord.Damage, before.Damage ?? 0, values.Damage ?? before.Damage ?? 0);
            Set(CreatureRecord.Resistance, before.Resistance, values.Resistance);
            Set(CreatureRecord.EnergyResistance, before.EnergyResistance, values.EnergyResistance);
            if (values.Level != before.Level)
                CreatureRecord.SetLevel(record, values.Level);
        }

        public Creature MakeOwn(Creature original, CreatureValues values)
        {
            CheckAll(values);
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            FoundRecord game = InGame(original.IsOwn ? KeyOfOriginal(original) : original.Key);
            AddMasters(mine, Needs(game));
            PluginRecord record = CopyOf(game);
            record.Id = mine.TakeNewId();
            string inside = Stem() + "_" + (record.Id & 0xFFF).ToString("X3") + "_" + ItemRecord.InsideName(game.Record);
            ItemRecord.SetInsideName(record, inside);
            FoundRecord race = RaceOf(game), named = Holder(game, Shares.Name);
            Change(mine, Path.GetFileName(path) ?? "", record, Read(game, race, named), values);
            mine.GroupFor(CreatureRecord.Type).Records.Add(record);
            path = path ?? NewPath();
            string key = mine.KeyOf(Path.GetFileName(path), record.Id);
            Write(mine, path, key, values);
            return new Creature
            {
                Key = key, InsideName = inside, Kind = original.Kind, Before = original.Before, Now = values, GrowsWithPlayer = original.GrowsWithPlayer, IsChanged = true, IsOwn = true,
                CopyOf = original.IsOwn ? original.CopyOf : original.Before.Name, From = Path.GetFileName(path), FromName = "Made by you", IsUsual = true
            };
        }

        private string Stem()
        {
            string stem = new string(_name.Where(c => c < 128 && char.IsLetterOrDigit(c)).Take(30).ToArray());
            return stem == "" ? "ModTether" : stem;
        }

        /// <summary>For one that the user made: what it was copied from, or null if that's not known.</summary>
        private string KeyOfOriginal(Creature own)
        {
            Match name = OwnName.Match(own.InsideName);
            return !name.Success ? null : _creatures.Where(c => ItemRecord.InsideName(c.Value.Record).Equals(name.Groups[1].Value, StringComparison.OrdinalIgnoreCase)).Select(c => c.Key).FirstOrDefault();
        }

        /// <summary>A copy for the user's plugin. That has no text files, so the texts themselves go in.</summary>
        private PluginRecord CopyOf(FoundRecord found)
        {
            PluginRecord copy = found.Record.Copy();
            if (found.File.IsLocalized)
            {
                foreach (PluginField field in copy.Fields.Where(f => (f.Type == "FULL" || f.Type == "SHRT" || f.Type == "ATTX" || f.Type == "DESC") && f.Data.Length == 4))
                    field.Data = TextsOf(found.Plugin).Find(BitConverter.ToUInt32(field.Data, 0), field.Type == "DESC" ? ".dlstrings" : ".strings") ?? new byte[1];
            }
            return copy;
        }

        public void Undo(Creature creature)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn();
            PluginRecord record = mine?.Records(CreatureRecord.Type).FirstOrDefault(r => mine.KeyOf(Path.GetFileName(path), r.Id) == creature.Key);
            if (record != null)
            {
                HashSet<uint> made = CreatureSkin.MadeFor(mine, record);
                TakeOut(mine, r => r == record || made.Contains(r.Id));
                Write(mine, path, null, null);
            }
            creature.Now = creature.Before;
            creature.IsChanged = creature.IsPainted = false;
        }

        private static void TakeOut(PluginFile mine, Func<PluginRecord, bool> isGone)
        {
            foreach (PluginGroup group in mine.Groups.Where(g => g.Records != null).ToList())
            {
                group.Records.RemoveAll(r => isGone(r));
                if (group.Records.Count == 0)
                    mine.Groups.Remove(group);
            }
        }

        // ---------------------------------------------------------------- add-ons

        public string WhyNotHere(Creature creature)
        {
            return _creatures.TryGetValue(creature.Key, out FoundRecord found) ? Clash(_masters, Needs(found)) : null;
        }

        /// <summary>The plugins that a copy of something builds on.</summary>
        private static List<string> Needs(FoundRecord record)
        {
            return record.File.Masters.Concat(new[] { record.Plugin }).ToList();
        }

        /// <summary>Why something can't go in the project, or null. It can only build on a longer list of the same plugins, which is the main game and one add-on.</summary>
        private static string Clash(List<string> has, List<string> needed)
        {
            int same = Math.Min(has.Count, needed.Count);
            return has.Take(same).SequenceEqual(needed.Take(same), StringComparer.OrdinalIgnoreCase) ? null
                : "this project is for " + PluginNames.Describe(has.Last()) + ", and this one is from " + PluginNames.Describe(needed.Last()) + ". Each add-on has a project of its own.";
        }

        private void AddMasters(PluginFile mine, List<string> needed)
        {
            string clash = Clash(_masters, needed) ?? Clash(mine.Masters, needed);
            if (clash != null)
                throw new CreaturesException(char.ToUpperInvariant(clash[0]) + clash.Substring(1));
            if (needed.Count <= mine.Masters.Count)
                return;
            // Numbers of new things start with how many masters there are, so those move along. That's only safe for the ones made here.
            List<PluginRecord> all = OwnTypes.SelectMany(mine.Records).ToList();
            var made = new HashSet<uint>(mine.Records(CreatureRecord.Type).SelectMany(r => CreatureSkin.MadeFor(mine, r)));
            if (mine.Groups.Any(g => g.Records == null) || all.Where(r => mine.IsNew(r.Id)).Any(r => r.Type == CreatureRecord.Type ? !OwnName.IsMatch(ItemRecord.InsideName(r)) : !made.Contains(r.Id)))
                throw new CreaturesException("Something new was added to this plugin with another tool, so things from " + PluginNames.Describe(needed.Last()) + " can't be added to it here. Make another project for those.");
            uint first = (uint)needed.Count << 24;
            foreach (PluginRecord record in all.Where(r => mine.IsNew(r.Id) || CreatureSkin.MadeFor(mine, r).Count > 0).ToList())
                CreatureSkin.Renumber(record, id => made.Contains(id) ? first | (id & 0xFFFFFF) : id);
            foreach (PluginRecord record in all.Where(r => mine.IsNew(r.Id)).ToList())
                record.Id = first | (record.Id & 0xFFFFFF);
            mine.Masters = needed;
        }

        // ---------------------------------------------------------------- colours

        public List<ItemModel> FindModels(Creature creature)
        {
            FoundRecord game = InGame(creature.IsOwn ? KeyOfOriginal(creature) : creature.Key);
            if (CreatureRecord.TakenFrom(game.Record, Shares.Looks) != 0)
                throw new CreaturesException("It takes its looks from " + LooksLike(game) + ", so it can't have colours of its own here.");
            return CreatureSkin.FindModels(PluginsOf(game), RaceOf(game));
        }

        private string LooksLike(FoundRecord creature)
        {
            FoundRecord other = Holder(creature, Shares.Looks), named = other == null ? null : Holder(other, Shares.Name);
            byte[] name = named == null ? null : NameIn(named, TextsOf);
            return name == null ? "another one" : PluginText.Decode(name) + " (" + ItemRecord.InsideName(other.Record) + ")";
        }

        private ItemPlugins PluginsOf(FoundRecord creature)
        {
            return new ItemPlugins(creature, LookFile, TextsOf);
        }

        private PluginFile LookFile(string plugin)
        {
            if (!_lookFiles.TryGetValue(plugin, out PluginFile file))
                _lookFiles[plugin] = file = PluginFile.Read(Path.Combine(_game.DataFolder, plugin), CreatureSkin.Types, false);
            return file;
        }

        private TextTable TextsOf(string plugin)
        {
            if (!_texts.TryGetValue(plugin, out TextTable texts))
                _texts[plugin] = texts = new TextTable(_game, plugin);
            return texts;
        }

        public string LookName(Creature creature)
        {
            return creature.IsOwn ? creature.InsideName : Stem() + "_" + new string(creature.InsideName.Where(c => c < 128 && (char.IsLetterOrDigit(c) || c == '_')).ToArray());
        }

        public void SetMaterials(Creature creature, Dictionary<string, ItemMaterial> materials)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn() ?? NewOwn();
            PluginRecord record = TakeIn(mine, path, creature);
            FoundRecord game = InGame(creature.IsOwn ? KeyOfOriginal(creature) : creature.Key);
            PutBackLooks(mine, record, game);
            CreatureSkin.SetMaterials(PluginsOf(game), RaceOf(game), new OwnItem(mine) { Record = record, InsideName = LookName(creature), Name = creature.Now.Name, Language = _game.Language }, materials, CopyOf);
            Finish(mine, path, creature, record, creature.Now);
        }

        public void TakeOffMaterials(Creature creature)
        {
            string path = FindOwn();
            PluginFile mine = ReadOwn();
            PluginRecord record = mine?.Records(CreatureRecord.Type).FirstOrDefault(r => mine.KeyOf(Path.GetFileName(path), r.Id) == creature.Key);
            if (record == null)
                return;
            PutBackLooks(mine, record, InGame(creature.IsOwn ? KeyOfOriginal(creature) : creature.Key));
            Finish(mine, path, creature, record, creature.Now);
        }

        private static void PutBackLooks(PluginFile mine, PluginRecord record, FoundRecord game)
        {
            HashSet<uint> made = CreatureSkin.MadeFor(mine, record);
            if (made.Count == 0)
                return;
            TakeOut(mine, r => made.Contains(r.Id));
            CreatureSkin.PutBack(record, game.Record);
        }

        // ---------------------------------------------------------------- writing

        /// <summary>
        /// Writes a new file beside the old one, reads that back to make sure it's right, and only then takes the old one's place. With nothing in it, the
        /// file goes.
        /// </summary>
        /// <param name="values">What the creature with this key should be like in the end.</param>
        private void Write(PluginFile file, string path, string key, CreatureValues values)
        {
            if (file.Groups.Count == 0)
            {
                File.Delete(path);
                FindMasters();
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string unfinished = path + ".unfinished";
            try
            {
                file.Write(unfinished);
                PluginFile back = PluginFile.Read(unfinished, OwnTypes, true);
                if (!back.Masters.SequenceEqual(file.Masters) || !back.Ids().SequenceEqual(file.Ids()) || (key != null && !(ReadBack(back, Path.GetFileName(path), key)?.IsSame(values) ?? false)))
                    throw new CreaturesException("The plugin didn't come out right, so your last change wasn't saved. What you had before is still there.");
                File.Delete(path);
                File.Move(unfinished, path);
            }
            finally
            {
                File.Delete(unfinished);
            }
            FindMasters();
        }

        private CreatureValues ReadBack(PluginFile file, string own, string key)
        {
            PluginRecord mine = file.Records(CreatureRecord.Type).FirstOrDefault(r => file.KeyOf(own, r.Id) == key);
            FoundRecord found = mine != null ? new FoundRecord { Plugin = own, File = file, Record = mine } : _creatures.TryGetValue(key, out FoundRecord game) ? game : null;
            FoundRecord race = found == null ? null : RaceOf(found);
            return race == null ? null : Read(found, race, Named(found));
        }
    }
}
