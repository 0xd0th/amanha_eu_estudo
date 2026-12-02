using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Core.Simulation;
using AmanhaEuEstudo.Flow;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Test helper: writes a save with the preparation finished, so CONTINUAR goes straight to the exam.
    public static class ExamTestSaves
    {
        private const string CoreDataPath = "Assets/_game/data/Resources/" + CoreData.ResourceName + ".asset";
        private const int LowStudyAttempts = 20000;

        [MenuItem("Tools/Amanhã eu estudo/Fase 6/Teste - Save na prova com muito estudo", priority = 152)]
        public static void HighStudy()
        {
            if (!TryLoad(out var core)) return;
            var route = RouteExplorer.BestStudyRoute(core.balance.rules, core.catalog.data, withBonus: false);
            if (!route.reachesBoss)
            {
                Debug.LogError("[Prova] Nenhuma rota deste catálogo chega à prova.");
                return;
            }
            Write(core, Section12.RouteSimulatorReplay(core.balance.rules, core.catalog.data, route.route));
        }

        [MenuItem("Tools/Amanhã eu estudo/Fase 6/Teste - Save na prova com pouco estudo", priority = 153)]
        public static void LowStudy()
        {
            if (!TryLoad(out var core)) return;
            var random = new SeededRandom(Section12.Seed);
            MatchState lowest = null;
            for (int i = 0; i < LowStudyAttempts; i++)
            {
                var result = RouteSimulator.Play(core.balance.rules, core.catalog.data, Performance.WithoutBonus,
                    (_, options) => options[random.Next(options.Count)]);
                if (!result.ReachedBoss) continue;
                if (lowest == null || result.state.Get(Meter.Study) < lowest.Get(Meter.Study))
                    lowest = result.state;
            }
            if (lowest == null)
            {
                Debug.LogError("[Prova] Nenhuma rota sorteada chegou à prova.");
                return;
            }
            Write(core, lowest);
        }

        private static bool TryLoad(out CoreData core)
        {
            core = AssetDatabase.LoadAssetAtPath<CoreData>(CoreDataPath);
            if (core != null && core.IsComplete) return true;
            Debug.LogError($"[Prova] Sem dados do jogo ({CoreDataPath}).");
            return false;
        }

        private static void Write(CoreData core, MatchState state)
        {
            if (!UiBuild.CanRun()) return;
            var flow = UiBuild.Load<FlowConfig>(FlowPaths.FlowConfig);
            if (flow == null) return;
            string path = Path.Combine(Application.persistentDataPath, flow.saveFileName);
            if (File.Exists(path) && !EditorUtility.DisplayDialog("Amanhã eu estudo",
                    "O save atual deste computador será substituído por um save de teste.",
                    "Substituir", "Cancelar")) return;

            var save = MatchSave.Capture("Teste", core.catalog.data.catalogId, state);
            if (new MatchSaveStore(path).Write(save))
                Debug.Log($"[Prova] Save de teste com estudo {state.Get(Meter.Study)}: dê Play em 00_opening "
                    + "e escolha CONTINUAR.");
        }
    }
}
