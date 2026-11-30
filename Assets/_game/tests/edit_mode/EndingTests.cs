using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Which ending is shown and the summary built from the history.
    public class EndingTests
    {
        [TestCase(BattleOutcome.Victory, "victory")]
        [TestCase(BattleOutcome.Defeat, "defeat")]
        [TestCase(BattleOutcome.None, "defeat")]
        public void Ending_DependsOnlyOnTheResult(BattleOutcome outcome, string expected)
        {
            var victory = new Ending { title = "victory" };
            var defeat = new Ending { title = "defeat" };
            Assert.AreEqual(expected, EndingSelector.Select(outcome, victory, defeat).title);
        }

        private static (MatchRules rules, CatalogData catalog, BalanceRules balance) Match()
        {
            var balance = new BalanceRules { meterNames = new[] { "Físico", "Psicológico", "Social", "Estudo" } };
            var catalog = CoreTestData.FullCatalog(balance);
            catalog.tags = new[] { "aula", "faltar", "estudo", "academia", "encontro", "sono", "social", "sair" };
            var tags = new Dictionary<string, string>
            {
                { "aula", "aula" }, { "faltar", "faltar" }, { "academia", "academia" },
                { "encontro", "encontro" }, { "dormir", "sono" },
            };
            foreach (var item in catalog.events)
            foreach (var alternative in item.alternatives)
                if (tags.TryGetValue(alternative.id, out string tag)) alternative.tags = new[] { tag };
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            return (rules, catalog, balance);
        }

        [Test]
        public void Summary_CountsTheHistory()
        {
            var (rules, catalog, balance) = Match();
            // Day 1: lesson with five hits (four count), study, night out (combo).
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(5));
            CoreTestData.Choose(rules, "estudar");
            CoreTestData.Choose(rules, "sair");
            // Day 2: skip, completed workout, sleep.
            CoreTestData.Choose(rules, "faltar");
            CoreTestData.Choose(rules, "academia", MinigameOutcome.Gym(true));
            CoreTestData.Choose(rules, "dormir");
            // Day 3: lesson, failed workout, extra event, sleep.
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(1));
            CoreTestData.Choose(rules, "academia", MinigameOutcome.Gym(false));
            CoreTestData.Choose(rules, "aceitar");
            CoreTestData.Choose(rules, "dormir");

            var summary = MatchSummary.Build(rules.State, catalog, balance);

            Assert.AreEqual(2, summary.lessons);
            Assert.AreEqual(1, summary.skippedLessons);
            Assert.AreEqual(5, summary.rightAnswers);
            Assert.AreEqual(8, summary.possibleAnswers);
            Assert.AreEqual(1, summary.studySessions);
            Assert.AreEqual(2, summary.workouts);
            Assert.AreEqual(1, summary.completedWorkouts);
            Assert.AreEqual(2, summary.nightsOfSleep);
            Assert.AreEqual(1, summary.combos);
            CollectionAssert.AreEqual(new[] { "aceitar" }, summary.extraChoices);
            Assert.AreEqual(3, summary.route.Count);
            Assert.AreEqual(4, summary.route[2].choices.Count);
            Assert.AreEqual(rules.State.Values, summary.meters);
        }

        [Test]
        public void Summary_WritesEveryDayOfTheRoute()
        {
            var (rules, catalog, balance) = Match();
            CoreTestData.PlayToTheEnd(rules);
            var texts = new SummaryTexts
            {
                header = "RESUMO", lessons = "A {0} F {1}", quiz = "Q {0}/{1}", study = "E {0}",
                workouts = "T {0} {1}", social = "S {0}", sleep = "N {0}", combos = "C {0}", meters = "MEDIDORES",
                extras = "EXTRAS", route = "ROTA", routeDay = "DIA {0}: {1}",
            };

            string text = MatchSummary.Build(rules.State, catalog, balance).ToText(texts, balance);

            StringAssert.Contains("DIA 1:", text);
            StringAssert.Contains("DIA 14:", text);
            StringAssert.Contains("PSICOLÓGICO: 50", text);
        }

        [Test]
        public void Summary_OfNoMatch_IsEmpty()
        {
            var summary = MatchSummary.Build(null, null, new BalanceRules());
            Assert.AreEqual(0, summary.route.Count);
        }
    }
}
