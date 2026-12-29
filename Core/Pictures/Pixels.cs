namespace ModTether.Core.Pictures
{
    /// <summary>An opened picture, one number for each dot: see-through, red, green and blue.</summary>
    internal class Pixels
    {
        public readonly int Width, Height;
        public readonly int[] Argb;

        public Pixels(int width, int height, int[] argb)
        {
            Width = width;
            Height = height;
            Argb = argb;
        }
    }
}
