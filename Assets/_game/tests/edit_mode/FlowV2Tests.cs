using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using NUnit.Framework;
using UnityEngine;

namespace AmanhaEuEstudo.Tests
{
    // Pure pieces used by the flow of mechanics v0.1.
    public class FlowV2Tests
    {
        private static readonly ActivityRoute[] Routes =
        {
            new ActivityRoute(MinigameKind.Lesson, "minigame_quiz"),
            new ActivityRoute(MinigameKind.Gym, "minigame_academia"),
        };

        [TestCase(MinigameKind.Lesson, "minigame_quiz")]
        [TestCase(MinigameKind.Gym, "minigame_academia")]
        public void Activity_OpensItsScene(MinigameKind kind, string expected)
        {
            Assert.IsTrue(ActivityRoutes.TryGetScene(Routes, kind, out var scene));
            Assert.AreEqual(expected, scene);
        }

        [Test]
        public void Activity_WithoutMinigameOrRoute_HasNoScene()
        {
            Assert.IsFalse(ActivityRoutes.TryGetScene(Routes, MinigameKind.None, out _));
            Assert.IsFalse(ActivityRoutes.TryGetScene(null, MinigameKind.Gym, out _));
            var empty = new[] { new ActivityRoute(MinigameKind.Gym, "") };
            Assert.IsFalse(ActivityRoutes.TryGetScene(empty, MinigameKind.Gym, out _));
        }

        [TestCase(true, true, false, true)]
        [TestCase(true, true, true, false)]
        [TestCase(true, false, false, false)]
        [TestCase(false, false, false, true)]
        public void Workout_IsCompletedWhenItNeverFallsBackIntoTheRed(bool hasRed, bool leftRed, bool failed,
            bool expected)
        {
            Assert.AreEqual(expected, WorkoutRule.IsCompleted(hasRed, leftRed, failed));
        }

        [Test]
        public void EventSystem_KeepsTheInputSystemOneThenTheLoadedScene()
        {
            Assert.AreEqual(-1, EventSystemPolicy.IndexToKeep(new EventSystemCandidate[0]));
            Assert.AreEqual(1, EventSystemPolicy.IndexToKeep(new[]
            {
                new EventSystemCandidate(true, false), new EventSystemCandidate(false, true),
            }));
            Assert.AreEqual(1, EventSystemPolicy.IndexToKeep(new[]
            {
                new EventSystemCandidate(false, true), new EventSystemCandidate(true, true),
            }));
            Assert.AreEqual(0, EventSystemPolicy.IndexToKeep(new[]
            {
                new EventSystemCandidate(true, true), new EventSystemCandidate(true, true),
            }));
        }

        [Test]
        public void SessionReset_RestoresTheTimeScale()
        {
            float before = Time.timeScale;
            try
            {
                Time.timeScale = 0f;
                SessionReset.Apply();
                Assert.AreEqual(1f, Time.timeScale);
            }
            finally
            {
                Time.timeScale = before;
            }
        }

        [TestCase(StatType.Health, Meter.Physical)]
        [TestCase(StatType.Psychological, Meter.Psychological)]
        [TestCase(StatType.Intelligence, Meter.Social)]
        public void HudBars_MapHeartBrainAndPeople(StatType bar, Meter meter)
        {
            Assert.AreEqual(meter, HudMeters.MeterOf(bar));
        }

        [TestCase(DayStage.Morning, TimeOfDay.Morning)]
        [TestCase(DayStage.Afternoon, TimeOfDay.Afternoon)]
        [TestCase(DayStage.ExtraEvent, TimeOfDay.Afternoon)]
        [TestCase(DayStage.Night, TimeOfDay.Night)]
        public void Stages_MapToTheThreeBackgrounds(DayStage stage, TimeOfDay period)
        {
            Assert.AreEqual(period, HudMeters.PeriodOf(stage));
        }
    }
}
