using System;
using System.Collections.Generic;

namespace ModTether.Core.Pictures
{
    /// <summary>
    /// The exact kind of WebP (VP8L): every dot comes back as it was.
    /// The dots are packed a bit like a zip file, after some steps that made them easier to pack, and those are undone here, the last one first.
    /// Based on golang.org/x/image/vp8l, see "WebP licence.txt".
    /// </summary>
    internal class WebpExact
    {
        private const int Literals = 256, LengthCodes = 24, DistanceCodes = 40;
        private const uint CacheMultiplier = 0x1e35a7bd;

        private static readonly int[] CodeSizes = { Literals + LengthCodes, Literals, Literals, Literals, DistanceCodes };
        private static readonly byte[] LengthOrder = { 17, 18, 0, 1, 2, 3, 4, 5, 16, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

        /// <summary>The nearest dots have the shortest distances, also those in the rows above: the row in the high 4 bits, 8 minus the column in the low 4.</summary>
        private static readonly byte[] NearDistances =
        {
            24, 7, 23, 25, 40, 6, 39, 41, 22, 26, 38, 42, 56, 5, 55, 57, 21, 27, 54, 58,
            37, 43, 72, 4, 71, 73, 20, 28, 53, 59, 70, 74, 36, 44, 88, 69, 75, 52, 60, 3,
            87, 89, 19, 29, 86, 90, 35, 45, 68, 76, 85, 91, 51, 61, 104, 2, 103, 105, 18, 30,
            102, 106, 34, 46, 84, 92, 67, 77, 101, 107, 50, 62, 120, 1, 119, 121, 83, 93, 17, 31,
            100, 108, 66, 78, 118, 122, 33, 47, 117, 123, 49, 63, 99, 109, 82, 94, 0, 116, 124, 65,
            79, 16, 32, 98, 110, 48, 115, 125, 81, 95, 64, 114, 126, 97, 111, 80, 113, 127, 96, 112
        };

        private enum StepKind { Guess, CrossColour, SubtractGreen, Palette }

        private class Step
        {
            public StepKind Kind;
            public int Width, Bits;
            public uint[] Data;
        }

        private readonly WebpBits _bits;

        private WebpExact(WebpBits bits)
        {
            _bits = bits;
        }

        public static Pixels Read(byte[] file, int from, int to)
        {
            const int mark = 0x2f;
            var bits = new WebpBits(file, from, to);
            if (bits.Read(8) != mark)
                throw WebpFile.Damaged();
            int width = bits.Read(14) + 1, height = bits.Read(14) + 1;
            bool isSeeThrough = bits.Read(1) != 0;
            if (bits.Read(3) != 0)
                throw WebpFile.Damaged();
            uint[] pixels = new WebpExact(bits).ReadAll(width, height);
            var argb = new int[pixels.Length];
            uint solid = isSeeThrough ? 0 : 0xff000000;
            for (int i = 0; i < argb.Length; i++)
                argb[i] = (int)(pixels[i] | solid);
            return new Pixels(width, height, argb);
        }

        /// <summary>Without the start of the file, where the size is known already.</summary>
        public static uint[] ReadPixels(byte[] file, int from, int to, int width, int height)
        {
            return new WebpExact(new WebpBits(file, from, to)).ReadAll(width, height);
        }

        private uint[] ReadAll(int width, int height)
        {
            WebpFile.CheckSize(width, height);
            var steps = new Stack<Step>();
            int seen = 0;
            while (_bits.Read(1) != 0)
            {
                Step step = ReadStep(width, height);
                if ((seen & 1 << (int)step.Kind) != 0)
                    throw WebpFile.Damaged();
                seen |= 1 << (int)step.Kind;
                steps.Push(step);
                if (step.Kind == StepKind.Palette)
                    width = Tiles(width, step.Bits);
            }
            uint[] pixels = ReadDots(width, height, true);
            foreach (Step step in steps)
                pixels = Undo(step, pixels, height);
            return pixels;
        }

        private Step ReadStep(int width, int height)
        {
            var step = new Step { Kind = (StepKind)_bits.Read(2), Width = width };
            if (step.Kind == StepKind.Guess || step.Kind == StepKind.CrossColour)
            {
                step.Bits = _bits.Read(3) + 2;
                step.Data = ReadDots(Tiles(width, step.Bits), Tiles(height, step.Bits), false);
            }
            else if (step.Kind == StepKind.Palette)
            {
                int count = _bits.Read(8) + 1;
                step.Bits = count <= 2 ? 3 : count <= 4 ? 2 : count <= 16 ? 1 : 0;
                uint[] colours = ReadDots(count, 1, false);
                for (int i = 1; i < count; i++)
                    colours[i] = Add(colours[i], colours[i - 1]);
                Array.Resize(ref colours, 256); // The rest is see-through.
                step.Data = colours;
            }
            return step;
        }

        #region Unpacking
        private uint[] ReadDots(int width, int height, bool isMain)
        {
            int cacheBits = 0;
            uint[] cache = null;
            if (_bits.Read(1) != 0)
            {
                cacheBits = _bits.Read(4);
                if (cacheBits < 1 || cacheBits > 11)
                    throw WebpFile.Damaged();
                cache = new uint[1 << cacheBits];
            }

            uint[] map = null;
            int mapBits = 0, mapWidth = 0;
            if (isMain && _bits.Read(1) != 0)
            {
                mapBits = _bits.Read(3) + 2;
                mapWidth = Tiles(width, mapBits);
                map = ReadDots(mapWidth, Tiles(height, mapBits), false);
            }
            WebpCodes[][] groups = ReadGroups(map, cacheBits);

            var dots = new uint[width * height];
            WebpCodes[] group = groups[0];
            int at = 0, cached = 0, x = 0, y = 0;
            while (at < dots.Length)
            {
                if (map != null)
                    group = groups[GroupOf(map[(y >> mapBits) * mapWidth + (x >> mapBits)])];
                int green = group[0].Next(_bits), count = 1;
                if (green < Literals)
                {
                    int red = group[1].Next(_bits), blue = group[2].Next(_bits), alpha = group[3].Next(_bits);
                    dots[at++] = (uint)alpha << 24 | (uint)red << 16 | (uint)green << 8 | (uint)blue;
                }
                else if (green < Literals + LengthCodes)
                {
                    count = ReadNumber(green - Literals);
                    int back = Distance(width, ReadNumber(group[4].Next(_bits)));
                    if (back > at || count > dots.Length - at)
                        throw WebpFile.Damaged();
                    for (int i = 0; i < count; i++, at++)
                        dots[at] = dots[at - back];
                }
                else
                {
                    for (; cached < at; cached++)
                        cache[dots[cached] * CacheMultiplier >> 32 - cacheBits] = dots[cached];
                    dots[at++] = cache[green - Literals - LengthCodes];
                }
                for (x += count; x >= width; x -= width)
                    y++;
            }
            return dots;
        }

        /// <summary>Different parts of the picture can have their own codes: five each, for green (with lengths and the cache), red, blue, alpha and distances.</summary>
        private WebpCodes[][] ReadGroups(uint[] map, int cacheBits)
        {
            int count = 1;
            bool[] isUsed = { true };
            if (map != null)
            {
                foreach (uint dot in map)
                    count = Math.Max(count, GroupOf(dot) + 1);
                isUsed = new bool[count];
                foreach (uint dot in map)
                    isUsed[GroupOf(dot)] = true;
            }
            var groups = new WebpCodes[count][];
            for (int i = 0; i < count; i++)
            {
                var group = new WebpCodes[CodeSizes.Length];
                for (int j = 0; j < group.Length; j++)
                {
                    int[] lengths = ReadLengths(CodeSizes[j] + (j == 0 && cacheBits > 0 ? 1 << cacheBits : 0));
                    if (isUsed[i])
                        group[j] = new WebpCodes(lengths);
                }
                groups[i] = group;
            }
            return groups;
        }

        private int[] ReadLengths(int size)
        {
            var lengths = new int[size];
            if (_bits.Read(1) != 0)
            {
                bool isTwo = _bits.Read(1) != 0;
                lengths[_bits.Read(_bits.Read(1) != 0 ? 8 : 1)] = 1;
                if (isTwo)
                    lengths[_bits.Read(8)] = 1;
                return lengths;
            }

            var lengthsOfLengths = new int[LengthOrder.Length];
            int count = _bits.Read(4) + 4;
            for (int i = 0; i < count; i++)
                lengthsOfLengths[LengthOrder[i]] = _bits.Read(3);
            var codes = new WebpCodes(lengthsOfLengths);
            int left = size, last = 8;
            if (_bits.Read(1) != 0)
                left = _bits.Read(2 + 2 * _bits.Read(3)) + 2;
            for (int at = 0; at < size && left > 0; left--)
            {
                int code = codes.Next(_bits);
                if (code < 16)
                {
                    lengths[at++] = code;
                    if (code != 0)
                        last = code;
                    continue;
                }
                int repeat = code == 16 ? _bits.Read(2) + 3 : code == 17 ? _bits.Read(3) + 3 : _bits.Read(7) + 11;
                if (at + repeat > size)
                    throw WebpFile.Damaged();
                for (; repeat > 0; repeat--)
                    lengths[at++] = code == 16 ? last : 0;
            }
            return lengths;
        }

        private int ReadNumber(int code)
        {
            if (code < 4)
                return code + 1;
            int extra = code - 2 >> 1;
            return (2 + (code & 1) << extra) + _bits.Read(extra) + 1;
        }

        private static int Distance(int width, int code)
        {
            if (code > NearDistances.Length)
                return code - NearDistances.Length;
            int near = NearDistances[code - 1];
            return Math.Max(1, (near >> 4) * width + 8 - (near & 15));
        }

        private static int GroupOf(uint dot)
        {
            return (int)(dot >> 8 & 0xffff);
        }

        private static int Tiles(int size, int bits)
        {
            return size + (1 << bits) - 1 >> bits;
        }
        #endregion

        #region Undoing the steps
        private static uint[] Undo(Step step, uint[] pixels, int height)
        {
            switch (step.Kind)
            {
                case StepKind.Guess:
                    UndoGuess(step, pixels, height);
                    return pixels;
                case StepKind.CrossColour:
                    UndoCrossColour(step, pixels, height);
                    return pixels;
                case StepKind.SubtractGreen:
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        uint green = pixels[i] >> 8 & 255;
                        pixels[i] = Add(pixels[i], green << 16 | green);
                    }
                    return pixels;
                default:
                    return UndoPalette(step, pixels, height);
            }
        }

