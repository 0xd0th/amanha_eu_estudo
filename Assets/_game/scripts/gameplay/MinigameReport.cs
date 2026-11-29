namespace AmanhaEuEstudo.Gameplay
{
    // What happened when a minigame score was applied.
    public sealed class MinigameReport
    {
        public float Score;
        // Day on which the minigame was played.
        public int Day;
        // Bars indexed by StatType.
        public int[] Before;
        public int[] After;
        // Low score that leaves the player exhausted (frames 55-56).
        public bool ExhaustionScreen;
    }
}
