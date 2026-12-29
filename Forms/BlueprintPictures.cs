using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.RegularExpressions;
using ModTether.Core.EasyEdits;

namespace ModTether.Forms
{
    /// <summary>
    /// Line drawings for the blueprint headers, one for each sort of thing that can be made. In each, M starts a line, L goes on straight, C goes on
    /// in a curve, Z closes it, and E is an oval. The middle is 0 0, and it's 48 high.
    /// </summary>
    internal static class BlueprintPictures
    {
        private static readonly Dictionary<string, string> Pictures = new Dictionary<string, string>
        {
            { "Gun", "M -36 -16 L 27 -16 L 29 -5 L 26 -3 L 33 20 L 18 22 L 11 0 L -36 0 Z M -36 -6 L 28 -6 M 10 0 C 11 12 -7 12 -6 0 M 4 0 C 4 4 2 6 0 7 M 16 -14 L 16 -8 M 19 -14 L 19 -8 M 22 -14 L 22 -8 M -33 -16 L -33 -20 L -29 -20 L -29 -16 M 17 4 L 24 3 M 19 10 L 26 9 M 21 16 L 28 15" },
            { "Blade", "M -38 3 C -28 -8 -10 -10 8 -10 L 8 6 Z M 8 -14 L 12 -14 L 12 10 L 8 10 Z M 12 -8 L 33 -7 C 38 -6 38 4 33 5 L 12 4 Z M -24 -3 L 6 -4 E 19 -2 1.8 1.8 E 28 -1 1.8 1.8" },
            { "Club", "M -33 -8 C -41 -7 -41 7 -33 8 C -14 8 4 3 26 3 L 26 -3 C 4 -3 -14 -8 -33 -8 Z M 26 -6 L 31 -6 L 31 6 L 26 6 Z M 6 -4 L 9 4 M 12 -3.5 L 15 3.5 M 18 -3 L 21 3" },
            { "Fist", "M -14 22 L -14 8 C -30 2 -26 -23 -4 -23 C 15 -24 23 -13 20 0 C 19 6 14 8 12 10 L 12 22 Z M -14 14 L 12 14 M -17 -3 C -8 -10 5 -7 6 0 C 6 7 -5 6 -9 3" },
            { "Grenade", "E 0 6 14 17 M -6 -10 L -6 -19 L 6 -19 L 6 -10 M 6 -18 L 13 -18 L 20 5 E -14 -17 5 5 M -9 -16 L -6 -16 M -13 0 L 13 0 M -13 11 L 13 11 M -5 -9 L -5 22 M 5 -9 L 5 22" },
            { "Mine", "E 0 0 31 10 M -31 0 L -31 8 C -30 21 30 21 31 8 L 31 0 E 0 -3 16 5 E 0 -4 4 2 M -20 13 L -20 17 M 0 17 L 0 21 M 20 13 L 20 17" },
            { "Chest", "M -10 -21 C -6 -13 6 -13 10 -21 L 20 -19 C 19 -10 21 -4 24 0 L 20 18 C 10 23 -10 23 -20 18 L -24 0 C -21 -4 -19 -10 -20 -19 Z M 0 5 L 0 22 M -23 1 L -5 1 L 0 5 L 5 1 L 23 1 M -21 9 L 21 9 M -20 14 L 20 14 M -15 -20 L -14 -13 M 15 -20 L 14 -13" },
            { "Arm", "M -14 -19 C 0 -28 19 -19 16 -2 L -12 0 C -17 -6 -17 -14 -14 -19 Z M -15 -10 C -4 -16 8 -15 17 -9 M -9 4 L 12 3 L 8 24 L -5 24 Z M -8 10 L 11 9 M -6 17 L 9 17" },
            { "Leg", "M -11 -24 L 13 -24 L 10 -5 L -8 -5 Z M -10 -17 L 12 -17 E 1 0 10 6 M -7 6 L 9 6 L 6 24 L -4 24 Z M 1 7 L 1 23" },
            { "Head", "M -22 6 C -25 -29 25 -29 22 6 L 27 10 L -27 10 Z M -22 2 L 22 2 M 0 -20 L 0 2 M -16 10 C -14 25 14 25 16 10 E -15 -4 1.6 1.6 E 15 -4 1.6 1.6" },
            { "Clothes", "M -9 -21 L -23 -15 L -31 14 L -22 17 L -16 0 L -17 22 L 17 22 L 16 0 L 22 17 L 31 14 L 23 -15 L 9 -21 L 0 -11 Z M 0 -11 L 0 22 E 4 -3 1.4 1.4 E 4 5 1.4 1.4 E 4 13 1.4 1.4 M -13 9 L -5 9" },
            { "Power armour", "M -6 -24 L 6 -24 L 9 -13 L -9 -13 Z M -6 -18 L 6 -18 M -14 -12 L 14 -12 L 16 5 L 9 10 L -9 10 L -16 5 Z E 0 -3 4 4 M -15 -12 C -31 -15 -31 2 -25 3 L -17 0 Z M 15 -12 C 31 -15 31 2 25 3 L 17 0 Z M -27 4 L -18 3 L -18 17 L -28 17 Z M 27 4 L 18 3 L 18 17 L 28 17 Z M -10 11 L -1 11 L -2 24 L -14 24 Z M 10 11 L 1 11 L 2 24 L 14 24 Z M -12 17 L -2 17 M 12 17 L 2 17" },
            { "Paw", "M -13 14 C -12 1 12 1 13 14 C 13 25 5 18 0 18 C -5 18 -13 25 -13 14 Z E -18 -2 5 7 E -7 -13 5 7 E 7 -13 5 7 E 18 -2 5 7" },
            { "Glasses", "E -15 1 12 10 E 15 1 12 10 M -4 -3 C -2 -7 2 -7 4 -3 M -27 -2 L -37 -8 M 27 -2 L 37 -8 M -21 -3 L -16 -6 M 9 -3 L 14 -6" },
            { "Mask", "M -26 -13 C -10 -19 10 -19 26 -13 C 22 8 8 20 0 23 C -8 20 -22 8 -26 -13 Z M -26 -13 L -35 -18 M 26 -13 L 35 -18 M -20 -6 C -8 -1 8 -1 20 -6 M -14 4 C -6 9 6 9 14 4" },
            { "Ring", "E 0 7 16 16 E 0 7 12 12 M -8 -13 L -5 -21 L 5 -21 L 8 -13 L 0 -7 Z M -8 -13 L 8 -13" }
        };

