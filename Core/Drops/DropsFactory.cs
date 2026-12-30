namespace ModTether.Core.Drops
{
    /// <summary>The one place that decides how the user's items get into the world. To do it another way, return your own IDrops here.
    /// To leave it out, return new NoDrops().</summary>
    internal static class DropsFactory
    {
        public static IDrops Create()
        {
            return new DropsEngine();
        }
    }
}
