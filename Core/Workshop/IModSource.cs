using System.Collections.Generic;

namespace ModTether.Core.Workshop
{
    /// <summary>A mod to start a project from. The app hands one over, so the Workshop needn't know how mods are installed.</summary>
    public interface IModSource
    {
        string Name { get; }
        string Version { get; }
        string Author { get; }
        /// <summary>Its page on the internet, or null.</summary>
        string Page { get; }

        /// <summary>From each file's place in the game folder, such as Data/Textures/a.dds, to where it can be copied from now.</summary>
        IReadOnlyDictionary<string, string> Files { get; }
    }
}
