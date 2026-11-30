using System.IO;
using System.Linq;
using System.Text;
using AmanhaEuEstudo.Core;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Imports the catalog files into the EventCatalog asset the game uses. The files of the author, in
    // Docs/mecanica/, win over the provisional ones.
    public static class CatalogImportMenu
    {
        private const string AuthorFolder = "Docs/mecanica";
        private const string ProvisionalFolder = "Assets/_game/data/catalog";
        private const string CatalogPath = "Assets/_game/data/core/event_catalog.asset";
        private const string BalancePath = "Assets/_game/data/core/balance_config.asset";
        private const string CoreDataPath = "Assets/_game/data/Resources/" + CoreData.ResourceName + ".asset";
        private const string QuizDocument = "Docs/QUIZ-REVISAO.md";
        private const string MermaidDocument = "Docs/GRAFO-ROTEIRO.md";

        // Four questions per lesson, +1 study per right answer: writes the rule of the code into the
        // balance asset and imports the questions.
        [MenuItem("Tools/Amanhã eu estudo/Quiz de 4 perguntas (atualizar e importar)", priority = 142)]
        public static void ApplyQuizPattern()
        {
            if (!UiBuild.CanRun()) return;
            var balance = UiBuild.Load<BalanceConfig>(BalancePath);
            if (balance == null) return;
            var standard = new BalanceRules().minigameBonuses.First(rule => rule.kind == MinigameKind.Lesson);
            var bonuses = balance.rules.minigameBonuses;
            for (int i = 0; i < bonuses.Length; i++)
            {
                if (bonuses[i].kind != MinigameKind.Lesson) continue;
                bonuses[i].perCorrectAnswer = standard.perCorrectAnswer;
                bonuses[i].maxCorrectAnswers = standard.maxCorrectAnswers;
            }
            EditorUtility.SetDirty(balance);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Quiz] {standard.maxCorrectAnswers} perguntas por aula, "
                + $"+{standard.perCorrectAnswer.study} de estudo por acerto.", balance);
            Import();
        }

        [MenuItem("Tools/Amanhã eu estudo/Importar catálogo", priority = 143)]
        public static void Import()
        {
            if (!UiBuild.CanRun()) return;
            var balance = UiBuild.Load<BalanceConfig>(BalancePath);
            var core = UiBuild.Load<CoreData>(CoreDataPath);
            if (balance == null || core == null) return;

            bool fromAuthor = File.Exists(AuthorFolder + "/catalogo.json");
            string catalogFile = fromAuthor
                ? AuthorFolder + "/catalogo.json" : ProvisionalFolder + "/catalogo_provisorio.json";
            // The author may deliver the catalog before the questions.
            string questionsFile = fromAuthor && File.Exists(AuthorFolder + "/perguntas.json")
                ? AuthorFolder + "/perguntas.json" : ProvisionalFolder + "/perguntas_provisorias.json";
            if (!File.Exists(catalogFile) || !File.Exists(questionsFile))
            {
                Debug.LogError($"[Catálogo] Arquivos não encontrados: {catalogFile}, {questionsFile}.");
                return;
            }

            var result = CatalogImporter.Import(File.ReadAllText(catalogFile), File.ReadAllText(questionsFile),
                balance.rules);
            if (!result.Success)
            {
                Debug.LogError($"[Catálogo] Nada foi importado. {result.Errors.Count} erro(s) em {catalogFile} e "
                    + $"{questionsFile}:\n{string.Join("\n", result.Errors)}");
                return;
            }

            var asset = AssetDatabase.LoadAssetAtPath<EventCatalog>(CatalogPath);
            if (asset != null && !UiBuild.ConfirmOverwrite($"{CatalogPath} já existe (será refeito de {catalogFile}).")) return;
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<EventCatalog>();
                AssetDatabase.CreateAsset(asset, CatalogPath);
            }
            asset.data = result.Data;
            EditorUtility.SetDirty(asset);
            core.catalog = asset;
            EditorUtility.SetDirty(core);
            AssetDatabase.SaveAssets();

            File.WriteAllText(QuizDocument, QuizReview(result.Data, questionsFile));
            Debug.Log($"[Catálogo] '{result.Data.catalogId}' importado de {catalogFile}: "
                + $"{result.Data.events.Length} pontos, "
                + $"{result.Data.events.Sum(e => e.alternatives.Length)} alternativas, "
                + $"{result.Data.questions.Length} perguntas. Perguntas para revisão: {QuizDocument}.", asset);
        }

        [MenuItem("Tools/Amanhã eu estudo/Exportar grafo do roteiro (Mermaid)", priority = 146)]
        public static void ExportGraph()
        {
            var catalog = UiBuild.Load<EventCatalog>(CatalogPath);
            if (catalog == null) return;
            var text = new StringBuilder($"# grafo do roteiro ({catalog.data.catalogId})\n\n```mermaid\nflowchart TD\n");
            string previous = null;
            foreach (var item in catalog.data.events.OrderBy(e => e.day).ThenBy(e => e.stage))
            {
                string choices = string.Join(" / ", item.alternatives.Select(a => a.text.Replace('"', '\'')));
                text.AppendLine($"    {item.id}[\"Dia {item.day} · {item.stage}<br/>{choices}\"]");
                if (previous != null) text.AppendLine($"    {previous} --> {item.id}");
                previous = item.id;
            }
            text.AppendLine($"    {previous} --> prova[\"Prova final\"]\n```");
            File.WriteAllText(MermaidDocument, text.ToString());
            Debug.Log($"[Catálogo] {MermaidDocument} gerado.");
        }

        private static string QuizReview(CatalogData data, string source)
        {
            var text = new StringBuilder("# perguntas do quiz para revisão\n\nGerado por `Tools > Amanhã eu estudo > "
                + $"Importar catálogo` a partir de `{source}`. A resposta marcada como certa está em **negrito**.\n");
            foreach (var group in data.questions.GroupBy(q => q.day).OrderBy(g => g.Key))
            {
                text.AppendLine($"\n## dia {group.Key}");
                foreach (var question in group)
                {
                    text.AppendLine($"\n`{question.id}`{(question.provisional ? " (provisória)" : "")} "
                        + question.prompt + "\n");
                    for (int i = 0; i < question.options.Length; i++)
                        text.AppendLine(i == question.correct
                            ? $"- **{question.options[i]}**" : $"- {question.options[i]}");
                }
            }
            return text.ToString();
        }
    }
}
