namespace ModTether.Core.Looks
{
    /// <summary>The one place that decides what does the recolouring. To use something else, return your own ILooks here.</summary>
    public static class LooksFactory
    {
        /// <param name="game">Where to get the game's files.</param>
        /// <param name="folder">Where the new files go: the Data folder of the user's mod.</param>
        public static ILooks Create(ILookSource game, string folder)
        {
            return new LooksGuard(new LooksEngine(game, folder));
        }
    }
}
