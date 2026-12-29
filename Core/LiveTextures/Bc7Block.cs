using System;

namespace ModTether.Core.LiveTextures
{
    /// <summary>
    /// Unpacks a block of 4 x 4 pixels in the BC7 format, the finest that Paint.NET offers for the game. Each block has two, four or six colours, and for
    /// each pixel how far it is from one to the other. The format is Microsoft's: https://learn.microsoft.com/windows/win32/direct3d11/bc7-format
    /// </summary>
    internal static class Bc7Block
    {
        /// <summary>For each of the eight kinds of block.</summary>
        private struct Kind
        {
            public int Groups, GroupBits, ColourBits, AlphaBits, StepBits, ExtraStepBits;
            /// <summary>1 if each colour has a last bit of its own, and 2 if two of them share one.</summary>
            public int LastBits;

            public Kind(int groups, int groupBits, int colourBits, int alphaBits, int lastBits, int stepBits, int extraStepBits)
            {
                Groups = groups;
                GroupBits = groupBits;
                ColourBits = colourBits;
                AlphaBits = alphaBits;
                LastBits = lastBits;
                StepBits = stepBits;
                ExtraStepBits = extraStepBits;
            }
        }

        private static readonly Kind[] Kinds =
        {
            new Kind(3, 4, 4, 0, 1, 3, 0), new Kind(2, 6, 6, 0, 2, 3, 0), new Kind(3, 6, 5, 0, 0, 2, 0), new Kind(2, 6, 7, 0, 1, 2, 0),
            new Kind(1, 0, 5, 6, 0, 2, 3), new Kind(1, 0, 7, 8, 0, 2, 2), new Kind(1, 0, 7, 7, 1, 4, 0), new Kind(2, 6, 5, 5, 1, 2, 0)
        };

        // Which pixels go together, for blocks with two groups and with three. A letter is the pixel in its group that has one bit less.
        private static readonly string[] InTwo =
        {
            "a01100110011001b", "a00100010001000b", "a11101110111011b", "a00100110011011b", "a00000010001001b", "a01101110111111b", "a00100110111111b", "a00000010011011b",
            "a00000000001001b", "a01101111111111b", "a00000010111111b", "a00000000001011b", "a00101111111111b", "a00000001111111b", "a00011111111111b", "a00000000000111b",
            "a00010001110111b", "a1b1000100000000", "a0000000b0001110", "a1b1001100010000", "a0b1000100000000", "a0001000b1001110", "a0000000b0001100", "a11100110011000b",
            "a0b1000100010000", "a0001000b0001100", "a1b0011001100110", "a0b1011001101100", "a0010111b1101000", "a0001111b1110000", "a1b1000110001110", "a0b1100110011100",
            "a10101010101010b", "a00011110000111b", "a10110b001011010", "a0110011b1001100", "a0b1110000111100", "a1010101b0101010", "a11010010110100b", "a10110101010010b",
            "a1b1001111001110", "a0010011b1001000", "a0b1001001001100", "a0b1101111011100", "a1b0100110010110", "a01111001100001b", "a11001101001100b", "a00001b001100000",
            "a10011b001000000", "a0b0011100100000", "a00000b001110010", "a0000100b1100100", "a11011001001001b", "a01101101100100b", "a1b0001110011100", "a0b1100111000110",
            "a11011001100100b", "a11000110011100b", "a11111101000000b", "a00110001110011b", "a00011110011001b", "a0b1001111110000", "a0b0001011101110", "a10001000111011b"
        };

        private static readonly string[] InThree =
        {
            "a01b00110221222c", "a00b0011c2112221", "a0002001c211221b", "a22c00220011011b", "a0000000b122112c", "a01b00110022002c", "a02c00221111111b", "a0110011c211221b",
            "a0000000b111222c", "a0001111b111222c", "a00011b12222222c", "a01200b20012001c", "a11201b20112011c", "a1220b220122012c", "a01b01121122122c", "a01b2001c2002220",
            "a00b00110112112c", "a11b0011c0012200", "a0001122b122112c", "a02c00220022111b", "a11b01110222022c", "a00b0001c2212221", "a00000b10122012c", "a0001100c2b02210",
            "a12c0b2200110000", "a0120012b122222c", "a11012c1b2210110", "a00001b012c11221", "a0221102b102002c", "a1100b102002222c", "a011012201c2001b", "a0002000c211222b",
            "a0000002b122122c", "a22c00220012001b", "a01b00120022022c", "a1200b2001c00120", "a00011b122c20000", "a1201201c0b20120", "a1202012bc010120", "a011220011c2001b",
            "a01111c22200001b", "a10b01012222222c", "a0000000c121212b", "a0221b220022112c", "a02c00110022001b", "a22012c10220122b", "a10122c22222010b", "a0002121c121212b",
            "a10b01010101222c", "a22c01110222011b", "a0021b120002111c", "a0002b122112211c", "a2220b110111022c", "a0021112b112000c", "a1100b100110222c", "a000000021b2211c",
            "a1100b102222222c", "a022001100b1002c", "a0221122b122002c", "a000000000002b1c", "a00c00010002000b", "a22212220222b22c", "a10b22222222222c", "a11b2011c2012220"
        };

