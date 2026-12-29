namespace ModTether.Core.EasyEdits
{
    /// <summary>The one place that decides which editor is used. To use another, return your own IEasyEdits here.</summary>
    public static class EasyEditsFactory
    {
        /// <param name="game">Where to look for the items.</param>
        /// <param name="folder">Where the plugin with the changes goes: the Data folder of the user's mod.</param>
        /// <param name="name">The mod's name, for the plugin.</param>
        public static IEasyEdits Create(IGameSource game, string folder, string name, string author)
        {
            return new EasyEditsGuard(new EasyEditsEngine(game, folder, name, author));
        }
    }
}
