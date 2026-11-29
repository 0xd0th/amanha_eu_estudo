using System.Collections.Generic;

namespace AmanhaEuEstudo.Core
{
    // Plays a recorded route again from the start, for debugging and for testing catalog changes.
    public static class RouteReplayer
    {
        // Returns the final state. "applied" tells how many steps were accepted; it is smaller than the
        // route when the catalog no longer offers a step or the match ended earlier.
        public static MatchState Replay(BalanceRules balance, CatalogData catalog,
            IReadOnlyList<DecisionRecord> route, out int applied)
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            applied = 0;
            if (route == null) return rules.State.Clone();
            foreach (var step in route)
            {
                if (!rules.ApplyDecision(step.eventId, step.alternativeId, step.outcome)) break;
                applied++;
            }
            return rules.State.Clone();
        }
    }
}
