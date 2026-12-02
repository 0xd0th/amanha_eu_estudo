using AmanhaEuEstudo.Core;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Math of a decision: atomic application, defeat on the raw values, study, combos, bonuses, history.
    public class MatchRulesTests
    {
        private BalanceRules balance;
        private CatalogData catalog;

        [SetUp]
        public void SetUp()
        {
            balance = new BalanceRules();
            catalog = CoreTestData.FullCatalog(balance);
        }

        private MatchRules Start()
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            return rules;
        }

        private static void AssertValues(MatchRules rules, int f, int p, int s, int e)
        {
            Assert.AreEqual(new EffectVector(f, p, s, e), rules.State.Values);
        }

        private static DecisionRecord Last(MatchRules rules)
        {
            return rules.State.history[rules.State.history.Count - 1];
        }

        private void SetUpDayOneOfTheDocument()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(-3, 3, -2, 3));
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "estudar", new EffectVector(-2, 5, -3, 8));
            CoreTestData.SetEffect(catalog, 1, DayStage.Night, "dormir", new EffectVector(8, -5, -3, 0));
        }

        // ------------------------------------------------------------ (a) section 7

        [Test]
        public void InitialState_Is50_50_50_30()
        {
            AssertValues(Start(), 50, 50, 50, 30);
        }

        [Test]
        public void DocumentExample_IsReproducedStepByStep()
        {
            SetUpDayOneOfTheDocument();
            var rules = Start();

            Assert.IsTrue(CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(1)));
            AssertValues(rules, 47, 53, 48, 35);
            Assert.IsTrue(CoreTestData.Choose(rules, "estudar"));
            AssertValues(rules, 45, 58, 45, 43);
            Assert.IsTrue(CoreTestData.Choose(rules, "dormir"));
            AssertValues(rules, 53, 53, 42, 43);
            Assert.AreEqual(2, rules.State.day);
            Assert.AreEqual(DayStage.Morning, rules.State.stage);
        }

        [Test]
        public void NoDailyDecay_ADayOfNeutralChoicesChangesNothing()
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 3, DayStage.Morning);
            AssertValues(rules, 50, 50, 50, 30);
        }

        // ------------------------------------------------------------ (b) defeat

        [TestCase(Meter.Physical, 0, MeterSide.Low)]
        [TestCase(Meter.Physical, -7, MeterSide.Low)]
        [TestCase(Meter.Physical, 100, MeterSide.High)]
        [TestCase(Meter.Physical, 112, MeterSide.High)]
        [TestCase(Meter.Psychological, 0, MeterSide.Low)]
        [TestCase(Meter.Psychological, -7, MeterSide.Low)]
        [TestCase(Meter.Psychological, 100, MeterSide.High)]
        [TestCase(Meter.Psychological, 112, MeterSide.High)]
        [TestCase(Meter.Social, 0, MeterSide.Low)]
        [TestCase(Meter.Social, -7, MeterSide.Low)]
        [TestCase(Meter.Social, 100, MeterSide.High)]
        [TestCase(Meter.Social, 112, MeterSide.High)]
        public void Extreme_EndsTheMatch_AndReportsMeterAndSide(Meter meter, int raw, MeterSide side)
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula",
                EffectVector.Zero.With(meter, raw - 50));
            var rules = Start();
            Meter? reportedMeter = null;
            MeterSide? reportedSide = null;
            rules.OnImbalance += (m, s) => { reportedMeter = m; reportedSide = s; };

            Assert.IsTrue(CoreTestData.Choose(rules, "aula"));

            Assert.AreEqual(MatchPhase.Imbalance, rules.State.phase);
            Assert.AreEqual(meter, reportedMeter);
            Assert.AreEqual(side, reportedSide);
            Assert.AreEqual(raw, rules.State.Get(meter), "the stored value stays raw");
            Assert.AreEqual(side == MeterSide.Low ? 0 : 100, balance.Display(meter, rules.State.Get(meter)));
            Assert.IsNull(rules.CurrentEvent);
            Assert.IsFalse(rules.ApplyDecision(CoreTestData.Id(1, DayStage.Morning), "aula"));
        }

        [TestCase(Meter.Physical, 1)]
        [TestCase(Meter.Physical, 99)]
        [TestCase(Meter.Psychological, 1)]
        [TestCase(Meter.Psychological, 99)]
        [TestCase(Meter.Social, 1)]
        [TestCase(Meter.Social, 99)]
        public void InsideTheExtremes_TheMatchGoesOn(Meter meter, int value)
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula",
                EffectVector.Zero.With(meter, value - 50));
            var rules = Start();
            Assert.IsTrue(CoreTestData.Choose(rules, "aula"));
            Assert.AreEqual(MatchPhase.Playing, rules.State.phase);
        }

        [Test]
        public void Defeat_IsCheckedOnTheSumOfAllParts()
        {
            // The event alone would reach -1; the wellbeing bonus brings it back to 1.
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "academia", new EffectVector(0, -51, 0, 0));
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);

            Assert.IsTrue(CoreTestData.Choose(rules, "academia", MinigameOutcome.Gym(true)));

            Assert.AreEqual(MatchPhase.Playing, rules.State.phase);
            Assert.AreEqual(1, rules.State.Get(Meter.Psychological));
        }

        [Test]
        public void Defeat_CanComeFromTheCombo()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "estudar", new EffectVector(0, 48, 0, 0));
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);
            CoreTestData.Choose(rules, "estudar");

            Assert.IsTrue(CoreTestData.Choose(rules, "sair"));

            Assert.AreEqual(MatchPhase.Imbalance, rules.State.phase);
            Assert.AreEqual(101, Last(rules).rawAfter.psychological);
        }

        [Test]
        public void SeveralExtremes_AreReportedInTheOrderFPS()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(0, 60, -60, 0));
            var rules = Start();
            Meter? reported = null;
            rules.OnImbalance += (m, s) => reported = m;

            CoreTestData.Choose(rules, "aula");

            Assert.AreEqual(Meter.Psychological, reported);
            Assert.AreEqual(2, rules.State.breaches.Length);
            Assert.AreEqual(Meter.Social, rules.State.breaches[1].meter);
            Assert.AreEqual(MeterSide.Low, rules.State.breaches[1].side);
        }

        // ------------------------------------------------------------ (c) study

        [TestCase(90, 100)]
        [TestCase(-90, 0)]
        [TestCase(70, 100)]
        [TestCase(-30, 0)]
        public void Study_IsClamped_AndNeverEndsTheMatch(int delta, int expected)
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(0, 0, 0, delta));
            var rules = Start();
            CoreTestData.Choose(rules, "aula");
            Assert.AreEqual(expected, rules.State.Get(Meter.Study));
            Assert.AreEqual(MatchPhase.Playing, rules.State.phase);
        }

        [Test]
        public void Study_WastedGainIsNotKept()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(0, 0, 0, 95));
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "encontro", new EffectVector(0, 0, 0, -3));
            var rules = Start();
            CoreTestData.Choose(rules, "aula");
            CoreTestData.Choose(rules, "encontro");
            Assert.AreEqual(97, rules.State.Get(Meter.Study));
            Assert.AreEqual(125, rules.State.history[0].rawAfter.study);
        }

        // ------------------------------------------------------------ (d) combo

        [Test]
        public void Combo_StudyThenGoingOut_AppliesOnTheNightDecision()
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);
            CoreTestData.Choose(rules, "estudar");
            AssertValues(rules, 50, 50, 50, 30);

            CoreTestData.Choose(rules, "sair");

            AssertValues(rules, 50, 53, 50, 27);
            var combo = Last(rules).parts[1];
            Assert.AreEqual(EffectSource.Combo, combo.source);
            Assert.AreEqual("revisao_interrompida", combo.ruleId);
        }

        [TestCase("encontro", "sair")]
        [TestCase("estudar", "dormir")]
        public void Combo_NeedsBothTags(string afternoon, string night)
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);
            CoreTestData.Choose(rules, afternoon);
            CoreTestData.Choose(rules, night);
            AssertValues(rules, 50, 50, 50, 30);
            Assert.AreEqual(1, Last(rules).parts.Length);
        }

        [Test]
        public void Combo_DoesNotCarryToAnotherDay()
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);
            CoreTestData.Choose(rules, "estudar");
            CoreTestData.AdvanceTo(rules, 2, DayStage.Night);
            CoreTestData.Choose(rules, "sair");
            AssertValues(rules, 50, 50, 50, 30);
        }

        [Test]
        public void Combo_StillAppliesAfterAnExtraEvent()
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 3, DayStage.Afternoon);
            CoreTestData.Choose(rules, "estudar");
            CoreTestData.Choose(rules, "aceitar");
            AssertValues(rules, 50, 50, 50, 30);
            CoreTestData.Choose(rules, "sair");
            AssertValues(rules, 50, 53, 50, 27);
        }

        // ------------------------------------------------------------ (e) bonuses

        [TestCase(0, 30)]
        [TestCase(1, 32)]
        [TestCase(2, 34)]
        [TestCase(3, 34)]
        [TestCase(-1, 30)]
        public void Lesson_AddsTwoStudyPerCorrectAnswer(int correct, int study)
        {
            var rules = Start();
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(correct));
            Assert.AreEqual(study, rules.State.Get(Meter.Study));
        }

        [TestCase(true, 52)]
        [TestCase(false, 50)]
        public void Gym_OnlyACompletedWorkoutImprovesWellbeing(bool completed, int psychological)
        {
            var rules = Start();
            CoreTestData.AdvanceTo(rules, 1, DayStage.Afternoon);
            CoreTestData.Choose(rules, "academia", MinigameOutcome.Gym(completed));
            Assert.AreEqual(psychological, rules.State.Get(Meter.Psychological));
        }

        [Test]
        public void MinigameNotPlayed_AddsNothing()
        {
            var rules = Start();
            CoreTestData.Choose(rules, "aula");
            AssertValues(rules, 50, 50, 50, 30);
            Assert.AreEqual(1, Last(rules).parts.Length);
        }

        [Test]
        public void OutcomeOfAnotherMinigame_IsRefused()
        {
            var rules = Start();
            Assert.IsFalse(CoreTestData.Choose(rules, "aula", MinigameOutcome.Gym(true)));
            Assert.IsFalse(CoreTestData.Choose(rules, "faltar", MinigameOutcome.Lesson(2)));
            Assert.IsEmpty(rules.State.history);
        }

        // ------------------------------------------------------------ (i) history

        [Test]
        public void History_KeepsEveryDecisionWithLabelledPartsInOrder()
        {
            SetUpDayOneOfTheDocument();
            var rules = Start();
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(1));
            CoreTestData.Choose(rules, "estudar");
            CoreTestData.Choose(rules, "dormir");

            Assert.AreEqual(3, rules.State.history.Count);
            var morning = rules.State.history[0];
            Assert.AreEqual(1, morning.day);
            Assert.AreEqual(DayStage.Morning, morning.stage);
            Assert.AreEqual(CoreTestData.Id(1, DayStage.Morning), morning.eventId);
            Assert.AreEqual("aula", morning.alternativeId);
            Assert.AreEqual(1, morning.outcome.correctAnswers);
            Assert.AreEqual(2, morning.parts.Length);
            Assert.AreEqual(EffectSource.Event, morning.parts[0].source);
            Assert.AreEqual(new EffectVector(-3, 3, -2, 3), morning.parts[0].effect);
            Assert.AreEqual(EffectSource.Minigame, morning.parts[1].source);
            Assert.AreEqual(new EffectVector(0, 0, 0, 2), morning.parts[1].effect);
            Assert.AreEqual(new EffectVector(50, 50, 50, 30), morning.stateBefore);
            Assert.AreEqual(new EffectVector(47, 53, 48, 35), morning.stateAfter);
            Assert.IsTrue(rules.State.history[1].HasTag("estudo"));
        }

        [Test]
        public void Replay_ReachesTheSameState()
        {
            SetUpDayOneOfTheDocument();
            var rules = Start();
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(1));
            CoreTestData.Choose(rules, "estudar");
            CoreTestData.Choose(rules, "sair");
            CoreTestData.Choose(rules, "faltar");

            var replayed = RouteReplayer.Replay(balance, catalog, rules.State.history, out int applied);

            Assert.AreEqual(4, applied);
            Assert.AreEqual(rules.State.Values, replayed.Values);
            Assert.AreEqual(rules.State.day, replayed.day);
            Assert.AreEqual(rules.State.stage, replayed.stage);
        }

        // ------------------------------------------------------------ catalog

        [Test]
        public void Validator_AcceptsTheTestCatalog()
        {
            Assert.IsEmpty(CatalogValidator.Validate(catalog, balance));
        }

        [Test]
        public void Validator_RejectsDuplicatesUnknownTagsAndMisplacedExtras()
        {
            catalog.events[1].id = catalog.events[0].id;
            catalog.events[2].alternatives[0].tags = new[] { "inexistente" };
            catalog.events[3].stage = DayStage.ExtraEvent;
            var errors = CatalogValidator.Validate(catalog, balance);
            Assert.GreaterOrEqual(errors.Count, 3);
        }
    }
}
