using System.Collections.Generic;
using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // (h) Save format 2: round trip, corrupted files, loading and the stage snapshot.
    public class MatchSaveTests
    {
        private BalanceRules balance;
        private CatalogData catalog;
        private string folder;
        private string path;

        [SetUp]
        public void SetUp()
        {
            balance = new BalanceRules();
            catalog = CoreTestData.FullCatalog(balance);
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(-3, 3, -2, 3));
            folder = Path.Combine(Path.GetTempPath(), "aee_match_" + System.Guid.NewGuid().ToString("N"));
            path = Path.Combine(folder, "save.json");
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }

        private MatchRules Played(int day, DayStage stage)
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            CoreTestData.AdvanceTo(rules, day, stage);
            return rules;
        }

        private static string Json(MatchRules rules)
        {
            return MatchSaveSerializer.ToJson(MatchSave.Capture("Ana", "test", rules.State));
        }

        [Test]
        public void RoundTrip_KeepsStateAndHistory()
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            CoreTestData.Choose(rules, "aula", MinigameOutcome.Lesson(2));
            CoreTestData.Choose(rules, "estudar");

            Assert.IsTrue(MatchSaveSerializer.TryParse(Json(rules), balance, out var data));

            Assert.AreEqual(MatchSave.CurrentVersion, data.version);
            Assert.AreEqual("Ana", data.playerName);
            Assert.AreEqual("test", data.catalogId);
            Assert.AreEqual(rules.State.day, data.state.day);
            Assert.AreEqual(rules.State.stage, data.state.stage);
            Assert.AreEqual(rules.State.Values, data.state.Values);
            Assert.AreEqual(2, data.state.history.Count);
            Assert.AreEqual(2, data.state.history[0].outcome.correctAnswers);
            Assert.AreEqual(2, data.state.history[0].parts.Length);
            Assert.IsTrue(data.state.history[1].HasTag("estudo"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("not a save")]
        [TestCase("{\"version\":2,\"state\":{\"day\":")]
        [TestCase("{}")]
        [TestCase("[]")]
        [TestCase("{\"version\":2}")]
        [TestCase("{\"version\":2,\"state\":{\"day\":5,\"meters\":[1,2]}}")]
        public void Corrupted_IsNoSave(string json)
        {
            Assert.IsFalse(MatchSaveSerializer.TryParse(json, balance, out var data));
            Assert.IsNull(data);
        }

        [Test]
        public void FormatOne_IsNoSave()
        {
            const string old = "{\"version\":1,\"playerName\":\"Ana\",\"state\":{\"day\":3,\"period\":1,"
                + "\"stats\":[60,55,40],\"studyDebt\":2}}";
            Assert.IsFalse(MatchSaveSerializer.TryParse(old, balance, out _));
        }

        [Test]
        public void ImpossibleStates_AreRejected()
        {
            var changes = new List<System.Action<MatchState>>
            {
                s => s.meters[(int)Meter.Physical] = 0,
                s => s.meters[(int)Meter.Social] = 100,
                s => s.meters[(int)Meter.Study] = 101,
                s => s.meters[(int)Meter.Psychological] += 1,
                s => s.day = 15,
                s => s.stage = DayStage.ExtraEvent,
                s => s.phase = MatchPhase.Imbalance,
                s => s.history.RemoveAt(0),
            };
            for (int i = 0; i < changes.Count; i++)
            {
                var state = Played(2, DayStage.Afternoon).State.Clone();
                Assert.IsTrue(state.CanResume(balance));
                changes[i](state);
                Assert.IsFalse(state.CanResume(balance), $"change #{i}");
            }
        }

        [Test]
        public void Load_RestoresAndAnnouncesWithoutReapplyingNorRestarting()
        {
            var saved = Played(2, DayStage.Afternoon).State.Clone();
            var target = new MatchRules(balance, catalog);
            var log = new List<string>();
            target.OnGameRestarted += () => log.Add("restarted");
            target.OnDecisionResolved += r => log.Add("resolved");
            target.OnMeterChanged += (m, o, n) => log.Add($"meter {o}>{n}");
            target.OnDayStarted += d => log.Add($"day {d}");
            target.OnStageChanged += s => log.Add($"stage {s}");

            Assert.IsTrue(target.Load(saved));

            CollectionAssert.AreEqual(new[]
            {
                "meter 47>47", "meter 53>53", "meter 48>48", "meter 33>33", "day 2", "stage Afternoon",
            }, log);
            Assert.AreEqual(saved.Values, target.State.Values);
            Assert.AreEqual(saved.history.Count, target.State.history.Count);
            Assert.AreNotSame(saved.history[0], target.State.history[0]);
            Assert.IsTrue(CoreTestData.Choose(target, "encontro"));
        }

        [Test]
        public void Load_Invalid_ChangesNothingAndStaysSilent()
        {
            var target = Played(1, DayStage.Afternoon);
            int events = 0;
            target.OnMeterChanged += (m, o, n) => events++;
            var broken = target.State.Clone();
            broken.meters[0] = 0;

            Assert.IsFalse(target.Load(broken));
            Assert.IsFalse(target.Load(null));
            Assert.AreEqual(0, events);
            Assert.AreEqual(DayStage.Afternoon, target.State.stage);
        }

        [Test]
        public void FinishedPreparation_CanBeSavedAndLoadsIntoTheFinalDay()
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            CoreTestData.PlayToTheEnd(rules);
            Assert.IsTrue(MatchSaveSerializer.TryParse(Json(rules), balance, out var data));

            var target = new MatchRules(balance, catalog);
            int finals = 0, stages = 0;
            target.OnFinalDayReached += () => finals++;
            target.OnStageChanged += s => stages++;

            Assert.IsTrue(target.Load(data.state));
            Assert.AreEqual(1, finals);
            Assert.AreEqual(0, stages);
        }

        [Test]
        public void Store_WritesLoadsAndOverwritesOnlyOnWrite()
        {
            var store = new MatchSaveStore(path);
            Assert.IsFalse(store.TryLoad(balance, out _));

            Assert.IsTrue(store.Write(MatchSave.Capture("Ana", "test", Played(1, DayStage.Night).State)));
            Assert.IsTrue(store.TryLoad(balance, out var first));
            Assert.AreEqual(DayStage.Night, first.state.stage);

            Assert.IsTrue(store.Write(MatchSave.Capture("Ana", "test", Played(2, DayStage.Morning).State)));
            Assert.IsTrue(store.TryLoad(balance, out var second));
            Assert.AreEqual(2, second.state.day);
        }

        [Test]
        public void Store_CorruptedFile_IsNoSaveAndDoesNotThrow()
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(path, "\u0000\u0001 broken");
            Assert.IsFalse(new MatchSaveStore(path).TryLoad(balance, out _));
        }

        [Test]
        public void Session_KeepsTheStageSnapshot_AndIgnoresALostMatch()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "encontro", new EffectVector(90, 0, 0, 0));
            var session = new MatchSession();
            var rules = new MatchRules(balance, catalog);
            rules.OnStageChanged += s => session.Capture("Ana", "test", rules.State);
            session.Begin();
            rules.StartGame();
            CoreTestData.Choose(rules, "aula");
            CoreTestData.Choose(rules, "encontro");
            Assert.AreEqual(MatchPhase.Imbalance, rules.State.phase);

            session.Capture("Ana", "test", rules.State);
            var snapshot = session.GetSnapshot();

            Assert.AreEqual(DayStage.Afternoon, snapshot.state.stage);
            Assert.AreEqual(1, snapshot.state.history.Count);
            Assert.IsTrue(snapshot.state.CanResume(balance));
            session.End();
            Assert.IsNull(session.GetSnapshot());
        }
    }
}
