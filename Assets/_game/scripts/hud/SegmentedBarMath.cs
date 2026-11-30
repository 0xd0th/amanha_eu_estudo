using System;

namespace AmanhaEuEstudo.UI
{
    public static class SegmentedBarMath
    {
        public const int Count = 10;
        // Each cell holds 10 percentage points. Values outside the displayed range are clipped.
        public static float Fill(float amount01, int cell)
        {
            if (cell < 0 || cell >= Count) throw new ArgumentOutOfRangeException(nameof(cell));
            return Math.Min(1f, Math.Max(0f, amount01 * Count - cell));
        }
    }
}
