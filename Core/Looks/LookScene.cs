using System;
using System.Collections.Generic;
using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>A bit of an item that can have a colour of its own.</summary>
    public struct LookPiece
    {
        public LookPart Part { get; set; }
        public int Number { get; set; }
        internal int Cell; // The place in its texture, for finding a patch there.

        public bool IsSame(LookPiece other)
        {
            return Part == other.Part && Number == other.Number;
        }
    }

    /// <summary>From where to look at something.</summary>
    public class LookAngle
    {
        /// <summary>How far it's turned around, in degrees. 0 is the front.</summary>
        public float Turn { get; set; }
        /// <summary>How far from above, in degrees. Below 0 is from below.</summary>
        public float Tilt { get; set; }
        /// <summary>1 to fit all of it in.</summary>
        public float Zoom { get; set; } = 1;
    }

    /// <summary>A picture of an item in 3D.</summary>
    public class LookDrawing : LookPicture
    {
        internal int[] Pieces; // For each pixel, a number in Known, or -1.
        internal int[] Cells; // And its place in the texture.
        internal List<LookPiece> Known;

        /// <summary>A patch has the same triangles as the piece that it's on, so this goes by the texture. Right at an edge that may have nothing.</summary>
        internal static int NumberAt(LookPiece known, int cell)
        {
            int number = known.Part.Map.PieceAt(cell, known.Part.Pieces.ContainsKey);
            return number < 0 ? known.Number : number;
        }

        /// <summary>What is at a place in the picture, or null for something that can't have a colour, such as skin.</summary>
        public LookPiece? PieceAt(int x, int y)
        {
            int piece = x < 0 || y < 0 || x >= Width || y >= Height ? -1 : Pieces[y * Width + x];
            if (piece < 0)
                return null;
            LookPiece known = Known[piece];
            return new LookPiece { Part = known.Part, Cell = Cells[y * Width + x], Number = NumberAt(known, Cells[y * Width + x]) };
        }
    }

    /// <summary>One of an item's models, ready to be drawn from any side.</summary>
    public class LookScene
    {
        internal class Triangle
        {
            public readonly float[] Places = new float[9], Facing = new float[9], InTexture = new float[6];
            public int Piece; // -1 for what can't have a colour.
        }

        private const float FromLeft = -0.45f, FromFront = 0.75f, FromAbove = 0.5f; // Where the light is.
        private const float Shade = 0.55f; // How light the darkest side is.
        private const int Plain = unchecked((int)0xFF8A8078), Empty = 0;

        internal readonly List<Triangle> Triangles = new List<Triangle>();
        internal readonly List<LookPiece> Pieces = new List<LookPiece>();

        /// <summary>How many there are to click.</summary>
        public int Count
        {
            get { return Pieces.Count; }
        }

        /// <param name="textures">The texture of each part, in the colours to show.</param>
        /// <param name="lit">The piece to show a little lighter, or null.</param>
        internal LookDrawing Draw(Dictionary<LookPart, LookPicture> textures, LookAngle angle, int width, int height, LookPiece? lit)
        {
            var drawing = new LookDrawing { Width = width, Height = height, Pixels = new int[width * height], Pieces = Enumerable.Repeat(-1, width * height).ToArray(), Cells = new int[width * height], Known = Pieces };
            if (Triangles.Count == 0 || width < 1 || height < 1)
                return drawing;
            var depths = Enumerable.Repeat(float.NegativeInfinity, width * height).ToArray();
            var low = Enumerable.Range(0, 3).Select(i => Triangles.Min(t => Math.Min(t.Places[i], Math.Min(t.Places[i + 3], t.Places[i + 6])))).ToArray();
            var high = Enumerable.Range(0, 3).Select(i => Triangles.Max(t => Math.Max(t.Places[i], Math.Max(t.Places[i + 3], t.Places[i + 6])))).ToArray();
            float reach = (float)Math.Sqrt(Enumerable.Range(0, 3).Sum(i => (high[i] - low[i]) * (high[i] - low[i]))) / 2;
            float scale = Math.Min(width, height) * 0.56f / Math.Max(reach, 0.001f) * angle.Zoom;
            double turn = (angle.Turn + 180) * Math.PI / 180, tilt = angle.Tilt * Math.PI / 180;
            float cosTurn = (float)Math.Cos(turn), sinTurn = (float)Math.Sin(turn), cosTilt = (float)Math.Cos(tilt), sinTilt = (float)Math.Sin(tilt);
            LookPicture[] pictures = Pieces.Select(p => textures[p.Part]).ToArray();

            var x = new float[3];
            var y = new float[3];
            var depth = new float[3];
            var light = new float[3];
            foreach (Triangle triangle in Triangles)
            {
                for (int i = 0; i < 3; i++)
                {
                    float a = triangle.Places[i * 3] - (low[0] + high[0]) / 2, b = triangle.Places[i * 3 + 1] - (low[1] + high[1]) / 2, c = triangle.Places[i * 3 + 2] - (low[2] + high[2]) / 2;
                    float side = a * cosTurn - b * sinTurn, away = a * sinTurn + b * cosTurn;
                    x[i] = width / 2f + side * scale;
                    y[i] = height / 2f - (c * cosTilt + away * sinTilt) * scale;
                    depth[i] = c * sinTilt - away * cosTilt;
                    a = triangle.Facing[i * 3];
                    b = triangle.Facing[i * 3 + 1];
                    c = triangle.Facing[i * 3 + 2];
                    side = a * cosTurn - b * sinTurn;
                    away = a * sinTurn + b * cosTurn;
                    float up = c * cosTilt + away * sinTilt, near = c * sinTilt - away * cosTilt;
                    float bright = side * FromLeft + near * FromFront + up * FromAbove;
                    light[i] = Shade + (1 - Shade) * Math.Max(0, near < 0 ? -bright : bright); // The back of something thin is lit too.
                }
                Fill(drawing, depths, triangle, x, y, depth, light, triangle.Piece < 0 ? null : pictures[triangle.Piece], triangle.Piece >= 0 && lit != null && Pieces[triangle.Piece].Part == lit.Value.Part ? lit : null);
            }
            return drawing;
        }

        private static void Fill(LookDrawing drawing, float[] depths, Triangle triangle, float[] x, float[] y, float[] depth, float[] light, LookPicture texture, LookPiece? lit)
        {
            float area = (x[1] - x[0]) * (y[2] - y[0]) - (x[2] - x[0]) * (y[1] - y[0]);
            if (Math.Abs(area) < 0.0001f)
                return;
            int left = Math.Max(0, (int)Math.Floor(Math.Min(x[0], Math.Min(x[1], x[2])))), right = Math.Min(drawing.Width - 1, (int)Math.Ceiling(Math.Max(x[0], Math.Max(x[1], x[2]))));
            int top = Math.Max(0, (int)Math.Floor(Math.Min(y[0], Math.Min(y[1], y[2])))), bottom = Math.Min(drawing.Height - 1, (int)Math.Ceiling(Math.Max(y[0], Math.Max(y[1], y[2]))));
            float[] uv = triangle.InTexture;
            for (int down = top; down <= bottom; down++)
            {
                for (int across = left; across <= right; across++)
                {
                    float a = across + 0.5f - x[0], b = down + 0.5f - y[0];
                    float one = (a * (y[2] - y[0]) - (x[2] - x[0]) * b) / area, two = ((x[1] - x[0]) * b - a * (y[1] - y[0])) / area, rest = 1 - one - two;
                    if (one < -0.001f || two < -0.001f || rest < -0.001f)
                        continue;
                    int at = down * drawing.Width + across;
                    float near = rest * depth[0] + one * depth[1] + two * depth[2];
                    if (near <= depths[at])
                        continue;
                    depths[at] = near;
                    drawing.Pieces[at] = triangle.Piece;
                    float u = rest * uv[0] + one * uv[2] + two * uv[4], v = rest * uv[1] + one * uv[3] + two * uv[5];
                    drawing.Cells[at] = PieceMap.CellAt(u, v);
                    bool isLit = lit != null && LookDrawing.NumberAt(drawing.Known[triangle.Piece], drawing.Cells[at]) == lit.Value.Number;
                    drawing.Pixels[at] = Lit(texture == null ? Plain : Sample(texture, u, v), rest * light[0] + one * light[1] + two * light[2], isLit);
                }
            }
        }

        private static int Sample(LookPicture texture, float across, float down)
        {
            int x = Math.Min(texture.Width - 1, (int)((across - (float)Math.Floor(across)) * texture.Width)), y = Math.Min(texture.Height - 1, (int)((down - (float)Math.Floor(down)) * texture.Height));
            return texture.Pixels[y * texture.Width + x];
        }

        private static int Lit(int colour, float light, bool isLit)
        {
            int Part(int shift)
            {
                float value = (colour >> shift & 255) * light * 1.25f;
                return Math.Min(255, (int)(isLit ? value * 0.6f + 102 : value));
            }
            return unchecked((int)0xFF000000) | Part(16) << 16 | Part(8) << 8 | Part(0);
        }
    }
}
