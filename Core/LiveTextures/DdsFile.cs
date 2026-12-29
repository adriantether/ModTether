using System;
using System.Text;

namespace ModTether.Core.LiveTextures
{
    /// <summary>
    /// A texture (.dds) in any of the formats that a paint program is likely to save, to show it. The layout is Microsoft's:
    /// https://learn.microsoft.com/windows/win32/direct3ddds/dx-graphics-dds-pguide
    /// </summary>
    internal class DdsFile
    {
        private const int HeaderSize = 128, ExtraSize = 20, LargestSide = 16384;
        private const int HasCode = 4, IsGrey = 0x20000;

        private readonly byte[] _data;
        private readonly int _start;
        private readonly int _pack; // The bytes in a block of 4 x 4 pixels, or 0 if each pixel is by itself.
        private readonly int _pixel; // The bytes in a pixel, for those.
        private readonly uint[] _masks = new uint[3]; // Where in a pixel its red, green and blue are.

        public readonly int Width, Height, Sizes;
        public readonly LiveFormat Format;

        public DdsFile(byte[] data)
        {
            if (data.Length < HeaderSize || Encoding.ASCII.GetString(data, 0, 4) != "DDS ")
                throw new LiveTexturesException("It isn't a .dds file, or it isn't finished yet.");
            _data = data;
            Height = BitConverter.ToInt32(data, 12);
            Width = BitConverter.ToInt32(data, 16);
            Sizes = Math.Max(1, BitConverter.ToInt32(data, 28));
            _start = HeaderSize;
            int flags = BitConverter.ToInt32(data, 80), number = 0;
            string code = (flags & HasCode) == 0 ? "" : Encoding.ASCII.GetString(data, 84, 4);
            if (code == "DX10" && data.Length >= HeaderSize + ExtraSize)
            {
                number = BitConverter.ToInt32(data, HeaderSize);
                _start += ExtraSize;
            }
            Format = FormatOf(code, number);
            if (Format == LiveFormat.Plain && code == "")
            {
                _pixel = BitConverter.ToInt32(data, 88) / 8;
                for (int i = 0; i < 3; i++)
                    _masks[i] = BitConverter.ToUInt32(data, 92 + i * 4);
                if ((flags & IsGrey) != 0)
                    _masks[1] = _masks[2] = _masks[0];
            }
            else if (Format == LiveFormat.Plain)
            {
                _pixel = 4;
                bool isRedFirst = number >= 27 && number <= 32;
                _masks[0] = isRedFirst ? 0xFFu : 0xFF0000;
                _masks[1] = 0xFF00;
                _masks[2] = isRedFirst ? 0xFF0000 : 0xFFu;
            }
            _pack = Format == LiveFormat.Plain ? 0 : Format == LiveFormat.Bc1 || Format == LiveFormat.Bc4 ? 8 : 16;
            if (_pack == 0 && (_pixel < 1 || _pixel > 4))
                throw new LiveTexturesException("It's in a format that ModTether can't show.");
            if (Width < 1 || Height < 1 || Width > LargestSide || Height > LargestSide || Sizes > 15 || PlaceOf(1) > data.Length)
                throw new LiveTexturesException("It's damaged, or it isn't finished yet.");
            while (PlaceOf(Sizes) > data.Length)
                Sizes--; // The smaller ones may not all be there.
        }

        private static LiveFormat FormatOf(string code, int number)
        {
            switch (code)
            {
                case "": return LiveFormat.Plain;
                case "DXT1": return LiveFormat.Bc1;
                case "DXT2":
                case "DXT3": return LiveFormat.Bc2;
                case "DXT4":
                case "DXT5": return LiveFormat.Bc3;
                case "ATI1":
                case "BC4U": return LiveFormat.Bc4;
                case "ATI2":
                case "BC5U": return LiveFormat.Bc5;
            }
            if (number >= 70 && number <= 81)
                return LiveFormat.Bc1 + (number - 70) / 3;
            if (number >= 82 && number <= 84)
                return LiveFormat.Bc5;
            if (number >= 97 && number <= 99)
                return LiveFormat.Bc7;
            if ((number >= 27 && number <= 32) || (number >= 87 && number <= 93 && number != 89))
                return LiveFormat.Plain;
            throw new LiveTexturesException("It's in a format that ModTether can't show, and that the game may not know either.");
        }

        private int WideAt(int size)
        {
            return Math.Max(1, Width >> size);
        }

        private int HighAt(int size)
        {
            return Math.Max(1, Height >> size);
        }

        /// <summary>The picture is in there several times, each half the size of the one before.</summary>
        private long PlaceOf(int size)
        {
            long at = _start;
            for (int i = 0; i < size; i++)
                at += _pack == 0 ? WideAt(i) * (long)HighAt(i) * _pixel : (WideAt(i) + 3) / 4 * (long)((HighAt(i) + 3) / 4) * _pack;
            return at;
        }

        /// <summary>The largest of its sizes that fits, or a smaller one that's made here if they're all too big. It's solid all over.</summary>
        public int[] Picture(int most, out int wide, out int high)
        {
            int size = 0;
            while (size < Sizes - 1 && Math.Max(WideAt(size), HighAt(size)) > most)
                size++;
            wide = WideAt(size);
            high = HighAt(size);
            int[] pixels = _pack == 0 ? ReadPlain(size) : ReadBlocks(size);
            while (Math.Max(wide, high) > most)
                pixels = Halve(pixels, ref wide, ref high);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] |= unchecked((int)0xFF000000); // What's in there means something else in most of the game's textures.
            return pixels;
        }

