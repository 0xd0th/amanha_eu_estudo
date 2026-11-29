using System.Collections.Generic;
using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;
using UnityEngine;

namespace AmanhaEuEstudo.Tests
{
    // Save data, loading a game and period advance.
    [Category("Legacy")]
    public class SaveTests
    {
        private readonly List<Object> created = new List<Object>();
        private GameConfig config;
        private ChoiceData rest;
        private string folder;

        [SetUp]
        public void SetUp()
        {
            rest = ScriptableObject.CreateInstance<ChoiceData>();
            rest.Setup("rest", "rest", PeriodMask.All, ChoiceAvailability.Always,
                new[] { new StatDelta(StatType.Health, -1) });
            config = ScriptableObject.CreateInstance<GameConfig>();
            config.Setup(60, 0, 100, 14, new StatDelta[0], new[] { rest });
            created.Add(rest);
            created.Add(config);
            folder = Path.Combine(Path.GetTempPath(), "aee_save_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in created) Object.DestroyImmediate(o);
            created.Clear();
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        private static GameState SampleState()
        {
            return new GameState
            {
                day = 5,
                period = TimeOfDay.Night,
                stats = new[] { 40, 70, 20 },
                exhaustedToday = true,
                exhaustedTomorrow = true,
                studyDebt = 3,
            };
        }

        private static void AssertSame(GameState expected, GameState actual)
        {
            Assert.AreEqual(expected.day, actual.day);
            Assert.AreEqual(expected.period, actual.period);
            CollectionAssert.AreEqual(expected.stats, actual.stats);
            Assert.AreEqual(expected.exhaustedToday, actual.exhaustedToday);
            Assert.AreEqual(expected.exhaustedTomorrow, actual.exhaustedTomorrow);
            Assert.AreEqual(expected.phase, actual.phase);
            Assert.AreEqual(expected.burnoutStat, actual.burnoutStat);
            Assert.AreEqual(expected.studyDebt, actual.studyDebt);
        }

        [Test]
        public void Serializer_RoundTrip_KeepsEverything()
        {
            string json = SaveSerializer.ToJson(SaveData.Capture("Ana", SampleState()));

            Assert.IsTrue(SaveSerializer.TryParse(json, config, out var loaded));

            Assert.AreEqual(SaveData.CurrentVersion, loaded.version);
            Assert.AreEqual("Ana", loaded.playerName);
            AssertSame(SampleState(), loaded.state);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("not a save")]
        [TestCase("{\"version\":1,\"state\":{\"day\":")]
        [TestCase("{}")]
        [TestCase("[]")]
        public void Serializer_Corrupted_IsNoSave(string json)
        {
            Assert.IsFalse(SaveSerializer.TryParse(json, config, out var data));
            Assert.IsNull(data);
        }

        [Test]
        public void Serializer_UnknownVersion_IsNoSave()
        {
            var save = SaveData.Capture("Ana", SampleState());
            save.version = SaveData.CurrentVersion + 1;

            Assert.IsFalse(SaveSerializer.TryParse(SaveSerializer.ToJson(save), config, out _));
        }

        private static IEnumerable<GameState> ImpossibleStates()
        {
            var s = SampleState(); s.day = 0; yield return s;
            s = SampleState(); s.day = 15; yield return s;
            s = SampleState(); s.period = (TimeOfDay)7; yield return s;
            s = SampleState(); s.stats = new[] { 10, 10 }; yield return s;
            s = SampleState(); s.stats[0] = 0; yield return s;
            s = SampleState(); s.stats[1] = 101; yield return s;
            s = SampleState(); s.phase = GamePhase.GameOver; yield return s;
            s = SampleState(); s.studyDebt = -1; yield return s;
        }

        [Test]
        public void ImpossibleStates_AreRejectedByParseAndLoad()
        {
            foreach (var state in ImpossibleStates())
            {
                string json = SaveSerializer.ToJson(SaveData.Capture("Ana", state));
                Assert.IsFalse(SaveSerializer.TryParse(json, config, out _), json);
                Assert.IsFalse(new GameRules(config).Load(state), json);
            }
        }

        [Test]
        public void Store_WriteLoadOverwriteDelete()
        {
            var store = new SaveStore(Path.Combine(folder, "slot.json"));
            Assert.IsFalse(store.TryLoad(config, out _));

            Assert.IsTrue(store.Write(SaveData.Capture("Ana", SampleState())));
            Assert.IsTrue(store.Write(SaveData.Capture("Bia", SampleState())));
            Assert.IsTrue(store.TryLoad(config, out var loaded));
            Assert.AreEqual("Bia", loaded.playerName);

            store.Delete();
            Assert.IsFalse(store.TryLoad(config, out _));
        }

        [Test]
        public void Session_SnapshotIsNotChangedByLaterPlay()
        {
            var session = new GameSession();
            var state = SampleState();
            session.CapturePeriodStart("Ana", state);
            Assert.IsNull(session.GetPeriodStart(), "no match in progress");

            session.Begin();
            session.CapturePeriodStart("Ana", state);
            state.stats[0] = 1;
            state.day = 9;

            AssertSame(SampleState(), session.GetPeriodStart().state);
            session.End();
            Assert.IsFalse(session.CanSave);
        }

        [Test]
        public void Load_RestoresStateAndAnnouncesInitialSequence_WithoutRestartedEvent()
        {
            var rules = new GameRules(config);
            var log = new List<string>();
            rules.OnGameRestarted += () => log.Add("Restarted");
            rules.OnStatChanged += (s, o, n) => log.Add($"Stat:{s}:{o}->{n}");
            rules.OnStudyDebtChanged += (o, n) => log.Add($"Debt:{o}->{n}");
            rules.OnDayStarted += d => log.Add($"Day:{d}");
            rules.OnPeriodChanged += p => log.Add($"Period:{p}");
            var saved = SampleState();

            Assert.IsTrue(rules.Load(saved));

            CollectionAssert.AreEqual(new[]
            {
                "Stat:Health:40->40", "Stat:Intelligence:70->70", "Stat:Psychological:20->20",
                "Debt:3->3", "Day:5", "Period:Night",
            }, log);
            AssertSame(SampleState(), rules.State);
            Assert.AreNotSame(saved.stats, rules.State.stats);
        }

        [Test]
        public void Load_Invalid_ChangesNothingAndStaysSilent()
        {
            var rules = new GameRules(config);
            int events = 0;
            rules.OnStatChanged += (s, o, n) => events++;
            rules.OnPeriodChanged += p => events++;
            var broken = SampleState();
            broken.stats = null;

            Assert.IsFalse(rules.Load(broken));
            Assert.IsFalse(rules.Load(null));

            Assert.AreEqual(0, events);
            Assert.AreEqual(1, rules.State.day);
        }

        [Test]
        public void PeriodsAdvance_MorningAfternoonNightNextDay()
        {
            var rules = new GameRules(config);
            var seen = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                seen.Add($"{rules.State.day}:{rules.State.period}");
                Assert.IsTrue(rules.ApplyChoice(rest));
            }
            CollectionAssert.AreEqual(new[] { "1:Morning", "1:Afternoon", "1:Night", "2:Morning" }, seen);
        }

        [Test]
        public void LoadedGame_ContinuesFromTheSavedPeriod()
        {
            var rules = new GameRules(config);
            Assert.IsTrue(rules.Load(SampleState()));

            Assert.IsTrue(rules.ApplyChoice(rest));

            Assert.AreEqual(6, rules.State.day);
            Assert.AreEqual(TimeOfDay.Morning, rules.State.period);
            Assert.IsTrue(rules.State.exhaustedToday);
        }
    }
}
