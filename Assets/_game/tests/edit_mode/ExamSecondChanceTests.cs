using AmanhaEuEstudo.Flow;
using NUnit.Framework;
namespace AmanhaEuEstudo.Tests
{
    public class ExamSecondChanceTests
    {
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void OneCorrectAnswerApprovesOnAnyOfTheThreeAttempts(int misses)
        {
            var chance=new ExamSecondChance();
            for(int i=0;i<misses;i++){Assert.IsTrue(chance.Answer(false));Assert.AreEqual(BattleOutcome.None,chance.Outcome);}
            Assert.IsTrue(chance.Answer(true));Assert.AreEqual(BattleOutcome.Victory,chance.Outcome);
            Assert.IsFalse(chance.Answer(false));Assert.AreEqual(misses+1,chance.AttemptsUsed);
        }
        [Test]
        public void ThreeWrongAnswersAreTerminal()
        {
            var chance=new ExamSecondChance();for(int i=0;i<3;i++)chance.Answer(false);
            Assert.AreEqual(0,chance.RemainingAttempts);Assert.AreEqual(BattleOutcome.Defeat,chance.Outcome);
            Assert.IsFalse(chance.Answer(true));
        }
        [Test]
        public void FailedClockDoesNotInvalidateExtraAttemptsAndOfferCannotRepeat()
        {
            var exam=new ComputerExamRules(6,170,100,40,20,60,2,3);
            Assert.IsFalse(exam.TryBeginSecondChance());exam.Tick(100);
            Assert.IsTrue(exam.CanOfferSecondChance);Assert.IsTrue(exam.TryBeginSecondChance());
            Assert.IsFalse(exam.TryBeginSecondChance());exam.Tick(1000);
            Assert.AreEqual(BattleOutcome.None,exam.Outcome);
            Assert.IsTrue(exam.Answer(true));Assert.AreEqual(BattleOutcome.Victory,exam.Outcome);
        }
        [Test]
        public void DecliningKeepsTheDefeatAndClosesTheOffer()
        {
            var exam=new ComputerExamRules(6,170,100,40,20,60,2,3);exam.Tick(100);
            Assert.IsTrue(exam.DeclineSecondChance());Assert.IsFalse(exam.CanOfferSecondChance);
            Assert.IsFalse(exam.TryBeginSecondChance());Assert.AreEqual(BattleOutcome.Defeat,exam.Outcome);
        }
        [Test]
        public void ExhaustedConcentrationDoesNotBlockAnAcceptedSecondChance()
        {
            var exam=new ComputerExamRules(6,170,100,40,20,60,2,3);
            for(int i=0;i<5;i++)exam.Answer(false);
            Assert.IsTrue(exam.TryBeginSecondChance());exam.Answer(false);exam.Answer(true);
            Assert.AreEqual(BattleOutcome.Victory,exam.Outcome);
        }
    }
}
