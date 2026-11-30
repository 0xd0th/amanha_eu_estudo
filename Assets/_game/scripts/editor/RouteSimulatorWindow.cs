using System;
using System.IO;
using System.Linq;
using System.Text;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Core.Simulation;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Route simulator over the catalog the game uses, with the same rules as the game.
    public class RouteSimulatorWindow : EditorWindow
    {
        private const string CoreDataPath = "Assets/_game/data/Resources/" + CoreData.ResourceName + ".asset";
        private const string ReportPath = "Docs/SIMULACAO.md";
        // The text area of the editor cannot show very long strings.
        private const int ShownCharacters = 15000;

        private enum Mode
        {
            Random,
            FixedRoute,
            Routine,
        }

        private Mode mode;
        private int routes = Section12.RandomRoutes;
        private long seed = (long)Section12.Seed;
        private int correctAnswers = 2;
        private bool gymCompleted = true;
        private string ids = "aula, estudar, dormir";
        private string morningTag = "aula";
        private string afternoonTag = "estudo";
        private string nightTag = "sono";
        private int extraChoice = 1;
        private string output = string.Empty;
        private Vector2 scroll;

        [MenuItem("Tools/Amanhã eu estudo/Simulador de rotas", priority = 144)]
        public static void Open()
        {
            GetWindow<RouteSimulatorWindow>("Simulador de rotas");
        }

        [MenuItem("Tools/Amanhã eu estudo/Simular critérios do §12", priority = 145)]
        public static void RunAcceptance()
        {
            var summary = Acceptance();
            if (summary != null) Debug.Log(summary);
        }

        // Command line: Unity -executeMethod AmanhaEuEstudo.EditorTools.RouteSimulatorWindow.RunFromCommandLine
        public static void RunFromCommandLine()
        {
            var summary = Acceptance();
            if (summary == null) EditorApplication.Exit(1);
            else Console.WriteLine(summary);
        }

        // Evaluates every criterion and writes the report. Null without data.
        private static string Acceptance()
        {
            if (!TryLoad(out var balance, out var catalog)) return null;
            var result = Section12.Evaluate(balance, catalog);
            File.WriteAllText(ReportPath, Section12.ToMarkdown(balance, catalog, result));
            var text = new StringBuilder($"[Simulador] catálogo '{catalog.catalogId}'. Relatório: {ReportPath}\n");
            foreach (var c in result.criteria)
                text.AppendLine($"({c.id}) {(c.passed ? "ok" : "NÃO FECHA")} — {c.observed}");
            return text.ToString();
        }

        private static bool TryLoad(out BalanceRules balance, out CatalogData catalog)
        {
            var core = AssetDatabase.LoadAssetAtPath<CoreData>(CoreDataPath);
            balance = core != null && core.balance != null ? core.balance.rules : null;
            catalog = core != null && core.catalog != null ? core.catalog.data : null;
            if (balance != null && catalog != null) return true;
            Debug.LogError($"[Simulador] Sem dados: rode 'Fase 3 > 1' e 'Importar catálogo' ({CoreDataPath}).");
            return false;
        }

        private void OnGUI()
        {
            mode = (Mode)EditorGUILayout.EnumPopup("Modo", mode);
            correctAnswers = EditorGUILayout.IntSlider("Acertos por aula", correctAnswers, 0, 4);
            gymCompleted = EditorGUILayout.Toggle("Academia concluída", gymCompleted);
            switch (mode)
            {
                case Mode.Random:
                    routes = Mathf.Max(1, EditorGUILayout.IntField("Rotas", routes));
                    seed = EditorGUILayout.LongField("Semente", seed);
                    break;
                case Mode.FixedRoute:
                    EditorGUILayout.LabelField("Ids das alternativas, em ordem (vírgula ou linha):");
                    ids = EditorGUILayout.TextArea(ids, GUILayout.MinHeight(60));
                    break;
                default:
                    morningTag = EditorGUILayout.TextField("Tag da manhã", morningTag);
                    afternoonTag = EditorGUILayout.TextField("Tag da tarde", afternoonTag);
                    nightTag = EditorGUILayout.TextField("Tag da noite", nightTag);
                    extraChoice = EditorGUILayout.IntSlider("Opção do evento extra", extraChoice, 1, 2);
                    break;
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Simular")) Simulate();
            if (GUILayout.Button("Critérios do §12")) output = Acceptance() ?? string.Empty;
            EditorGUILayout.EndHorizontal();

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(output, GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
        }

        private void Simulate()
        {
            if (!TryLoad(out var balance, out var catalog)) return;
            var performance = new Performance { correctAnswers = correctAnswers, gymCompleted = gymCompleted };
            var text = new StringBuilder();
            if (mode == Mode.Random)
            {
                var report = RouteSimulator.Random(balance, catalog, routes, (ulong)seed, performance);
                text.AppendLine($"{report.reachedBoss} de {report.total} chegaram à prova "
                    + $"({report.SurvivalPercent:0.00}%). Sem desfecho: {report.incomplete}.");
                text.AppendLine("\nderrotas (dia, etapa, medidor, lado: rotas)");
                foreach (var entry in report.defeats.OrderByDescending(e => e.Value))
                    text.AppendLine($"{entry.Key.day}, {entry.Key.stage}, {entry.Key.meter}, {entry.Key.side}: "
                        + entry.Value);
            }
            else
            {
                var route = mode == Mode.FixedRoute
                    ? RouteSimulator.Fixed(balance, catalog,
                        ids.Split(new[] { ',', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries),
                        performance)
                    : RouteSimulator.Repeat(balance, catalog,
                        new Routine("rotina", morningTag, afternoonTag, nightTag, extraChoice - 1), performance);
                text.AppendLine(Section12.Describe(route) + "\n");
                Section12.AppendRoute(text, route.state);
            }
            output = text.Length > ShownCharacters ? text.ToString(0, ShownCharacters) : text.ToString();
        }
    }
}
