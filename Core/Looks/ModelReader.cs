using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ModTether.Core.Looks
{
    /// <summary>A part of a model with one material: points, and triangles between them.</summary>
    internal class ModelShape
    {
        public string Material;
        /// <summary>Three for each point: to the right, to the front and up.</summary>
        public float[] Places;
        /// <summary>Which way the surface faces at each point. Three for each.</summary>
        public float[] Facing;
        /// <summary>Two for each point: where it is in the texture, from 0 to 1. Past that, the texture starts over.</summary>
        public float[] InTexture;
        /// <summary>The numbers of three points for each triangle.</summary>
        public ushort[] Corners;
    }

    /// <summary>
    /// Reads a model (.nif): the names of its materials, and its shape. Only what's needed for a simple picture of it is read. The layout is from
    /// NifTools: https://github.com/niftools/nifxml
    /// </summary>
    internal class ModelReader
    {
        private const string Start = "Gamebryo File Format", FrontSight = "CFrontSight";
        private const uint Fallout4 = 130; // The earliest that its models have.
        private const int LinkSize = 4, PlaceSize = 56; // Of a block's place, after its name and its extras.
        private const int HasFacing = 0x8, HasFullNumbers = 0x400; // What a point can have.

        private readonly byte[] _data;
        private readonly List<string> _texts = new List<string>();
        private readonly List<Block> _blocks = new List<Block>();
        private readonly Dictionary<string, Pose> _nodes = new Dictionary<string, Pose>(); // Where each named point is, once it's been walked.

        private class Block
        {
            public string Type;
            public int At;
            public int Size;
        }

        public ModelReader(byte[] data)
        {
            _data = data;
            Guard(() =>
            {
                using (var reader = new BinaryReader(new MemoryStream(data)))
                    ReadStart(reader);
                return true;
            });
        }

        /// <summary>Models come from mods too, so what's in them can be anything.</summary>
        private static T Guard<T>(Func<T> job)
        {
            try
            {
                return job();
            }
            catch (Exception ex) when (ex is EndOfStreamException || ex is ArgumentException || ex is IndexOutOfRangeException || ex is OverflowException)
            {
                throw new LooksException("One of its models is damaged.", ex);
            }
        }

        private void ReadStart(BinaryReader reader)
        {
            int end = Array.IndexOf(_data, (byte)'\n');
            if (end < Start.Length || end > 100 || Encoding.ASCII.GetString(_data, 0, Start.Length) != Start)
                throw new LooksException("One of its models isn't one for Fallout 4.");
            reader.BaseStream.Position = end + 1 + 4 + 1 + 4; // The version, which way round numbers are, and who it's for.
            uint count = reader.ReadUInt32();
            uint kind = reader.ReadUInt32();
            if (kind < Fallout4)
                throw new LooksException("One of its models isn't one for Fallout 4.");
            Skip(reader, reader.ReadByte()); // Who made it.
            if (kind > Fallout4)
                reader.ReadUInt32();
            else
                Skip(reader, reader.ReadByte());
            Skip(reader, reader.ReadByte()); // How it was made, and from what.
            Skip(reader, reader.ReadByte());
            var types = new List<string>();
            int typeCount = reader.ReadUInt16();
            for (int i = 0; i < typeCount; i++)
                types.Add(ReadText(reader));
            Skip(reader, count * 6L);
            long after = reader.BaseStream.Position;
            uint texts = reader.ReadUInt32();
            reader.ReadUInt32(); // The longest.
            for (uint i = 0; i < texts; i++)
                _texts.Add(ReadText(reader));

            // Where each block is follows from the sizes of those before it.
            uint groups = reader.ReadUInt32();
            Skip(reader, groups * 4L);
            long at = reader.BaseStream.Position;
            for (int i = 0; i < count; i++)
            {
                int size = checked((int)BitConverter.ToUInt32(_data, (int)(after - count * 4L) + i * 4));
                int type = BitConverter.ToUInt16(_data, (int)(after - count * 6L) + i * 2) & 0x7FFF;
                _blocks.Add(new Block { Type = types[type], At = (int)Math.Min(at, _data.Length), Size = size });
                at += size;
            }
        }

        private string ReadText(BinaryReader reader)
        {
            uint length = reader.ReadUInt32();
            long at = reader.BaseStream.Position;
            Skip(reader, length);
            return Encoding.Latin1.GetString(_data, (int)at, (int)length).TrimEnd('\0');
        }

        private static void Skip(BinaryReader reader, long size)
        {
            if (size > reader.BaseStream.Length - reader.BaseStream.Position)
                throw new EndOfStreamException();
            reader.BaseStream.Position += size;
        }

        /// <summary>The start of the file has a list of every text that's in it, so this doesn't need the rest.</summary>
        public List<string> Materials
        {
            get { return _texts.Where(t => t.EndsWith(".bgsm", StringComparison.OrdinalIgnoreCase)).ToList(); }
        }

        // ---------------------------------------------------------------- its shape

        /// <param name="pose">Where to put it.</param>
        /// <param name="places">The places on all the models that go together, for a bit of this one that goes on another.</param>
        public List<ModelShape> ReadShapes(Pose pose, Dictionary<string, Pose> places)
        {
            return Guard(() =>
            {
                var shapes = new List<ModelShape>();
                var done = new HashSet<int>();
                for (int i = 0; i < _blocks.Count; i++)
                    Walk(i, pose, shapes, done, places);
                return shapes;
            });
        }

        /// <summary>The places where other models fit onto this one, by name.</summary>
        /// <param name="pose">Where this one is itself.</param>
        public Dictionary<string, Pose> ReadPlaces(Pose pose)
        {
            return Guard(() =>
            {
                var places = new Dictionary<string, Pose>(StringComparer.OrdinalIgnoreCase);
                Block block = _blocks.Find(b => b.Type == "BSConnectPoint::Parents");
                if (block == null)
                    return places;
                var done = new HashSet<int>();
                for (int i = 0; i < _blocks.Count; i++)
                    Walk(i, pose, null, done);
                using (var reader = new BinaryReader(new MemoryStream(_data)))
                {
                    reader.BaseStream.Position = block.At + 4; // After its name.
                    uint count = reader.ReadUInt32();
                    for (uint i = 0; i < count; i++)
                    {
                        string node = ReadText(reader), name = ReadText(reader);
                        float[] n = Enumerable.Range(0, 8).Select(k => reader.ReadSingle()).ToArray();
                        places[name] = new Pose { Turn = Pose.TurnFrom(n[0], n[1], n[2], n[3]), Move = new[] { n[4], n[5], n[6] }, Scale = n[7] }.Under(_nodes.TryGetValue(node, out Pose under) ? under : pose);
                    }
                }
                return places;
            });
        }

        /// <summary>The names of the places on another model that this one goes in.</summary>
        public List<string> ReadFits()
        {
            return Guard(() =>
            {
                var fits = new List<string>();
                Block block = _blocks.Find(b => b.Type == "BSConnectPoint::Children");
                if (block == null)
                    return fits;
                using (var reader = new BinaryReader(new MemoryStream(_data)))
                {
                    reader.BaseStream.Position = block.At + 5; // After its name, and whether it moves along.
                    uint count = reader.ReadUInt32();
                    for (uint i = 0; i < count; i++)
                        fits.Add(ReadText(reader));
                }
                return fits;
            });
        }

        private int Whole(int at)
        {
            return BitConverter.ToInt32(_data, at);
        }

        private float Number(int at)
        {
            return BitConverter.ToSingle(_data, at);
        }

        private float Half(int at)
        {
            return (float)BitConverter.ToHalf(_data, at);
        }

        /// <summary>A block and those that hang from it. The first in the file is the one that all the others hang from.</summary>
        /// <param name="shapes">Where to put its shapes, or null for only finding out where everything is.</param>
        private void Walk(int index, Pose parent, List<ModelShape> shapes, HashSet<int> done, Dictionary<string, Pose> places = null)
        {
            if (index < 0 || index >= _blocks.Count || !done.Add(index))
                return;
            Block block = _blocks[index];
            bool isShape = block.Type == "BSTriShape" || block.Type == "BSSubIndexTriShape" || block.Type == "BSMeshLODTriShape";
            bool isNode = block.Type == "NiNode" || block.Type == "BSFadeNode" || block.Type == "BSLeafAnimNode" || block.Type == "BSValueNode";
            if (!isShape && !isNode)
            {
                done.Remove(index);
                return;
            }
            int at = block.At + 8 + Whole(block.At + 4) * LinkSize + 8; // Its name, its extras, what moves it, and some flags.
            var pose = new Pose
            {
                Move = Enumerable.Range(0, 3).Select(i => Number(at + i * 4)).ToArray(),
                Turn = Enumerable.Range(0, 9).Select(i => Number(at + 12 + i * 4)).ToArray(),
                Scale = Number(at + 48)
            }.Under(parent);
            at += PlaceSize;
            if (isNode)
            {
                int name = Whole(block.At);
                if (name >= 0 && name < _texts.Count)
                {
                    // Iron sights are one model, but the front one goes on the end of the barrel. Without a place for it, there's no telling where that is.
                    if (places != null && _texts[name] == FrontSight && !places.TryGetValue("P-FrontSight", out pose))
                        return;
                    _nodes[_texts[name]] = pose;
                }
                int children = Whole(at);
                for (int i = 0; i < children; i++)
                    Walk(Whole(at + 4 + i * LinkSize), pose, shapes, done, places);
                return;
            }
            if (shapes == null)
                return;
            ModelShape shape = ReadShape(at + 16, pose); // After how far it reaches.
            if (shape != null)
                shapes.Add(shape);
        }

        private ModelShape ReadShape(int at, Pose pose)
        {
            int material = Whole(at + 4);
            ulong points = BitConverter.ToUInt64(_data, at + 12);
            int size = (int)(points & 15) * 4, textureAt = (int)(points >> 8 & 15) * 4, facingAt = (int)(points >> 16 & 15) * 4, has = (int)(points >> 44);
            int triangles = Whole(at + 20), count = BitConverter.ToUInt16(_data, at + 24);
            at += 30;
            if (material < 0 || material >= _blocks.Count || _blocks[material].Type != "BSLightingShaderProperty" || count == 0 || triangles <= 0 || size == 0
                || at + (long)size * count + triangles * 6L > _data.Length)
                return null;
            int name = Whole(_blocks[material].At + 4); // After what kind of material it is.
            var shape = new ModelShape
            {
                Material = name >= 0 && name < _texts.Count ? _texts[name] : "",
                Places = new float[count * 3],
                Facing = new float[count * 3],
                InTexture = new float[count * 2],
                Corners = new ushort[triangles * 3]
            };
            for (int i = 0; i < count; i++, at += size)
            {
                bool isFull = (has & HasFullNumbers) != 0;
                pose.Apply(Enumerable.Range(0, 3).Select(k => isFull ? Number(at + k * 4) : Half(at + k * 2)).ToArray()).CopyTo(shape.Places, i * 3);
                if ((has & HasFacing) != 0)
                    pose.Rotate(Enumerable.Range(0, 3).Select(k => _data[at + facingAt + k] / 127.5f - 1).ToArray()).CopyTo(shape.Facing, i * 3);
                shape.InTexture[i * 2] = Half(at + textureAt);
                shape.InTexture[i * 2 + 1] = Half(at + textureAt + 2);
            }
            Buffer.BlockCopy(_data, at, shape.Corners, 0, triangles * 6);
            return shape.Corners.Any(c => c >= count) || shape.Places.Concat(shape.InTexture).Any(n => float.IsNaN(n) || Math.Abs(n) > 100000) ? null : shape;
        }
    }
}
