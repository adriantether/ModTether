using System;
using System.Drawing;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Works out the new colours for a texture. How light or dark each spot is next to the rest is what makes the folds, scratches and dirt, so
    /// that's kept, and only the colour itself is replaced. An average spot gets exactly the colour that was chosen.
    /// </summary>
    internal class Dye
    {
        private const int SampleSize = 128;
        private const float Unused = 0.03f; // Darker than this is mostly the empty space between the pieces.
        private const float Calm = 0.75f; // Brings light and dark a little closer together. Rust has so much of both that it would look like noise.
        private const float Shine = 0.6f; // How much of what is too bright for one colour goes to the others.

        private readonly LookPicture _strip;
        private readonly int _row;
        private readonly float _usual;
        private readonly float[] _colour;

        /// <param name="strip">The colours to use for a grey texture, or null if it has its own.</param>
        /// <param name="shade">Which row of those, from 0 to 1.</param>
        public Dye(TextureFile texture, TextureFile strip, float shade, Color colour)
        {
            _strip = strip?.Picture(int.MaxValue, null);
            _row = _strip == null ? 0 : Math.Min(_strip.Height - 1, (int)(shade * _strip.Height));
            _colour = Split(colour.ToArgb());
            float[] lights = texture.Picture(SampleSize, null).Pixels.Select(p => Light(Real(Split(p)))).Where(l => l > Unused).ToArray();
            _usual = lights.Length == 0 ? 0.5f : lights.Average();
        }

        private static float[] Split(int pixel)
        {
            return new[] { (pixel >> 16 & 255) / 255f, (pixel >> 8 & 255) / 255f, (pixel & 255) / 255f };
        }

        private static float Light(float[] colour)
        {
            return colour[0] * 0.299f + colour[1] * 0.587f + colour[2] * 0.114f;
        }

        /// <summary>The colour that the game shows for one in the texture. With a strip, the green in it says how far along that is.</summary>
        private float[] Real(float[] colour)
        {
            return _strip == null ? colour : Split(_strip.Pixels[_row * _strip.Width + Math.Min(_strip.Width - 1, (int)(colour[1] * _strip.Width))]);
        }

        /// <summary>What it looks like without a new colour.</summary>
        public void Show(float[] colour)
        {
            Real(colour).CopyTo(colour, 0);
        }

        public void Paint(float[] colour)
        {
            float light = Light(Real(colour)) / _usual;
            light = (float)Math.Pow(light, Calm);
            for (int i = 0; i < 3; i++)
                colour[i] = _colour[i] * light;
            float over = colour.Max() - 1;
            for (int i = 0; i < 3 && over > 0; i++)
                colour[i] = Math.Min(1, colour[i] + over * Shine);
        }
    }
}
