using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // The match in progress. Saving always writes the snapshot taken when the current stage started (or
    // when the preparation finished), so quitting in the middle of an activity never saves half a choice.
    public sealed class MatchSession
    {
        private MatchSave stageStart;

        public bool IsActive { get; private set; }
        public bool CanSave => IsActive && stageStart != null;

        public void Begin()
        {
            IsActive = true;
            stageStart = null;
        }

        public void End()
        {
            IsActive = false;
            stageStart = null;
        }

        // Call on OnStageChanged and on OnFinalDayReached. A lost match is never captured.
        public void Capture(string playerName, string catalogId, MatchState state, PresentationProgress presentation = null)
        {
            if (!IsActive || state == null || state.phase == MatchPhase.Imbalance) return;
            stageStart = MatchSave.Capture(playerName, catalogId, state, presentation);
        }

        // A copy of the snapshot, or null when there is nothing to save.
        public MatchSave GetSnapshot()
        {
            return CanSave
                ? MatchSave.Capture(stageStart.playerName, stageStart.catalogId, stageStart.state, stageStart.presentation)
                : null;
        }
    }
}
