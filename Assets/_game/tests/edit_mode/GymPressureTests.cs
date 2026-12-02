using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class GymPressureTests
    {
        private static GymPressureRules Create(float duration = 30, bool fails = true)
            => new GymPressureRules(duration, .1f, .05f, fails, .25f);

        [Test]
        public void PressesIncreaseLevelAndIdleDecaysByElapsedTime()
        {
            var rules = Create();
            rules.Tick(.1f, true);
            rules.Tick(1, false);
            Assert.AreEqual(.045f, rules.Level, .0001f);
            Assert.AreEqual(28.9f, rules.Remaining, .0001f);
        }

        [Test]
        public void ReturningToRedAfterLeavingItFailsAndStopsState()
        {
            var rules = Create();
            for (int i = 0; i < 3; i++) rules.Tick(.01f, true);
            rules.Tick(2, false);
            Assert.IsTrue(rules.Failed);
            Assert.IsTrue(rules.IsOver);
            Assert.IsFalse(rules.Completed);
            float remaining = rules.Remaining;
            rules.Tick(10, true);
            Assert.AreEqual(remaining, rules.Remaining);
        }

        [Test]
        public void NeverLeavingRedDoesNotCompleteWorkout()
        {
            var rules = Create();
            rules.Tick(30, false);
            Assert.IsTrue(rules.IsOver);
            Assert.IsFalse(rules.Failed);
            Assert.IsFalse(rules.Completed);
        }

        [Test]
        public void SurvivingTimerAboveRedCompletesWorkout()
        {
            var rules = Create(1);
            for (int i = 0; i < 4; i++) rules.Tick(.25f, true);
            Assert.IsTrue(rules.Completed);
            Assert.AreEqual(0, rules.Remaining);
        }

        [Test]
        public void InstancesHaveIndependentState()
        {
            var puller = Create();
            var treadmill = Create();
            puller.Tick(1, true);
            Assert.AreEqual(0, treadmill.Level);
            Assert.AreEqual(30, treadmill.Remaining);
        }

        [Test]
        public void NewTuningNeedsRepeatedPressesAndOnlyLastsTwelveSeconds()
        {
            var rules=new GymPressureRules(12,.025f,.08f,true,.25f);
            rules.Tick(1f/60,true);
            Assert.Less(rules.Level,.025f);
            for(int i=0;i<119;i++)rules.Tick(1f/60,false);
            Assert.AreEqual(0,rules.Level);
            Assert.Greater(rules.Remaining,9.9f);
            rules.Tick(20,false);
            Assert.IsTrue(rules.IsOver);Assert.IsFalse(rules.Completed);
        }
        [Test]
        public void RepeatedNewPressesCanStillReachTheTargetWithNewTuning()
        {
            var rules=new GymPressureRules(12,.025f,.08f,true,.25f);
            // Rapid tapping: roughly 8.6 new presses per second over twelve seconds.
            for(int frame=0;frame<720;frame++)rules.Tick(1f/60,frame%7==0);
            rules.Tick(.01f,false);
            Assert.IsTrue(rules.Completed);
            Assert.Greater(rules.Level,.65f);
        }
        [Test]
        public void DecayAlsoAppliesOnFramesWithInput()
        {
            var rules=new GymPressureRules(12,.025f,.08f,false,.25f);
            rules.Tick(.1f,true);
            Assert.AreEqual(.017f,rules.Level,.0001f);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void NonPositiveDeltaDoesNotConsumeInputOrTime(float delta)
        {
            var rules = Create();
            rules.Tick(delta, true);
            Assert.AreEqual(0, rules.Level);
            Assert.AreEqual(30, rules.Remaining);
        }

        [Test]
        public void LevelIsClampedAndRedRuleCanBeDisabled()
        {
            var rules = Create(100, false);
            for (int i = 0; i < 20; i++) rules.Tick(.01f, true);
            Assert.AreEqual(1, rules.Level);
            rules.Tick(99.8f, false);
            rules.Finish();
            Assert.AreEqual(0, rules.Level);
            Assert.IsFalse(rules.Failed);
            Assert.IsTrue(rules.Completed);
        }
    }
}
