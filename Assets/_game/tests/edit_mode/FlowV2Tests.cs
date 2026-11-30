using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AmanhaEuEstudo.Tests
{
    // Pure pieces used by the flow of mechanics v0.1.
    public class FlowV2Tests
    {
        private static readonly ActivityRoute[] Routes =
        {
            new ActivityRoute(MinigameKind.Lesson, "MinigameQuiz"),
            new ActivityRoute(MinigameKind.Gym, "MinigameAcademia"),
        };

        [TestCase(MinigameKind.Lesson, "MinigameQuiz")]
        [TestCase(MinigameKind.Gym, "MinigameAcademia")]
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

        // The controller lives in Assembly-CSharp and is reached by reflection.
        [Test]
        public void Burnout_ErasesTheSave()
        {
            var type = System.Type.GetType("AmanhaEuEstudo.Gameplay.GameFlowController, Assembly-CSharp");
            Assert.IsNotNull(type, "GameFlowController not found");
            var config = ScriptableObject.CreateInstance<FlowConfig>();
            config.saveFileName = "test_burnout_" + System.Guid.NewGuid().ToString("N") + ".json";
            var texts = ScriptableObject.CreateInstance<FlowTexts>();
            string path = System.IO.Path.Combine(Application.persistentDataPath, config.saveFileName);
            var host = new GameObject("flow");
            try
            {
                var flow = host.AddComponent(type);
                const System.Reflection.BindingFlags Hidden =
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                type.GetField("config", Hidden).SetValue(flow, config);
                type.GetField("texts", Hidden).SetValue(flow, texts);
                // As during a minigame: the end screen waits, so no UI is needed here.
                type.GetField("resolving", Hidden).SetValue(flow, true);
                ((MatchSession)type.GetField("session", Hidden).GetValue(flow)).Begin();
                System.IO.File.WriteAllText(path, "save");

                type.GetMethod("HandleImbalance", Hidden)
                    .Invoke(flow, new object[] { Meter.Social, default(MeterSide) });

                Assert.IsFalse(System.IO.File.Exists(path));
            }
            finally
            {
                System.IO.File.Delete(path);
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(config);
                Object.DestroyImmediate(texts);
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
