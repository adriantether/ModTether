using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>
    /// Which piece each place in a texture belongs to. A piece is a bit of the model that hangs together in the texture, such as a tank or a hose.
    /// Two that use the same bit of the texture, such as a left and a right one, can't have different colours, so those count as one.
    /// </summary>
    internal class PieceMap
    {
        private const int Side = 1024;
        private const float Shared = 0.5f; // How much of a piece has to be in an earlier one to be the same.
        private const float Alike = 0.42f; // How much the colours in a patch can differ. Blue cloth and brown leather are twice as far apart.
        private const float Whole = 0.7f; // A patch that takes up more of a piece than this is just the piece.
        private const int Growth = 1; // A patch goes this far over its edge, as that's blurred.
        private const int Margin = 6; // The game mixes in a bit of what's just outside a piece.

        private readonly short[] _map = Enumerable.Repeat((short)-1, Side * Side).ToArray();

        /// <summary>For a patch, the piece that it's on.</summary>
        private readonly Dictionary<int, int> _on = new Dictionary<int, int>();

        public int Count { get; private set; }

        /// <summary>Adds the pieces of a shape. Returns the number of the piece that each triangle is in.</summary>
        public int[] Add(ModelShape shape)
        {
            int[] groups = Group(shape);
            int triangles = shape.Corners.Length / 3;
            var cells = new Dictionary<int, HashSet<int>>();
            for (int i = 0; i < triangles; i++)
            {
                int group = groups[shape.Corners[i * 3]];
                if (!cells.TryGetValue(group, out HashSet<int> own))
                    cells[group] = own = new HashSet<int>();
                Cover(shape, i, own);
            }
            var pieces = new Dictionary<int, int>();
            // The large ones first, so that a bolt doesn't take over what it's on.
            foreach (KeyValuePair<int, HashSet<int>> group in cells.OrderByDescending(c => c.Value.Count))
            {
                IGrouping<short, int> most = group.Value.Where(c => _map[c] >= 0).GroupBy(c => _map[c]).OrderByDescending(g => g.Count()).FirstOrDefault();
                int piece = most != null && (most.Count() >= group.Value.Count * Shared || Count == short.MaxValue) ? most.Key : Count++;
                foreach (int cell in group.Value.Where(c => _map[c] < 0))
                    _map[cell] = (short)piece;
                pieces[group.Key] = piece;
            }
            return Enumerable.Range(0, triangles).Select(i => pieces[groups[shape.Corners[i * 3]]]).ToArray();
        }

        /// <summary>For each point, a number that is the same for all those that hang together.</summary>
        private static int[] Group(ModelShape shape)
        {
            int count = shape.InTexture.Length / 2;
            int[] next = Enumerable.Range(0, count).ToArray();
            int Find(int i)
            {
                while (next[i] != i)
                    i = next[i] = next[next[i]];
                return i;
            }
            for (int i = 0; i < shape.Corners.Length; i += 3)
            {
                next[Find(shape.Corners[i])] = Find(shape.Corners[i + 1]);
                next[Find(shape.Corners[i + 1])] = Find(shape.Corners[i + 2]);
            }
            // At a sharp edge there are two points in the same spot. That's still one piece, if they're in the same spot of the texture too.
            var spots = new Dictionary<(int, int, int, int, int), int>();
            for (int i = 0; i < count; i++)
            {
                int At(float number, int steps) => (int)Math.Round(number * steps);
                var spot = (At(shape.Places[i * 3], 50), At(shape.Places[i * 3 + 1], 50), At(shape.Places[i * 3 + 2], 50), At(shape.InTexture[i * 2], 2000), At(shape.InTexture[i * 2 + 1], 2000));
                if (spots.TryGetValue(spot, out int other))
                    next[Find(i)] = Find(other);
                else
                    spots[spot] = i;
            }
            return Enumerable.Range(0, count).Select(Find).ToArray();
        }

        private static int Cell(int across, int down)
        {
            return (down & (Side - 1)) * Side + (across & (Side - 1)); // Past the edge, the texture starts over.
        }

        private static void Cover(ModelShape shape, int triangle, HashSet<int> cells)
        {
            var x = new float[3];
            var y = new float[3];
            for (int i = 0; i < 3; i++)
            {
                int point = shape.Corners[triangle * 3 + i];
                x[i] = shape.InTexture[point * 2] * Side;
                y[i] = shape.InTexture[point * 2 + 1] * Side;
            }
            cells.Add(Cell((int)Math.Floor(x.Average()), (int)Math.Floor(y.Average()))); // Even the smallest has one.
            float area = (x[1] - x[0]) * (y[2] - y[0]) - (x[2] - x[0]) * (y[1] - y[0]);
            if (Math.Abs(area) < 0.01f || x.Max() - x.Min() > Side * 2 || y.Max() - y.Min() > Side * 2)
                return;
            for (int down = (int)Math.Floor(y.Min()); down <= y.Max(); down++)
            {
                for (int across = (int)Math.Floor(x.Min()); across <= x.Max(); across++)
                {
                    float a = across + 0.5f, b = down + 0.5f;
                    float one = ((a - x[0]) * (y[2] - y[0]) - (x[2] - x[0]) * (b - y[0])) / area, two = ((x[1] - x[0]) * (b - y[0]) - (a - x[0]) * (y[1] - y[0])) / area;
                    if (one >= 0 && two >= 0 && one + two <= 1)
                        cells.Add(Cell(across, down));
                }
            }
        }

        /// <summary>Call this once all the shapes are in. It makes each piece a little larger where there's room.</summary>
        public void Finish()
        {
            for (int round = 0; round < Margin; round++)
            {
                var old = (short[])_map.Clone();
                for (int i = 0; i < old.Length; i++)
                {
                    if (old[i] >= 0)
                        continue;
                    int across = i % Side, down = i / Side;
                    short piece = old[Cell(across - 1, down)];
                    piece = piece >= 0 ? piece : old[Cell(across + 1, down)];
                    piece = piece >= 0 ? piece : old[Cell(across, down - 1)];
                    _map[i] = piece >= 0 ? piece : old[Cell(across, down + 1)];
                }
            }
        }

        /// <summary>A number for a place, from 0 to 1 across and down. Past that, the texture starts over.</summary>
        public static int CellAt(float across, float down)
        {
            return Cell((int)Math.Floor(across * Side), (int)Math.Floor(down * Side));
        }

        /// <summary>The piece at a place, or -1. A patch only counts if it has a colour, and otherwise it's the piece that it's on.</summary>
        public int PieceAt(int cell, Func<int, bool> hasColour)
        {
            int piece = _map[cell];
            while (_on.Count > 0 && !hasColour(piece) && _on.TryGetValue(piece, out int under))
                piece = under;
            return piece;
        }

        /// <summary>
        /// The patch at a place: all that hangs together there, on the same piece, in about the same colour. That's for what is only painted on, such as
        /// a pocket. It gets a number of its own, or that of the piece if it's as good as all of it.
        /// </summary>
        /// <param name="picture">The original texture.</param>
        public int FindPatch(int cell, LookPicture picture)
        {
            short piece = _map[cell];
            if (piece < 0 || _on.ContainsKey(piece) || Count >= short.MaxValue)
                return piece;
            cell = Steady(picture, cell, piece);
            float[] start = ColourSplit.Place(Around(picture, cell, 3));
            var patch = new HashSet<int> { cell };
            var next = new Queue<int>(patch);
            while (next.Count > 0)
            {
                foreach (int beside in Beside(next.Dequeue()))
                {
                    if (_map[beside] == piece && !patch.Contains(beside) && ColourSplit.Apart(ColourSplit.Place(Around(picture, beside, 1)), start) < Alike)
                    {
                        patch.Add(beside);
                        next.Enqueue(beside);
                    }
                }
            }
            FillHoles(patch, piece);
            for (int i = 0; i < Growth; i++)
                patch.UnionWith(patch.SelectMany(Beside).Where(c => _map[c] == piece).ToList());
            if (patch.Count > _map.Count(p => p == piece) * Whole)
                return piece;
            int number = Count++;
            _on[number] = piece;
            foreach (int covered in patch)
                _map[covered] = (short)number;
            return number;
        }

        /// <summary>
        /// The place nearby where the colour changes least. A click right on an edge gives a mix of both sides, and that matches seams and dirt all over.
        /// </summary>
        private int Steady(LookPicture picture, int cell, short piece)
        {
            const int reach = 12, step = 3;
            int best = cell;
            float least = float.MaxValue;
            for (int down = -reach; down <= reach; down += step)
            {
                for (int across = -reach; across <= reach; across += step)
                {
                    int place = Cell(cell % Side + across, cell / Side + down);
                    if (_map[place] != piece)
                        continue;
                    float[] middle = ColourSplit.Place(Around(picture, place, 3));
                    float change = new[] { (-6, 0), (6, 0), (0, -6), (0, 6) }.Max(s => ColourSplit.Apart(middle, ColourSplit.Place(Around(picture, Cell(place % Side + s.Item1, place / Side + s.Item2), 3))));
                    change += 0.01f * (Math.Abs(down) + Math.Abs(across));
                    if (change < least)
                    {
                        least = change;
                        best = place;
                    }
                }
            }
            return best;
        }

        private static IEnumerable<int> Beside(int cell)
        {
            int across = cell % Side, down = cell / Side;
            yield return Cell(across - 1, down);
            yield return Cell(across + 1, down);
            yield return Cell(across, down - 1);
            yield return Cell(across, down + 1);
        }

        /// <summary>Stitches and buttons in a patch have another colour, but belong to it. Those are the bits that nothing else reaches.</summary>
        private void FillHoles(HashSet<int> patch, short piece)
        {
            var seen = new HashSet<int>();
            foreach (int first in patch.SelectMany(Beside).Where(c => !patch.Contains(c)).Distinct().ToList())
            {
                if (_map[first] != piece || !seen.Add(first))
                    continue;
                var hole = new List<int> { first };
                bool isOpen = false;
                for (int i = 0; i < hole.Count; i++)
                {
                    foreach (int beside in Beside(hole[i]).Where(c => !patch.Contains(c)))
                    {
                        if (_map[beside] != piece)
                            isOpen = true;
                        else if (seen.Add(beside))
                            hole.Add(beside);
                    }
                }
                if (!isOpen && hole.Count < patch.Count)
                    patch.UnionWith(hole);
            }
        }

        /// <summary>The average colour around a place, so that a single thread or scratch doesn't count.</summary>
        private static float[] Around(LookPicture picture, int cell, int reach)
        {
            int x = cell % Side * picture.Width / Side, y = cell / Side * picture.Height / Side, count = 0;
            var sum = new float[3];
            for (int down = Math.Max(0, y - reach); down <= Math.Min(picture.Height - 1, y + reach); down++)
            {
                for (int across = Math.Max(0, x - reach); across <= Math.Min(picture.Width - 1, x + reach); across++)
                {
                    float[] colour = Dye.Split(picture.Pixels[down * picture.Width + across]);
                    for (int i = 0; i < 3; i++)
                        sum[i] += colour[i];
                    count++;
                }
            }
            return sum.Select(s => s / count).ToArray();
        }
    }
}
