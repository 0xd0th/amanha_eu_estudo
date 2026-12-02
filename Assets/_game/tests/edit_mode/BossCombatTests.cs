using System;
using System.Collections.Generic;
using System.Reflection;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AmanhaEuEstudo.Tests
{
    // The limits of the exam (T20) on the REAL combat script, which lives in Assembly-CSharp and is
    // reached by reflection. The delayed boss turn is called directly.
    public class BossCombatTests
    {
        private readonly List<Object> created = new List<Object>();
        private Component combat;
        private Type type;

        [TearDown]
        public void TearDown()
        {
            foreach (var o in created) Object.DestroyImmediate(o);
            created.Clear();
        }

        private void Begin(int study)
        {
            type = Type.GetType("TurnBasedManager, Assembly-CSharp");
            Assert.IsNotNull(type, "TurnBasedManager not found");
            var host = new GameObject("combat");
            created.Add(host);
            combat = host.AddComponent(type);
            foreach (string panel in new[] { "mainActionsPanel", "skillsPanel" })
            {
                var go = new GameObject(panel);
                created.Add(go);
                Set(panel, go);
            }
            float multiplier = ExamDifficulty.Multiplier(new ExamRules(), new BalanceRules(), study);
            Set("bossMaxHealth", Get<float>("bossMaxHealth") * multiplier);
            Call("Start");
        }

        private T Get<T>(string field)
        {
            var info = type.GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(info, field);
            return (T)info.GetValue(combat);
        }

        private void Set(string field, object value)
        {
            var info = type.GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(info, field);
            info.SetValue(combat, value);
        }

        private void Call(string method)
        {
            var info = type.GetMethod(method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(info, method);
            info.Invoke(combat, null);
        }

        // Cleans the mind when a negative status appears, focuses "focusTimes" times and then attacks.
        // A negative number of times means "only attack".
        private BattleOutcome Fight(int focusTimes)
        {
            int focused = 0;
            for (int turn = 0; turn < 200; turn++)
            {
                string action = "ActionAttack";
                if (focusTimes >= 0)
                {
                    bool negative = Get<bool>("hasNegativeStatus");
                    if (negative && !Get<bool>("isPlayerStunnedByDistraction")) action = "ActionSkillCleanMind";
                    else if (focused < focusTimes && !negative)
                    {
                        action = "ActionSkillFocus";
                        focused++;
                    }
                }
                Call(action);
                ((MonoBehaviour)combat).CancelInvoke();
                var outcome = BattleWatch.Check(Get<float>("currentHealth"), Get<float>("bossCurrentHealth"));
                if (outcome != BattleOutcome.None) return outcome;
                Call("ExecuteBossTurn");
                outcome = BattleWatch.Check(Get<float>("currentHealth"), Get<float>("bossCurrentHealth"));
                if (outcome != BattleOutcome.None) return outcome;
            }
            return BattleOutcome.None;
        }

        [Test]
        public void Baseline_IsWhatTheSceneAlreadyUses()
        {
            Begin(0);
            Assert.AreEqual(100f, Get<float>("maxHealth"));
            Assert.AreEqual(10f, Get<float>("baseAttack"));
            Assert.AreEqual(100f, Get<float>("maxFocus"));
            Assert.AreEqual(170f, Get<float>("bossCurrentHealth"), 0.001f);
        }

        [TestCase(0, 5)]
        [TestCase(50, 3)]
        [TestCase(100, 2)]
        public void WithAGoodStrategy_TheExamIsWinnable(int study, int focusTimes)
        {
            Begin(study);
            Assert.AreEqual(BattleOutcome.Victory, Fight(focusTimes));
        }

        [TestCase(0)]
        [TestCase(100)]
        public void OnlyAttacking_NeverWins(int study)
        {
            Begin(study);
            Assert.AreEqual(BattleOutcome.Defeat, Fight(-1));
        }

        [Test]
        public void SameActions_SameBattle()
        {
            Begin(50);
            Fight(3);
            float boss = Get<float>("bossCurrentHealth");
            float player = Get<float>("currentHealth");
            TearDown();
            Begin(50);
            Fight(3);
            Assert.AreEqual(boss, Get<float>("bossCurrentHealth"));
            Assert.AreEqual(player, Get<float>("currentHealth"));
        }
    }
}