        /// <summary>Each dot was guessed from the ones before it, and only how far off that was is in the file.</summary>
        private static void UndoGuess(Step step, uint[] pixels, int height)
        {
            int width = step.Width, tiles = Tiles(width, step.Bits);
            pixels[0] = Add(pixels[0], 0xff000000);
            for (int x = 1; x < width; x++)
                pixels[x] = Add(pixels[x], pixels[x - 1]);
            for (int y = 1, at = width; y < height; y++)
            {
                pixels[at] = Add(pixels[at], pixels[at - width]);
                at++;
                for (int x = 1; x < width; x++, at++)
                {
                    uint kind = step.Data[(y >> step.Bits) * tiles + (x >> step.Bits)] >> 8 & 15;
                    pixels[at] = Add(pixels[at], Guess(kind, pixels[at - 1], pixels[at - width], pixels[at - width + 1], pixels[at - width - 1]));
                }
            }
        }

        private static uint Guess(uint kind, uint left, uint top, uint topRight, uint topLeft)
        {
            switch (kind)
            {
                case 1: return left;
                case 2: return top;
                case 3: return topRight;
                case 4: return topLeft;
                case 5: return Average(Average(left, topRight), top);
                case 6: return Average(left, topLeft);
                case 7: return Average(left, top);
                case 8: return Average(topLeft, top);
                case 9: return Average(top, topRight);
                case 10: return Average(Average(left, topLeft), Average(top, topRight));
                case 11: return Difference(topLeft, top) < Difference(topLeft, left) ? left : top;
                case 12: return PerChannel(left, top, topLeft, false);
                case 13: return PerChannel(Average(left, top), 0, topLeft, true);
                default: return 0xff000000;
            }
        }

