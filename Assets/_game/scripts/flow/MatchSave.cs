using System;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // One save slot, format 2 (mechanics v0.1). Bump CurrentVersion when the format changes.
    [Serializable]
    public class MatchSave
    {
        public const int CurrentVersion = 2;

        // No initializer on purpose: a file without a version must not pass as a current one.
        public int version;
        public string playerName = string.Empty;
        // Informative: which catalog was in use. A different catalog does not invalidate the save.
        public string catalogId = string.Empty;
        public MatchState state;
        // Optional in old format-2 saves; missing progress means show the current introduction again.
        public PresentationProgress presentation;

        // Deep copy of the given values, so later changes to the match never alter the snapshot.
        public static MatchSave Capture(string playerName, string catalogId, MatchState state, PresentationProgress presentation = null)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            return new MatchSave
            {
                version = CurrentVersion,
                playerName = playerName ?? string.Empty,
                catalogId = catalogId ?? string.Empty,
                state = state.Clone(),
                presentation = (presentation ?? new PresentationProgress()).Clone(),
            };
        }
    }
}
