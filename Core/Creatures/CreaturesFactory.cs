using ModTether.Core.EasyEdits;

namespace ModTether.Core.Creatures
{
    /// <summary>The one place that decides how creatures are changed. To do it another way, return your own ICreatures here.</summary>
    public static class CreaturesFactory
    {
        /// <summary>Whether the Workshop has a button for this. Make it false to leave creatures out of the app.</summary>
        public static readonly bool IsOn = true;

        /// <param name="game">Where to look for the creatures.</param>
        /// <param name="folder">Where the plugin with the changes goes: the Data folder of the user's mod.</param>
        /// <param name="name">The mod's name, for the plugin.</param>
        public static ICreatures Create(IGameSource game, string folder, string name, string author)
        {
            return new CreaturesGuard(new CreaturesEngine(game, folder, name, author));
        }
    }
}
