using System;

namespace AmanhaEuEstudo.Core
{
    public enum EffectSource
    {
        Event = 0,
        Minigame = 1,
        Combo = 2,
        Repetition = 3,
    }

    // One labelled share of a decision, kept in the order it was added.
    [Serializable]
    public struct EffectPart
    {
        public EffectSource source;
        // Alternative id, bonus rule id or combo id.
        public string ruleId;
        public EffectVector effect;

        public EffectPart(EffectSource source, string ruleId, EffectVector effect)
        {
            this.source = source;
            this.ruleId = ruleId;
            this.effect = effect;
        }
    }

    [Serializable]
    public struct MeterBreach
    {
        public Meter meter;
        public MeterSide side;

        public MeterBreach(Meter meter, MeterSide side)
        {
            this.meter = meter;
            this.side = side;
        }
    }

    // One resolved decision: enough to show the result, to check combos and to replay the route.
    // Listeners must treat it as read only: it is the instance stored in the history.
    [Serializable]
    public class DecisionRecord
    {
        public int day;
        public int studyDebtBefore;
        public int studyDebtAfter;
        public DayStage stage;
        public string eventId;
        public string alternativeId;
        // Tags of the alternative at the moment of the decision.
        public string[] tags = new string[0];
        public MinigameOutcome outcome;
        public EffectPart[] parts = new EffectPart[0];
        public EffectVector stateBefore;
        // Sum before any clamp: defeat is checked on these values.
        public EffectVector rawAfter;
        // Stored state: F, P and S raw, study clamped.
        public EffectVector stateAfter;
        // Empty unless this decision ended the match.
        public MeterBreach[] breaches = new MeterBreach[0];

        public bool HasTag(string tag) => tags != null && Array.IndexOf(tags, tag) >= 0;

        public DecisionRecord Clone()
        {
            var copy = (DecisionRecord)MemberwiseClone();
            copy.tags = tags != null ? (string[])tags.Clone() : new string[0];
            copy.parts = parts != null ? (EffectPart[])parts.Clone() : new EffectPart[0];
            copy.breaches = breaches != null ? (MeterBreach[])breaches.Clone() : new MeterBreach[0];
            return copy;
        }
    }
}
