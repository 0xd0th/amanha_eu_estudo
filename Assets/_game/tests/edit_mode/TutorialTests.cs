using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // When the tutorial is shown.
    public class TutorialTests
    {
        private static MatchRules Start()
        {
            var balance = new BalanceRules();
            var rules = new MatchRules(balance, CoreTestData.FullCatalog(balance));
            rules.StartGame();
            return rules;
        }

        [Test]
        public void ExamPages_AcceptTheValuesOfTheMatch()
        {
            var pages = new BossHudTexts().tutorial;
            Assert.Greater(pages.Length, 0);
            foreach (var page in pages)
                Assert.DoesNotThrow(() => string.Format(page.text, 62, 155, 100, 100), page.title);
            StringAssert.Contains("155", string.Format(pages[0].text, 62, 155, 100, 100));
        }

        [Test]
        public void ANewGame_HasTheTutorial()
        {
            Assert.IsTrue(TutorialRule.AppliesTo(Start().State));
        }

        [Test]
        public void AfterTheFirstDecision_ThereIsNoTutorial()
        {
            var rules = Start();
            CoreTestData.Choose(rules, "aula");
            Assert.IsFalse(TutorialRule.AppliesTo(rules.State));
        }

        [Test]
        public void LaterDays_AndNoMatch_HaveNoTutorial()
        {
            var rules = Start();
            CoreTestData.PlayToTheEnd(rules);
            Assert.IsFalse(TutorialRule.AppliesTo(rules.State));
            Assert.IsFalse(TutorialRule.AppliesTo(null));
        }
    }
}
