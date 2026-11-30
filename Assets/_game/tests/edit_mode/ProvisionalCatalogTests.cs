using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Core.Simulation;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // Structure, texts and acceptance criteria of the provisional catalog. The data is loaded and
    // evaluated once for the whole class.
    public class ProvisionalCatalogTests
    {
        private const string Folder = "Assets/_game/data/catalog/";
        private const int LongestLabel = 28;

        private static readonly BalanceRules Balance = new BalanceRules();
        private static CatalogData cachedCatalog;
        private static AcceptanceResult cachedResult;

        private static CatalogData Catalog
        {
            get
            {
                if (cachedCatalog != null) return cachedCatalog;
                var result = CatalogImporter.Import(File.ReadAllText(Folder + "catalogo_provisorio.json"),
                    File.ReadAllText(Folder + "perguntas_provisorias.json"), Balance);
                Assert.IsTrue(result.Success, string.Join("\n", result.Errors));
                return cachedCatalog = result.Data;
            }
        }

        private static AcceptanceResult Result =>
            cachedResult ?? (cachedResult = Section12.Evaluate(Balance, Catalog));

        private static IEnumerable<AlternativeDefinition> Alternatives =>
            Catalog.events.SelectMany(e => e.alternatives);

        private static AlternativeDefinition Get(int day, DayStage stage, string id)
        {
            return Catalog.EventAt(day, stage).Find(id);
        }

        // ------------------------------------------------------------ structure

        [Test]
        public void Has46DecisionPointsAnd105Alternatives()
        {
            Assert.AreEqual(46, Catalog.events.Length);
            Assert.AreEqual(105, Alternatives.Count());
        }

        [TestCase(DayStage.Morning, 27)]
        [TestCase(DayStage.Afternoon, 42)]
        [TestCase(DayStage.Night, 28)]
        [TestCase(DayStage.ExtraEvent, 8)]
        public void AlternativesPerStage_MatchTheDocument(DayStage stage, int expected)
        {
            Assert.AreEqual(expected,
                Catalog.events.Where(e => e.stage == stage).Sum(e => e.alternatives.Length));
        }

        [Test]
        public void ExtraEvents_OnlyOnDays3_6_9_12()
        {
            CollectionAssert.AreEquivalent(new[] { 3, 6, 9, 12 },
                Catalog.events.Where(e => e.stage == DayStage.ExtraEvent).Select(e => e.day).ToArray());
        }

        [Test]
        public void DayOne_HasNoSkippingAndOnlyTheDocumentValues()
        {
            Assert.AreEqual(1, Catalog.EventAt(1, DayStage.Morning).alternatives.Length);
            Assert.AreEqual(new EffectVector(-3, 3, -2, 3), Get(1, DayStage.Morning, "aula").effect);
            Assert.AreEqual(new EffectVector(-2, 5, -3, 8), Get(1, DayStage.Afternoon, "estudar").effect);
            Assert.AreEqual(new EffectVector(8, -5, -3, 0), Get(1, DayStage.Night, "dormir").effect);
        }

        [Test]
        public void Ids_AreUniqueAndTagsAreListed()
        {
            CollectionAssert.AllItemsAreUnique(Catalog.events.Select(e => e.id).ToArray());
            foreach (var item in Catalog.events)
                CollectionAssert.AllItemsAreUnique(item.alternatives.Select(a => a.id).ToArray(), item.id);
            foreach (var alternative in Alternatives)
                CollectionAssert.IsSubsetOf(alternative.tags, Catalog.tags);
        }

        [Test]
        public void Tags_StudyOnlyOnTheAfternoonStudy_GoingOutOnNights3_6_9_13()
        {
            foreach (var item in Catalog.events)
            foreach (var alternative in item.alternatives)
                Assert.AreEqual(item.stage == DayStage.Afternoon && alternative.id == "estudar",
                    alternative.HasTag("estudo"), item.id);
            CollectionAssert.AreEquivalent(new[] { 3, 6, 9, 13 }, Catalog.events
                .Where(e => e.alternatives.Any(a => a.HasTag("sair"))).Select(e => e.day).ToArray());
            Assert.IsTrue(Catalog.events.Where(e => e.alternatives.Any(a => a.HasTag("sair")))
                .All(e => e.stage == DayStage.Night));
        }

        [Test]
        public void EveryValueIsMarkedProvisional()
        {
            Assert.IsTrue(Alternatives.All(a => a.provisional));
            Assert.IsTrue(Catalog.questions.All(q => q.provisional));
        }

        [Test]
        public void TheDocumentCounts_568DailyCombinationsAndTheNumberOfSequences()
        {
            long daily = 0, sequences = 1;
            for (int day = 1; day <= Balance.totalDays; day++)
            {
                long variations = 1, choices = 1;
                foreach (var stage in Balance.StagesOf(day))
                {
                    var alternatives = Catalog.EventAt(day, stage).alternatives;
                    choices *= alternatives.Length;
                    // Lesson: 0, 1 or 2 right answers. Gym: completed or not.
                    variations *= alternatives.Sum(a => a.minigame == MinigameKind.Lesson ? 3
                        : a.minigame == MinigameKind.Gym ? 2 : 1);
                }
                daily += variations;
                sequences *= choices;
            }
            Assert.AreEqual(568, daily);
            Assert.AreEqual(10271347716390912L, sequences);
        }

        // ------------------------------------------------------------ narrative

        [Test]
        public void OneConversationPerDay_AndDayOneUsesTheStoryboardTexts()
        {
            Assert.AreEqual(14, Catalog.conversations.Length);
            var first = Catalog.ConversationOf(1);
            CollectionAssert.AreEqual(new[]
            {
                "VISH, CARA, QUE PAIA QUE ELA TERMINOU COM VOCÊ", "ELA FALOU O MOTIVO?",
            }, first.lines.Select(l => l.text).ToArray());
            Assert.AreEqual("RONALDO", first.lines[0].speaker);
            Assert.AreEqual("NÃO QUERO FALAR SOBRE", first.responses.Single().text);
        }

        [Test]
        public void Conversations_FromDayTwo_HaveDifferentResponsesAndAClosingLine()
        {
            foreach (var conversation in Catalog.conversations.Where(c => c.day > 1))
            {
                Assert.AreEqual(2, conversation.responses.Length, $"day {conversation.day}");
                Assert.AreNotEqual(conversation.responses[0].text, conversation.responses[1].text);
                Assert.IsNotEmpty(conversation.closing, $"day {conversation.day}");
            }
        }

        [Test]
        public void Quiz_HasTwelveDifferentQuestionsPerDayWithFourOptions()
        {
            Assert.AreEqual(168, Catalog.questions.Length);
            for (int day = 1; day <= 14; day++) Assert.AreEqual(12, Catalog.QuestionsOf(day).Count);
            Assert.IsTrue(Catalog.questions.All(q => q.options.Length == 4));
            CollectionAssert.AllItemsAreUnique(Catalog.questions.Select(q => q.prompt).ToArray());
        }

        private static IEnumerable<string> ShownBeforeOrAfterChoosing()
        {
            foreach (var item in Catalog.events)
            {
                yield return item.context;
                foreach (var a in item.alternatives)
                {
                    yield return a.text;
                    yield return a.consequence;
                }
            }
        }

        [Test]
        public void Texts_NeverRevealValues()
        {
            var number = new Regex(@"[+\-−]\s*\d|\d|%");
            foreach (string text in ShownBeforeOrAfterChoosing())
                Assert.IsFalse(number.IsMatch(text), text);
        }

        [Test]
        public void Texts_AreFilled_CharactersResolved_AndLabelsFitTheBubble()
        {
            foreach (string text in ShownBeforeOrAfterChoosing())
            {
                Assert.IsNotEmpty(text);
                Assert.IsFalse(text.Contains("{"), text);
            }
            foreach (var alternative in Alternatives)
                Assert.LessOrEqual(PlayerNameText.Apply(alternative.text, "X").Length, LongestLabel,
                    alternative.text);
        }

        // ------------------------------------------------------------ meaning of the values

        [Test]
        public void Values_FollowTheirArchetype()
        {
            foreach (var item in Catalog.events.Where(e => e.stage != DayStage.ExtraEvent))
            foreach (var a in item.alternatives)
            {
                var v = a.effect;
                switch (a.id)
                {
                    case "aula": Assert.IsTrue(v.physical < 0 && v.psychological > 0 && v.study > 0, item.id); break;
                    case "estudar": Assert.IsTrue(v.physical < 0 && v.social < 0 && v.study > 0, item.id); break;
                    case "academia": Assert.IsTrue(v.physical < 0 && v.psychological <= 0 && v.social >= 0
                                                   && v.study == 0, item.id); break;
                    case "dormir": Assert.IsTrue(v.physical > 0 && v.psychological < 0 && v.social < 0
                                                 && v.study == 0, item.id); break;
                    case "social":
                    case "encontro": Assert.IsTrue(v.physical <= 0 && v.social > 0, item.id); break;
                }
            }
        }

        [Test]
        public void TheLongPartyOfDayNine_IsWorseThanTheFarewellOfDayThirteen()
        {
            var party = Get(9, DayStage.Night, "social").effect;
            var farewell = Get(13, DayStage.Night, "social").effect;
            Assert.Less(party.study, farewell.study);
            Assert.Greater(party.psychological, farewell.psychological);
        }

        // ------------------------------------------------------------ section 12

        [TestCase("a")]
        [TestCase("b")]
        [TestCase("c")]
        [TestCase("d")]
        [TestCase("e")]
        [TestCase("dia1")]
        public void Acceptance_CriterionIsMet(string id)
        {
            var criterion = Result.Find(id);
            Assert.IsTrue(criterion.passed, $"{criterion.expected}\nobserved: {criterion.observed}");
        }

        // (f) is not zero: every dead end must come from a meter already pushed near an extreme.
        [Test]
        public void DeadEnds_OnlyExistCloseToAnExtreme()
        {
            var ends = Result.deadEnds;
            int largestPush = Alternatives.Max(a => new[] { Meter.Physical, Meter.Psychological, Meter.Social }
                .Max(m => System.Math.Abs(a.effect[m]))) + 3;
            Assert.LessOrEqual(ends.FarthestFromTheEdge, largestPush);
            Assert.Less(ends.deadEnds, ends.states / 10);
        }

        [Test]
        public void ConsumedExtraEvent_IsInTheHistoryAndDoesNotComeBack()
        {
            var rules = new MatchRules(Balance, Catalog);
            rules.StartGame();
            var route = Result.reference.route;
            int index = 0;
            while (!(rules.State.day == 3 && rules.State.stage == DayStage.Night))
            {
                var step = route[index++];
                Assert.IsTrue(rules.ApplyDecision(step.eventId, step.alternativeId, step.outcome));
            }
            var saved = rules.State.Clone();
            var reopened = new MatchRules(Balance, Catalog);
            Assert.IsTrue(reopened.Load(saved));

            Assert.AreEqual(1, reopened.State.history.Count(r => r.eventId == "d03_extra"));
            Assert.AreEqual("d03_noite", reopened.CurrentEvent.id);
            var extra = reopened.State.history.Last();
            Assert.IsFalse(reopened.ApplyDecision("d03_extra", extra.alternativeId));
        }
    }
}
