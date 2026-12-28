using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace ModTether.Forms
{
    /// <summary>The app's own icon, which is stored inside the program.</summary>
    internal static class AppIcon
    {
        /// <param name="size">The size wanted, or 0 for all of them, so that Windows can choose.</param>
        /// <returns>Null if it can't be read, which is no reason not to open a window.</returns>
        public static Icon Load(int size)
        {
            try
            {
                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ModTether.ico"))
                    return size > 0 ? new Icon(stream, size, size) : new Icon(stream);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>The icon as a picture, or null.</summary>
        public static Image Draw(int size)
        {
            using (Icon icon = Load(256))
            {
                if (icon == null)
                    return null;
                using (Bitmap large = icon.ToBitmap())
                    return new Bitmap(large, new Size(size, size));
            }
        }
    }
}
