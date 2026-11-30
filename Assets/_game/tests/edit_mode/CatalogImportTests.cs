using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AmanhaEuEstudo.Core;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // The strict JSON reader and the importer, with the provisional files as the valid base.
    public class CatalogImportTests
    {
        private const string Folder = "Assets/_game/data/catalog/";

        private static string Catalog => File.ReadAllText(Folder + "catalogo_provisorio.json");
        private static string Questions => File.ReadAllText(Folder + "perguntas_provisorias.json");

        private static CatalogImportResult Import(string catalog, string questions = null)
        {
            return CatalogImporter.Import(catalog, questions ?? Questions, new BalanceRules());
        }

        // Replaces the first occurrence; fails if the text is not there.
        private static string Change(string text, string find, string replace)
        {
            int index = text.IndexOf(find, System.StringComparison.Ordinal);
            Assert.GreaterOrEqual(index, 0, $"'{find}' not found");
            return text.Substring(0, index) + replace + text.Substring(index + find.Length);
        }

        // Regular expression version of Change.
        private static string ChangeFirst(string text, string pattern, string replacement)
        {
            var regex = new System.Text.RegularExpressions.Regex(pattern);
            Assert.IsTrue(regex.IsMatch(text), $"'{pattern}' not found");
            return regex.Replace(text, replacement, 1);
        }

        private static void AssertError(CatalogImportResult result, string part)
        {
            Assert.IsFalse(result.Success);
            Assert.IsTrue(result.Errors.Any(e => e.Contains(part)),
                $"No error mentions '{part}':\n{string.Join("\n", result.Errors)}");
        }

        [Test]
        public void ValidFiles_AreImported()
        {
            var result = Import(Catalog);
            Assert.IsTrue(result.Success, string.Join("\n", result.Errors));
            Assert.AreEqual("provisorio_v1", result.Data.catalogId);
        }

        [Test]
        public void Importing_TwiceGivesTheSameData()
        {
            var first = Import(Catalog).Data;
            var second = Import(Catalog).Data;
            CollectionAssert.AreEqual(
                first.events.SelectMany(e => e.alternatives).Select(a => a.effect).ToArray(),
                second.events.SelectMany(e => e.alternatives).Select(a => a.effect).ToArray());
        }

        [TestCase("")]
        [TestCase("not json")]
        [TestCase("[1, 2]")]
        [TestCase("{\"formato\": 1,}")]
        [TestCase("{\"formato\": 1, \"formato\": 1}")]
        [TestCase("{} extra")]
        public void BrokenJson_IsRejected(string json)
        {
            Assert.IsFalse(Import(json).Success);
        }

        [Test]
        public void Reader_HandlesEscapesAndNumbers()
        {
            var value = (System.Collections.Generic.Dictionary<string, object>)CatalogJson.Parse(
                "{\"a\": \"x\\n\\\"y\\\" \\u00e7\", \"b\": -3, \"c\": [true, null]}");
            Assert.AreEqual("x\n\"y\" ç", value["a"]);
            Assert.AreEqual(-3d, value["b"]);
        }

        [Test]
        public void UnknownKey_IsReported()
        {
            AssertError(Import(Change(Catalog, "\"rotulo\"", "\"rotulos\"")), "unknown key 'rotulos'");
        }

        [Test]
        public void MissingEffect_IsReported_NeverASilentZero()
        {
            AssertError(Import(Change(Catalog, "\"efeito\": [-3, 3, -2, 3],", "")), "missing 'efeito'");
        }

        [TestCase("[-3, 3, -2]")]
        [TestCase("[-3, 3, -2, 3.5]")]
        [TestCase("[-3, 3, -2, \"3\"]")]
        public void BadEffect_IsReported(string effect)
        {
            AssertError(Import(Change(Catalog, "[-3, 3, -2, 3]", effect)), "four whole numbers");
        }

        [TestCase("\"estagio\": \"manha\"", "\"estagio\": \"madrugada\"", "estagio")]
        [TestCase("\"minigame\": \"aula\"", "\"minigame\": \"prova\"", "minigame")]
        [TestCase("\"dia\": 1,", "\"dia\": 15,", "out of range")]
        [TestCase("\"id\": \"d01_tarde\"", "\"id\": \"d01_manha\"", "Duplicated event id")]
        [TestCase("\"tagNoite\": \"sair\"", "\"tagNoite\": \"balada\"", "not listed")]
        [TestCase("{C}", "{Z}", "unknown character")]
        public void WrongContent_IsRejected(string find, string replace, string expected)
        {
            AssertError(Import(Change(Catalog, find, replace)), expected);
        }

        [Test]
        public void Conditions_AreRefusedWhileThereIsNoRuleForThem()
        {
            var changed = Change(Catalog, "\"rotulo\":", "\"condicoes\": [\"x\"], \"rotulo\":");
            AssertError(Import(changed), "not supported");
        }

        [Test]
        public void MissingEvent_IsReported()
        {
            var changed = ChangeFirst(Catalog, "(\"id\": \"d02_manha\",\\s*\"dia\": )2", "${1}1");
            AssertError(Import(changed), "Missing event: day 2");
        }

        [Test]
        public void HiddenAlternative_IsImportedAndNeverOffered()
        {
            var changed = Change(Catalog, "\"id\": \"estudar\",", "\"id\": \"estudar\", \"disponivel\": false,");
            var result = Import(changed);
            Assert.IsTrue(result.Success, string.Join("\n", result.Errors));
            var rules = new MatchRules(new BalanceRules(), result.Data);
            rules.StartGame();
            Assert.IsTrue(CoreTestData.Choose(rules, "aula"));
            Assert.IsFalse(rules.GetAvailableAlternatives().Any(a => a.id == "estudar"));
            Assert.IsFalse(CoreTestData.Choose(rules, "estudar"));
        }

        [Test]
        public void DayWithoutEnoughQuestions_IsRejected()
        {
            var questions = Regex.Replace(Questions, "\"dia\": 2,", "\"dia\": 1,");
            AssertError(Import(Catalog, questions), "Day 2: expected at least 4 questions");
        }

        [Test]
        public void QuestionWithThreeOptions_IsRejected()
        {
            var questions = ChangeFirst(Questions, ",\\s*\"Recorte\"", "");
            AssertError(Import(Catalog, questions), "q01_1: use exactly 4 options");
        }

        [TestCase("(\"correta\": )\\d", "${1}9", "points to no option")]
        [TestCase("\"q01_2\"", "\"q01_1\"", "Repeated question id")]
        public void WrongQuestions_AreRejected(string pattern, string replacement, string expected)
        {
            AssertError(Import(Catalog, ChangeFirst(Questions, pattern, replacement)), expected);
        }
    }
}
