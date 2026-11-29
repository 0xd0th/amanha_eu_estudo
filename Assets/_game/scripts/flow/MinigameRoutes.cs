using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Flow
{
    // Which minigame scenes a choice opens. With more than one, they rotate by day (day 1 = first).
    [Serializable]
    public struct MinigameRoute
    {
        public string choiceId;
        public string[] scenes;

        public MinigameRoute(string choiceId, params string[] scenes)
        {
            this.choiceId = choiceId;
            this.scenes = scenes;
        }
    }

    public static class MinigameRoutes
    {
        // False when the choice has no minigame (it is applied directly).
        public static bool TryGetScene(IReadOnlyList<MinigameRoute> routes, string choiceId, int day,
            out string scene)
        {
            scene = null;
            if (routes == null) return false;
            foreach (var route in routes)
            {
                if (route.choiceId != choiceId || route.scenes == null || route.scenes.Length == 0) continue;
                scene = route.scenes[Rotation(day, route.scenes.Length)];
                return !string.IsNullOrWhiteSpace(scene);
            }
            return false;
        }

        // Day based index into a list of alternatives: day 1 -> 0, day 2 -> 1, ... wrapping around.
        public static int Rotation(int day, int count)
        {
            if (count <= 0) return 0;
            return (((day - 1) % count) + count) % count;
        }
    }
}
