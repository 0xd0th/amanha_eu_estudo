using System;

namespace AmanhaEuEstudo.Flow
{
    public enum CombatRoll
    {
        BossEvasion = 0,
        PlayerCritical = 1,
        PlayerEvasion = 2,
        SpellHit = 3,
    }

    // The combat has no luck (decisão G03), keeping the same averages as before: a 20% chance happens
    // once every five attempts, damage is the middle of its range and the spells take turns.
    public sealed class CombatRolls
    {
        private const float Full = 100f;
        private const float Tolerance = 0.001f;

        private readonly float[] accumulated = new float[Enum.GetValues(typeof(CombatRoll)).Length];
        private int turn;

        public bool Chance(CombatRoll roll, float percent)
        {
            int index = (int)roll;
            accumulated[index] += Math.Max(0f, Math.Min(Full, percent));
            if (accumulated[index] < Full - Tolerance) return false;
            accumulated[index] -= Full;
            return true;
        }

        public float Middle(float min, float max)
        {
            return (min + max) / 2f;
        }

        // 0, 1, ..., count - 1, 0, 1, ...
        public int Alternate(int count)
        {
            if (count <= 0) return 0;
            int value = turn % count;
            turn++;
            return value;
        }
    }
}
