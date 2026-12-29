using System;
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
        private const int BadgeAt = 47, ReflectsAt = 57, StrengthAt = 58, HasStripAt = 62, NamesAt = 63;
        private const int ReflectionName = 4;
        private const string PlainReflection = "Shared/Cubemaps/mipblur_DefaultOutside1.dds"; // What most of the game's things have.
        private const float PlainStrength = 1;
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
            string reflection = NameAt(ReflectionName, out _, out _);
            Reflection = data[ReflectsAt] != 0 && reflection != "" ? reflection : null;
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
        /// <summary>The surroundings that it reflects, or null if it doesn't shine.</summary>
        public string Reflection { get; }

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
        /// <param name="isPlain">True to have it reflect no colour of its own.</param>
        public byte[] With(string texture, bool isPlain)
        {
            byte[] data = _data;
            // The last name first, as the places of those after it change.
            if (isPlain)
            {
                data = Replace(data, ReflectionName, PlainReflection);
                BitConverter.GetBytes(Math.Min(PlainStrength, BitConverter.ToSingle(data, StrengthAt))).CopyTo(data, StrengthAt);
            }
            data = Replace(data, 0, texture);
            data[HasStripAt] = 0;
            return data;
        }

        private byte[] Replace(byte[] data, int number, string text)
        {
            NameAt(number, out int at, out int next);
            byte[] name = Encoding.Latin1.GetBytes(text + "\0");
            return data.Take(at).Concat(BitConverter.GetBytes(name.Length)).Concat(name).Concat(data.Skip(next)).ToArray();
        }
    }
}
