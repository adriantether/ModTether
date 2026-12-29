namespace ModTether.Core.Pictures
{
    /// <summary>The one place that decides how pictures are opened. To do that another way, return your own IPictureReader here.</summary>
    public static class PictureReaderFactory
    {
        public static IPictureReader Create()
        {
            return new PictureGuard(new PictureReader());
        }
    }
}
