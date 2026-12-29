using System;
using System.Drawing;

namespace ModTether.Core.Pictures
{
    /// <summary>Stands in front of the real one, so that every error in there comes out as a PictureException. A damaged picture can go wrong anywhere.</summary>
    internal class PictureGuard : IPictureReader
    {
        private readonly IPictureReader _reader;

        public PictureGuard(IPictureReader reader)
        {
            _reader = reader;
        }

        public Bitmap Read(byte[] file)
        {
            try
            {
                return _reader.Read(file);
            }
            catch (Exception ex) when (!(ex is PictureException))
            {
                throw new PictureException("The picture is damaged, or of a kind that can't be shown.", ex);
            }
        }
    }
}
