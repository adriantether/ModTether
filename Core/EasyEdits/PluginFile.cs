using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace ModTether.Core.EasyEdits
{
    /// <summary>A piece of a record: four letters that say what it is, and what's in it.</summary>
    internal class PluginField
    {
        public string Type;
        public byte[] Data;

        public PluginField(string type, byte[] data)
        {
            Type = type;
            Data = data;
        }
    }

    /// <summary>One thing in a plugin, such as a weapon.</summary>
    internal class PluginRecord
    {
        public const uint Compressed = 0x40000;

        public string Type;
        public uint Flags;
        /// <summary>The first two digits say which plugin it was made in: its place in the list of masters, or past the end for this plugin itself.</summary>
        public uint Id;
        public ushort Version;
        public List<PluginField> Fields;

        public PluginField Find(string type)
        {
            return Fields.FirstOrDefault(f => f.Type == type);
        }

        /// <summary>The fields are new, but what's in them is shared until one of them is given something else.</summary>
        public PluginRecord Copy()
        {
            return new PluginRecord { Type = Type, Flags = Flags, Id = Id, Version = Version, Fields = Fields.Select(f => new PluginField(f.Type, f.Data)).ToList() };
        }
    }

    /// <summary>Everything of one type. Types that nobody asked for are kept exactly as they were, and not looked into.</summary>
    internal class PluginGroup
    {
        public byte[] Header;
        public List<PluginRecord> Records; // Null if it's kept as it was.
        public byte[] Raw;

        public string Type
        {
            get { return Encoding.ASCII.GetString(Header, 8, 4); }
        }
    }

    /// <summary>
    /// Reads and writes Fallout 4 plugins: a TES4 record with the details, and then a group for each type of thing. It only looks into the types
    /// it's asked for, as the game's own plugin is hundreds of megabytes. The layout is from the source code of FO4Edit.
    /// </summary>
    internal class PluginFile
    {
        private const int HeaderSize = 24;
        private const uint LightFlag = 0x200, LocalizedFlag = 0x80;
        private const uint FirstNewId = 0x800, LastNewId = 0xFFF; // All that a light plugin has room for.
        public const ushort CurrentVersion = 131;

        public uint Flags = LightFlag; // A light plugin doesn't use up one of the 254 places for full ones.
        public ushort Version = CurrentVersion;
        public List<string> Masters = new List<string>();
        /// <summary>The TES4 record without the masters.</summary>
        public List<PluginField> Details = new List<PluginField>();
        public List<PluginGroup> Groups = new List<PluginGroup>();

        /// <summary>True if its texts are in files of their own, and it only has numbers for them.</summary>
        public bool IsLocalized
        {
            get { return (Flags & LocalizedFlag) != 0; }
        }

        public PluginGroup Group(string type)
        {
            return Groups.FirstOrDefault(g => g.Type == type);
        }

        /// <summary>The group for a type of thing. It's added if there's none yet.</summary>
        public PluginGroup GroupFor(string type)
        {
            PluginGroup group = Group(type);
            if (group == null)
                Groups.Add(group = NewGroup(type));
            return group;
        }

        /// <summary>All the records of a type that Read looked into. The game's own plugin has more than one group of weapons.</summary>
        public IEnumerable<PluginRecord> Records(string type)
        {
            return Groups.Where(g => g.Records != null && g.Type == type).SelectMany(g => g.Records);
        }

        /// <summary>The same thing has a different number in each plugin, so this goes by the plugin that it was made in.</summary>
        /// <param name="plugin">The file name of this one.</param>
        public string KeyOf(string plugin, uint id)
        {
            int master = (int)(id >> 24);
            return (master < Masters.Count ? Masters[master] : plugin).ToLowerInvariant() + "|" + (id & 0xFFFFFF).ToString("X6");
        }

        // ---------------------------------------------------------------- reading

        /// <param name="types">The types to look into.</param>
        /// <param name="keepRest">True to keep the others too, for writing it back. Not for the game's own plugins, as they are huge.</param>
        public static PluginFile Read(string path, ICollection<string> types, bool keepRest)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new BinaryReader(stream))
            {
                var file = new PluginFile();
                PluginRecord start = ReadRecord(reader, stream.Length);
                if (start.Type != "TES4")
                    throw Damaged();
                file.Flags = start.Flags;
                file.Version = start.Version;
                foreach (PluginField field in start.Fields)
                {
                    if (field.Type == "MAST")
                        file.Masters.Add(PluginText.Decode(field.Data));
                    else if (field.Type != "DATA") // One comes with each master, and says nothing.
                        file.Details.Add(field);
                }
                while (stream.Position < stream.Length)
                    file.ReadGroup(reader, types, keepRest);
                return file;
            }
        }

        private void ReadGroup(BinaryReader reader, ICollection<string> types, bool keepRest)
        {
            Stream stream = reader.BaseStream;
            long start = stream.Position;
            byte[] header = Take(reader, HeaderSize, stream.Length);
            long end = start + BitConverter.ToUInt32(header, 4);
            if (Encoding.ASCII.GetString(header, 0, 4) != "GRUP" || end < start + HeaderSize || end > stream.Length)
                throw Damaged();
            var group = new PluginGroup { Header = header };
            if (types.Contains(group.Type))
            {
                group.Records = new List<PluginRecord>();
                while (stream.Position < end)
                    group.Records.Add(ReadRecord(reader, end));
                Groups.Add(group);
            }
            else if (keepRest)
            {
                group.Raw = Take(reader, end - stream.Position, end);
                Groups.Add(group);
            }
            stream.Position = end;
        }

        private static PluginRecord ReadRecord(BinaryReader reader, long end)
        {
            byte[] header = Take(reader, HeaderSize, end);
            var record = new PluginRecord
            {
                Type = Encoding.ASCII.GetString(header, 0, 4),
                Flags = BitConverter.ToUInt32(header, 8),
                Id = BitConverter.ToUInt32(header, 12),
                Version = BitConverter.ToUInt16(header, 20)
            };
            byte[] data = Take(reader, BitConverter.ToUInt32(header, 4), end);
            if ((record.Flags & PluginRecord.Compressed) != 0)
            {
                data = Unpack(data);
                record.Flags &= ~PluginRecord.Compressed;
            }
            record.Fields = ReadFields(data);
            return record;
        }

        private static byte[] Unpack(byte[] data)
        {
            if (data.Length < 6)
                throw Damaged();
            var unpacked = new byte[Math.Min(BitConverter.ToUInt32(data, 0), 100000000)];
            using (var stream = new DeflateStream(new MemoryStream(data, 6, data.Length - 6), CompressionMode.Decompress))
            {
                for (int at = 0; at < unpacked.Length;)
                {
                    int read = stream.Read(unpacked, at, unpacked.Length - at);
                    if (read == 0)
                        throw Damaged();
                    at += read;
                }
            }
            return unpacked;
        }

        private static List<PluginField> ReadFields(byte[] data)
        {
            var fields = new List<PluginField>();
            long big = -1; // A field too long for its own size has a field in front of it with the real one.
            for (int at = 0; at < data.Length;)
            {
                if (at + 6 > data.Length)
                    throw Damaged();
                string type = Encoding.ASCII.GetString(data, at, 4);
                long size = big >= 0 ? big : BitConverter.ToUInt16(data, at + 4);
                big = -1;
                at += 6;
                if (at + size > data.Length)
                    throw Damaged();
                if (type == "XXXX" && size == 4)
                    big = BitConverter.ToUInt32(data, at);
                else
                    fields.Add(new PluginField(type, data.Skip(at).Take((int)size).ToArray()));
                at += (int)size;
            }
            return fields;
        }

        private static byte[] Take(BinaryReader reader, long size, long end)
        {
            if (size < 0 || size > int.MaxValue || reader.BaseStream.Position + size > end)
                throw Damaged();
            byte[] data = reader.ReadBytes((int)size);
            return data.Length == size ? data : throw Damaged();
        }

        private static EasyEditsException Damaged()
        {
            return new EasyEditsException("This plugin is damaged, or isn't one for Fallout 4.");
        }

        // ---------------------------------------------------------------- writing

        public void Write(string path)
        {
            using (var stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (var writer = new BinaryWriter(stream))
            {
                var fields = new List<PluginField>(Details);
                fields.RemoveAll(f => f.Type == "HEDR");
                fields.Insert(0, new PluginField("HEDR", BitConverter.GetBytes(1f).Concat(BitConverter.GetBytes(Groups.Sum(Count))).Concat(BitConverter.GetBytes(NextId())).ToArray()));
                // The masters go after who made it and what it is, and before anything else.
                int place = fields.FindLastIndex(f => f.Type == "HEDR" || f.Type == "CNAM" || f.Type == "SNAM") + 1;
                fields.InsertRange(place, Masters.SelectMany(m => new[] { new PluginField("MAST", PluginText.Encode(m)), new PluginField("DATA", new byte[8]) }));
                WriteRecord(writer, new PluginRecord { Type = "TES4", Flags = Flags, Version = Version, Fields = fields });
                foreach (PluginGroup group in Groups)
                {
                    byte[] inside = group.Raw ?? Join(group.Records);
                    writer.Write(group.Header, 0, 4);
                    writer.Write((uint)(HeaderSize + inside.Length));
                    writer.Write(group.Header, 8, HeaderSize - 8);
                    writer.Write(inside);
                }
            }
        }

        /// <summary>
        /// A number that no new thing in this plugin has had yet. One from something that was deleted isn't used again, as somebody's saved game
        /// may still have that in it.
        /// </summary>
        public uint TakeNewId()
        {
            uint next = NextId();
            if (next > LastNewId)
                throw new EasyEditsException("There's no room for more new things in this project. Make another project for this one.");
            _nextId = next + 1;
            return (uint)Masters.Count << 24 | next;
        }

        private uint? _nextId;

        private uint NextId()
        {
            if (_nextId != null)
                return _nextId.Value;
            byte[] old = Details.FirstOrDefault(f => f.Type == "HEDR")?.Data;
            uint next = old != null && old.Length >= 12 ? BitConverter.ToUInt32(old, 8) & 0xFFFFFF : FirstNewId;
            // Another tool may have left something else there.
            uint last = Ids().Where(IsNew).Select(id => id & 0xFFFFFF).DefaultIfEmpty(0u).Max();
            return Math.Max(FirstNewId, Math.Max(last + 1, next > LastNewId + 1 ? 0 : next));
        }

        /// <summary>True for something that this plugin adds, rather than changes.</summary>
        public bool IsNew(uint id)
        {
            return id >> 24 >= Masters.Count;
        }

        /// <summary>How many records and groups there are, the way the game counts them.</summary>
        private static int Count(PluginGroup group)
        {
            return 1 + (group.Records != null ? group.Records.Count : Count(group.Raw, 0, group.Raw.Length));
        }

        private static int Count(byte[] data, int at, int end)
        {
            int count = 0;
            while (at + HeaderSize <= end)
            {
                bool isGroup = Encoding.ASCII.GetString(data, at, 4) == "GRUP";
                long next = at + (isGroup ? 0 : HeaderSize) + (long)BitConverter.ToUInt32(data, at + 4);
                if (next > end || next < at + HeaderSize)
                    throw Damaged();
                count += 1 + (isGroup ? Count(data, at + HeaderSize, (int)next) : 0);
                at = (int)next;
            }
            return count;
        }

        /// <summary>The numbers of every record in here, other groups included.</summary>
        public IEnumerable<uint> Ids()
        {
            return Groups.SelectMany(g => g.Records != null ? g.Records.Select(r => r.Id) : IdsIn(g.Raw, 0, g.Raw.Length));
        }

        private static IEnumerable<uint> IdsIn(byte[] data, int at, int end)
        {
            while (at + HeaderSize <= end)
            {
                int size = (int)BitConverter.ToUInt32(data, at + 4);
                bool isGroup = Encoding.ASCII.GetString(data, at, 4) == "GRUP";
                if (isGroup)
                {
                    foreach (uint id in IdsIn(data, at + HeaderSize, at + size))
                        yield return id;
                }
                else
                    yield return BitConverter.ToUInt32(data, at + 12);
                at += size + (isGroup ? 0 : HeaderSize);
            }
        }

        private static byte[] Join(IEnumerable<PluginRecord> records)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                foreach (PluginRecord record in records)
                    WriteRecord(writer, record);
                writer.Flush();
                return stream.ToArray();
            }
        }

        private static void WriteRecord(BinaryWriter writer, PluginRecord record)
        {
            writer.Write(Encoding.ASCII.GetBytes(record.Type));
            writer.Write((uint)record.Fields.Sum(f => 6L + f.Data.Length + (f.Data.Length > ushort.MaxValue ? 10 : 0)));
            writer.Write(record.Flags);
            writer.Write(record.Id);
            writer.Write(0u); // Who changed it last, in Bethesda's own system.
            writer.Write(record.Version);
            writer.Write((ushort)0);
            foreach (PluginField field in record.Fields)
            {
                bool isBig = field.Data.Length > ushort.MaxValue;
                if (isBig)
                {
                    writer.Write(Encoding.ASCII.GetBytes("XXXX"));
                    writer.Write((ushort)4);
                    writer.Write(field.Data.Length);
                }
                writer.Write(Encoding.ASCII.GetBytes(field.Type));
                writer.Write((ushort)(isBig ? 0 : field.Data.Length));
                writer.Write(field.Data);
            }
        }

        public static PluginGroup NewGroup(string type)
        {
            return new PluginGroup { Header = Encoding.ASCII.GetBytes("GRUP\0\0\0\0" + type).Concat(new byte[12]).ToArray(), Records = new List<PluginRecord>() };
        }
    }
}
