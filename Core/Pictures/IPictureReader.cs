using System.Drawing;

namespace ModTether.Core.Pictures
{
    /// <summary>Opens a picture from the web, also of the kinds that Windows doesn't know by itself.</summary>
    public interface IPictureReader
    {
        /// <summary>The picture in the file, for the caller to dispose. Throws a PictureException that says why, if it can't be shown.</summary>
        Bitmap Read(byte[] file);
    }
}
