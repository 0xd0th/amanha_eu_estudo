using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core.Simulation
{
    public struct RouteStep
    {
        public string eventId;
        public string alternativeId;
        public MinigameOutcome outcome;

        public RouteStep(string eventId, string alternativeId, MinigameOutcome outcome = default)
        {
            this.eventId = eventId;
            this.alternativeId = alternativeId;
            this.outcome = outcome;
        }
    }

    // How the player does in the minigames during a simulation.
    public sealed class Performance
    {
        public bool playsMinigames = true;
        public int correctAnswers = 2;
        public bool gymCompleted = true;

        public static Performance WithoutBonus => new Performance { playsMinigames = false };

        public MinigameOutcome For(MinigameKind kind)
        {
            if (!playsMinigames) return MinigameOutcome.None;
            switch (kind)
            {
                case MinigameKind.Lesson: return MinigameOutcome.Lesson(correctAnswers);
                case MinigameKind.Gym: return MinigameOutcome.Gym(gymCompleted);
                default: return MinigameOutcome.None;
            }
        }
    }

    // A repeated routine, chosen by tags so it works with any catalog that uses the same tags.
    public sealed class Routine
    {
        public string name;
        public string morningTag;
        public string afternoonTag;
        public string nightTag;
        // Which alternative of the extra events is taken (0 = first).
        public int extraChoice;

        public Routine(string name, string morningTag, string afternoonTag, string nightTag, int extraChoice = 0)
        {
            this.name = name;
            this.morningTag = morningTag;
            this.afternoonTag = afternoonTag;
            this.nightTag = nightTag;
            this.extraChoice = extraChoice;
        }

        public AlternativeDefinition Pick(DayStage stage, IReadOnlyList<AlternativeDefinition> options)
        {
            if (stage == DayStage.ExtraEvent)
                return options.Count > 0 ? options[Math.Max(0, Math.Min(extraChoice, options.Count - 1))] : null;
            string tag = stage == DayStage.Morning ? morningTag
                : stage == DayStage.Afternoon ? afternoonTag : nightTag;
            // The mandatory lesson may be the only option.
            foreach (var option in options)
                if (option.HasTag(tag)) return option;
            return null;
        }
    }

    public sealed class RouteResult
    {
        public MatchState state;
        // Set when the route could not go on: the catalog or the list had no valid choice.
        public string problem;
        public bool ReachedBoss => state.phase == MatchPhase.PreparationFinished;
        public bool Lost => state.phase == MatchPhase.Imbalance;
        // The decision that ended the match, or null.
        public DecisionRecord Defeat => Lost ? state.history[state.history.Count - 1] : null;
    }

    public struct DefeatKey : IEquatable<DefeatKey>
    {
        public int day;
        public DayStage stage;
        public Meter meter;
        public MeterSide side;

        public bool Equals(DefeatKey other) =>
            day == other.day && stage == other.stage && meter == other.meter && side == other.side;

        public override bool Equals(object obj) => obj is DefeatKey other && Equals(other);
        public override int GetHashCode() => ((day * 397 ^ (int)stage) * 397 ^ (int)meter) * 397 ^ (int)side;
    }

    public sealed class RandomReport
    {
        public int total;
        public int reachedBoss;
        public int incomplete;
        public ulong seed;
        // Defeats by day, stage, meter and side (first breach).
        public readonly Dictionary<DefeatKey, int> defeats = new Dictionary<DefeatKey, int>();
        public double SurvivalPercent => total > 0 ? 100.0 * reachedBoss / total : 0;
    }

    // Plays routes with the same rules as the game (MatchRules).
    public static class RouteSimulator
    {
        public static RouteResult Play(BalanceRules balance, CatalogData catalog, Performance performance,
            Func<MatchRules, IReadOnlyList<AlternativeDefinition>, AlternativeDefinition> choose)
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            return Continue(rules, performance, choose);
        }

        public static RouteResult Repeat(BalanceRules balance, CatalogData catalog, Routine routine,
            Performance performance)
        {
            return Play(balance, catalog, performance,
                (rules, options) => routine.Pick(rules.State.stage, options));
        }

        // A fixed list of alternative ids, one per decision.
        public static RouteResult Fixed(BalanceRules balance, CatalogData catalog, IReadOnlyList<string> ids,
            Performance performance)
        {
            return Play(balance, catalog, performance, (rules, options) =>
            {
                int index = rules.State.history.Count;
                if (index >= ids.Count) return null;
                foreach (var option in options)
                    if (option.id == ids[index]) return option;
                return null;
            });
        }

        // Every alternative equally likely.
        public static RandomReport Random(BalanceRules balance, CatalogData catalog, int count, ulong seed,
            Performance performance)
        {
            var report = new RandomReport { total = count, seed = seed };
            var random = new SeededRandom(seed);
            var rules = new MatchRules(balance, catalog);
            for (int i = 0; i < count; i++)
            {
                rules.Restart();
                var result = Continue(rules, performance, (_, options) => options[random.Next(options.Count)]);
                if (result.ReachedBoss)
                {
                    report.reachedBoss++;
                }
                else if (result.Lost)
                {
                    var last = result.Defeat;
                    var key = new DefeatKey
                    {
                        day = last.day, stage = last.stage,
                        meter = last.breaches[0].meter, side = last.breaches[0].side,
                    };
                    report.defeats.TryGetValue(key, out int current);
                    report.defeats[key] = current + 1;
                }
                else
                {
                    report.incomplete++;
                }
            }
            return report;
        }

        private static RouteResult Continue(MatchRules rules, Performance performance,
            Func<MatchRules, IReadOnlyList<AlternativeDefinition>, AlternativeDefinition> choose)
        {
            while (rules.State.phase == MatchPhase.Playing)
            {
                var options = rules.GetAvailableAlternatives();
                var picked = options.Count > 0 ? choose(rules, options) : null;
                if (picked == null || !rules.ApplyDecision(rules.CurrentEvent.id, picked.id,
                        performance.For(picked.minigame)))
                {
                    return new RouteResult
                    {
                        state = rules.State,
                        problem = $"No valid choice on day {rules.State.day}, {rules.State.stage}.",
                    };
                }
            }
            return new RouteResult { state = rules.State };
        }
    }
}
