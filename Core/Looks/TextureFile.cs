using System;
using System.Collections.Generic;
using System.Text;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// A texture (.dds) in one of the formats that the game's colours are in. DXT1 and DXT5 keep two colours for each block of 4 x 4 pixels, and for
    /// each pixel how far it is from one to the other. Changing just those two recolours the picture without squeezing it all over again,
    /// so nothing gets blurry. The layout is Microsoft's: https://learn.microsoft.com/windows/win32/direct3ddds/dx-graphics-dds-pguide
    /// </summary>
    internal class TextureFile
    {
        private const int HeaderSize = 128, ExtraSize = 20;
        private const int LargestSide = 16384;

        private readonly byte[] _data;
        private readonly int _start;
        private readonly int _sizes;
        private readonly int _pack; // The bytes in a block, or 0 for four bytes for each pixel.
        private readonly bool _isDxt1;

        public int Width { get; }
        public int Height { get; }

        /// <summary>Changes a colour, given as red, green and blue from 0 to 1.</summary>
        /// <param name="kind">What the Finder said about the place that it's in.</param>
        public delegate void Painter(float[] colour, int kind);

        /// <summary>For a place in the picture, from 0 to 1 across and down, a number that the Painter gets.</summary>
        public delegate int Finder(float across, float down);

        public TextureFile(byte[] data)
        {
            if (data.Length < HeaderSize || Encoding.ASCII.GetString(data, 0, 4) != "DDS ")
                throw new LooksException("One of its textures is damaged.");
            _data = data;
            Height = BitConverter.ToInt32(data, 12);
            Width = BitConverter.ToInt32(data, 16);
            _sizes = Math.Max(1, BitConverter.ToInt32(data, 28));
            string code = (BitConverter.ToInt32(data, 80) & 4) == 0 ? "" : Encoding.ASCII.GetString(data, 84, 4);
            _start = HeaderSize;
            int format = 0;
            if (code == "DX10" && data.Length >= HeaderSize + ExtraSize)
            {
                format = BitConverter.ToInt32(data, HeaderSize);
                _start += ExtraSize;
            }
            _isDxt1 = code == "DXT1" || format == 71 || format == 72;
            bool isDxt5 = code == "DXT5" || format == 77 || format == 78;
            bool isPlain = format == 87 || format == 88 || format == 91 || format == 93;
            if (!_isDxt1 && !isDxt5 && !isPlain)
                throw new LooksException("One of its textures is in a format that can't be recoloured yet. That's most likely from a mod that changes how this item looks.");
            _pack = _isDxt1 ? 8 : isDxt5 ? 16 : 0;
            if (Width < 1 || Height < 1 || Width > LargestSide || Height > LargestSide || _sizes > 15 || PlaceOf(_sizes) > data.Length)
                throw new LooksException("One of its textures is damaged.");
        }

        private TextureFile(TextureFile other)
        {
            _data = (byte[])other._data.Clone();
            _start = other._start;
            _sizes = other._sizes;
            _pack = other._pack;
            _isDxt1 = other._isDxt1;
            Width = other.Width;
            Height = other.Height;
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
                at += _pack == 0 ? WideAt(i) * (long)HighAt(i) * 4 : (long)((WideAt(i) + 3) / 4) * ((HighAt(i) + 3) / 4) * _pack;
            return at;
        }

        /// <summary>The largest of the sizes in here that fits.</summary>
        private int SizeThatFits(int most)
        {
            int size = 0;
            while (size < _sizes - 1 && Math.Max(WideAt(size), HighAt(size)) > most)
                size++;
            return size;
        }

        /// <param name="find">Null if the place doesn't matter.</param>
        public byte[] Recolour(Painter paint, Finder find)
        {
            var copy = new TextureFile(this);
            for (int size = 0; size < _sizes; size++)
                copy.Paint(size, paint, find);
            return copy._data;
        }

        /// <summary>One of the smaller sizes, recoloured if paint isn't null.</summary>
        public LookPicture Picture(int most, Painter paint, Finder find = null)
        {
            int size = SizeThatFits(most);
            TextureFile file = this;
            if (paint != null)
            {
                file = new TextureFile(this);
                file.Paint(size, paint, find);
            }
            return file.Unpack(size);
        }

        // ---------------------------------------------------------------- changing

        private void Paint(int size, Painter paint, Finder find)
        {
            int from = (int)PlaceOf(size), to = (int)PlaceOf(size + 1), wide = WideAt(size), high = HighAt(size), across = (wide + 3) / 4;
            var colour = new float[3];
            if (_pack == 0)
            {
                for (int at = from; at < to; at += 4)
                {
                    for (int i = 0; i < 3; i++)
                        colour[i] = _data[at + 2 - i] / 255f; // They're in there back to front.
                    int pixel = (at - from) / 4;
                    paint(colour, find == null ? 0 : find((pixel % wide + 0.5f) / wide, (pixel / wide + 0.5f) / high));
                    for (int i = 0; i < 3; i++)
                        _data[at + 2 - i] = (byte)(Within(colour[i]) * 255 + 0.5f);
                }
                return;
            }
            // There are only 65,536 different ones, and a large texture has millions.
            var known = new Dictionary<int, int[]>();
            for (int at = from + _pack - 8; at < to; at += _pack)
            {
                int block = (at - from) / _pack;
                int kind = find == null ? 0 : find(Math.Min(1, (block % across * 4 + 2f) / wide), Math.Min(1, (block / across * 4 + 2f) / high));
                if (!known.TryGetValue(kind, out int[] done))
                    known[kind] = done = new int[65536];
                int first = Change(BitConverter.ToUInt16(_data, at), done, colour, paint, kind), second = Change(BitConverter.ToUInt16(_data, at + 2), done, colour, paint, kind);
                uint pixels = BitConverter.ToUInt32(_data, at + 4);
                if (_isDxt1)
                    Order(BitConverter.ToUInt16(_data, at) > BitConverter.ToUInt16(_data, at + 2), ref first, ref second, ref pixels);
                Put(at, (uint)first | (uint)second << 16);
                Put(at + 4, pixels);
            }
        }

        private void Put(int at, uint number)
        {
            for (int i = 0; i < 4; i++)
                _data[at + i] = (byte)(number >> (i * 8));
        }

        /// <summary>
        /// In DXT1, which of the two colours is higher says if the block can have see-through pixels. So that has to stay the way it was, even
        /// if the new colours are the other way round.
        /// </summary>
        private static void Order(bool isSolid, ref int first, ref int second, ref uint pixels)
        {
            if (isSolid && first == second)
                pixels = 0; // It's all one colour now, and as equal ones can have see-through pixels, make sure it has none.
            else if (isSolid && first < second)
            {
                (first, second) = (second, first);
                pixels ^= 0x55555555; // 0 and 1 trade places, and so do 2 and 3, the ones in between.
            }
            else if (!isSolid && first > second)
            {
                (first, second) = (second, first);
                pixels ^= ~(pixels >> 1) & 0x55555555; // Here 2 is halfway and 3 is see-through, so those two stay.
            }
        }

        private static int Change(int packed, int[] done, float[] colour, Painter paint, int kind)
        {
            if (done[packed] == 0)
            {
                Open(packed, colour);
                paint(colour, kind);
                done[packed] = 1 + ((int)(Within(colour[0]) * 31 + 0.5f) << 11 | (int)(Within(colour[1]) * 63 + 0.5f) << 5 | (int)(Within(colour[2]) * 31 + 0.5f));
            }
            return done[packed] - 1;
        }

        private static float Within(float value)
        {
            return value > 0 ? Math.Min(value, 1) : 0;
        }

        private static void Open(int packed, float[] colour)
        {
            colour[0] = (packed >> 11) / 31f;
            colour[1] = (packed >> 5 & 63) / 63f;
            colour[2] = (packed & 31) / 31f;
        }

        // ---------------------------------------------------------------- showing

        private LookPicture Unpack(int size)
        {
            int wide = WideAt(size), high = HighAt(size), at = (int)PlaceOf(size);
            var picture = new LookPicture { Width = wide, Height = high, Pixels = new int[wide * high] };
            if (_pack == 0)
            {
                for (int i = 0; i < picture.Pixels.Length; i++)
                    picture.Pixels[i] = Join(_data[at + i * 4 + 2], _data[at + i * 4 + 1], _data[at + i * 4]);
                return picture;
            }
            float[] first = new float[3], second = new float[3];
            var colours = new int[4];
            for (int top = 0; top < high; top += 4)
            {
                for (int left = 0; left < wide; left += 4, at += _pack)
                {
                    int block = at + _pack - 8;
                    int a = BitConverter.ToUInt16(_data, block), b = BitConverter.ToUInt16(_data, block + 2);
                    Open(a, first);
                    Open(b, second);
                    bool isSolid = !_isDxt1 || a > b;
                    colours[0] = Mix(first, second, 0);
                    colours[1] = Mix(first, second, 1);
                    colours[2] = Mix(first, second, isSolid ? 1 / 3f : 0.5f);
                    colours[3] = isSolid ? Mix(first, second, 2 / 3f) : Join(0, 0, 0);
                    uint pixels = BitConverter.ToUInt32(_data, block + 4);
                    for (int i = 0; i < 16; i++)
                    {
                        int x = left + i % 4, y = top + i / 4;
                        if (x < wide && y < high)
                            picture.Pixels[y * wide + x] = colours[pixels >> (i * 2) & 3];
                    }
                }
            }
            return picture;
        }

        private static int Mix(float[] first, float[] second, float part)
        {
            int Part(int i) => (int)((first[i] + (second[i] - first[i]) * part) * 255 + 0.5f);
            return Join(Part(0), Part(1), Part(2));
        }

        private static int Join(int red, int green, int blue)
        {
            return unchecked((int)0xFF000000) | red << 16 | green << 8 | blue;
        }
    }
}
