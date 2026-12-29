using System;
using System.Collections.Generic;

namespace ModTether.Core.Looks
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class LooksException : Exception
    {
        public LooksException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>A material that takes the place of another.</summary>
    public class LookMaterial
    {
        /// <summary>Its place in the game's materials folder.</summary>
        public string Name { get; set; }
        /// <summary>For one that gets its colours from a strip of them: which ones, from 0 to 1. Null to leave that to the material.</summary>
        public float? Shade { get; set; }
    }

    /// <summary>A model that an item uses.</summary>
    public class LookModel
    {
        /// <summary>Its place in the game's meshes folder.</summary>
        public string Name { get; set; }
        /// <summary>The materials that this item already uses in place of the model's own.</summary>
        public Dictionary<string, LookMaterial> Swaps { get; set; } = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>One texture of an item, with all the materials that use it.</summary>
    public class LookPart
    {
        /// <summary>From the name of its file.</summary>
        public string Name { get; set; }
        /// <summary>True to give this part the colour.</summary>
        public bool IsChosen { get; set; }
        /// <summary>True for a picture on top of something else, such as a badge or a number. Those start out not chosen.</summary>
        public bool IsBadge { get; set; }

        internal string Texture;
        internal string Strip; // Where it gets its colours from, or null if the texture has them itself.
        internal float Shade;
        internal readonly List<string> Materials = new List<string>();
    }

    /// <summary>What an item looks like.</summary>
    public class ItemLook
    {
        public List<LookPart> Parts { get; } = new List<LookPart>();
        /// <summary>Why it can't have another colour, or null if it can.</summary>
        public string Problem { get; set; }
        /// <summary>How many of its materials couldn't be read. Those stay as they are.</summary>
        public int Missed { get; set; }

        /// <summary>What each material in the models is for this item now.</summary>
        internal readonly Dictionary<string, LookMaterial> Materials = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>A picture without its transparency, as that means something else in most of the game's textures.</summary>
    public class LookPicture
    {
        public int Width { get; set; }
        public int Height { get; set; }
        /// <summary>Row by row, from the top, each as 0xFFRRGGBB.</summary>
        public int[] Pixels { get; set; }
    }
}
