using System;
using System.Collections.Generic;
using System.Linq;
using ModTether.Core.EasyEdits;
using ModTether.Core.ItemLooks;

namespace ModTether.Core.Explosions
{
    internal class ExplosionsEngine : IExplosions
    {
        private const string Weapon = "WEAP", Ammo = "AMMO", Shot = "PROJ", Blast = "EXPL", Part = "OMOD";
        // Places in the fields, from the source code of FO4Edit, and checked against the game's own files.
        private const int WeaponShotAt = 29, WeaponAmmoAt = 0, AmmoShotAt = 0; // A weapon's shot is in FNAM, and its ammo in DNAM.
        private const int ShotFlagsAt = 0, ShotBlastAt = 32, ShotWeaponAt = 60; // In DNAM. The last is what you get back when you pick up a mine.
        private const int WhenShotAt = 8; // In DSTD: what a grenade or mine does when somebody shoots it.
        private const int DamageAt = 28, FullAt = 32, ReachAt = 36, SmallestBlast = 40; // In DATA.
        private const ushort OldestVersion = 97; // Before that, they were kept in another way. Only things that players never see are still like that.
        private const ushort Explodes = 2; // Some shots do have an explosion, but this says that it isn't used.
        private const ushort FiresProperty = 80; // Which property of a weapon a part changes to make it fire something else.

        private readonly Dictionary<string, FoundRecord> _weapons = new Dictionary<string, FoundRecord>();
        private readonly Dictionary<string, string> _ammo = new Dictionary<string, string>(); // The shot of each kind of ammo.
        // Every version of them, as the last one may be from a plugin that the user's one can't build on.
        private readonly Dictionary<string, List<FoundRecord>> _shots = new Dictionary<string, List<FoundRecord>>(), _blasts = new Dictionary<string, List<FoundRecord>>();
        private readonly Dictionary<string, PartInfo> _parts = new Dictionary<string, PartInfo>();
        private Func<string, TextTable> _texts;

        /// <summary>A part that changes what a weapon fires.</summary>
        private class PartInfo
        {
            public string Name;
            public HashSet<string> Fits; // The keywords of the weapons that it goes on.
            public string Shot;
        }

        public IReadOnlyList<string> UsedTypes { get; } = new[] { Ammo, Shot, Blast, Part };
        public IReadOnlyList<string> OwnTypes { get; } = new[] { Shot, Blast };

        // ---------------------------------------------------------------- reading

        public void Clear()
        {
            _weapons.Clear();
            _ammo.Clear();
            _shots.Clear();
            _blasts.Clear();
            _parts.Clear();
        }

        public void Read(string plugin, PluginFile file, Func<string, TextTable> texts)
        {
            _texts = texts;
            foreach (PluginRecord record in file.Records(Weapon))
                _weapons[file.KeyOf(plugin, record.Id)] = new FoundRecord { Plugin = plugin, File = file, Record = record };
            foreach (PluginRecord record in file.Records(Ammo))
                _ammo[file.KeyOf(plugin, record.Id)] = KeyAt(plugin, file, record.Find("DNAM"), AmmoShotAt);
            Keep(_shots, plugin, file, file.Records(Shot));
            Keep(_blasts, plugin, file, file.Records(Blast));
            foreach (PluginRecord record in file.Records(Part))
            {
                uint shot = PartRecord.RecordIn(record, FiresProperty);
                string key = file.KeyOf(plugin, record.Id);
                if (shot == 0)
                    _parts.Remove(key);
                else
                    _parts[key] = new PartInfo { Name = NameOf(plugin, file, record), Fits = KeysIn(plugin, file, record.Find("MNAM")), Shot = file.KeyOf(plugin, shot) };
            }
        }

        private static void Keep(Dictionary<string, List<FoundRecord>> all, string plugin, PluginFile file, IEnumerable<PluginRecord> records)
        {
            foreach (PluginRecord record in records)
            {
                string key = file.KeyOf(plugin, record.Id);
                if (!all.TryGetValue(key, out List<FoundRecord> versions))
                    all[key] = versions = new List<FoundRecord>();
                versions.Add(new FoundRecord { Plugin = plugin, File = file, Record = record });
            }
        }

        private string NameOf(string plugin, PluginFile file, PluginRecord record)
        {
            byte[] name = record.Find("FULL")?.Data;
            if (name != null && file.IsLocalized && name.Length == 4)
                name = _texts(plugin).Find(BitConverter.ToUInt32(name, 0), ".strings");
            return name == null ? "" : PluginText.Decode(name);
        }

        private static uint NumberAt(PluginField field, int at)
        {
            return field == null || field.Data.Length < at + 4 ? 0 : BitConverter.ToUInt32(field.Data, at);
        }

