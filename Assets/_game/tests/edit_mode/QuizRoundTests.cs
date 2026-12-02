using System;
using System.Linq;
using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class QuizRoundTests
    {
        private static QuizQuestion[] Bank() => Enumerable.Range(0, 30).Select(i => new QuizQuestion
        {
            id = "q" + i, difficulty = (QuestionDifficulty)(i % 3), prompt = "Questão " + i,
            options = new[] { "correta " + i, "b", "c", "d" }, correct = 0,
        }).ToArray();

        [Test]
        public void SixUniqueQuestionsAndShuffledAnswersKeepCorrectMappingAndSourceUntouched()
        {
            var bank = Bank();
            var round = new QuizRoundRules().Draw(bank, 50, 0, new Random(42));
            Assert.AreEqual(6, round.Questions.Length);
            Assert.AreEqual(6, round.Questions.Select(q => q.id).Distinct().Count());
            foreach (var q in round.Questions)
            {
                var source = bank.Single(item => item.id == q.id);
                Assert.AreEqual(source.options[source.correct], q.options[q.correct]);
                Assert.AreNotSame(source.options, q.options);
                Assert.AreEqual(0, source.correct);
            }
            Assert.IsTrue(round.Questions.Any(q => q.correct != 0));
        }

        [Test]
        public void SeedReproducesRoundAndDifferentSeedsVaryIt()
        {
            var rules = new QuizRoundRules();
            var a = rules.Draw(Bank(), 50, 0, new Random(4)).Questions.Select(q => q.id).ToArray();
            CollectionAssert.AreEqual(a, rules.Draw(Bank(), 50, 0, new Random(4)).Questions.Select(q => q.id));
            CollectionAssert.AreNotEqual(a, rules.Draw(Bank(), 50, 0, new Random(8)).Questions.Select(q => q.id));
        }

        [Test]
        public void MoreStudyAndMoreDebtIncreaseHardWeight()
        {
            var rules = new QuizRoundRules();
            Assert.Greater(rules.DifficultyWeights(100, 0)[2], rules.DifficultyWeights(0, 0)[2]);
            Assert.Greater(rules.DifficultyWeights(50, 4)[2], rules.DifficultyWeights(50, 0)[2]);
            Assert.Less(rules.DifficultyWeights(50, 4)[0], rules.DifficultyWeights(50, 0)[0]);
        }

        [TestCase(-100, -5)] [TestCase(0, 0)] [TestCase(50, 2)] [TestCase(1000, 100)]
        public void WeightsStayPositiveAndSumToOne(int study, int debt)
        {
            var weights = new QuizRoundRules().DifficultyWeights(study, debt);
            Assert.AreEqual(1, weights.Sum(), .000001);
            Assert.IsTrue(weights.All(w => w > 0));
        }

        [Test]
        public void DistributionActuallyIncreasesHardQuestionsAcrossManyRounds()
        {
            var rules = new QuizRoundRules(); var bank = Bank();
            int low = 0, highStudy = 0, highDebt = 0;
            for (int i = 0; i < 500; i++)
            {
                low += rules.Draw(bank, 0, 0, new Random(i)).Questions.Count(q => q.difficulty == QuestionDifficulty.Hard);
                highStudy += rules.Draw(bank, 100, 0, new Random(i)).Questions.Count(q => q.difficulty == QuestionDifficulty.Hard);
                highDebt += rules.Draw(bank, 0, 4, new Random(i)).Questions.Count(q => q.difficulty == QuestionDifficulty.Hard);
            }
            Assert.Greater(highStudy, low + 500);
            Assert.Greater(highDebt, low + 500);
        }

        [Test]
        public void MissingDifficultyBucketFallsBackWithoutRepeats()
        {
            var bank = Bank(); foreach (var q in bank) q.difficulty = QuestionDifficulty.Easy;
            var round = new QuizRoundRules().Draw(bank, 100, 4, new Random(1));
            Assert.AreEqual(6, round.Questions.Select(q => q.id).Distinct().Count());
        }

        [Test]
        public void BankTooSmallOrDuplicatedIsRejected()
        {
            var rules = new QuizRoundRules();
            Assert.Throws<ArgumentException>(() => rules.Draw(Bank().Take(5).ToArray(), 0, 0, new Random()));
            var bank = Bank(); bank[1].id = bank[0].id;
            Assert.Throws<ArgumentException>(() => rules.Draw(bank, 0, 0, new Random()));
        }

        [TestCase(0, 30f)] [TestCase(1, 27f)] [TestCase(2, 24f)] [TestCase(4, 18f)] [TestCase(100, 18f)]
        public void DebtShortensTimeWithoutGoingBelowFloor(int debt, float seconds)
            => Assert.AreEqual(seconds, new QuizRoundRules().QuestionSeconds(debt));

        [TestCase(0, 0)] [TestCase(1, 1)] [TestCase(2, 1)] [TestCase(3, 2)]
        [TestCase(4, 3)] [TestCase(5, 3)] [TestCase(6, 4)]
        public void SixQuestionsPreserveOriginalBonusCeiling(int hits, int study)
        {
            new BalanceRules().TryGetBonus(MinigameKind.Lesson, out var rule);
            Assert.AreEqual(study, rule.Evaluate(MinigameOutcome.Lesson(hits, 6)).study);
        }

        [Test]
        public void SkippingAccumulatesStudyingRecoversAndOtherActivitiesKeepDebt()
        {
            var rules = new QuizRoundRules();
            var skip = new AlternativeDefinition { tags = new[] { "faltar" } };
            var study = new AlternativeDefinition { tags = new[] { "estudo" } };
            Assert.AreEqual(3, rules.ResolveDebt(2, DayStage.Morning, skip));
            Assert.AreEqual(1, rules.ResolveDebt(2, DayStage.Afternoon, study));
            Assert.AreEqual(0, rules.ResolveDebt(0, DayStage.Afternoon, study));
            Assert.AreEqual(2, rules.ResolveDebt(2, DayStage.Afternoon, new AlternativeDefinition()));
        }

        [Test]
        public void DecisionsTrackDebtAtomicallyAndRestartResetsIt()
        {
            var balance = new BalanceRules { mandatoryLessonDays = Array.Empty<int>() };
            var catalog = new CatalogData { events = new[] {
                new EventDefinition {id="morning",day=1,stage=DayStage.Morning,alternatives=new[] {
                    new AlternativeDefinition {id="skip",tags=new[]{"faltar"}}}},
                new EventDefinition {id="afternoon",day=1,stage=DayStage.Afternoon,alternatives=new[] {
                    new AlternativeDefinition {id="study",tags=new[]{"estudo"}}}}
            }};
            var match = new MatchRules(balance,catalog);
            Assert.IsTrue(match.ApplyDecision("morning","skip"));
            Assert.AreEqual(1,match.State.studyDebt);
            Assert.AreEqual(0,match.State.history[0].studyDebtBefore);
            Assert.AreEqual(1,match.State.history[0].studyDebtAfter);
            Assert.IsFalse(match.ApplyDecision("morning","skip"));
            Assert.AreEqual(1,match.State.studyDebt);
            Assert.IsTrue(match.ApplyDecision("afternoon","study"));
            Assert.AreEqual(0,match.State.studyDebt);
            match.State.studyDebt=3; match.Restart(); Assert.AreEqual(0,match.State.studyDebt);
        }

        [Test]
        public void SaveAndClonePreserveDebtAndOldSavesDefaultToZero()
        {
            var state = new MatchState(); state.Reset(new BalanceRules()); state.studyDebt=3;
            Assert.AreEqual(3,state.Clone().studyDebt);
            string json = MatchSaveSerializer.ToJson(MatchSave.Capture("P","bank",state));
            Assert.IsTrue(MatchSaveSerializer.TryParse(json,new BalanceRules(),out var save));
            Assert.AreEqual(3,save.state.studyDebt);
            json = json.Replace("\"studyDebt\": 3,", "");
            Assert.IsTrue(MatchSaveSerializer.TryParse(json,new BalanceRules(),out save));
            Assert.AreEqual(0,save.state.studyDebt);
            state.studyDebt=-1; Assert.IsFalse(state.CanResume(new BalanceRules()));
        }

        [Test]
        public void ImportedBankContainsAllThreeDifficultiesAndRejectsUnknownLevel()
        {
            string catalog = File.ReadAllText("Assets/_game/data/catalog/catalogo_provisorio.json");
            string questions = File.ReadAllText("Assets/_game/data/catalog/perguntas_provisorias.json");
            var imported = CatalogImporter.Import(catalog,questions,new BalanceRules());
            Assert.IsTrue(imported.Success,string.Join("\n",imported.Errors));
            CollectionAssert.AreEquivalent(new[]{10,9,9},Enum.GetValues(typeof(QuestionDifficulty)).Cast<QuestionDifficulty>()
                .Select(d => imported.Data.questions.Count(q => q.difficulty==d)).ToArray());
            Assert.IsFalse(CatalogImporter.Import(catalog,questions.Replace("\"facil\"","\"impossivel\""),new BalanceRules()).Success);
        }
    }
}
