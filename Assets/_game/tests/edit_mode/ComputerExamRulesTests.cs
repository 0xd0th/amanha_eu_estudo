using AmanhaEuEstudo.Flow;
using NUnit.Framework;
namespace AmanhaEuEstudo.Tests
{
    public class ComputerExamRulesTests
    {
        [TestCase(145,4)]
        [TestCase(170,5)]
        public void PreparationReducesRequiredCorrectAnswers(int exam,int hits)
        {
            var rules=new ComputerExamRules(6,exam,100,40,20,60,2,3);
            for(int i=0;i<hits-1;i++){Assert.IsTrue(rules.Answer(true));Assert.AreEqual(BattleOutcome.None,rules.Outcome);}
            Assert.IsTrue(rules.Answer(true));Assert.AreEqual(BattleOutcome.Victory,rules.Outcome);
            Assert.IsFalse(rules.Answer(true));Assert.AreEqual(hits,rules.AnsweredCount);
        }
        [Test]
        public void AllQuestionsAnsweredWithoutResolvingTheExamLoses()
        {
            var rules=new ComputerExamRules(6,170,100,40,20,60,2,3);
            for(int i=0;i<6;i++)rules.Answer(i%2==0);
            Assert.AreEqual(BattleOutcome.Defeat,rules.Outcome);
            Assert.AreEqual(50,rules.RemainingExam);
        }
        [Test]
        public void GlobalClockAndPenaltiesArePreservedAcrossAnswers()
        {
            var rules=new ComputerExamRules(6,170,100,40,20,60,2,3);
            rules.Tick(12);rules.Answer(false);rules.Answer(true);
            Assert.AreEqual(47,rules.Timer.RemainingSeconds);
            Assert.AreEqual(80,rules.Focus);
        }
        [Test]
        public void ExhaustionAndTimeoutAreTerminal()
        {
            var exhausted=new ComputerExamRules(6,170,100,40,20,60,2,3);
            for(int i=0;i<5;i++)exhausted.Answer(false);
            Assert.AreEqual(BattleOutcome.Defeat,exhausted.Outcome);
            var timeout=new ComputerExamRules(6,170,100,40,20,60,2,3);timeout.Tick(100);
            Assert.AreEqual(BattleOutcome.Defeat,timeout.Outcome);Assert.IsFalse(timeout.Answer(true));
        }
    }
}
