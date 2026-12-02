namespace AmanhaEuEstudo.Core.Simulation
{
    // SplitMix64: the same seed gives the same routes on every runtime. Only used by the simulator;
    // nothing is drawn during a match.
    public sealed class SeededRandom
    {
        private ulong state;

        public SeededRandom(ulong seed)
        {
            state = seed;
        }

        // Uniform value in [0, count).
        public int Next(int count)
        {
            if (count <= 1) return 0;
            ulong limit = ulong.MaxValue - ulong.MaxValue % (ulong)count;
            ulong value;
            do value = NextBits();
            while (value >= limit);
            return (int)(value % (ulong)count);
        }

        private ulong NextBits()
        {
            state += 0x9E3779B97F4A7C15UL;
            ulong z = state;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }
}
