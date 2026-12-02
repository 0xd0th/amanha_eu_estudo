using System.Collections.Generic;

namespace AmanhaEuEstudo.Flow
{
    public struct EventSystemCandidate
    {
        public bool inLoadedScene;
        public bool usesInputSystem;

        public EventSystemCandidate(bool inLoadedScene, bool usesInputSystem)
        {
            this.inLoadedScene = inLoadedScene;
            this.usesInputSystem = usesInputSystem;
        }
    }

    // Which EventSystem stays on when more than one is active.
    public static class EventSystemPolicy
    {
        // The new Input System wins, then the scene that has just been loaded, then the first found.
        // -1 when there is none.
        public static int IndexToKeep(IReadOnlyList<EventSystemCandidate> candidates)
        {
            if (candidates == null) return -1;
            int best = -1;
            int bestScore = -1;
            for (int i = 0; i < candidates.Count; i++)
            {
                int score = (candidates[i].usesInputSystem ? 2 : 0) + (candidates[i].inLoadedScene ? 1 : 0);
                if (score <= bestScore) continue;
                best = i;
                bestScore = score;
            }
            return best;
        }
    }
}
