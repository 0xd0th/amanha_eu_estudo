using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Gameplay
{
    // What happened when a minigame result was applied.
    public sealed class MinigameReport
    {
        public float Score;
        // Meters before and after the decision.
        public EffectVector Before;
        public EffectVector After;
    }
}
