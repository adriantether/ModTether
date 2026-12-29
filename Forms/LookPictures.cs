using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>Puts the pictures that ILooks makes on the screen.</summary>
    internal static class LookPictures
    {
        /// <param name="picture">Null to empty the box.</param>
        public static void Put(PictureBox box, LookPicture picture)
        {
            Image old = box.Image;
            Bitmap image = null;
            if (picture != null)
            {
                image = new Bitmap(picture.Width, picture.Height, PixelFormat.Format32bppArgb);
                BitmapData data = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.WriteOnly, image.PixelFormat);
                Marshal.Copy(picture.Pixels, 0, data.Scan0, picture.Pixels.Length);
                image.UnlockBits(data);
            }
            box.Image = image;
            old?.Dispose();
        }
    }
}
