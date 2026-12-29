using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// A material (.bgsm): which textures something has, and how it shines. Only what's needed to give it another texture is read, and the rest
    /// is kept exactly as it was. The layout is from Material Editor: https://github.com/ousnius/Material-Editor
    /// </summary>
    internal class MaterialFile
    {
        private const string Start = "BGSM";
        private const int BadgeAt = 47, HasStripAt = 62, NamesAt = 63;
        private const int StripName = 3; // After the texture itself, and those for bumps and shine.
        private const uint Known = 2; // The version that all of Fallout 4's have.

        private readonly byte[] _data;

        public MaterialFile(byte[] data)
        {
            if (data.Length < NamesAt || Encoding.ASCII.GetString(data, 0, 4) != Start || BitConverter.ToUInt32(data, 4) != Known)
                throw new LooksException("One of its materials is of a kind that can't be read.");
            _data = data;
            Texture = NameAt(0, out _, out _);
            IsBadge = data[BadgeAt] != 0;
            string strip = NameAt(StripName, out _, out _);
            if (data[HasStripAt] != 0 && strip != "")
            {
                Strip = strip;
                Shade = BitConverter.ToSingle(data, data.Length - 5); // Only one yes or no comes after it.
                Shade = Shade >= 0 && Shade <= 1 ? Shade : 1;
            }
        }

        /// <summary>Its colours. Empty if it has none of its own.</summary>
        public string Texture { get; }
        /// <summary>For one whose texture is only grey: a small picture with the colours to use for the greys. Otherwise null.</summary>
        public string Strip { get; }
        /// <summary>Which row of that, from 0 to 1.</summary>
        public float Shade { get; }
        public bool IsBadge { get; }

        private string NameAt(int number, out int at, out int next)
        {
            at = next = NamesAt;
            string name = null;
            for (int i = 0; i <= number; i++)
            {
                at = next;
                long size = at + 4 <= _data.Length ? BitConverter.ToUInt32(_data, at) : long.MaxValue;
                if (at + 4 + size > _data.Length - 5)
                    throw new LooksException("One of its materials is damaged.");
                name = Encoding.Latin1.GetString(_data, at + 4, (int)size).TrimEnd('\0');
                next = at + 4 + (int)size;
            }
            return name;
        }

        /// <summary>The same material with another texture, that has its colours in it.</summary>
        public byte[] With(string texture)
        {
            NameAt(0, out int at, out int next);
            byte[] name = Encoding.Latin1.GetBytes(texture + "\0");
            IEnumerable<byte> start = _data.Take(at).Select((b, i) => i == HasStripAt ? (byte)0 : b);
            return start.Concat(BitConverter.GetBytes(name.Length)).Concat(name).Concat(_data.Skip(next)).ToArray();
        }
    }
}
