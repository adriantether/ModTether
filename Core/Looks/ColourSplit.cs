using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Tells the two main colours of a texture apart, such as the blue and the yellow of a vault suit. It sorts a small version of the picture into
    /// two groups of colours that are alike, and then says for any colour how much it belongs to the second. It also goes by what's around a spot:
    /// a bit of yellow dirt on something blue is still a part of the blue.
    /// </summary>
    internal class ColourSplit
    {
        private const int Rounds = 15;
        private const float LightCounts = 0.5f; // Folds and dirt make the same colour lighter and darker, so that counts for less than the colour itself.
        private const float Dark = 0.12f; // Nearly black has hardly any colour, and this stops it from counting as a strong one.
        private const float Empty = 0.06f; // How much of the picture one exact colour takes up before it's the empty space between the pieces.
        private const float Soft = 0.12f; // How wide the change from one to the other is. Without that, the edges get jagged.

        // When it's not worth it: hardly any of the second, too much alike, or mixed together all over, like rust.
        private const float LeastShare = 0.04f, LeastApart = 1.9f, LeastTogether = 0.4f;
        private const float Neat = 0.55f; // Below this, the edges between the two are rather rough.

        private const int Reach = 2; // How far around a spot it looks.
        private const float Hardly = 0.3f, Mostly = 0.75f; // How much of what's around has to be the second colour.

        private readonly float[] _first, _second;
        private readonly Zone[] _zones;
        private readonly int _width, _height;

        /// <summary>What an area is.</summary>
        public enum Zone : byte
        {
            /// <summary>It has both, so go by the colour of each spot.</summary>
            Mixed,
            Main,
            Second
        }

        /// <summary>True if the two are different enough, and are in places of their own.</summary>
        public bool IsClear { get; }

        /// <summary>True if the two are so mixed that it's only just worth it.</summary>
        public bool IsRough
        {
            get { return Together < Neat; }
        }

        /// <param name="picture">With the colours as the game shows them.</param>
        public ColourSplit(LookPicture picture)
        {
            int[] pixels = picture.Pixels;
            var counts = new Dictionary<int, int>();
            foreach (int pixel in pixels)
                counts[pixel] = counts.TryGetValue(pixel, out int count) ? count + 1 : 1;
            var empty = new HashSet<int>(counts.Where(c => c.Value > pixels.Length * Empty).Select(c => c.Key));
            float[][] places = pixels.Select(p => empty.Contains(p) ? null : Place(Dye.Split(p))).ToArray();
            float[][] used = places.Where(p => p != null).ToArray();
            if (used.Length < 100)
                return;

            _first = Average(used);
            _second = used.OrderByDescending(p => Apart(p, _first)).ElementAt(used.Length / 50); // Not the very furthest, as that's a stray spot.
            for (int i = 0; i < Rounds; i++)
            {
                ILookup<bool, float[]> groups = used.ToLookup(p => Apart(p, _second) < Apart(p, _first));
                if (!groups[true].Any() || !groups[false].Any())
                    return;
                _first = Average(groups[false]);
                _second = Average(groups[true]);
            }
            if (used.Count(IsSecond) > used.Length / 2)
                (_first, _second) = (_second, _first);

            float share = used.Count(IsSecond) / (float)used.Length;
            float spread = (float)Math.Sqrt(used.Average(p => Math.Pow(Math.Min(Apart(p, _first), Apart(p, _second)), 2)));
            Share = share;
            Distance = Apart(_first, _second) / Math.Max(spread, 0.001f);
            _width = picture.Width;
            _height = picture.Height;
            _zones = FindZones(places);
            Together = Enumerable.Range(0, places.Length).Count(i => places[i] != null && IsSecond(places[i]) && _zones[i] == Zone.Second) / (share * used.Length);
            IsClear = share >= LeastShare && Distance >= LeastApart && Together >= LeastTogether;
        }

        /// <summary>How much of it is the second colour, how different the two are for their spread, and how much of the second is in one piece.</summary>
        internal float Share, Distance, Together;

        private bool IsSecond(float[] place)
        {
            return Apart(place, _second) < Apart(place, _first);
        }

        private Zone[] FindZones(float[][] places)
        {
            var zones = new Zone[places.Length];
            for (int i = 0; i < places.Length; i++)
            {
                int second = 0, all = 0;
                for (int y = Math.Max(0, i / _width - Reach); y <= Math.Min(_height - 1, i / _width + Reach); y++)
                {
                    for (int x = Math.Max(0, i % _width - Reach); x <= Math.Min(_width - 1, i % _width + Reach); x++)
                    {
                        float[] place = places[y * _width + x];
                        all += place == null ? 0 : 1;
                        second += place != null && IsSecond(place) ? 1 : 0;
                    }
                }
                zones[i] = second <= all * Hardly ? Zone.Main : second >= all * Mostly ? Zone.Second : Zone.Mixed;
            }
            return zones;
        }

        /// <param name="across">From 0 at the left to 1 at the right.</param>
        /// <param name="down">From 0 at the top to 1 at the bottom.</param>
        public Zone ZoneAt(float across, float down)
        {
            return _zones[Math.Min(_height - 1, (int)(down * _height)) * _width + Math.Min(_width - 1, (int)(across * _width))];
        }

        /// <summary>Where a colour is among all the others: how red or green it is, how yellow or blue, and how light.</summary>
        private static float[] Place(float[] colour)
        {
            float light = Dye.Light(colour), strength = 1 / (light + Dark);
            return new[] { (colour[0] - colour[1]) * strength, ((colour[0] + colour[1]) / 2 - colour[2]) * strength, light * LightCounts };
        }

        private static float[] Average(IEnumerable<float[]> places)
        {
            var sum = new float[3];
            int count = 0;
            foreach (float[] place in places)
            {
                for (int i = 0; i < 3; i++)
                    sum[i] += place[i];
                count++;
            }
            return sum.Select(s => s / count).ToArray();
        }

        private static float Apart(float[] one, float[] other)
        {
            float a = one[0] - other[0], b = one[1] - other[1], c = one[2] - other[2];
            return (float)Math.Sqrt(a * a + b * b + c * c);
        }

        /// <summary>From 0 for the main colour to 1 for the second.</summary>
        public float SecondPart(float[] colour, Zone zone)
        {
            if (zone != Zone.Mixed)
                return zone == Zone.Second ? 1 : 0;
            float[] place = Place(colour);
            float first = Apart(place, _first), second = Apart(place, _second);
            float part = ((first - second) / Math.Max(first + second, 0.001f) + Soft) / (2 * Soft);
            return Math.Max(0, Math.Min(1, part));
        }
    }
}