        /// <summary>The key of what a field has the number of, or null.</summary>
        private static string KeyAt(string plugin, PluginFile file, PluginField field, int at)
        {
            uint id = NumberAt(field, at);
            return id == 0 ? null : file.KeyOf(plugin, id);
        }

        private static HashSet<string> KeysIn(string plugin, PluginFile file, PluginField field)
        {
            return new HashSet<string>(field == null ? new string[0] : Enumerable.Range(0, field.Data.Length / 4).Select(i => file.KeyOf(plugin, NumberAt(field, i * 4))));
        }

        // ---------------------------------------------------------------- finding

        public Explosion Find(FoundRecord weapon, FoundPlugin mine)
        {
            string shot = KeyAt(weapon.Plugin, weapon.File, weapon.Record.Find("FNAM"), WeaponShotAt);
            if (shot == null)
            {
                string ammo = KeyAt(weapon.Plugin, weapon.File, weapon.Record.Find("DNAM"), WeaponAmmoAt);
                if (ammo == null || !_ammo.TryGetValue(ammo, out shot))
                    return null;
            }
            return shot == null ? null : FromShot(shot, mine);
        }

        private Explosion FromShot(string key, FoundPlugin mine)
        {
            Explosion explosion = AnyFromShot(key, mine);
            return explosion?.Values == null ? null : explosion;
        }

        /// <summary>Also one that does no damage by itself. Some let go of smaller bombs that do.</summary>
        private Explosion AnyFromShot(string key, FoundPlugin mine)
        {
            FoundRecord shot = Find(Shot, _shots, key, mine);
            PluginField data = shot?.Record.Find("DNAM");
            if (data == null || data.Data.Length < ShotBlastAt + 4 || (BitConverter.ToUInt16(data.Data, ShotFlagsAt) & Explodes) == 0)
                return null;
            string blast = KeyAt(shot.Plugin, shot.File, data, ShotBlastAt);
            FoundRecord record = blast == null ? null : Find(Blast, _blasts, blast, mine);
            return record == null ? null : new Explosion { Values = Read(record.Record), Key = blast, ShotKey = key, Shot = shot, Record = record };
        }

        private static FoundRecord Find(string type, Dictionary<string, List<FoundRecord>> all, string key, FoundPlugin mine)
        {
            PluginRecord own = mine?.File.Records(type).FirstOrDefault(r => mine.File.KeyOf(mine.Name, r.Id) == key);
            return own != null ? new FoundRecord { Plugin = mine.Name, File = mine.File, Record = own } : all.TryGetValue(key, out List<FoundRecord> versions) ? versions.Last() : null;
        }

        /// <summary>Null if it does no damage by itself, or can't be read.</summary>
        private static ItemBlast Read(PluginRecord record)
        {
            byte[] data = record.Find("DATA")?.Data;
            if (data == null || data.Length < SmallestBlast || record.Version < OldestVersion)
                return null;
            float damage = BitConverter.ToSingle(data, DamageAt);
            return !(damage >= 1 && damage <= ItemValues.MostDamage) ? null
                : new ItemBlast { Damage = (int)Math.Round(damage), Full = BitConverter.ToSingle(data, FullAt), Reach = BitConverter.ToSingle(data, ReachAt) };
        }

        public Dictionary<string, string> UsersOf(string explosion)
        {
            return _weapons.Where(w => Find(w.Value, null)?.Key == explosion).ToDictionary(w => w.Key, w => ItemRecord.InsideName(w.Value.Record));
        }

        public List<KeyValuePair<string, string>> PartsFor(FoundRecord weapon)
        {
            HashSet<string> words = KeysIn(weapon.Plugin, weapon.File, weapon.Record.Find("KWDA"));
            return _parts.Values.Where(p => p.Name != "" && p.Fits.Overlaps(words)).Select(p => new KeyValuePair<string, string>(p.Name, AnyFromShot(p.Shot, null)?.Key))
                .Where(p => p.Value != null).Distinct().ToList();
        }

        public FoundRecord Latest(string explosion)
        {
            return _blasts.TryGetValue(explosion, out List<FoundRecord> versions) ? versions.Last() : null;
        }

        // ---------------------------------------------------------------- changing

        public PluginRecord CopyOf(FoundRecord record)
        {
            PluginRecord copy = record.Record.Copy();
            if (!record.File.IsLocalized)
                return copy;
            // The user's plugin has no text files, so the texts themselves go in.
            foreach (PluginField name in copy.Fields.Where(f => f.Type == "FULL" && f.Data.Length == 4))
                name.Data = _texts(record.Plugin).Find(BitConverter.ToUInt32(name.Data, 0), ".strings") ?? new byte[1];
            return copy;
        }

