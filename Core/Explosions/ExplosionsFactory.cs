namespace ModTether.Core.Explosions
{
    /// <summary>The one place that decides how explosions are read and changed. To do it another way, return your own IExplosions here.
    /// To leave explosions out, return new NoExplosions().</summary>
    internal static class ExplosionsFactory
    {
        public static IExplosions Create()
        {
            return new ExplosionsEngine();
        }
    }
}
