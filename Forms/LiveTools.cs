using System;
using ModTether.Core.LiveTextures;
using ModTether.Core.Looks;

namespace ModTether.Forms
{
    /// <summary>What the live view works with. The main window makes these, as they need the game's files.</summary>
    internal class LiveTools
    {
        public ILiveTextures Textures;
        public ILooks Looks;
        /// <summary>Has Looks use this for a texture, given by its place in the Data folder, in place of the file itself.</summary>
        public Action<string, byte[]> Put;
    }
}
