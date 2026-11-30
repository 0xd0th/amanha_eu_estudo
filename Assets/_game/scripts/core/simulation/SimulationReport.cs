using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AmanhaEuEstudo.Core.Simulation
{
    public sealed class Criterion
    {
        public string id;
        public string expected;
        public string observed;
        public bool passed;
    }

    // Everything measured for the acceptance of a catalog.
    public sealed class AcceptanceResult
    {
        public readonly List<Criterion> criteria = new List<Criterion>();
        public RandomReport random;
        public DeadEndReport deadEnds;
        public ReferenceRoute reference;
        // One per routine and extra event choice.
        public readonly List<(Routine routine, RouteResult result)> routines =
            new List<(Routine, RouteResult)>();

        public Criterion Find(string id) => criteria.FirstOrDefault(c => c.id == id);
    }

    // Acceptance criteria of section 12 of the mechanics document, plus the tutorial day.
    public static class Section12
    {
        public const int RandomRoutes = 20000;
        public const ulong Seed = 20261129;
        // Survival of the author's catalog (1,127 of 20,000) and the range accepted for a provisional one.
        public const double AuthorSurvivalPercent = 5.635;
        private const double AuthorTolerance = 1.0;
        private const double ProvisionalMinPercent = 3.0;
        private const double ProvisionalMaxPercent = 10.0;
        private const int ReferenceStudy = 100;

        private struct Expected
        {
            public string id;
            public string name;
            public string afternoon;
            public string night;
            public DefeatKey defeat;
        }

        private static readonly Expected[] Routines =
        {
            Make("a", "aula + estudar + dormir", "estudo", "sono", 5, DayStage.Night, Meter.Social, MeterSide.Low),
            Make("b", "aula + academia + dormir", "academia", "sono", 10, DayStage.Afternoon,
                Meter.Psychological, MeterSide.Low),
            Make("c", "aula + encontros + saídas", "encontro", "social", 5, DayStage.Afternoon, Meter.Social,
                MeterSide.High),
        };

        public static AcceptanceResult Evaluate(BalanceRules balance, CatalogData catalog,
            int randomRoutes = RandomRoutes, ulong seed = Seed)
        {
            var result = new AcceptanceResult();
            var performance = new Performance();

            foreach (var expected in Routines)
            {
                var observed = new List<string>();
                bool passed = true;
                // Both choices of the extra events, so the criterion does not depend on them.
                for (int extra = 0; extra < 2; extra++)
                {
                    var routine = new Routine(expected.name, "aula", expected.afternoon, expected.night, extra);
                    var route = RouteSimulator.Repeat(balance, catalog, routine, performance);
                    result.routines.Add((routine, route));
                    observed.Add($"extra {extra + 1}: {Describe(route)}");
                    var defeat = route.Defeat;
                    passed &= defeat != null && defeat.day == expected.defeat.day
                        && defeat.stage == expected.defeat.stage
                        && defeat.breaches[0].meter == expected.defeat.meter
                        && defeat.breaches[0].side == expected.defeat.side;
                }
                result.criteria.Add(new Criterion
                {
                    id = expected.id,
                    expected = $"{expected.name}: dia {expected.defeat.day}, {Name(expected.defeat.stage)}, "
                        + $"{Name(expected.defeat.meter)} no {Name(expected.defeat.side)}",
                    observed = string.Join("; ", observed),
                    passed = passed,
                });
            }

            result.reference = RouteExplorer.BestStudyRoute(balance, catalog, withBonus: false);
            result.criteria.Add(new Criterion
            {
                id = "d",
                expected = "existe rota com E=100 que chega à prova sem bônus de minigame",
                observed = result.reference.reachesBoss
                    ? $"melhor E = {result.reference.study}" : "nenhuma rota chega à prova",
                passed = result.reference.reachesBoss && result.reference.study >= ReferenceStudy,
            });

            result.random = RouteSimulator.Random(balance, catalog, randomRoutes, seed, performance);
            bool provisional = catalog.events.Any(e => e.alternatives.Any(a => a.provisional));
            double percent = result.random.SurvivalPercent;
            result.criteria.Add(new Criterion
            {
                id = "e",
                expected = provisional
                    ? $"sobrevivência aleatória entre {ProvisionalMinPercent}% e {ProvisionalMaxPercent}% (provisório)"
                    : $"sobrevivência aleatória próxima de {Number(AuthorSurvivalPercent)}% (1.127 de 20.000)",
                observed = $"{result.random.reachedBoss} de {result.random.total} = {Number(percent)}%",
                passed = result.random.incomplete == 0 && (provisional
                    ? percent >= ProvisionalMinPercent && percent <= ProvisionalMaxPercent
                    : System.Math.Abs(percent - AuthorSurvivalPercent) <= AuthorTolerance),
            });

            result.deadEnds = RouteExplorer.FindDeadEnds(balance, catalog);
            var ends = result.deadEnds;
            result.criteria.Add(new Criterion
            {
                id = "f",
                expected = "nenhum estado sem saída, ou justificado",
                observed = ends.deadEnds == 0
                    ? "nenhum"
                    : $"{ends.deadEnds} de {ends.states} ({Number(100.0 * ends.deadEnds / ends.states)}%); o mais "
                        + $"distante de um extremo está a {ends.FarthestFromTheEdge} pontos",
                passed = ends.deadEnds == 0,
            });

            result.criteria.Add(TutorialDay(balance, catalog));
            return result;
        }

        // No alternative of day 1 may lose the match, whatever was chosen before it on that day.
        private static Criterion TutorialDay(BalanceRules balance, CatalogData catalog)
        {
            int paths = 0, defeats = 0;
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            var pending = new Stack<MatchState>();
            pending.Push(rules.State.Clone());
            while (pending.Count > 0)
            {
                var state = pending.Pop();
                rules.Load(state);
                foreach (var alternative in rules.GetAvailableAlternatives())
                {
                    foreach (var outcome in new[]
                             {
                                 MinigameOutcome.None,
                                 alternative.minigame == MinigameKind.Lesson ? MinigameOutcome.Lesson(4)
                                     : alternative.minigame == MinigameKind.Gym ? MinigameOutcome.Gym(true)
                                     : MinigameOutcome.None,
                             })
                    {
                        rules.Load(state);
                        if (!rules.ApplyDecision(rules.CurrentEvent.id, alternative.id, outcome)) continue;
                        paths++;
                        if (rules.State.phase == MatchPhase.Imbalance) defeats++;
                        else if (rules.State.day == 1) pending.Push(rules.State.Clone());
                    }
                }
            }
            return new Criterion
            {
                id = "dia1",
                expected = "nenhuma alternativa do dia 1 causa derrota imediata",
                observed = $"{defeats} derrota(s) em {paths} decisões possíveis",
                passed = paths > 0 && defeats == 0,
            };
        }

        public static string ToMarkdown(BalanceRules balance, CatalogData catalog, AcceptanceResult result)
        {
            var text = new StringBuilder();
            text.AppendLine("# simulação do catálogo\n");
            text.AppendLine($"Catálogo: `{catalog.catalogId}`. Sorteio com semente {result.random.seed}, "
                + "2 acertos por aula e academia concluída.\n");

            text.AppendLine("## critérios do §12\n\n| | esperado | observado | situação |\n|---|---|---|---|");
            foreach (var c in result.criteria)
                text.AppendLine($"| {c.id} | {c.expected} | {c.observed} | {(c.passed ? "ok" : "NÃO FECHA")} |");

            text.AppendLine("\n## derrotas no sorteio (20 mais frequentes)\n\n| dia | etapa | medidor | lado | rotas |"
                + "\n|---|---|---|---|---|");
            foreach (var entry in result.random.defeats.OrderByDescending(e => e.Value).ThenBy(e => e.Key.day)
                         .ThenBy(e => e.Key.stage).Take(20))
                text.AppendLine($"| {entry.Key.day} | {Name(entry.Key.stage)} | {Name(entry.Key.meter)} | "
                    + $"{Name(entry.Key.side)} | {entry.Value} |");

            text.AppendLine("\n## estados sem saída\n");
            var ends = result.deadEnds;
            if (ends.deadEnds == 0)
            {
                text.AppendLine("Nenhum.");
            }
            else
            {
                text.AppendLine($"{ends.deadEnds} de {ends.states} estados alcançáveis. Distância do medidor mais "
                    + "próximo de um extremo (0 ou 100):\n\n| distância | estados |\n|---|---|");
                for (int d = 1; d < ends.deadEndsByDistance.Length; d++)
                    if (ends.deadEndsByDistance[d] > 0) text.AppendLine($"| {d} | {ends.deadEndsByDistance[d]} |");
                var first = ends.earliest;
                text.AppendLine($"\nPrimeiro caso: dia {first.day}, {Name(first.stage)}, F={first.physical}, "
                    + $"P={first.psychological}, S={first.social}. Rota: "
                    + string.Join(", ", first.route.Select(s => $"{s.eventId}/{s.alternativeId}")) + ".");
            }

            text.AppendLine("\n## rota de referência (sem bônus de minigame)\n");
            if (result.reference.reachesBoss)
                AppendRoute(text, RouteSimulatorReplay(balance, catalog, result.reference.route));
            else
                text.AppendLine("Nenhuma rota chega à prova.");

            foreach (var (routine, route) in result.routines.Where(r => r.routine.extraChoice == 0))
            {
                text.AppendLine($"\n## rotina: {routine.name}\n");
                AppendRoute(text, route.state);
            }
            return text.ToString();
        }

        public static MatchState RouteSimulatorReplay(BalanceRules balance, CatalogData catalog,
            IReadOnlyList<RouteStep> route)
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            foreach (var step in route)
                if (!rules.ApplyDecision(step.eventId, step.alternativeId, step.outcome)) break;
            return rules.State;
        }

        // The bars after every decision of a route.
        public static void AppendRoute(StringBuilder text, MatchState state)
        {
            text.AppendLine("| dia | etapa | escolha | F | P | S | E |\n|---|---|---|---|---|---|---|");
            foreach (var record in state.history)
                text.AppendLine($"| {record.day} | {Name(record.stage)} | {record.alternativeId} | "
                    + $"{record.stateAfter.physical} | {record.stateAfter.psychological} | "
                    + $"{record.stateAfter.social} | {record.stateAfter.study} |");
        }

        public static string Describe(RouteResult route)
        {
            if (route.ReachedBoss) return $"chegou à prova com E={route.state.Get(Meter.Study)}";
            var defeat = route.Defeat;
            if (defeat == null) return route.problem;
            return $"dia {defeat.day}, {Name(defeat.stage)}, {Name(defeat.breaches[0].meter)} no "
                + Name(defeat.breaches[0].side);
        }

        private static Expected Make(string id, string name, string afternoon, string night, int day,
            DayStage stage, Meter meter, MeterSide side)
        {
            return new Expected
            {
                id = id, name = name, afternoon = afternoon, night = night,
                defeat = new DefeatKey { day = day, stage = stage, meter = meter, side = side },
            };
        }

        private static string Number(double value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        private static string Name(DayStage stage)
        {
            switch (stage)
            {
                case DayStage.Morning: return "manhã";
                case DayStage.Afternoon: return "tarde";
                case DayStage.ExtraEvent: return "extra";
                default: return "noite";
            }
        }

        private static string Name(Meter meter)
        {
            switch (meter)
            {
                case Meter.Physical: return "físico";
                case Meter.Psychological: return "psicológico";
                case Meter.Social: return "social";
                default: return "estudo";
            }
        }

        private static string Name(MeterSide side) => side == MeterSide.Low ? "extremo baixo" : "extremo alto";
    }
}
