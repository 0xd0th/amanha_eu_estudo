namespace AmanhaEuEstudo.Flow
{
    // "Caso o nível chegue no vermelho, o exercício falha" (frame 42). The bar starts empty, so the rule
    // only arms after the level leaves the red zone for the first time.
    public sealed class RedZoneRule
    {
        private readonly float threshold;

        public bool Armed { get; private set; }
        public bool Failed { get; private set; }

        public RedZoneRule(float threshold)
        {
            this.threshold = threshold;
        }

        // True only on the update where the exercise fails.
        public bool Update(float level)
        {
            if (Failed) return false;
            if (level > threshold)
            {
                Armed = true;
                return false;
            }
            if (!Armed) return false;
            Failed = true;
            return true;
        }
    }
}
