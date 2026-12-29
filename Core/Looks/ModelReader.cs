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
        private const string Start = "Gamebryo File Format";
        private const uint Fallout4 = 130; // The earliest that its models have.
        private const int LinkSize = 4, PlaceSize = 56; // Of a block's place, after its name and its extras.
        private const int HasFacing = 0x8, HasFullNumbers = 0x400; // What a point can have.

        private readonly byte[] _data;
        private readonly List<string> _texts = new List<string>();
        private readonly List<Block> _blocks = new List<Block>();

        private class Block
        {
            public string Type;
            public int At;
            public int Size;
        }

        /// <summary>Where a block is, how it's turned, and how large it is, next to the one it hangs from.</summary>
        private class Pose
        {
            public float[] Turn = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };
            public float[] Move = new float[3];
            public float Scale = 1;

            public Pose Under(Pose parent)
            {
                var pose = new Pose { Scale = Scale * parent.Scale, Move = parent.Apply(Move), Turn = new float[9] };
                for (int i = 0; i < 9; i++)
                    pose.Turn[i] = Enumerable.Range(0, 3).Sum(k => parent.Turn[i / 3 * 3 + k] * Turn[k * 3 + i % 3]);
                return pose;
            }

            public float[] Rotate(float[] place)
            {
                return Enumerable.Range(0, 3).Select(i => Turn[i * 3] * place[0] + Turn[i * 3 + 1] * place[1] + Turn[i * 3 + 2] * place[2]).ToArray();
            }

            public float[] Apply(float[] place)
            {
                float[] turned = Rotate(place);
                return Enumerable.Range(0, 3).Select(i => turned[i] * Scale + Move[i]).ToArray();
            }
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

        public List<ModelShape> ReadShapes()
        {
            return Guard(() =>
            {
                var shapes = new List<ModelShape>();
                var done = new HashSet<int>();
                for (int i = 0; i < _blocks.Count; i++)
                    Walk(i, new Pose(), shapes, done);
                return shapes;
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
        private void Walk(int index, Pose parent, List<ModelShape> shapes, HashSet<int> done)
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
                int children = Whole(at);
                for (int i = 0; i < children; i++)
                    Walk(Whole(at + 4 + i * LinkSize), pose, shapes, done);
                return;
            }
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
