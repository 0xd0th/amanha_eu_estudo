using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // The tutorial belongs to the first morning, before any decision. It never consumes a turn.
    public static class TutorialRule
    {
        public static bool AppliesTo(MatchState state)
        {
            return state != null && state.phase == MatchPhase.Playing && state.day == 1
                   && state.stage == DayStage.Morning && (state.history == null || state.history.Count == 0);
        }
    }
}
