using System.Text;
using AmanhaEuEstudo.Core;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Data of mechanics v0.1 and a console simulation of the example of section 7.
    public static class CoreDataBuilder
    {
        private const string CoreFolder = "Assets/_game/data/core";
        private const string ResourcesFolder = "Assets/_game/data/Resources";
        private const string BalancePath = CoreFolder + "/balance_config.asset";
        private const string SamplePath = CoreFolder + "/catalog_sample_day1.asset";
        private const string CoreDataPath = ResourcesFolder + "/" + CoreData.ResourceName + ".asset";

        [MenuItem("Tools/Amanhã eu estudo/Fase 3/1 - Criar dados do Core v2", priority = 140)]
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            bool exists = AssetDatabase.LoadAssetAtPath<BalanceConfig>(BalancePath) != null
                || AssetDatabase.LoadAssetAtPath<EventCatalog>(SamplePath) != null;
            if (exists && !UiBuild.ConfirmOverwrite(
                    "balance_config e catalog_sample_day1 já existem. Os valores voltam ao padrão.")) return;

            UiBuild.EnsureFolder(CoreFolder);
            UiBuild.EnsureFolder(ResourcesFolder);

            var balance = LoadOrCreate<BalanceConfig>(BalancePath);
            balance.rules = new BalanceRules
            {
                meterNames = new[] { "Físico / repouso", "Bem-estar mental", "Social", "Estudo" },
                repetitionRules = new[]
                {
                    new RepetitionRule { id="estudo_repetido", tag="estudo", stage=DayStage.Afternoon, threshold=3,
                        effect=new EffectVector(0,-4,-3,0) },
                    new RepetitionRule { id="sono_repetido", tag="sono", stage=DayStage.Night, threshold=3,
                        effect=new EffectVector(0,0,-4,0) },
                    new RepetitionRule { id="social_repetido", tag="social", stage=DayStage.Night, threshold=3,
                        effect=new EffectVector(-4,-2,0,0) },
                },
            };
            EditorUtility.SetDirty(balance);

            var sample = LoadOrCreate<EventCatalog>(SamplePath);
            sample.data = SampleDay1();
            EditorUtility.SetDirty(sample);

            // A catalog already chosen (the full one, later) is kept.
            var core = LoadOrCreate<CoreData>(CoreDataPath);
            core.balance = balance;
            if (core.catalog == null) core.catalog = sample;
            EditorUtility.SetDirty(core);

            AssetDatabase.SaveAssets();
            var errors = CatalogValidator.Validate(sample.data, balance.rules);
            if (errors.Count > 0) Debug.LogError("[Core v2] Catálogo inválido:\n" + string.Join("\n", errors));
            else Debug.Log($"[Core v2] Dados prontos em {CoreFolder} e {CoreDataPath}.");
        }

        [MenuItem("Tools/Amanhã eu estudo/Fase 3/2 - Simular exemplo do §7 (Console)", priority = 141)]
        public static void SimulateExample()
        {
            var balance = UiBuild.Load<BalanceConfig>(BalancePath);
            var sample = UiBuild.Load<EventCatalog>(SamplePath);
            if (balance == null || sample == null) return;

            var rules = new MatchRules(balance.rules, sample.data);
            rules.StartGame();
            var log = new StringBuilder("[Core v2] Exemplo do §7 — [F, P, S, E]\n");
            log.AppendLine($"Início: {rules.State.Values}");
            Step(rules, log, "d01_manha", "aula", MinigameOutcome.Lesson(1));
            Step(rules, log, "d01_tarde", "estudar", MinigameOutcome.None);
            Step(rules, log, "d01_noite", "dormir", MinigameOutcome.None);
            log.Append($"Agora: dia {rules.State.day}, {rules.State.stage}, {rules.State.phase}.");
            Debug.Log(log.ToString());
        }

        private static void Step(MatchRules rules, StringBuilder log, string eventId, string alternativeId,
            MinigameOutcome outcome)
        {
            if (!rules.ApplyDecision(eventId, alternativeId, outcome))
            {
                log.AppendLine($"{eventId}/{alternativeId}: RECUSADA");
                return;
            }
            var record = rules.State.history[rules.State.history.Count - 1];
            log.Append($"{eventId}/{alternativeId}: {record.stateAfter}  parcelas:");
            foreach (var part in record.parts) log.Append($" {part.source} {part.effect}");
            log.AppendLine();
        }

        // Day 1 only: the three alternatives whose values appear in the mechanics document (section 7),
        // plus the gym with no base effect (unknown values), so the workout can be played.
        private static CatalogData SampleDay1()
        {
            var sample = new CatalogData
            {
                catalogId = "sample_day1",
                tags = new[] { "estudo", "sair" },
                combos = new[]
                {
                    new ComboRule
                    {
                        id = "revisao_interrompida", afternoonTag = "estudo", nightTag = "sair",
                        effect = new EffectVector(0, 3, 0, -3),
                    },
                },
                events = new[]
                {
                    Event("d01_manha", DayStage.Morning, "aula", "ASSISTIR À AULA",
                        new EffectVector(-3, 3, -2, 3), MinigameKind.Lesson),
                    Event("d01_tarde", DayStage.Afternoon, "estudar", "ESTUDAR",
                        new EffectVector(-2, 5, -3, 8), MinigameKind.None, "estudo"),
                    Event("d01_noite", DayStage.Night, "dormir", "DORMIR CEDO",
                        new EffectVector(8, -5, -3, 0), MinigameKind.None),
                },
            };
            var afternoon = sample.events[1];
            var gym = new AlternativeDefinition
            {
                id = "academia",
                text = "ACADEMIA",
                effect = EffectVector.Zero,
                minigame = MinigameKind.Gym,
                provisional = true,
            };
            afternoon.alternatives = new[] { afternoon.alternatives[0], gym };
            return sample;
        }

        private static EventDefinition Event(string id, DayStage stage, string alternativeId, string text,
            EffectVector effect, MinigameKind minigame, params string[] tags)
        {
            return new EventDefinition
            {
                id = id,
                day = 1,
                stage = stage,
                alternatives = new[]
                {
                    new AlternativeDefinition
                    {
                        id = alternativeId,
                        text = text,
                        effect = effect,
                        minigame = minigame,
                        tags = tags,
                        provisional = true,
                    },
                },
            };
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
