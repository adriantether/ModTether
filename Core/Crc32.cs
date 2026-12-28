using System.IO;

namespace ModTether.Core
{
    /// <summary>The checksum that .7z and .zip files store for each file inside them.</summary>
    public static class Crc32
    {
        private static readonly uint[] Table = CreateTable();

        private static uint[] CreateTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint value = i;
                for (int bit = 0; bit < 8; bit++)
                    value = (value & 1) != 0 ? (value >> 1) ^ 0xEDB88320u : value >> 1;
                table[i] = value;
            }
            return table;
        }

        public static string OfFile(string path)
        {
            uint crc = 0xFFFFFFFFu;
            var buffer = new byte[1024 * 1024];
            using (FileStream stream = File.OpenRead(path))
            {
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < read; i++)
                        crc = (crc >> 8) ^ Table[(crc ^ buffer[i]) & 0xFF];
                }
            }
            return (crc ^ 0xFFFFFFFFu).ToString("X8");
        }
    }
}
