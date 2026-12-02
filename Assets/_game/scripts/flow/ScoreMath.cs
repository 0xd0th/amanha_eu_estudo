using System;

namespace AmanhaEuEstudo.Flow
{
    // Every minigame ends in a 0..1 score.
    public static class ScoreMath
    {
        public static float Clamp(float score)
        {
            if (float.IsNaN(score)) return 0f;
            return Math.Min(1f, Math.Max(0f, score));
        }

        // Right answers / total. No questions = 0.
        public static float Ratio(int hits, int total)
        {
            return total <= 0 ? 0f : Clamp((float)hits / total);
        }

        public static int Percent(float score)
        {
            return (int)Math.Round(Clamp(score) * 100f, MidpointRounding.AwayFromZero);
        }
    }
}
