using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core
{
    // Plain serializable data of a match (JsonUtility friendly: no Dictionary). Rules live in MatchRules.
    [Serializable]
    public class MatchState
    {
        public int day = 1;
        public int studyDebt;
        public DayStage stage = DayStage.Morning;
        public MatchPhase phase = MatchPhase.Playing;
        // Indexed by Meter. F, P and S keep the raw value when the match ends by imbalance.
        public int[] meters = new int[Meters.Count];
        public MeterBreach[] breaches = new MeterBreach[0];
        public List<DecisionRecord> history = new List<DecisionRecord>();

        public int Get(Meter meter) => meters[(int)meter];

        public EffectVector Values => new EffectVector(Get(Meter.Physical), Get(Meter.Psychological),
            Get(Meter.Social), Get(Meter.Study));

        // Always a fresh array: nobody may keep a reference to older values.
        public void SetValues(EffectVector values)
        {
            meters = new int[Meters.Count];
            for (int i = 0; i < Meters.Count; i++) meters[i] = values[(Meter)i];
        }

        public void Reset(BalanceRules rules)
        {
            day = 1;
            studyDebt = 0;
            stage = DayStage.Morning;
            phase = MatchPhase.Playing;
            SetValues(rules.initialValues);
            breaches = new MeterBreach[0];
            history = new List<DecisionRecord>();
        }

        // Deep copy: no array or record is shared between the two states.
        public void CopyFrom(MatchState other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            day = other.day;
            studyDebt = other.studyDebt;
            stage = other.stage;
            phase = other.phase;
            meters = other.meters != null ? (int[])other.meters.Clone() : new int[Meters.Count];
            breaches = other.breaches != null ? (MeterBreach[])other.breaches.Clone() : new MeterBreach[0];
            history = new List<DecisionRecord>();
            if (other.history == null) return;
            foreach (var record in other.history) history.Add(record?.Clone());
        }

        public MatchState Clone()
        {
            var copy = new MatchState();
            copy.CopyFrom(this);
            return copy;
        }

        // True when the state is consistent and the match can go on from it (used by saves).
        // A match lost by imbalance cannot be resumed.
        public bool CanResume(BalanceRules rules)
        {
            if (studyDebt < 0) return false;
            if (rules == null || meters == null || meters.Length != Meters.Count || history == null) return false;
            if (phase != MatchPhase.Playing && phase != MatchPhase.PreparationFinished) return false;

            var schedule = rules.Schedule();
            int position = phase == MatchPhase.PreparationFinished
                ? schedule.Count
                : schedule.IndexOf((day, stage));
            if (position < 0 || history.Count != position) return false;
            if (phase == MatchPhase.PreparationFinished
                && (day != rules.totalDays || stage != DayStage.Night)) return false;

            for (int i = 0; i < Meters.Count; i++)
            {
                var meter = (Meter)i;
                int value = meters[i];
                if (Meters.CausesDefeat(meter))
                {
                    if (value <= rules.lowLimit || value >= rules.highLimit) return false;
                }
                else if (value < rules.studyMin || value > rules.studyMax)
                {
                    return false;
                }
            }

            for (int i = 0; i < history.Count; i++)
            {
                var record = history[i];
                if (record == null || record.day != schedule[i].day || record.stage != schedule[i].stage) return false;
                if (string.IsNullOrEmpty(record.eventId) || string.IsNullOrEmpty(record.alternativeId)) return false;
            }
            return history.Count == 0 || history[history.Count - 1].stateAfter == Values;
        }
    }
}
