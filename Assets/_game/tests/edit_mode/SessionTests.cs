using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using NUnit.Framework;
using UnityEngine;

namespace AmanhaEuEstudo.Tests
{
    // Robustness of the session: double fire, reentrancy, restart and the GameManager wrapper.
    public class SessionTests
    {
        private readonly List<Object> created = new List<Object>();
        private BalanceRules balance;
        private CatalogData catalog;

        [SetUp]
        public void SetUp()
        {
            balance = new BalanceRules();
            catalog = CoreTestData.FullCatalog(balance);
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(-3, 0, 0, 0));
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in created) Object.DestroyImmediate(o);
            created.Clear();
        }

        private MatchRules Start()
        {
            var rules = new MatchRules(balance, catalog);
            rules.StartGame();
            return rules;
        }

        private GameManager Manager()
        {
            var balanceConfig = ScriptableObject.CreateInstance<BalanceConfig>();
            balanceConfig.rules = balance;
            var eventCatalog = ScriptableObject.CreateInstance<EventCatalog>();
            eventCatalog.data = catalog;
            var data = ScriptableObject.CreateInstance<CoreData>();
            data.balance = balanceConfig;
            data.catalog = eventCatalog;
            // Awake does not run in Edit Mode: Setup is what it would call.
            var host = new GameObject("manager");
            var manager = host.AddComponent<GameManager>();
            created.AddRange(new Object[] { host, data, eventCatalog, balanceConfig });
            Assert.IsTrue(manager.Setup(data));
            return manager;
        }

        // ------------------------------------------------------------ double fire

        [Test]
        public void SameDecisionTwice_AppliesOnce()
        {
            var rules = Start();
            string eventId = rules.CurrentEvent.id;
            Assert.IsTrue(rules.ApplyDecision(eventId, "aula"));
            Assert.IsFalse(rules.ApplyDecision(eventId, "aula"));
            Assert.AreEqual(47, rules.State.Get(Meter.Physical));
            Assert.AreEqual(1, rules.State.history.Count);
        }

        [Test]
        public void DecisionFromInsideAnEvent_IsRefused()
        {
            var rules = Start();
            var refused = new List<bool>();
            rules.OnDecisionResolved += r => refused.Add(!CoreTestData.Choose(rules, "encontro"));
            rules.OnStageChanged += s => refused.Add(!CoreTestData.Choose(rules, "encontro"));

            Assert.IsTrue(CoreTestData.Choose(rules, "aula"));

            CollectionAssert.AreEqual(new[] { true, true }, refused);
            Assert.AreEqual(1, rules.State.history.Count);
            Assert.IsFalse(rules.IsDispatching);
        }

        [Test]
        public void RestartAndLoadFromInsideAnEvent_AreRefused()
        {
            var rules = Start();
            var saved = rules.State.Clone();
            bool restarted = true, loaded = true;
            rules.OnDecisionResolved += r => { restarted = rules.Restart(); loaded = rules.Load(saved); };
            CoreTestData.Choose(rules, "aula");
            Assert.IsFalse(restarted);
            Assert.IsFalse(loaded);
        }

        [Test]
        public void AListenerThatThrows_DoesNotLockTheRules()
        {
            var rules = Start();
            System.Action<DecisionRecord> broken = r => throw new System.InvalidOperationException("boom");
            rules.OnDecisionResolved += broken;
            Assert.Throws<System.InvalidOperationException>(() => CoreTestData.Choose(rules, "aula"));
            rules.OnDecisionResolved -= broken;
            Assert.IsTrue(CoreTestData.Choose(rules, "encontro"));
        }

        [Test]
        public void Defeat_IsRaisedOnce()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Morning, "aula", new EffectVector(-60, 0, 0, 0));
            var rules = Start();
            int defeats = 0;
            rules.OnImbalance += (m, s) => defeats++;
            CoreTestData.Choose(rules, "aula");
            rules.ApplyDecision(CoreTestData.Id(1, DayStage.Morning), "aula");
            Assert.AreEqual(1, defeats);
        }

        // ------------------------------------------------------------ restart

        [Test]
        public void Restart_ClearsHistoryMetersAndPhase()
        {
            CoreTestData.SetEffect(catalog, 1, DayStage.Afternoon, "encontro", new EffectVector(90, 0, 0, 0));
            var rules = Start();
            CoreTestData.Choose(rules, "aula");
            CoreTestData.Choose(rules, "encontro");
            var oldHistory = rules.State.history;
            var oldMeters = rules.State.meters;

            Assert.IsTrue(rules.Restart());

            Assert.AreEqual(MatchPhase.Playing, rules.State.phase);
            Assert.AreEqual(1, rules.State.day);
            Assert.AreEqual(DayStage.Morning, rules.State.stage);
            Assert.AreEqual(balance.initialValues, rules.State.Values);
            Assert.IsEmpty(rules.State.history);
            Assert.IsEmpty(rules.State.breaches);
            Assert.AreNotSame(oldHistory, rules.State.history);
            Assert.AreNotSame(oldMeters, rules.State.meters);
            Assert.AreEqual(2, oldHistory.Count);
        }

        // ------------------------------------------------------------ GameManager

        [Test]
        public void Manager_ForwardsEachEventOnce_AlsoAfterRestart()
        {
            var manager = Manager();
            int meters = 0, resolved = 0, restarted = 0;
            manager.OnMeterChanged += (m, o, n) => meters++;
            manager.OnDecisionResolved += r => resolved++;
            manager.OnGameRestarted += () => restarted++;

            manager.StartNewGame();
            Assert.AreEqual(4, meters);
            Assert.AreEqual(0, restarted);
            Assert.IsTrue(manager.ApplyDecision(manager.CurrentEvent.id, "aula"));
            Assert.AreEqual(5, meters);
            Assert.AreEqual(1, resolved);

            manager.StartNewGame();
            Assert.AreEqual(1, restarted);
            Assert.AreEqual(9, meters);
            Assert.IsEmpty(manager.Match.history);
        }

        [Test]
        public void Manager_UnsubscribedListenerReceivesNothing_ResubscribedReceivesOnce()
        {
            var manager = Manager();
            int calls = 0;
            System.Action<DayStage> listener = s => calls++;
            manager.OnStageChanged += listener;
            manager.OnStageChanged -= listener;
            manager.StartNewGame();
            Assert.AreEqual(0, calls);

            manager.OnStageChanged += listener;
            manager.RestartGame();
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void Manager_SetupWorksOnlyOnce()
        {
            var manager = Manager();
            var other = ScriptableObject.CreateInstance<CoreData>();
            created.Add(other);
            Assert.IsFalse(manager.Setup(other));
        }

        [Test]
        public void Manager_LoadsAMatch()
        {
            var source = Start();
            CoreTestData.Choose(source, "aula");
            var manager = Manager();
            Assert.IsTrue(manager.LoadGame(source.State.Clone()));
            Assert.AreEqual(47, manager.Match.Get(Meter.Physical));
            Assert.AreEqual(DayStage.Afternoon, manager.CurrentEvent.stage);
        }
    }
}
