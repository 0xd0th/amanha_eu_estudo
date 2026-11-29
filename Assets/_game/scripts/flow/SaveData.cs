using System;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // One save slot. Day and period live inside the GameState. Bump CurrentVersion when the format changes.
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        // No initializer on purpose: a file without a version must not pass as a current one.
        public int version;
        public string playerName = string.Empty;
        public GameState state;

        // Deep copy of the given values, so later changes to the game never alter the snapshot.
        public static SaveData Capture(string playerName, GameState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            return new SaveData
            {
                version = CurrentVersion,
                playerName = playerName ?? string.Empty,
                state = state.Clone(),
            };
        }
    }
}
