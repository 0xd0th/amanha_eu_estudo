using AmanhaEuEstudo.Core;
using NUnit.Framework;
namespace AmanhaEuEstudo.Tests
{
    public class QuizRoundTimerTests
    {
        [Test]
        public void AnswersAdjustTheSameRemainingBudget()
        {
            var timer=new QuizRoundTimer(30);
            timer.Tick(8);timer.Adjust(2);
            Assert.AreEqual(24,timer.RemainingSeconds);
            timer.Tick(4);timer.Adjust(-3);
            Assert.AreEqual(17,timer.RemainingSeconds);
            Assert.AreEqual(30,timer.InitialSeconds);
            Assert.AreEqual(17f/30,timer.Fill,.0001f);
        }
        [Test]
        public void WrongAnswerCanEndTheRoundWithoutNegativeTimeOrRevival()
        {
            var timer=new QuizRoundTimer(30);timer.Tick(29);timer.Adjust(-3);
            Assert.IsTrue(timer.IsExpired);Assert.AreEqual(0,timer.RemainingSeconds);
            timer.Adjust(2);Assert.AreEqual(0,timer.RemainingSeconds);
        }
        [Test]
        public void ExpirationEndsTheClockAndTickNeverRestartsIt()
        {
            var timer=new QuizRoundTimer(18);timer.Tick(50);timer.Tick(1);
            Assert.IsTrue(timer.IsExpired);Assert.AreEqual(0,timer.Fill);
        }
        [Test]
        public void BonusesAreKeptEvenAboveTheInitialBudget()
        {
            var timer=new QuizRoundTimer(30);timer.Adjust(2);
            Assert.AreEqual(32,timer.RemainingSeconds);Assert.AreEqual(1,timer.Fill);
            timer.Tick(4);Assert.AreEqual(28,timer.RemainingSeconds);
        }
    }
}
