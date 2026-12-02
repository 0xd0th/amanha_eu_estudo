using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Difficulty of the exam, the combat without luck and the single result.
    public class ExamTests
    {
        private readonly ExamRules rules = new ExamRules();
        private readonly BalanceRules balance = new BalanceRules();

        // Boss health of the exam scene is 100.
        [TestCase(0, 170f)]
        [TestCase(50, 157.5f)]
        [TestCase(100, 145f)]
        [TestCase(-20, 170f)]
        [TestCase(250, 145f)]
        public void BossHealth_FollowsStudy(int study, float health)
        {
            Assert.AreEqual(health, 100f * ExamDifficulty.Multiplier(rules, balance, study), 0.001f);
        }

        [Test]
        public void MoreStudy_NeverMakesTheExamHarder()
        {
            var values = Enumerable.Range(0, 101)
                .Select(study => ExamDifficulty.Multiplier(rules, balance, study)).ToArray();
            for (int i = 1; i < values.Length; i++) Assert.LessOrEqual(values[i], values[i - 1]);
        }

        // ------------------------------------------------------------ no luck

        [TestCase(20f, "....x....x")]
        [TestCase(10f, ".........x")]
        [TestCase(75f, ".xxx.xxx.x")]
        [TestCase(0f, "..........")]
        [TestCase(100f, "xxxxxxxxxx")]
        public void Chance_HappensAtItsAverageRate(float percent, string expected)
        {
            var rolls = new CombatRolls();
            var observed = new string(Enumerable.Range(0, 10)
                .Select(_ => rolls.Chance(CombatRoll.BossEvasion, percent) ? 'x' : '.').ToArray());
            Assert.AreEqual(expected, observed);
        }

        [Test]
        public void Rolls_AreIndependentAndRepeatable()
        {
            var first = new CombatRolls();
            var second = new CombatRolls();
            for (int i = 0; i < 30; i++)
            {
                first.Chance(CombatRoll.PlayerEvasion, 33f);
                Assert.AreEqual(first.Chance(CombatRoll.PlayerCritical, 40f),
                    second.Chance(CombatRoll.PlayerCritical, 40f));
            }
        }

        [Test]
        public void DamageIsTheMiddle_AndSpellsTakeTurns()
        {
            var rolls = new CombatRolls();
            Assert.AreEqual(6.05f, rolls.Middle(4f, 8.1f), 0.001f);
            CollectionAssert.AreEqual(new[] { 0, 1, 0, 1 },
                Enumerable.Range(0, 4).Select(_ => rolls.Alternate(2)).ToArray());
        }

        // ------------------------------------------------------------ terminal state

        [TestCase(50f, 50f, BattleOutcome.None)]
        [TestCase(50f, 0f, BattleOutcome.Victory)]
        [TestCase(50f, -4f, BattleOutcome.Victory)]
        [TestCase(0f, 50f, BattleOutcome.Defeat)]
        [TestCase(-3f, 50f, BattleOutcome.Defeat)]
        [TestCase(0f, 0f, BattleOutcome.Victory)]
        public void Watch_ReadsTheEndOfTheBattle(float player, float boss, BattleOutcome expected)
        {
            Assert.AreEqual(expected, BattleWatch.Check(player, boss));
        }

        [Test]
        public void Gate_StartsOnce_AndPublishesOneResult()
        {
            var gate = new ExamGate();
            Assert.IsFalse(gate.Publish(BattleOutcome.Victory), "not started");
            Assert.IsTrue(gate.Start());
            Assert.IsFalse(gate.Start(), "already running");
            Assert.IsFalse(gate.Publish(BattleOutcome.None));
            Assert.IsTrue(gate.Publish(BattleOutcome.Defeat));
            Assert.IsFalse(gate.Publish(BattleOutcome.Victory));
            Assert.AreEqual(BattleOutcome.Defeat, gate.Result);
            Assert.IsFalse(gate.IsRunning);
            Assert.IsFalse(gate.Start(), "the exam of this match is over");

            gate.Reset();
            Assert.AreEqual(BattleOutcome.None, gate.Result);
            Assert.IsTrue(gate.Start());
        }

        [Test]
        public void CalendarIsFrozenDuringTheExam()
        {
            var match = new MatchRules(balance, CoreTestData.FullCatalog(balance));
            match.StartGame();
            CoreTestData.PlayToTheEnd(match);
            int decisions = match.State.history.Count;
            Assert.IsNull(match.CurrentEvent);
            Assert.IsFalse(match.ApplyDecision(CoreTestData.Id(14, DayStage.Night), "dormir"));
            Assert.AreEqual(decisions, match.State.history.Count);
        }
    }
}
