using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core
{
    // Pure rules of the preparation phase (mechanics v0.1). GameManager is a thin wrapper around this.
    //
    // Event order. The whole state is committed before the first event, and every call that would change
    // the match while events are being raised is refused.
    //   Start:    [OnGameRestarted] -> OnMeterChanged x4 (old == new) -> OnDayStarted -> OnStageChanged
    //   Load:     the same without OnGameRestarted; a finished preparation ends with OnFinalDayReached
    //             instead of OnStageChanged
    //   Decision: OnMeterChanged (changed meters only) -> OnDecisionResolved -> exactly one of
    //             OnImbalance, OnFinalDayReached or [OnDayStarted] -> OnStageChanged
    // Meter events carry the values to display (clamped to the range).
    public sealed class MatchRules
    {
        public BalanceRules Balance { get; }
        public CatalogData Catalog { get; }
        public MatchState State { get; } = new MatchState();
        public bool IsDispatching { get; private set; }

        public event Action<Meter, int, int> OnMeterChanged;
        public event Action<DecisionRecord> OnDecisionResolved;
        public event Action<Meter, MeterSide> OnImbalance;
        public event Action<int> OnDayStarted;
        public event Action<DayStage> OnStageChanged;
        public event Action OnFinalDayReached;
        public event Action OnGameRestarted;

        public MatchRules(BalanceRules balance, CatalogData catalog)
        {
            Balance = balance ?? throw new ArgumentNullException(nameof(balance));
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            State.Reset(balance);
        }

        // The decision point waiting for the player, or null (match over, or nothing in the catalog).
        public EventDefinition CurrentEvent =>
            State.phase == MatchPhase.Playing ? Catalog.EventAt(State.day, State.stage) : null;

        public List<AlternativeDefinition> GetAvailableAlternatives()
        {
            var result = new List<AlternativeDefinition>();
            var current = CurrentEvent;
            if (current?.alternatives == null) return result;
            foreach (var alternative in current.alternatives)
                if (IsAllowed(Balance, State.day, State.stage, alternative)) result.Add(alternative);
            return result;
        }

        public bool StartGame() => Begin(restarted: false);

        // Works from any phase.
        public bool Restart() => Begin(restarted: true);

        // Restores a saved match. Nothing is reapplied. False (state untouched, no events) if impossible.
        public bool Load(MatchState saved)
        {
            if (IsDispatching || saved == null || !saved.CanResume(Balance)) return false;
            State.CopyFrom(saved);
            Dispatch(Announce);
            return true;
        }

        // Applies one choice of the current event, atomically. False (and nothing changes) when the ids
        // do not match the current decision, so a repeated call can never apply a choice twice.
        public bool ApplyDecision(string eventId, string alternativeId, MinigameOutcome outcome = default)
        {
            if (IsDispatching) return false;
            var current = CurrentEvent;
            if (current == null || current.id != eventId) return false;
            var alternative = current.Find(alternativeId);
            if (!IsAllowed(Balance, State.day, State.stage, alternative)) return false;
            if (outcome.performed && outcome.kind != alternative.minigame) return false;

            var before = State.Values;
            var parts = DecisionResolver.BuildParts(Balance, Catalog, State.history, State.day, State.stage,
                alternative, outcome);
            var resolution = DecisionResolver.Resolve(Balance, before, parts);
            var record = new DecisionRecord
            {
                studyDebtBefore = State.studyDebt,
                studyDebtAfter = (Balance.quiz ?? new QuizRoundRules()).ResolveDebt(State.studyDebt, State.stage, alternative),
                day = State.day,
                stage = State.stage,
                eventId = current.id,
                alternativeId = alternative.id,
                tags = alternative.tags != null ? (string[])alternative.tags.Clone() : new string[0],
                outcome = outcome,
                parts = parts,
                stateBefore = before,
                rawAfter = resolution.raw,
                stateAfter = resolution.result,
                breaches = resolution.breaches,
            };

            State.SetValues(resolution.result);
            State.studyDebt = record.studyDebtAfter;
            State.history.Add(record);
            bool dayChanged = false;
            if (resolution.breaches.Length > 0)
            {
                State.phase = MatchPhase.Imbalance;
                State.breaches = (MeterBreach[])resolution.breaches.Clone();
            }
            else if (Balance.TryGetNextStage(State.day, State.stage, out var next))
            {
                State.stage = next;
            }
            else if (State.day >= Balance.totalDays)
            {
                State.phase = MatchPhase.PreparationFinished;
            }
            else
            {
                State.day++;
                State.stage = DayStage.Morning;
                dayChanged = true;
            }

            Dispatch(() =>
            {
                for (int i = 0; i < Meters.Count; i++)
                {
                    var meter = (Meter)i;
                    int old = Balance.Display(meter, before[meter]);
                    int now = Balance.Display(meter, record.stateAfter[meter]);
                    if (old != now) OnMeterChanged?.Invoke(meter, old, now);
                }
                OnDecisionResolved?.Invoke(record);

                if (State.phase == MatchPhase.Imbalance)
                {
                    OnImbalance?.Invoke(record.breaches[0].meter, record.breaches[0].side);
                }
                else if (State.phase == MatchPhase.PreparationFinished)
                {
                    OnFinalDayReached?.Invoke();
                }
                else
                {
                    if (dayChanged) OnDayStarted?.Invoke(State.day);
                    OnStageChanged?.Invoke(State.stage);
                }
            });
            return true;
        }

        // Hidden alternatives are never offered; on a mandatory lesson day the morning only offers the
        // lesson.
        public static bool IsAllowed(BalanceRules balance, int day, DayStage stage,
            AlternativeDefinition alternative)
        {
            if (alternative == null || alternative.hidden) return false;
            return stage != DayStage.Morning || !balance.IsLessonMandatory(day)
                || alternative.minigame == MinigameKind.Lesson;
        }

        // Single path for start and restart, so both always announce the same sequence.
        private bool Begin(bool restarted)
        {
            if (IsDispatching) return false;
            State.Reset(Balance);
            Dispatch(() =>
            {
                if (restarted) OnGameRestarted?.Invoke();
                Announce();
            });
            return true;
        }

        private void Announce()
        {
            for (int i = 0; i < Meters.Count; i++)
            {
                var meter = (Meter)i;
                int value = Balance.Display(meter, State.Get(meter));
                OnMeterChanged?.Invoke(meter, value, value);
            }
            OnDayStarted?.Invoke(State.day);
            if (State.phase == MatchPhase.PreparationFinished) OnFinalDayReached?.Invoke();
            else OnStageChanged?.Invoke(State.stage);
        }

        private void Dispatch(Action raise)
        {
            IsDispatching = true;
            try
            {
                raise();
            }
            finally
            {
                IsDispatching = false;
            }
        }
    }
}
