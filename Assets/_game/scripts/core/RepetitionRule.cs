using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // Compare consecutive opportunities in the same period. Morning lessons and extra events
    // do not break an afternoon/night routine, and merely hovering never changes the history.
    [Serializable]
    public sealed class RepetitionRule
    {
        public string id;
        public string tag;
        public DayStage stage;
        [Min(2)] public int threshold = 3;
        public EffectVector effect;

        public bool Applies(IReadOnlyList<DecisionRecord> history, DayStage currentStage, AlternativeDefinition choice)
        {
            if (currentStage != stage || choice == null || !choice.HasTag(tag)) return false;
            int count = 1;
            for (int i = (history?.Count ?? 0) - 1; i >= 0; i--)
            {
                var previous = history[i];
                if (previous.stage != stage) continue;
                if (!previous.HasTag(tag)) break;
                count++;
                if (count >= Math.Max(2, threshold)) return true;
            }
            return false;
        }
    }
}
