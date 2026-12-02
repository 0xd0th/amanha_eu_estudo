using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // The game in progress. Saving always writes the snapshot taken when the current period started,
    // so quitting in the middle of an activity never saves a half applied choice.
    public sealed class GameSession
    {
        private SaveData periodStart;

        public bool IsActive { get; private set; }
        public bool CanSave => IsActive && periodStart != null;

        public void Begin()
        {
            IsActive = true;
            periodStart = null;
        }

        public void End()
        {
            IsActive = false;
            periodStart = null;
        }

        public void CapturePeriodStart(string playerName, GameState state)
        {
            if (!IsActive || state == null) return;
            periodStart = SaveData.Capture(playerName, state);
        }

        // A copy of the snapshot, or null when there is nothing to save.
        public SaveData GetPeriodStart()
        {
            return CanSave ? SaveData.Capture(periodStart.playerName, periodStart.state) : null;
        }
    }
}
