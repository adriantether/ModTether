using System;
using System.IO;
using System.Text;

namespace ModTether.Core.Workshop
{
    /// <summary>
    /// Makes the start of a .dds file. Texture archives only keep the picture's size and format, so it has to be written again when one is taken out.
    /// The layout is Microsoft's: https://learn.microsoft.com/windows/win32/direct3ddds/dx-graphics-dds-pguide
    /// </summary>
    internal static class TextureHeader
    {
        public static byte[] Make(int width, int height, int mips, int format, bool isCube)
        {
            int blockSize = BlockSize(format);
            string code = OldCode(format);
            var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream))
            {
                writer.Write(Encoding.ASCII.GetBytes("DDS "));
                writer.Write(124);
                writer.Write(0x1007 | (mips > 1 ? 0x20000 : 0) | (blockSize > 0 ? 0x80000 : 0x8));
                writer.Write(height);
                writer.Write(width);
                writer.Write(blockSize > 0 ? Math.Max(1, (width + 3) / 4) * Math.Max(1, (height + 3) / 4) * blockSize : width * PixelSize(format));
                writer.Write(0); // Depth
                writer.Write(mips);
                writer.Write(new byte[44]);
                writer.Write(32);
                writer.Write(4); // The format is given as a code of four letters.
                writer.Write(Encoding.ASCII.GetBytes(code ?? "DX10"));
                writer.Write(new byte[20]);
                writer.Write(0x1000 | (mips > 1 ? 0x400000 : 0) | (mips > 1 || isCube ? 0x8 : 0));
                writer.Write(isCube ? 0xFE00 : 0);
                writer.Write(new byte[12]);
                if (code == null)
                {
                    writer.Write(format);
                    writer.Write(3); // A flat picture
                    writer.Write(isCube ? 4 : 0);
                    writer.Write(1);
                    writer.Write(0);
                }
            }
            return stream.ToArray();
        }

        /// <summary>The code that older programs know a format by, or null if it doesn't have one.</summary>
        private static string OldCode(int format)
        {
            switch (format)
            {
                case 71: return "DXT1"; // BC1
                case 74: return "DXT3"; // BC2
                case 77: return "DXT5"; // BC3
                case 80: return "BC4U";
                case 83: return "BC5U";
                default: return null;
            }
        }

        /// <summary>The size of each block of 4 x 4 pixels, or 0 for a format that isn't in blocks.</summary>
        private static int BlockSize(int format)
        {
            if ((format >= 70 && format <= 72) || (format >= 79 && format <= 81))
                return 8;
            return (format >= 73 && format <= 78) || (format >= 82 && format <= 84) || (format >= 94 && format <= 99) ? 16 : 0;
        }

        private static int PixelSize(int format)
        {
            if (format <= 4)
                return 16;
            if (format <= 8)
                return 12;
            if (format <= 22)
                return 8;
            if (format <= 47 || (format >= 87 && format <= 93) || format == 67)
                return 4;
            return format <= 59 || format == 85 || format == 86 || format == 115 ? 2 : 1;
        }
    }
}