        private static uint PerChannel(uint a, uint b, uint c, bool isHalf)
        {
            uint all = 0;
            for (int shift = 0; shift < 32; shift += 8)
            {
                int x = (int)(a >> shift & 255), z = (int)(c >> shift & 255);
                int value = isHalf ? x + (x - z) / 2 : x + (int)(b >> shift & 255) - z;
                all |= (uint)(value < 0 ? 0 : value > 255 ? 255 : value) << shift;
            }
            return all;
        }

        private static int Difference(uint a, uint b)
        {
            int all = 0;
            for (int shift = 0; shift < 32; shift += 8)
                all += Math.Abs((int)(a >> shift & 255) - (int)(b >> shift & 255));
            return all;
        }

        private static void UndoCrossColour(Step step, uint[] pixels, int height)
        {
            int tiles = Tiles(step.Width, step.Bits);
            for (int y = 0, at = 0; y < height; y++)
                for (int x = 0; x < step.Width; x++, at++)
                {
                    uint how = step.Data[(y >> step.Bits) * tiles + (x >> step.Bits)], dot = pixels[at];
                    int green = (sbyte)(dot >> 8), red = (int)(dot >> 16 & 255), blue = (int)(dot & 255);
                    red = red + ((sbyte)how * green >> 5) & 255;
                    blue = blue + ((sbyte)(how >> 8) * green >> 5) + ((sbyte)(how >> 16) * (sbyte)red >> 5) & 255;
                    pixels[at] = dot & 0xff00ff00 | (uint)red << 16 | (uint)blue;
                }
        }

        /// <summary>With only a few colours, one dot in the file can stand for up to eight in the picture.</summary>
        private static uint[] UndoPalette(Step step, uint[] pixels, int height)
        {
            int tiles = Tiles(step.Width, step.Bits), size = 8 >> step.Bits, mask = (1 << size) - 1, inTile = (1 << step.Bits) - 1;
            var all = new uint[step.Width * height];
            for (int y = 0, at = 0; y < height; y++)
                for (int x = 0; x < step.Width; x++, at++)
                    all[at] = step.Data[pixels[y * tiles + (x >> step.Bits)] >> 8 + (x & inTile) * size & mask];
            return all;
        }

        /// <summary>All four parts of the colour at once, each by itself.</summary>
        private static uint Add(uint a, uint b)
        {
            return (a & 0xff00ff00) + (b & 0xff00ff00) & 0xff00ff00 | (a & 0x00ff00ff) + (b & 0x00ff00ff) & 0x00ff00ff;
        }

        private static uint Average(uint a, uint b)
        {
            return ((a ^ b) & 0xfefefefe) / 2 + (a & b);
        }
        #endregion
    }
}
