using System;
using System.Collections;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core.Simulation
{
    // A reachable decision where every alternative, with any minigame result, loses the match.
    public sealed class DeadEnd
    {
        public int day;
        public DayStage stage;
        public int physical;
        public int psychological;
        public int social;
        // One way of getting there.
        public List<RouteStep> route;
    }

    public sealed class DeadEndReport
    {
        // Reachable (decision point, meters) pairs, and how many of them have no way out.
        public long states;
        public long deadEnds;
        // deadEndsByDistance[d]: dead ends whose meter closest to an extreme is d points away from it.
        public long[] deadEndsByDistance;
        public DeadEnd earliest;

        // The largest distance among the dead ends (0 when there is none).
        public int FarthestFromTheEdge
        {
            get
            {
                for (int d = deadEndsByDistance.Length - 1; d > 0; d--)
                    if (deadEndsByDistance[d] > 0) return d;
                return 0;
            }
        }
    }

    public sealed class ReferenceRoute
    {
        public bool reachesBoss;
        public int study;
        public List<RouteStep> route = new List<RouteStep>();
    }

    // Exact search over every reachable state. Study never causes a defeat, so the state is F, P, S and
    // which combos are armed for tonight. Effects come from DecisionResolver.
    public static class RouteExplorer
    {
        private const int MaxCombos = 6;

        private struct Transition
        {
            public RouteStep step;
            public int physical;
            public int psychological;
            public int social;
            public int study;
            public int nextMask;
        }

        private sealed class Model
        {
            public BalanceRules balance;
            public int side;
            public int masks;
            public int size;
            // transitions[decision][mask]
            public Transition[][][] transitions;

            public int Index(int f, int p, int s, int mask) => ((f * side + p) * side + s) * masks + mask;

            public void Decode(int index, out int f, out int p, out int s, out int mask)
            {
                mask = index % masks;
                int rest = index / masks;
                s = rest % side;
                rest /= side;
                p = rest % side;
                f = rest / side;
            }

            // Index after a transition, or -1 when it loses the match.
            public int Move(int f, int p, int s, in Transition t)
            {
                int nf = f + t.physical, np = p + t.psychological, ns = s + t.social;
                if (nf < 0 || nf >= side || np < 0 || np >= side || ns < 0 || ns >= side) return -1;
                return Index(nf, np, ns, t.nextMask);
            }

            // Values are stored as offsets from the first surviving value.
            public int Offset(int value) => value - balance.lowLimit - 1;
            public int Value(int offset) => offset + balance.lowLimit + 1;

            public int Start => Index(Offset(balance.initialValues.physical),
                Offset(balance.initialValues.psychological), Offset(balance.initialValues.social), 0);
        }

        public static DeadEndReport FindDeadEnds(BalanceRules balance, CatalogData catalog)
        {
            var model = Build(balance, catalog, withBonus: true);
            var report = new DeadEndReport { deadEndsByDistance = new long[model.side + 1] };
            var layers = new List<BitArray>();
            var current = new BitArray(model.size);
            current[model.Start] = true;
            var schedule = balance.Schedule();

            for (int layer = 0; layer < model.transitions.Length; layer++)
            {
                layers.Add(current);
                var next = new BitArray(model.size);
                for (int index = 0; index < model.size; index++)
                {
                    if (!current[index]) continue;
                    model.Decode(index, out int f, out int p, out int s, out int mask);
                    report.states++;
                    bool alive = false;
                    foreach (var transition in model.transitions[layer][mask])
                    {
                        int target = model.Move(f, p, s, transition);
                        if (target < 0) continue;
                        alive = true;
                        next[target] = true;
                    }
                    if (alive) continue;

                    report.deadEnds++;
                    report.deadEndsByDistance[Math.Min(Edge(model, f), Math.Min(Edge(model, p), Edge(model, s)))]++;
                    if (report.earliest != null) continue;
                    report.earliest = new DeadEnd
                    {
                        day = schedule[layer].day,
                        stage = schedule[layer].stage,
                        physical = model.Value(f),
                        psychological = model.Value(p),
                        social = model.Value(s),
                        route = Trace(model, layers, layer, index),
                    };
                }
                current = next;
            }
            return report;
        }

        // The route that reaches the boss with the highest study.
        public static ReferenceRoute BestStudyRoute(BalanceRules balance, CatalogData catalog, bool withBonus)
        {
            var model = Build(balance, catalog, withBonus);
            int count = model.transitions.Length;
            // Best study per state, shifted by one: 0 means unreachable.
            var layers = new List<byte[]>();
            var current = new byte[model.size];
            current[model.Start] = Pack(balance, balance.initialValues.study);
            layers.Add(current);

            for (int layer = 0; layer < count; layer++)
            {
                var next = new byte[model.size];
                for (int index = 0; index < model.size; index++)
                {
                    if (current[index] == 0) continue;
                    model.Decode(index, out int f, out int p, out int s, out int mask);
                    int study = Unpack(balance, current[index]);
                    foreach (var transition in model.transitions[layer][mask])
                    {
                        int target = model.Move(f, p, s, transition);
                        if (target < 0) continue;
                        byte value = Pack(balance, balance.Display(Meter.Study, study + transition.study));
                        if (value > next[target]) next[target] = value;
                    }
                }
                current = next;
                layers.Add(current);
            }

            var result = new ReferenceRoute();
            int best = -1;
            for (int index = 0; index < model.size; index++)
                if (current[index] > 0 && (best < 0 || current[index] > current[best])) best = index;
            if (best < 0) return result;

            result.reachesBoss = true;
            result.study = Unpack(balance, current[best]);
            int cursor = best;
            for (int layer = count - 1; layer >= 0; layer--)
            {
                var before = layers[layer];
                byte wanted = layers[layer + 1][cursor];
                cursor = Previous(model, layer, cursor, (index, studyDelta) => before[index] > 0
                    && Pack(balance, balance.Display(Meter.Study,
                        Unpack(balance, before[index]) + studyDelta)) == wanted, out var step);
                result.route.Add(step);
            }
            result.route.Reverse();
            return result;
        }

        // Finds a state of a layer that reaches "target". "accept" receives the state and the study delta of
        // the transition.
        private static int Previous(Model model, int layer, int target, Func<int, int, bool> accept,
            out RouteStep step)
        {
            model.Decode(target, out int f, out int p, out int s, out int targetMask);
            for (int mask = 0; mask < model.masks; mask++)
            {
                foreach (var t in model.transitions[layer][mask])
                {
                    if (t.nextMask != targetMask) continue;
                    int pf = f - t.physical, pp = p - t.psychological, ps = s - t.social;
                    if (pf < 0 || pf >= model.side || pp < 0 || pp >= model.side || ps < 0 || ps >= model.side)
                        continue;
                    int index = model.Index(pf, pp, ps, mask);
                    if (!accept(index, t.study)) continue;
                    step = t.step;
                    return index;
                }
            }
            throw new InvalidOperationException("The explorer lost a route it had found.");
        }

        private static List<RouteStep> Trace(Model model, List<BitArray> layers, int layer, int target)
        {
            var route = new List<RouteStep>();
            for (int previous = layer - 1; previous >= 0; previous--)
            {
                var reached = layers[previous];
                target = Previous(model, previous, target, (index, _) => reached[index], out var step);
                route.Add(step);
            }
            route.Reverse();
            return route;
        }

        // Points between a meter and the nearest extreme.
        private static int Edge(Model model, int offset) => Math.Min(offset + 1, model.side - offset);

        private static byte Pack(BalanceRules balance, int study) => (byte)(study - balance.studyMin + 1);
        private static int Unpack(BalanceRules balance, byte value) => value - 1 + balance.studyMin;

        private static Model Build(BalanceRules balance, CatalogData catalog, bool withBonus)
        {
            if (balance.repetitionRules != null && balance.repetitionRules.Length > 0)
                throw new NotSupportedException("O explorador exato não representa sequências de repetição. Use RouteSimulator com o histórico completo para este balanceamento.");
            var combos = catalog.combos ?? new ComboRule[0];
            if (combos.Length > MaxCombos)
                throw new NotSupportedException($"The explorer handles up to {MaxCombos} combos.");
            if (balance.studyMax - balance.studyMin > byte.MaxValue - 1)
                throw new NotSupportedException("The study range is too large for the explorer.");

            var model = new Model
            {
                balance = balance,
                side = balance.highLimit - balance.lowLimit - 1,
                masks = 1 << combos.Length,
            };
            model.size = model.side * model.side * model.side * model.masks;

            var schedule = balance.Schedule();
            model.transitions = new Transition[schedule.Count][][];
            for (int i = 0; i < schedule.Count; i++)
            {
                var (day, stage) = schedule[i];
                var current = catalog.EventAt(day, stage);
                if (current == null)
                    throw new InvalidOperationException($"The catalog has no event on day {day}, {stage}.");
                model.transitions[i] = new Transition[model.masks][];
                for (int mask = 0; mask < model.masks; mask++)
                    model.transitions[i][mask] = Transitions(balance, catalog, combos, current, mask, withBonus);
            }
            return model;
        }

        private static Transition[] Transitions(BalanceRules balance, CatalogData catalog, ComboRule[] combos,
            EventDefinition current, int mask, bool withBonus)
        {
            // A stand-in for the afternoon of the day, carrying the tags of the armed combos.
            var tags = new List<string>();
            for (int i = 0; i < combos.Length; i++)
                if ((mask & (1 << i)) != 0) tags.Add(combos[i].afternoonTag);
            var history = new[]
            {
                new DecisionRecord { day = current.day, stage = DayStage.Afternoon, tags = tags.ToArray() },
            };

            var result = new List<Transition>();
            foreach (var alternative in current.alternatives)
            {
                if (!MatchRules.IsAllowed(balance, current.day, current.stage, alternative)) continue;
                int nextMask = mask;
                if (current.stage == DayStage.Afternoon)
                {
                    nextMask = 0;
                    for (int i = 0; i < combos.Length; i++)
                        if (alternative.HasTag(combos[i].afternoonTag)) nextMask |= 1 << i;
                }
                else if (current.stage == DayStage.Night)
                {
                    nextMask = 0;
                }

                foreach (var outcome in Outcomes(balance, alternative.minigame, withBonus))
                {
                    var total = EffectVector.Zero;
                    foreach (var part in DecisionResolver.BuildParts(balance, catalog, history, current.day,
                                 current.stage, alternative, outcome))
                        total += part.effect;
                    result.Add(new Transition
                    {
                        step = new RouteStep(current.id, alternative.id, outcome),
                        physical = total.physical,
                        psychological = total.psychological,
                        social = total.social,
                        study = total.study,
                        nextMask = nextMask,
                    });
                }
            }
            return result.ToArray();
        }

        private static IEnumerable<MinigameOutcome> Outcomes(BalanceRules balance, MinigameKind kind, bool withBonus)
        {
            if (!withBonus || kind == MinigameKind.None)
            {
                yield return MinigameOutcome.None;
                yield break;
            }
            if (kind == MinigameKind.Gym)
            {
                yield return MinigameOutcome.Gym(true);
                yield return MinigameOutcome.Gym(false);
                yield break;
            }
            int max = balance.TryGetBonus(kind, out var bonus) ? bonus.maxCorrectAnswers : 0;
            for (int correct = max; correct >= 0; correct--) yield return MinigameOutcome.Lesson(correct);
        }
    }
}