        public ExplosionCopy Copy(Explosion explosion, Func<FoundRecord, bool> fits)
        {
            FoundRecord shot = Pick(_shots, explosion.ShotKey, fits), record = Pick(_blasts, explosion.Key, fits);
            return new ExplosionCopy { Shot = CopyOf(shot), Record = CopyOf(record), From = new[] { shot, record } };
        }

        private static FoundRecord Pick(Dictionary<string, List<FoundRecord>> all, string key, Func<FoundRecord, bool> fits)
        {
            return (all.TryGetValue(key, out List<FoundRecord> versions) ? versions.LastOrDefault(fits) : null)
                ?? throw new EasyEditsException("Its explosion is from another add-on than this project is for, so it can't be copied here.");
        }

        public void Add(ExplosionCopy copy, PluginFile mine, PluginRecord weapon, uint copiedFrom, byte[] name, ItemBlast values)
        {
            PluginField fires = weapon.Find("FNAM"), data = copy.Shot.Find("DNAM");
            if (fires == null || fires.Data.Length < WeaponShotAt + 4)
                throw new EasyEditsException("This one can't have an explosion of its own.");
            string inside = ItemRecord.InsideName(weapon);
            uint before = copy.Record.Id;
            copy.Record.Id = mine.TakeNewId();
            ItemRecord.SetInsideName(copy.Record, inside + "_Explosion");
            Change(copy.Record, values);
            copy.Shot.Id = mine.TakeNewId();
            ItemRecord.SetInsideName(copy.Shot, inside + "_Shot");
            data.Data = Put(data.Data, ShotBlastAt, copy.Record.Id);
            if (NumberAt(data, ShotWeaponAt) == copiedFrom)
                data.Data = Put(data.Data, ShotWeaponAt, weapon.Id);
            foreach (PluginField field in copy.Shot.Fields.Where(f => f.Type == "DSTD" && NumberAt(f, WhenShotAt) == before))
                field.Data = Put(field.Data, WhenShotAt, copy.Record.Id);
            PluginField full = copy.Shot.Find("FULL"); // What it says when you look at a mine on the ground.
            if (full != null)
                full.Data = name;
            fires.Data = Put(fires.Data, WeaponShotAt, copy.Shot.Id);
            mine.GroupFor(Blast).Records.Add(copy.Record);
            mine.GroupFor(Shot).Records.Add(copy.Shot);
        }

        public void Change(PluginRecord explosion, ItemBlast values)
        {
            ItemBlast before = Read(explosion);
            PluginField data = explosion.Find("DATA");
            // Only what is different, so that the rest stays exactly as it was.
            if (values.Damage != before.Damage)
                data.Data = Put(data.Data, DamageAt, (float)values.Damage);
            if (values.Full != before.Full)
                data.Data = Put(data.Data, FullAt, values.Full);
            if (values.Reach != before.Reach)
                data.Data = Put(data.Data, ReachAt, values.Reach);
        }

        /// <summary>A copy with a number in it changed. The old one may be shared with the record it was copied from.</summary>
        private static byte[] Put(byte[] data, int at, uint number)
        {
            return PutBytes(data, at, BitConverter.GetBytes(number));
        }

        private static byte[] Put(byte[] data, int at, float number)
        {
            return PutBytes(data, at, BitConverter.GetBytes(number));
        }

        private static byte[] PutBytes(byte[] data, int at, byte[] number)
        {
            data = (byte[])data.Clone();
            number.CopyTo(data, at);
            return data;
        }

        // ---------------------------------------------------------------- the user's own

        public HashSet<uint> MadeFor(PluginFile mine, PluginRecord weapon)
        {
            var made = new HashSet<uint>();
            if (weapon.Type != Weapon)
                return made;
            uint id = NumberAt(weapon.Find("FNAM"), WeaponShotAt);
            PluginRecord shot = id != 0 && mine.IsNew(id) ? mine.Records(Shot).FirstOrDefault(r => r.Id == id) : null;
            if (shot == null)
                return made;
            made.Add(id);
            uint blast = NumberAt(shot.Find("DNAM"), ShotBlastAt);
            if (blast != 0 && mine.IsNew(blast))
                made.Add(blast);
            return made;
        }

        public void Renumber(PluginRecord record, Func<uint, uint> change)
        {
            foreach (PluginField field in record.Fields)
            {
                int[] places = record.Type == Weapon && field.Type == "FNAM" ? new[] { WeaponShotAt }
                    : record.Type == Shot && field.Type == "DNAM" ? new[] { ShotBlastAt, ShotWeaponAt } : record.Type == Shot && field.Type == "DSTD" ? new[] { WhenShotAt } : new int[0];
                foreach (int at in places.Where(p => NumberAt(field, p) != 0))
                    field.Data = Put(field.Data, at, change(NumberAt(field, at)));
            }
        }
    }
}
