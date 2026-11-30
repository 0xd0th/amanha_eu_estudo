using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Core.Simulation;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // The simulator on small synthetic catalogs.
    public class RouteSimulatorTests
    {
        private BalanceRules balance;
        private CatalogData catalog;

        [SetUp]
        public void SetUp()
        {
            balance = new BalanceRules();
            catalog = CoreTestData.FullCatalog(balance);
        }

        [Test]
        public void Random_SameSeedSameSequence()
        {
            var first = new SeededRandom(7);
            var second = new SeededRandom(7);
            var other = new SeededRandom(8);
            var a = Enumerable.Range(0, 50).Select(_ => first.Next(5)).ToArray();
            var b = Enumerable.Range(0, 50).Select(_ => second.Next(5)).ToArray();
            var c = Enumerable.Range(0, 50).Select(_ => other.Next(5)).ToArray();
            CollectionAssert.AreEqual(a, b);
            CollectionAssert.AreNotEqual(a, c);
            Assert.IsTrue(a.All(value => value >= 0 && value < 5));
            Assert.AreEqual(0, first.Next(1));
        }

        [Test]
        public void RandomRoutes_WithAFixedSeedAreDeterministic()
        {
            foreach (int day in new[] { 2, 4, 6 })
                CoreTestData.SetEffect(catalog, day, DayStage.Night, "sair", new EffectVector(0, 0, 25, 0));
            var first = RouteSimulator.Random(balance, catalog, 300, 11, new Performance());
            var second = RouteSimulator.Random(balance, catalog, 300, 11, new Performance());
            Assert.AreEqual(first.reachedBoss, second.reachedBoss);
            CollectionAssert.AreEquivalent(first.defeats, second.defeats);
            Assert.Less(first.reachedBoss, 300);
            Assert.AreEqual(300, first.reachedBoss + first.incomplete + first.defeats.Values.Sum());
        }

        [Test]
        public void Routine_IsChosenByTags_AndTheExtraByPosition()
        {
            catalog.tags = new[] { "aula", "estudo", "sair" };
            foreach (var item in catalog.events)
                if (item.stage == DayStage.Morning) item.Find("aula").tags = new[] { "aula" };
            var routine = new Routine("study", "aula", "estudo", "sair", extraChoice: 1);

            var result = RouteSimulator.Repeat(balance, catalog, routine, new Performance());

            Assert.IsTrue(result.ReachedBoss, result.problem);
            CollectionAssert.AreEqual(new[] { "aula", "estudar", "sair", "aula" },
                result.state.history.Take(4).Select(r => r.alternativeId).ToArray());
            Assert.IsTrue(result.state.history.Where(r => r.stage == DayStage.ExtraEvent)
                .All(r => r.alternativeId == "recusar"));
        }

        [Test]
        public void Routine_WithoutTheTag_ReportsTheProblem()
        {
            var result = RouteSimulator.Repeat(balance, catalog, new Routine("x", "nada", "nada", "nada"),
                new Performance());
            Assert.IsNotNull(result.problem);
            Assert.IsFalse(result.ReachedBoss);
        }

        [Test]
        public void FixedRoute_FollowsTheIdsAndStopsWhenTheyEnd()
        {
            var ids = new[] { "aula", "estudar", "sair" };
            var result = RouteSimulator.Fixed(balance, catalog, ids, new Performance { correctAnswers = 4 });
            Assert.AreEqual(3, result.state.history.Count);
            CollectionAssert.AreEqual(ids, result.state.history.Select(r => r.alternativeId).ToArray());
            Assert.AreEqual(34 - 3, result.state.Get(Meter.Study));
            Assert.IsNotNull(result.problem);
        }

        [Test]
        public void Explorer_ReferenceRouteReplaysToTheReportedStudy()
        {
            for (int day = 1; day <= 14; day++)
                CoreTestData.SetEffect(catalog, day, DayStage.Afternoon, "estudar", new EffectVector(0, 3, -3, 6));
            for (int day = 1; day <= 14; day++)
                CoreTestData.SetEffect(catalog, day, DayStage.Night, "sair", new EffectVector(0, -3, 3, 0));

            var reference = RouteExplorer.BestStudyRoute(balance, catalog, withBonus: false);

            Assert.IsTrue(reference.reachesBoss);
            Assert.AreEqual(46, reference.route.Count);
            var state = Section12.RouteSimulatorReplay(balance, catalog, reference.route);
            Assert.AreEqual(MatchPhase.PreparationFinished, state.phase);
            Assert.AreEqual(reference.study, state.Get(Meter.Study));
        }

        [Test]
        public void Explorer_BonusRaisesTheBestStudy()
        {
            var without = RouteExplorer.BestStudyRoute(balance, catalog, withBonus: false);
            var with = RouteExplorer.BestStudyRoute(balance, catalog, withBonus: true);
            Assert.AreEqual(30, without.study);
            // Two right answers in each of the 14 lessons.
            Assert.AreEqual(86, with.study);
        }

        [Test]
        public void Explorer_NoDeadEndWhenNothingChangesTheMeters()
        {
            var report = RouteExplorer.FindDeadEnds(balance, catalog);
            Assert.AreEqual(0, report.deadEnds);
            Assert.IsNull(report.earliest);
            Assert.Greater(report.states, 0);
        }

        [Test]
        public void Explorer_FindsADeadEndAndTheRouteToIt()
        {
            // Day 1 night leaves the social meter at 95; every option of day 2 morning adds 10.
            CoreTestData.SetEffect(catalog, 1, DayStage.Night, "sair", new EffectVector(0, 0, 45, 0));
            CoreTestData.SetEffect(catalog, 2, DayStage.Morning, "aula", new EffectVector(0, 0, 10, 0));
            CoreTestData.SetEffect(catalog, 2, DayStage.Morning, "faltar", new EffectVector(0, 0, 10, 0));

            var report = RouteExplorer.FindDeadEnds(balance, catalog);

            Assert.Greater(report.deadEnds, 0);
            Assert.AreEqual(2, report.earliest.day);
            Assert.AreEqual(DayStage.Morning, report.earliest.stage);
            Assert.AreEqual(95, report.earliest.social);
            Assert.AreEqual(5, report.FarthestFromTheEdge);
            var state = Section12.RouteSimulatorReplay(balance, catalog, report.earliest.route);
            Assert.AreEqual(95, state.Get(Meter.Social));
            var rules = new MatchRules(balance, catalog);
            foreach (var option in catalog.EventAt(2, DayStage.Morning).alternatives)
            {
                Assert.IsTrue(rules.Load(state));
                Assert.IsTrue(CoreTestData.Choose(rules, option.id));
                Assert.AreEqual(MatchPhase.Imbalance, rules.State.phase);
            }
        }
    }
}
