using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ModTether.Core.Pictures
{
    /// <summary>Reads WebP itself, since not every Windows can, and leaves the other kinds to Windows. It looks in the file for the kind, because the name is often wrong.</summary>
    internal class PictureReader : IPictureReader
    {
        public Bitmap Read(byte[] file)
        {
            return WebpFile.IsWebp(file) ? ToBitmap(WebpFile.Read(file)) : ReadWithWindows(file);
        }

        private static Bitmap ReadWithWindows(byte[] file)
        {
            try
            {
                using (var stream = new MemoryStream(file))
                using (Image picture = Image.FromStream(stream))
                    return new Bitmap(picture);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException || ex is ExternalException) // All three can mean that Windows doesn't know the kind.
            {
                throw new PictureException("Windows can't show this kind of picture (" + KindOf(file) + ").", ex);
            }
        }

        private static Bitmap ToBitmap(Pixels pixels)
        {
            var bitmap = new Bitmap(pixels.Width, pixels.Height, PixelFormat.Format32bppArgb);
            BitmapData data = bitmap.LockBits(new Rectangle(0, 0, pixels.Width, pixels.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                for (int y = 0; y < pixels.Height; y++)
                    Marshal.Copy(pixels.Argb, y * pixels.Width, data.Scan0 + y * data.Stride, pixels.Width);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return bitmap;
        }

        /// <summary>From the first letters in the file.</summary>
        private static string KindOf(byte[] file)
        {
            string start = new string(file.Take(12).Select(b => b >= 32 && b < 127 ? (char)b : '.').ToArray());
            return start.Contains("ftypavif") ? "AVIF" : start.TrimStart('.').StartsWith("<") ? "it's a web page" : "it starts with " + start;
        }
    }
}
