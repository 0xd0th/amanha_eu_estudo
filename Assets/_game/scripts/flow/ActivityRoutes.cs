using System;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // Scene of each minigame of mechanics v0.1.
    [Serializable]
    public struct ActivityRoute
    {
        public MinigameKind kind;
        public string scene;

        public ActivityRoute(MinigameKind kind, string scene)
        {
            this.kind = kind;
            this.scene = scene;
        }
    }

    public static class ActivityRoutes
    {
        // False when the alternative has no minigame (it is applied directly).
        public static bool TryGetScene(IReadOnlyList<ActivityRoute> routes, MinigameKind kind, out string scene)
        {
            scene = null;
            if (routes == null || kind == MinigameKind.None) return false;
            foreach (var route in routes)
            {
                if (route.kind != kind || string.IsNullOrWhiteSpace(route.scene)) continue;
                scene = route.scene;
                return true;
            }
            return false;
        }
    }
}
