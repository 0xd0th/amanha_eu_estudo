using System;

namespace AmanhaEuEstudo.UI
{
    public static class BarFill
    {
        // Maps a 0..1 value into the part of the bar art that comes after the icon (start..1).
        public static float Remap(float amount01, float start)
        {
            float amount = Math.Min(1f, Math.Max(0f, amount01));
            float from = Math.Min(1f, Math.Max(0f, start));
            return from + (1f - from) * amount;
        }
    }
}
