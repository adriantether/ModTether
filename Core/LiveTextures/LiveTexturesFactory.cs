namespace ModTether.Core.LiveTextures
{
    /// <summary>The one place that decides how textures are read and looked up for the live view. To do that another way, return your own ILiveTextures here.</summary>
    public static class LiveTexturesFactory
    {
        public static ILiveTextures Create(ILiveSource source)
        {
            return new LiveTexturesGuard(new LiveTexturesEngine(source));
        }
    }
}
