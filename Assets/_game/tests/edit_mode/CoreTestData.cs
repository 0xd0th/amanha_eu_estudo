using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Synthetic catalog for the v0.1 tests: every stage of the 14 days, all effects zero.
    internal static class CoreTestData
    {
        public static CatalogData FullCatalog(BalanceRules rules)
        {
            var events = new List<EventDefinition>();
            foreach (var (day, stage) in rules.Schedule())
                events.Add(new EventDefinition
                {
                    id = Id(day, stage),
                    day = day,
                    stage = stage,
                    alternatives = Alternatives(stage),
                });
            return new CatalogData
            {
                catalogId = "test",
                tags = new[] { "estudo", "sair" },
                combos = new[]
                {
                    new ComboRule
                    {
                        id = "revisao_interrompida", afternoonTag = "estudo", nightTag = "sair",
                        effect = new EffectVector(0, 3, 0, -3),
                    },
                },
                events = events.ToArray(),
            };
        }

        public static string Id(int day, DayStage stage) => $"d{day:00}_{stage}";

        public static void SetEffect(CatalogData catalog, int day, DayStage stage, string alternativeId,
            EffectVector effect)
        {
            catalog.EventAt(day, stage).Find(alternativeId).effect = effect;
        }

        // The choice that changes nothing and triggers no combo.
        public static string Neutral(DayStage stage)
        {
            switch (stage)
            {
                case DayStage.Morning: return "aula";
                case DayStage.Afternoon: return "encontro";
                case DayStage.ExtraEvent: return "recusar";
                default: return "dormir";
            }
        }

        public static bool Choose(MatchRules rules, string alternativeId, MinigameOutcome outcome = default)
        {
            var current = rules.CurrentEvent;
            return current != null && rules.ApplyDecision(current.id, alternativeId, outcome);
        }

        // Plays neutral choices until the given decision is the current one.
        public static void AdvanceTo(MatchRules rules, int day, DayStage stage)
        {
            while (rules.State.day != day || rules.State.stage != stage)
                Assert.IsTrue(Choose(rules, Neutral(rules.State.stage)),
                    $"Could not advance from day {rules.State.day}, {rules.State.stage}.");
        }

        public static void PlayToTheEnd(MatchRules rules)
        {
            while (rules.State.phase == MatchPhase.Playing)
                Assert.IsTrue(Choose(rules, Neutral(rules.State.stage)));
        }

        private static AlternativeDefinition[] Alternatives(DayStage stage)
        {
            switch (stage)
            {
                case DayStage.Morning:
                    return new[] { Alt("aula", MinigameKind.Lesson), Alt("faltar") };
                case DayStage.Afternoon:
                    return new[]
                    {
                        Alt("estudar", MinigameKind.None, "estudo"), Alt("academia", MinigameKind.Gym),
                        Alt("encontro"),
                    };
                case DayStage.ExtraEvent:
                    return new[] { Alt("aceitar"), Alt("recusar") };
                default:
                    return new[] { Alt("dormir"), Alt("sair", MinigameKind.None, "sair") };
            }
        }

        private static AlternativeDefinition Alt(string id, MinigameKind minigame = MinigameKind.None,
            params string[] tags)
        {
            return new AlternativeDefinition { id = id, text = id, minigame = minigame, tags = tags };
        }
    }
}
