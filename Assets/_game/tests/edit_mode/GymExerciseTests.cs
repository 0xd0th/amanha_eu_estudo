using System;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // The three gym exercises, played frame by frame with the default values.
    public class GymExerciseTests
    {
        private const float Frame = 0.02f;
        private const float Duration = 30f;
        // The treadmill player presses at most one foot at each of these intervals.
        private const int FramesPerStep = 7;

        private static void Play(GymExerciseRules rules, Func<int, GymInput> player)
        {
            for (int frame = 0; frame < 3000 && !rules.Finished; frame++) rules.Tick(Frame, player(frame));
        }

        private static GymExerciseRules Rules(GymExerciseKind kind)
        {
            var config = UnityEngine.ScriptableObject.CreateInstance<GymExercisesConfig>();
            try
            {
                return config.CreateRules(kind);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(config);
            }
        }

        private static PullerRules Puller() => new PullerRules(new PullerSettings(), Duration);
        private static TreadmillRules Treadmill() => new TreadmillRules(new TreadmillSettings(), Duration);
        private static DumbbellRules Dumbbells() => new DumbbellRules(new DumbbellSettings(), Duration);

        [TestCase(GymExerciseKind.Puller, typeof(PullerRules))]
        [TestCase(GymExerciseKind.Treadmill, typeof(TreadmillRules))]
        [TestCase(GymExerciseKind.Dumbbells, typeof(DumbbellRules))]
        public void EachMachine_HasItsOwnExercise(GymExerciseKind kind, Type expected)
        {
            Assert.IsInstanceOf(expected, Rules(kind));
        }

        [Test]
        public void DoingNothing_NeverCompletes()
        {
            foreach (var rules in new GymExerciseRules[] { Puller(), Treadmill(), Dumbbells() })
            {
                Play(rules, _ => default);
                Assert.IsTrue(rules.Finished);
                Assert.IsFalse(rules.Completed);
                Assert.AreEqual(0f, rules.TimeLeft);
            }
        }

        [Test]
        public void PausedFrames_IgnoreTimeAndKeys()
        {
            var rules = Dumbbells();
            rules.Tick(0f, new GymInput { holdPressed = true, holdHeld = true, leftPressed = true });
            Assert.AreEqual(0, rules.Mistakes);
            Assert.AreEqual(Duration, rules.TimeLeft);
        }

        [Test]
        public void Puller_HoldingAndReleasingInTheZones_Completes()
        {
            var rules = Puller();
            Play(rules, _ => new GymInput { holdHeld = rules.Rising });

            Assert.IsTrue(rules.Completed);
            Assert.AreEqual(rules.Target, rules.Progress);
            Assert.AreEqual(0, rules.Mistakes);
            Assert.Greater(rules.TimeLeft, 5f);
        }

        [Test]
        public void Puller_AlwaysHolding_NeverCompletes()
        {
            var rules = Puller();
            Play(rules, _ => new GymInput { holdHeld = true });

            Assert.IsFalse(rules.Completed);
            Assert.AreEqual(0, rules.Progress);
        }

        [Test]
        public void Puller_HittingTheTop_SpoilsOnlyThatRepetition()
        {
            var rules = Puller();
            while (rules.Level < 1f) rules.Tick(Frame, new GymInput { holdHeld = true });
            while (!rules.Rising) rules.Tick(Frame, default);
            Assert.AreEqual(0, rules.Progress);
            Assert.AreEqual(1, rules.Mistakes);

            while (rules.Rising) rules.Tick(Frame, new GymInput { holdHeld = true });
            while (!rules.Rising) rules.Tick(Frame, default);
            Assert.AreEqual(1, rules.Progress);
        }

        [Test]
        public void Treadmill_AlternatingToFollowTheZone_Completes()
        {
            var rules = Treadmill();
            bool left = false;
            Play(rules, frame =>
            {
                float middle = (rules.ZoneMin + rules.ZoneMax) * 0.5f;
                if (frame % FramesPerStep != 0 || rules.Level >= middle) return default;
                left = !left;
                return new GymInput { leftPressed = left, rightPressed = !left };
            });

            Assert.IsTrue(rules.Completed, $"{rules.Progress}/{rules.Target}");
            Assert.AreEqual(0, rules.Mistakes);
        }

        [Test]
        public void Treadmill_TheSameFootTwice_Stumbles()
        {
            var rules = Treadmill();
            var foot = new GymInput { leftPressed = true };
            rules.Tick(Frame, foot);
            float before = rules.Level;
            rules.Tick(Frame, foot);

            Assert.AreEqual(1, rules.Mistakes);
            Assert.Less(rules.Level, before);

            Play(rules, frame => frame % FramesPerStep == 0 ? foot : default);
            Assert.IsFalse(rules.Completed);
        }

        [Test]
        public void Dumbbells_PressingInsideTheZone_CompletesAndSpeedsUp()
        {
            var rules = Dumbbells();
            float start = rules.Speed;
            bool pressed = false;
            Play(rules, _ =>
            {
                bool inside = rules.Level >= rules.ZoneMin && rules.Level <= rules.ZoneMax;
                if (!inside) pressed = false;
                if (!inside || pressed) return default;
                pressed = true;
                return new GymInput { holdPressed = true };
            });

            Assert.IsTrue(rules.Completed);
            Assert.AreEqual(0, rules.Mistakes);
            Assert.Greater(rules.Speed, start);
        }

        [Test]
        public void Dumbbells_ThreeMisses_EndTheWorkout()
        {
            var rules = Dumbbells();
            for (int i = 0; i < 3; i++)
            {
                rules.Tick(0.001f, new GymInput { holdPressed = true });
                Assert.AreEqual(i + 1, rules.Mistakes);
            }

            Assert.IsTrue(rules.Finished);
            Assert.IsFalse(rules.Completed);
            Assert.Greater(rules.TimeLeft, 29f);
        }

        [Test]
        public void Dumbbells_OnlyOneHitForEachPass()
        {
            var rules = Dumbbells();
            while (rules.Level < rules.ZoneMin) rules.Tick(Frame, default);
            rules.Tick(0.001f, new GymInput { holdPressed = true });
            rules.Tick(0.001f, new GymInput { holdPressed = true });

            Assert.AreEqual(1, rules.Progress);
            Assert.AreEqual(0, rules.Mistakes);
        }
    }
}
