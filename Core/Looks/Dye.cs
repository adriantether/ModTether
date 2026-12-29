using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Works out the new colours for a texture. How light or dark each spot is next to the rest is what makes the folds, scratches and dirt, so
    /// that's kept, and only the colour itself is replaced. An average spot gets exactly the colour that was chosen. With two colours, each has an
    /// average of its own.
    /// </summary>
    internal class Dye
    {
        private const int SampleSize = 128;
        private const float Unused = 0.03f; // Darker than this is mostly the empty space between the pieces.
        private const float Calm = 0.75f; // Brings light and dark a little closer together. Rust has so much of both that it would look like noise.
        private const float Shine = 0.6f; // How much of what is too bright for one colour goes to the others.

        private readonly LookPicture _strip;
        private readonly int _row;
        private readonly ColourSplit _split;
        private readonly Ink _main = new Ink(), _second = new Ink();

        /// <summary>One of the two colours.</summary>
        private class Ink
        {
            public float[] Colour; // Null to leave it as it is.
            public float Usual = 0.5f; // How light the texture normally is there.
        }

        /// <param name="strip">The colours to use for a grey texture, or null if it has its own.</param>
        /// <param name="shade">Which row of those, from 0 to 1.</param>
        public Dye(TextureFile strip, float shade)
        {
            _strip = strip?.Picture(int.MaxValue, null);
            _row = _strip == null ? 0 : Math.Min(_strip.Height - 1, (int)(shade * _strip.Height));
        }

        /// <param name="split">Which places get the second colour, or null if it all gets the main one.</param>
        public Dye(TextureFile texture, TextureFile strip, float shade, Color? main, Color? second, ColourSplit split) : this(strip, shade)
        {
            _split = split;
            _main.Colour = main == null ? null : Split(main.Value.ToArgb());
            _second.Colour = second == null ? null : Split(second.Value.ToArgb());
            LookPicture sample = texture.Picture(SampleSize, null);
            List<float> mainLights = new List<float>(), secondLights = new List<float>();
            for (int i = 0; i < sample.Pixels.Length; i++)
            {
                float[] colour = Real(Split(sample.Pixels[i]));
                byte zone = Find((i % sample.Width + 0.5f) / sample.Width, (i / sample.Width + 0.5f) / sample.Height);
                if (Light(colour) > Unused)
                    (SecondPart(colour, zone) > 0.5f ? secondLights : mainLights).Add(Light(colour));
            }
            _main.Usual = mainLights.Count == 0 ? _main.Usual : mainLights.Average();
            _second.Usual = secondLights.Count == 0 ? _second.Usual : secondLights.Average();
        }

        /// <summary>For a place in the texture, what Paint needs to know about it.</summary>
        public byte Find(float across, float down)
        {
            return _split == null ? (byte)0 : (byte)_split.ZoneAt(across, down);
        }

        private float SecondPart(float[] colour, byte zone)
        {
            return _split == null ? 0 : _split.SecondPart(colour, (ColourSplit.Zone)zone);
        }

        public static float[] Split(int pixel)
        {
            return new[] { (pixel >> 16 & 255) / 255f, (pixel >> 8 & 255) / 255f, (pixel & 255) / 255f };
        }

        public static float Light(float[] colour)
        {
            return colour[0] * 0.299f + colour[1] * 0.587f + colour[2] * 0.114f;
        }

        /// <summary>The colour that the game shows for one in the texture. With a strip, the green in it says how far along that is.</summary>
        private float[] Real(float[] colour)
        {
            return _strip == null ? colour : Split(_strip.Pixels[_row * _strip.Width + Math.Min(_strip.Width - 1, (int)(colour[1] * _strip.Width))]);
        }

        /// <summary>What it looks like without a new colour.</summary>
        public void Show(float[] colour, byte kind)
        {
            Real(colour).CopyTo(colour, 0);
        }

        public void Paint(float[] colour, byte kind)
        {
            float[] real = Real(colour);
            float second = SecondPart(real, kind);
            float[] one = second < 1 ? With(_main, real) : null, other = second > 0 ? With(_second, real) : null;
            for (int i = 0; i < 3; i++)
                colour[i] = one == null ? other[i] : other == null ? one[i] : one[i] + (other[i] - one[i]) * second;
        }

        private static float[] With(Ink ink, float[] real)
        {
            if (ink.Colour == null)
                return real;
            float light = (float)Math.Pow(Light(real) / ink.Usual, Calm);
            float[] colour = ink.Colour.Select(c => c * light).ToArray();
            float over = colour.Max() - 1;
            return over <= 0 ? colour : colour.Select(c => Math.Min(1, c + over * Shine)).ToArray();
        }
    }
}
