using System.Collections.Generic;
using System.Linq;
using AmanhaEuEstudo.Core;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Structure of the day (section 8) and order of the events.
    public class DayStructureTests
    {
        private BalanceRules balance;
        private CatalogData catalog;
        private MatchRules rules;
        private List<string> log;

        [SetUp]
        public void SetUp()
        {
            balance = new BalanceRules();
            catalog = CoreTestData.FullCatalog(balance);
            rules = new MatchRules(balance, catalog);
            log = new List<string>();
            rules.OnGameRestarted += () => log.Add("restarted");
            rules.OnMeterChanged += (m, o, n) => log.Add($"meter {m} {o}>{n}");
            rules.OnDecisionResolved += r => log.Add($"resolved {r.alternativeId}");
            rules.OnImbalance += (m, s) => log.Add($"imbalance {m} {s}");
            rules.OnDayStarted += d => log.Add($"day {d}");
            rules.OnStageChanged += s => log.Add($"stage {s}");
            rules.OnFinalDayReached += () => log.Add("final");
        }

        private static readonly string[] InitialAnnouncement =
        {
            "meter Physical 50>50", "meter Psychological 50>50", "meter Social 50>50", "meter Study 30>30",
            "day 1", "stage Morning",
        };

        // ------------------------------------------------------------ (f) extra events

        [Test]
        public void Schedule_Has46DecisionPoints_WithExtrasOnDays3_6_9_12()
        {
            var schedule = balance.Schedule();
            Assert.AreEqual(46, schedule.Count);
            CollectionAssert.AreEqual(new[] { 3, 6, 9, 12 },
                schedule.Where(s => s.stage == DayStage.ExtraEvent).Select(s => s.day).ToArray());
        }

        [Test]
        public void ExtraEvent_SitsBetweenAfternoonAndNight_WithoutConsumingATurn()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 3, DayStage.Afternoon);
            CoreTestData.Choose(rules, "encontro");
            Assert.AreEqual(DayStage.ExtraEvent, rules.State.stage);
            Assert.AreEqual(3, rules.State.day);
            CoreTestData.Choose(rules, "recusar");
            Assert.AreEqual(DayStage.Night, rules.State.stage);
            Assert.AreEqual(3, rules.State.day);
            CoreTestData.Choose(rules, "dormir");
            Assert.AreEqual(4, rules.State.day);
        }

        [Test]
        public void OrdinaryDay_HasNoExtraEvent()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 2, DayStage.Afternoon);
            CoreTestData.Choose(rules, "encontro");
            Assert.AreEqual(DayStage.Night, rules.State.stage);
        }

        [Test]
        public void FinalDay_IsReachedOnceAfterTheNightOfDay14()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 14, DayStage.Night);
            Assert.IsFalse(log.Contains("final"));

            CoreTestData.Choose(rules, "dormir");

            Assert.AreEqual(1, log.Count(entry => entry == "final"));
            Assert.AreEqual(MatchPhase.PreparationFinished, rules.State.phase);
            Assert.AreEqual(14, rules.State.day);
            Assert.AreEqual(46, rules.State.history.Count);
            Assert.IsNull(rules.CurrentEvent);
            Assert.IsFalse(rules.ApplyDecision(CoreTestData.Id(14, DayStage.Night), "dormir"));
        }

        // ------------------------------------------------------------ (g) day 1

        [Test]
        public void DayOne_TheLessonCannotBeSkipped()
        {
            rules.StartGame();
            CollectionAssert.AreEqual(new[] { "aula" },
                rules.GetAvailableAlternatives().Select(a => a.id).ToArray());
            Assert.IsFalse(CoreTestData.Choose(rules, "faltar"));
            Assert.IsEmpty(rules.State.history);
        }

        [Test]
        public void DayTwo_OffersLessonAndSkipping()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 2, DayStage.Morning);
            Assert.AreEqual(2, rules.GetAvailableAlternatives().Count);
            Assert.IsTrue(CoreTestData.Choose(rules, "faltar"));
        }

        // ------------------------------------------------------------ event order

        [Test]
        public void Start_AnnouncesTheStateWithoutRestarted()
        {
            rules.StartGame();
            CollectionAssert.AreEqual(InitialAnnouncement, log);
        }

        [Test]
        public void Restart_AnnouncesTheSameSequenceAfterRestarted()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 2, DayStage.Night);
            log.Clear();
            rules.Restart();
            CollectionAssert.AreEqual(new[] { "restarted" }.Concat(InitialAnnouncement), log);
        }

        [Test]
        public void Decision_RaisesChangedMetersThenResolvedThenStage()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(-3, 0, -2, 0));
            rules.StartGame();
            log.Clear();
            CoreTestData.Choose(rules, "aula");
            CollectionAssert.AreEqual(new[]
            {
                "meter Physical 50>47", "meter Social 50>48", "resolved aula", "stage Afternoon",
            }, log);
        }

        [Test]
        public void LastDecisionOfADay_RaisesDayThenStage()
        {
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Night);
            log.Clear();
            CoreTestData.Choose(rules, "dormir");
            CollectionAssert.AreEqual(new[] { "resolved dormir", "day 2", "stage Morning" }, log);
        }

        [Test]
        public void Defeat_RaisesImbalanceInsteadOfTheNextStage()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(80, 0, 0, 0));
            rules.StartGame();
            log.Clear();
            CoreTestData.Choose(rules, "aula");
            CollectionAssert.AreEqual(new[]
            {
                "meter Physical 50>100", "resolved aula", "imbalance Physical High",
            }, log);
        }
    }
}
