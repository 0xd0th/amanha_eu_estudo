using System;
using System.Collections.Generic;
using System.Reflection;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AmanhaEuEstudo.Tests
{
    // The HUD subscribes in OnEnable and unsubscribes in OnDisable, never twice. Awake/OnEnable do not
    // run by themselves in Edit Mode, so they are invoked here.
    public class HudViewTests
    {
        private static readonly string[] Subscribed =
        {
            "OnMeterChanged", "OnDayStarted", "OnStageChanged", "OnGameRestarted",
        };

        private readonly List<Object> created = new List<Object>();
        private GameManager manager;
        private HudView hud;
        private StatBarView heart;
        private GameManager previousInstance;

        [SetUp]
        public void SetUp()
        {
            var balance = ScriptableObject.CreateInstance<BalanceConfig>();
            var catalog = ScriptableObject.CreateInstance<EventCatalog>();
            catalog.data = CoreTestData.FullCatalog(balance.rules);
            CoreTestData.SetEffect(catalog.data, 1, DayStage.Morning, "aula", new EffectVector(-7, 0, 0, 0));
            var data = ScriptableObject.CreateInstance<CoreData>();
            data.balance = balance;
            data.catalog = catalog;

            var managerHost = new GameObject("manager");
            manager = managerHost.AddComponent<GameManager>();
            Assert.IsTrue(manager.Setup(data));
            previousInstance = GameManager.Instance;
            SetInstance(manager);

            var hudHost = new GameObject("hud");
            heart = new GameObject("heart").AddComponent<StatBarView>();
            heart.transform.SetParent(hudHost.transform);
            hud = hudHost.AddComponent<HudView>();
            var serialized = new SerializedObject(hud);
            var bars = serialized.FindProperty("bars");
            bars.arraySize = 1;
            bars.GetArrayElementAtIndex(0).objectReferenceValue = heart;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            created.AddRange(new Object[] { hudHost, managerHost, data, catalog, balance });
        }

        [TearDown]
        public void TearDown()
        {
            SetInstance(previousInstance);
            foreach (var o in created) Object.DestroyImmediate(o);
            created.Clear();
        }

        private static void SetInstance(GameManager value)
        {
            typeof(GameManager).GetProperty(nameof(GameManager.Instance)).GetSetMethod(true)
                .Invoke(null, new object[] { value });
        }

        private void Call(string method)
        {
            typeof(HudView).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(hud, null);
        }

        private void AssertListeners(int expected)
        {
            foreach (string name in Subscribed)
            {
                var field = typeof(GameManager).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
                var handlers = (Delegate)field.GetValue(manager);
                Assert.AreEqual(expected, handlers?.GetInvocationList().Length ?? 0, name);
            }
        }

        [Test]
        public void EnableAndDisable_SubscribeAndUnsubscribe()
        {
            Call("OnEnable");
            AssertListeners(1);
            Call("OnDisable");
            AssertListeners(0);
        }

        [Test]
        public void EnableCycles_NeverDuplicate()
        {
            for (int i = 0; i < 3; i++)
            {
                Call("OnEnable");
                Call("OnEnable");
                AssertListeners(1);
                Call("OnDisable");
                AssertListeners(0);
            }
        }

        [Test]
        public void Restart_DoesNotAddListeners()
        {
            manager.StartNewGame();
            Call("OnEnable");
            manager.RestartGame();
            manager.RestartGame();
            AssertListeners(1);
        }

        [Test]
        public void Enable_ShowsTheCurrentStateAndTheHeartIsThePhysicalMeter()
        {
            manager.StartNewGame();
            Assert.IsTrue(manager.ApplyDecision(manager.CurrentEvent.id, "aula"));
            Call("OnEnable");
            Assert.AreEqual(43, heart.DisplayedValue);

            manager.RestartGame();
            Assert.AreEqual(50, heart.DisplayedValue);
        }
    }
}
