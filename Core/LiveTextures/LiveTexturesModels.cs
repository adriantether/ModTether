using System;

namespace ModTether.Core.LiveTextures
{
    /// <summary>A problem to show the user in plain words.</summary>
    public class LiveTexturesException : Exception
    {
        public LiveTexturesException(string message, Exception inner = null) : base(message, inner) { }
    }

    /// <summary>How the colours are stored. They're in the order that Microsoft numbers them.</summary>
    public enum LiveFormat { Plain, Bc1, Bc2, Bc3, Bc4, Bc5, Bc7 }

    /// <summary>A texture as it was read.</summary>
    public class LiveTexture
    {
        /// <summary>Of the file itself.</summary>
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public LiveFormat Format { get; internal set; }
        /// <summary>How many times the picture is in there, each half the size of the one before. The game uses the small ones for things that are far away.</summary>
        public int Sizes { get; internal set; }

        /// <summary>The picture, which can be smaller than the file. Row by row, from the top, each as 0xFFRRGGBB.</summary>
        public int[] Pixels { get; internal set; }
        public int PictureWidth { get; internal set; }
        public int PictureHeight { get; internal set; }
    }

    /// <summary>A model that a texture is on.</summary>
    public class LiveModel
    {
        /// <summary>Its place in the game's meshes folder.</summary>
        public string Name { get; internal set; }
        /// <summary>For a texture that is only on it with some paint or upgrade: the material that the model has by itself, and the one that takes its place. Otherwise null.</summary>
        public string SwapFrom { get; internal set; }
        public string SwapTo { get; internal set; }
    }
}