        private static readonly Regex Sharp = new Regex("knife|sword|blade|machete|axe|ripper|shishkebab|katana|kremv|scythe|hook", RegexOptions.IgnoreCase);

        /// <summary>The picture for an item, or null for the cog.</summary>
        public static string For(EasyItem item)
        {
            switch (item.Kind)
            {
                case "One hand":
                case "Two hands":
                    return Sharp.IsMatch(item.InsideName + " " + item.Before.Name) ? "Blade" : "Club";
                case "Body armour":
                case "Super mutant":
                    return "Chest";
                case "Outfit":
                case "Under armour":
                    return "Clothes";
                case "For a dog":
                    return "Paw";
                case "Face or neck":
                    return "Mask";
                default:
                    return Pictures.ContainsKey(item.Kind) ? item.Kind : null;
            }
        }

        /// <summary>Half of how wide a picture is.</summary>
        public static float Draw(Graphics g, Pen pen, string picture, float x, float y, float scale)
        {
            using (var path = new GraphicsPath())
            {
                string[] words = Pictures[picture].Split(' ');
                float last = 0, lastY = 0;
                for (int i = 0; i < words.Length;)
                {
                    string step = words[i++];
                    float Next() => float.Parse(words[i++], CultureInfo.InvariantCulture) * scale;
                    if (step == "M")
                    {
                        path.StartFigure();
                        last = x + Next();
                        lastY = y + Next();
                    }
                    else if (step == "L")
                    {
                        float toX = x + Next(), toY = y + Next();
                        path.AddLine(last, lastY, toX, toY);
                        last = toX;
                        lastY = toY;
                    }
                    else if (step == "C")
                    {
                        float oneX = x + Next(), oneY = y + Next(), twoX = x + Next(), twoY = y + Next(), toX = x + Next(), toY = y + Next();
                        path.AddBezier(last, lastY, oneX, oneY, twoX, twoY, toX, toY);
                        last = toX;
                        lastY = toY;
                    }
                    else if (step == "E")
                    {
                        float midX = x + Next(), midY = y + Next(), wide = Next(), high = Next();
                        path.StartFigure();
                        path.AddEllipse(midX - wide, midY - high, wide * 2, high * 2);
                    }
                    else
                        path.CloseFigure();
                }
                g.DrawPath(pen, path);
                RectangleF bounds = path.GetBounds();
                return Math.Max(x - bounds.Left, bounds.Right - x);
            }
        }
    }
}