        private const string AsOne = "a000000000000000";
        private static readonly int[][] Steps = { null, null, new[] { 0, 21, 43, 64 }, new[] { 0, 9, 18, 27, 37, 46, 55, 64 }, new[] { 0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64 } };

        private struct Bits
        {
            private ulong _low, _high;

            public Bits(byte[] data, int at)
            {
                _low = BitConverter.ToUInt64(data, at);
                _high = BitConverter.ToUInt64(data, at + 8);
            }

            public int Read(int count)
            {
                if (count == 0)
                    return 0;
                int value = (int)(_low & (1UL << count) - 1);
                _low = _low >> count | _high << 64 - count;
                _high >>= count;
                return value;
            }
        }

        /// <param name="pixels">Gets 16 of them, row by row, each as alpha, red, green and blue.</param>
        public static void Unpack(byte[] data, int at, int[] pixels)
        {
            var bits = new Bits(data, at);
            int number = 0;
            while (number < 8 && bits.Read(1) == 0)
                number++;
            if (number == 8)
            {
                Array.Clear(pixels, 0, 16); // There's no such kind.
                return;
            }
            Kind kind = Kinds[number];
            int shape = bits.Read(kind.GroupBits);
            string groups = kind.Groups == 1 ? AsOne : kind.Groups == 2 ? InTwo[shape] : InThree[shape];
            int swap = kind.ExtraStepBits > 0 ? bits.Read(2) : 0;
            bool isOtherWay = number == 4 && bits.Read(1) == 1; // The finer steps are then for the colours.
            int ends = kind.Groups * 2;
            var colours = new int[ends, 4];
            for (int part = 0; part < 4; part++)
                for (int i = 0; i < ends; i++)
                    colours[i, part] = bits.Read(part == 3 ? kind.AlphaBits : kind.ColourBits);
            ReadLastBits(ref bits, kind, colours, ends);

            int[] first = ReadSteps(ref bits, kind.StepBits, groups), second = kind.ExtraStepBits > 0 ? ReadSteps(ref bits, kind.ExtraStepBits, AsOne) : first;
            int[] weights = Steps[kind.StepBits], extraWeights = kind.ExtraStepBits > 0 ? Steps[kind.ExtraStepBits] : weights;
            for (int i = 0; i < 16; i++)
            {
                int group = GroupOf(groups[i]) * 2, forColour = weights[first[i]], forAlpha = extraWeights[second[i]];
                if (isOtherWay)
                    (forColour, forAlpha) = (forAlpha, forColour);
                int red = Mix(colours, group, 0, forColour), green = Mix(colours, group, 1, forColour), blue = Mix(colours, group, 2, forColour), alpha = Mix(colours, group, 3, forAlpha);
                if (swap == 1)
                    (alpha, red) = (red, alpha);
                else if (swap == 2)
                    (alpha, green) = (green, alpha);
                else if (swap == 3)
                    (alpha, blue) = (blue, alpha);
                pixels[i] = alpha << 24 | red << 16 | green << 8 | blue;
            }
        }

        /// <summary>And makes them all go from 0 to 255.</summary>
        private static void ReadLastBits(ref Bits bits, Kind kind, int[,] colours, int ends)
        {
            int extra = kind.LastBits == 0 ? 0 : 1;
            var last = new int[ends];
            for (int i = 0; i < ends && extra == 1; i++)
                last[i] = kind.LastBits == 2 && i % 2 == 1 ? last[i - 1] : bits.Read(1);
            for (int i = 0; i < ends; i++)
                for (int part = 0; part < 4; part++)
                {
                    int size = (part == 3 ? kind.AlphaBits : kind.ColourBits) + extra;
                    if (part == 3 && kind.AlphaBits == 0)
                    {
                        colours[i, part] = 255;
                        continue;
                    }
                    int value = (extra == 0 ? colours[i, part] : colours[i, part] << 1 | last[i]) << 8 - size;
                    colours[i, part] = value | value >> size;
                }
        }

        private static int[] ReadSteps(ref Bits bits, int size, string groups)
        {
            var steps = new int[16];
            for (int i = 0; i < 16; i++)
                steps[i] = bits.Read(groups[i] >= 'a' ? size - 1 : size);
            return steps;
        }

        private static int GroupOf(char letter)
        {
            return letter >= 'a' ? letter - 'a' : letter - '0';
        }

        private static int Mix(int[,] colours, int group, int part, int weight)
        {
            return colours[group, part] * (64 - weight) + colours[group + 1, part] * weight + 32 >> 6;
        }
    }
}
