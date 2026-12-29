using System;
using System.Collections.Generic;
using System.Drawing;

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
        /// <summary>What it's for, to choose it by. Null for one that isn't worth showing, such as what you see of your own arms.</summary>
        public string Use { get; set; }
        /// <summary>Other models that fit onto this one, such as the barrel and the grip of a gun.</summary>
        public IReadOnlyList<string> Attached { get; set; } = new string[0];
        /// <summary>True to use the finer version of each model, that has _1 after its name, if there is one. It's left out if there are none.</summary>
        public bool IsCloseUp { get; set; }
        /// <summary>True for something that's best looked at from the side, such as a gun. Its front is then its side.</summary>
        public bool IsSideOn { get; set; }
        /// <summary>The materials that this item already uses in place of the model's own.</summary>
        public Dictionary<string, LookMaterial> Swaps { get; set; } = new Dictionary<string, LookMaterial>(StringComparer.OrdinalIgnoreCase);

        internal List<string> Files; // The names of all of them, once it's known which there are.
    }

    /// <summary>Which of the two colours a texture gets.</summary>
    public enum PartColour
    {
        /// <summary>Neither: it stays as it is.</summary>
        None,
        Main,
        Second,
        /// <summary>Each where the texture has its own two colours now. Only for one that CanSplit.</summary>
        Both
    }

    /// <summary>What the user picked. Null leaves the colour as it is.</summary>
    public class LookColours
    {
        public Color? Main { get; set; }
        public Color? Second { get; set; }

        /// <summary>True if a texture is any different with these.</summary>
        public bool Changes(LookPart part)
        {
            return part.Pieces.Count > 0 || (part.Colour != PartColour.None && part.Colour != PartColour.Second && Main != null) || (part.Colour != PartColour.None && part.Colour != PartColour.Main && Second != null);
        }
    }

    /// <summary>One texture of an item, with all the materials that use it.</summary>
    public class LookPart
    {
        /// <summary>From the name of its file.</summary>
        public string Name { get; set; }
        /// <summary>What this one gets. It starts with both if it has two clear colours, and otherwise the main one.</summary>
        public PartColour Colour { get; set; }
        /// <summary>True if it has two colours that can be told apart.</summary>
        public bool CanSplit { get; internal set; }
        /// <summary>True if those two are mixed in places, so that the edges between them aren't neat.</summary>
        public bool IsRough { get; internal set; }
        /// <summary>True for a picture on top of something else, such as a badge or a number. Those start out with no colour.</summary>
        public bool IsBadge { get; set; }

        /// <summary>The pieces that have a colour of their own, by number. That goes over the other colours. Null leaves a piece as it is on the original.</summary>
        public Dictionary<int, Color?> Pieces { get; } = new Dictionary<int, Color?>();

        /// <summary>True if this is where it gets its look from.</summary>
        /// <param name="texture">Its place in the Data folder, with forward slashes.</param>
        public bool IsFrom(string texture)
        {
            string name = GameNames.Below("textures", texture);
            return name == Texture || name == Strip;
        }

        internal PieceMap Map; // Null until a scene is opened.
        internal string Texture;
        internal string Strip; // Where it gets its colours from, or null if the texture has them itself.
        internal float Shade;
        internal ColourSplit Split; // Null if it can't be split.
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

        internal readonly List<LookModel> Models = new List<LookModel>();
        /// <summary>For each material, some places in its texture that it's used for: across, down, and how much is there.</summary>
        internal readonly Dictionary<string, List<float[]>> Places = new Dictionary<string, List<float[]>>();
        internal List<LookScene> Scenes; // Null until the first is opened.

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
