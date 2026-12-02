using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class MinigameTests
    {
        private static readonly MinigameRoute[] Routes =
        {
            new MinigameRoute("go_to_college", "minigame_aula", "minigame_quiz"),
            new MinigameRoute("study", "minigame_quiz"),
            new MinigameRoute("gym", "minigame_academia"),
            new MinigameRoute("memes", "minigame_doomscroll"),
        };

        [TestCase("study", "minigame_quiz")]
        [TestCase("gym", "minigame_academia")]
        [TestCase("memes", "minigame_doomscroll")]
        [Category("Legacy")]
        public void Route_MapsChoiceToScene(string choice, string expected)
        {
            Assert.IsTrue(MinigameRoutes.TryGetScene(Routes, choice, 3, out var scene));
            Assert.AreEqual(expected, scene);
        }

        [TestCase(1, "minigame_aula")]
        [TestCase(2, "minigame_quiz")]
        [TestCase(13, "minigame_aula")]
        [TestCase(14, "minigame_quiz")]
        [Category("Legacy")]
        public void Route_MorningAlternatesByDayParity(int day, string expected)
        {
            Assert.IsTrue(MinigameRoutes.TryGetScene(Routes, "go_to_college", day, out var scene));
            Assert.AreEqual(expected, scene);
        }

        [Test]
        [Category("Legacy")]
        public void Route_ChoiceWithoutMinigame_IsFalse()
        {
            Assert.IsFalse(MinigameRoutes.TryGetScene(Routes, "sleep_early", 1, out var scene));
            Assert.IsNull(scene);
            Assert.IsFalse(MinigameRoutes.TryGetScene(null, "study", 1, out _));
        }

        [TestCase(0, 3, 0f)]
        [TestCase(2, 4, 0.5f)]
        [TestCase(3, 3, 1f)]
        [TestCase(5, 3, 1f)]
        [TestCase(1, 0, 0f)]
        public void Score_Ratio(int hits, int total, float expected)
        {
            Assert.AreEqual(expected, ScoreMath.Ratio(hits, total), 0.0001f);
        }

        [Test]
        public void Score_ClampAndPercent()
        {
            Assert.AreEqual(0f, ScoreMath.Clamp(-1f));
            Assert.AreEqual(1f, ScoreMath.Clamp(2f));
            Assert.AreEqual(0f, ScoreMath.Clamp(float.NaN));
            Assert.AreEqual(67, ScoreMath.Percent(2f / 3f));
        }

        [Test]
        public void RedZone_DoesNotFailBeforeLeavingTheRed()
        {
            var rule = new RedZoneRule(0.25f);
            Assert.IsFalse(rule.Update(0f));
            Assert.IsFalse(rule.Update(0.2f));
            Assert.IsFalse(rule.Armed);
        }

        [Test]
        public void RedZone_FailsOnce_WhenFallingBack()
        {
            var rule = new RedZoneRule(0.25f);
            Assert.IsFalse(rule.Update(0.6f));
            Assert.IsTrue(rule.Armed);
            Assert.IsTrue(rule.Update(0.25f));
            Assert.IsFalse(rule.Update(0f));
            Assert.IsTrue(rule.Failed);
        }

        // Gap 1 s, window 0.5 s, 3 misses lose.
        private static DoomscrollRules Doom(float duration = 20f)
        {
            return new DoomscrollRules(duration, 1f, 1f, 0.5f, 3, () => 0f);
        }

        private static void ShowSymbol(DoomscrollRules rules)
        {
            Assert.AreEqual(DoomscrollEvent.SymbolShown, rules.Tick(1f));
        }

        [Test]
        [Category("Legacy")]
        public void Doom_PressOnSymbol_IsHit_AndScores()
        {
            var rules = Doom();
            ShowSymbol(rules);
            Assert.AreEqual(DoomscrollEvent.Hit, rules.Press());
            Assert.IsFalse(rules.SymbolVisible);
            Assert.AreEqual(1f, rules.Score);
        }

        [Test]
        [Category("Legacy")]
        public void Doom_ThreeExpiredSymbolsInARow_Lose_WithScoreZero()
        {
            var rules = Doom();
            ShowSymbol(rules);
            rules.Press();
            for (int i = 0; i < 2; i++)
            {
                ShowSymbol(rules);
                Assert.AreEqual(DoomscrollEvent.Miss, rules.Tick(0.6f));
            }
            ShowSymbol(rules);
            Assert.AreEqual(DoomscrollEvent.Lost, rules.Tick(0.6f));
            Assert.IsTrue(rules.IsOver);
            Assert.AreEqual(0f, rules.Score);
        }

        [Test]
        [Category("Legacy")]
        public void Doom_HitResetsTheMissStreak()
        {
            var rules = Doom();
            for (int i = 0; i < 2; i++) { ShowSymbol(rules); rules.Tick(0.6f); }
            ShowSymbol(rules);
            rules.Press();
            Assert.AreEqual(0, rules.ConsecutiveMisses);
            Assert.IsFalse(rules.IsOver);
        }

        [Test]
        [Category("Legacy")]
        public void Doom_MashingWithoutSymbol_Loses()
        {
            var rules = Doom();
            Assert.AreEqual(DoomscrollEvent.Miss, rules.Press());
            Assert.AreEqual(DoomscrollEvent.Miss, rules.Press());
            Assert.AreEqual(DoomscrollEvent.Lost, rules.Press());
            Assert.AreEqual(DoomscrollEvent.None, rules.Press());
        }

        [Test]
        [Category("Legacy")]
        public void Doom_Finishes_WithHitsOverSymbols()
        {
            // Room for exactly two symbols.
            var rules = Doom(3.6f);
            ShowSymbol(rules);
            rules.Press();
            ShowSymbol(rules);
            rules.Tick(0.6f);
            Assert.AreEqual(DoomscrollEvent.Finished, rules.Tick(1.1f));
            Assert.IsFalse(rules.Lost);
            Assert.AreEqual(0.5f, rules.Score, 0.0001f);
        }

        [Test]
        [Category("Legacy")]
        public void Doom_DoesNotShowASymbolThatDoesNotFit()
        {
            var rules = Doom(1.2f);
            Assert.AreEqual(DoomscrollEvent.None, rules.Tick(1f));
            Assert.IsFalse(rules.SymbolVisible);
            Assert.AreEqual(DoomscrollEvent.Finished, rules.Tick(0.5f));
            Assert.AreEqual(0f, rules.Score);
        }
    }
}