        private static int[] Halve(int[] pixels, ref int wide, ref int high)
        {
            int newWide = Math.Max(1, wide / 2), newHigh = Math.Max(1, high / 2);
            var half = new int[newWide * newHigh];
            for (int y = 0; y < newHigh; y++)
                for (int x = 0; x < newWide; x++)
                {
                    int right = Math.Min(wide - 1, x * 2 + 1), below = Math.Min(high - 1, y * 2 + 1) * wide, above = y * 2 * wide, colour = 0;
                    for (int shift = 0; shift < 24; shift += 8)
                        colour |= ((pixels[above + x * 2] >> shift & 255) + (pixels[above + right] >> shift & 255) + (pixels[below + x * 2] >> shift & 255) + (pixels[below + right] >> shift & 255) + 2 >> 2) << shift;
                    half[y * newWide + x] = colour;
                }
            wide = newWide;
            high = newHigh;
            return half;
        }

        private int[] ReadPlain(int size)
        {
            var pixels = new int[WideAt(size) * HighAt(size)];
            var shifts = new int[3];
            for (int i = 0; i < 3; i++)
                while (_masks[i] != 0 && (_masks[i] >> shifts[i] & 1) == 0)
                    shifts[i]++;
            for (int i = 0, at = (int)PlaceOf(size); i < pixels.Length; i++, at += _pixel)
            {
                uint value = 0;
                for (int k = 0; k < _pixel; k++)
                    value |= (uint)_data[at + k] << k * 8;
                for (int part = 0; part < 3; part++)
                {
                    uint most = _masks[part] >> shifts[part];
                    if (most != 0)
                        pixels[i] |= (int)(((value & _masks[part]) >> shifts[part]) * 255UL / most) << 16 - part * 8;
                }
            }
            return pixels;
        }

        // ---------------------------------------------------------------- blocks

        private int[] ReadBlocks(int size)
        {
            int wide = WideAt(size), high = HighAt(size), at = (int)PlaceOf(size);
            var pixels = new int[wide * high];
            var block = new int[16];
            for (int top = 0; top < high; top += 4)
                for (int left = 0; left < wide; left += 4, at += _pack)
                {
                    ReadBlock(at, block);
                    for (int y = 0; y < 4 && top + y < high; y++)
                        for (int x = 0; x < 4 && left + x < wide; x++)
                            pixels[(top + y) * wide + left + x] = block[y * 4 + x];
                }
            return pixels;
        }

        private void ReadBlock(int at, int[] block)
        {
            switch (Format)
            {
                case LiveFormat.Bc7:
                    Bc7Block.Unpack(_data, at, block);
                    break;
                case LiveFormat.Bc4:
                case LiveFormat.Bc5:
                    int[] red = ReadOne(at), green = Format == LiveFormat.Bc5 ? ReadOne(at + 8) : red;
                    for (int i = 0; i < 16; i++)
                        block[i] = red[i] << 16 | green[i] << 8 | (Format == LiveFormat.Bc5 ? 0 : red[i]); // There's no blue in there, and paint programs show it like this too.
                    break;
                default:
                    ReadColours(at + _pack - 8, Format == LiveFormat.Bc1, block);
                    break;
            }
        }

        private void ReadColours(int at, bool canHaveGaps, int[] block)
        {
            int first = BitConverter.ToUInt16(_data, at), second = BitConverter.ToUInt16(_data, at + 2);
            uint steps = BitConverter.ToUInt32(_data, at + 4);
            int a = Open(first), b = Open(second);
            bool isSolid = !canHaveGaps || first > second;
            var colours = new[] { a, b, isSolid ? Mix(a, b, 2, 1) : Mix(a, b, 1, 1), isSolid ? Mix(a, b, 1, 2) : 0 };
            for (int i = 0; i < 16; i++)
                block[i] = colours[steps >> i * 2 & 3];
        }

        private static int Open(int packed)
        {
            int red = packed >> 11, green = packed >> 5 & 63, blue = packed & 31;
            return (red << 3 | red >> 2) << 16 | (green << 2 | green >> 4) << 8 | (blue << 3 | blue >> 2);
        }

        private static int Mix(int a, int b, int partsOfA, int partsOfB)
        {
            int colour = 0;
            for (int shift = 0; shift < 24; shift += 8)
                colour |= ((a >> shift & 255) * partsOfA + (b >> shift & 255) * partsOfB) / (partsOfA + partsOfB) << shift;
            return colour;
        }

        /// <summary>Just one number for each pixel.</summary>
        private int[] ReadOne(int at)
        {
            int first = _data[at], second = _data[at + 1];
            var steps = new int[8];
            steps[0] = first;
            steps[1] = second;
            int parts = first > second ? 7 : 5;
            for (int i = 1; i < parts; i++)
                steps[i + 1] = ((parts - i) * first + i * second) / parts;
            if (parts == 5)
                steps[7] = 255;
            ulong bits = 0;
            for (int i = 0; i < 6; i++)
                bits |= (ulong)_data[at + 2 + i] << i * 8;
            var values = new int[16];
            for (int i = 0; i < 16; i++)
                values[i] = steps[bits >> i * 3 & 7];
            return values;
        }
    }
}
