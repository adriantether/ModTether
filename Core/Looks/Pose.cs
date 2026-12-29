using System.Linq;

namespace ModTether.Core.Looks
{
    /// <summary>Where something in a model is, how it's turned, and how large it is, next to what it hangs from.</summary>
    internal class Pose
    {
        public float[] Turn = { 1, 0, 0, 0, 1, 0, 0, 0, 1 };
        public float[] Move = new float[3];
        public float Scale = 1;

        public Pose Under(Pose parent)
        {
            var pose = new Pose { Scale = Scale * parent.Scale, Move = parent.Apply(Move), Turn = new float[9] };
            for (int i = 0; i < 9; i++)
                pose.Turn[i] = Enumerable.Range(0, 3).Sum(k => parent.Turn[i / 3 * 3 + k] * Turn[k * 3 + i % 3]);
            return pose;
        }

        public float[] Rotate(float[] place)
        {
            return Enumerable.Range(0, 3).Select(i => Turn[i * 3] * place[0] + Turn[i * 3 + 1] * place[1] + Turn[i * 3 + 2] * place[2]).ToArray();
        }

        public float[] Apply(float[] place)
        {
            float[] turned = Rotate(place);
            return Enumerable.Range(0, 3).Select(i => turned[i] * Scale + Move[i]).ToArray();
        }

        /// <summary>From four numbers that say how it's turned, the way that models have that for the places where parts fit.</summary>
        public static float[] TurnFrom(float w, float x, float y, float z)
        {
            return new[]
            {
                1 - 2 * (y * y + z * z), 2 * (x * y - w * z), 2 * (x * z + w * y),
                2 * (x * y + w * z), 1 - 2 * (x * x + z * z), 2 * (y * z - w * x),
                2 * (x * z - w * y), 2 * (y * z + w * x), 1 - 2 * (x * x + y * y)
            };
        }
    }
}
