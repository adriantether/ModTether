using System;
using System.Text;

namespace ModTether.Core.Pictures
{
    /// <summary>
    /// Opens a WebP file, the kind of picture that Nexus Mods sends, even for names that end in .png.
    /// The picture in it is stored in one of two ways: like a photo (WebpPhoto) or exactly (WebpExact).
    /// The classes that start with Webp are based on golang.org/x/image, see "WebP licence.txt".
    /// </summary>
    internal static class WebpFile
    {
        private const int FileStart = 12, ChunkStart = 8, FrameStart = 16;

        /// <summary>Far more than any picture on a web page. A damaged file could ask for gigabytes.</summary>
        private const int MostPixels = 100000000;

        public static bool IsWebp(byte[] file)
        {
            return file != null && file.Length > FileStart && NameAt(file, 0) == "RIFF" && NameAt(file, 8) == "WEBP";
        }

        public static Pixels Read(byte[] file)
        {
            return ReadChunks(file, FileStart, file.Length) ?? throw Damaged();
        }

        internal static PictureException Damaged()
        {
            return new PictureException("The picture is damaged.");
        }

        internal static void CheckSize(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw Damaged();
            if ((long)width * height > MostPixels)
                throw new PictureException("The picture is too big to show.");
        }

        private static Pixels ReadChunks(byte[] file, int from, int to)
        {
            int alphaAt = -1, alphaEnd = 0;
            while (from + ChunkStart <= to)
            {
                string name = NameAt(file, from);
                uint length = BitConverter.ToUInt32(file, from + 4);
                from += ChunkStart;
                int end = (int)Math.Min(to, from + (long)length);
                switch (name)
                {
                    case "ALPH":
                        alphaAt = from;
                        alphaEnd = end;
                        break;
                    case "VP8 ":
                        WebpPhoto photo = WebpPhoto.Read(file, from, end);
                        return photo.ToPixels(alphaAt < 0 ? null : ReadAlpha(file, alphaAt, alphaEnd, photo.Width, photo.Height));
                    case "VP8L":
                        return WebpExact.Read(file, from, end);
                    case "ANMF": // A moving picture. The first one will do.
                        return ReadChunks(file, Math.Min(end, from + FrameStart), end);
                }
                from = (int)Math.Min(to, from + (long)length + (length & 1));
            }
            return null;
        }

        /// <summary>How see-through each dot is, which a photo keeps apart from its colours.</summary>
        private static byte[] ReadAlpha(byte[] file, int from, int to, int width, int height)
        {
            if (from >= to)
                throw Damaged();
            int kind = file[from] & 3, filter = file[from] >> 2 & 3;
            from++;
            var alpha = new byte[width * height];
            if (kind == 0)
            {
                if (to - from < alpha.Length)
                    throw Damaged();
                Buffer.BlockCopy(file, from, alpha, 0, alpha.Length);
            }
            else if (kind == 1)
            {
                uint[] pixels = WebpExact.ReadPixels(file, from, to, width, height);
                for (int i = 0; i < alpha.Length; i++)
                    alpha[i] = (byte)(pixels[i] >> 8);
            }
            else
                throw Damaged();
            if (filter != 0)
                Unfilter(alpha, width, filter);
            return alpha;
        }

        /// <summary>The file only has the difference with the dots before it.</summary>
        private static void Unfilter(byte[] alpha, int width, int filter)
        {
            const int fromLeft = 1, fromAbove = 2;
            for (int i = 1; i < alpha.Length; i++)
            {
                int guess;
                if (i < width)
                    guess = alpha[i - 1];
                else if (i % width == 0 || filter == fromAbove)
                    guess = alpha[i - width];
                else if (filter == fromLeft)
                    guess = alpha[i - 1];
                else
                    guess = Math.Max(0, Math.Min(255, alpha[i - 1] + alpha[i - width] - alpha[i - width - 1]));
                alpha[i] = (byte)(alpha[i] + guess);
            }
        }

        private static string NameAt(byte[] file, int at)
        {
            return Encoding.ASCII.GetString(file, at, 4);
        }
    }
}
