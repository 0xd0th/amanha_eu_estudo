using System.Collections.Generic;
using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Adapts the flow data of phases 1-2 to mechanics v0.1. Only the listed fields change.
    public static class FlowDataUpdater
    {
        // Phone apps that start an alternative; every other linked app stays dimmed.
        private static readonly Dictionary<string, string> AppAlternatives = new Dictionary<string, string>
        {
            { "college", "aula" },
            { "gym", "academia" },
        };

        [MenuItem("Tools/Amanhã eu estudo/Fase 3/3 - Atualizar dados do fluxo (v0.1)", priority = 142)]
        public static void Update()
        {
            if (!UiBuild.CanRun()) return;
            var minigames = UiBuild.Load<MinigameCatalog>(FlowPaths.Catalog);
            var hub = UiBuild.Load<HubConfig>(FlowPaths.HubConfig);
            var texts = UiBuild.Load<FlowTexts>(FlowPaths.FlowTexts);
            if (minigames == null || hub == null || texts == null) return;
            if (!EditorUtility.DisplayDialog("Amanhã eu estudo",
                    "Atualizar rotas dos minigames, apps do telefone e textos de estágio para a mecânica v0.1?",
                    "Atualizar", "Cancelar")) return;

            minigames.activityRoutes = new[]
            {
                new ActivityRoute(MinigameKind.Lesson, "minigame_quiz"),
                new ActivityRoute(MinigameKind.Gym, "minigame_academia"),
            };
            minigames.morningAutoStart = false;
            EditorUtility.SetDirty(minigames);

            hub.appLinks = (hub.appLinks ?? new AppLink[0])
                .Select(link => AppAlternatives.TryGetValue(link.appId, out string alternative)
                    ? new AppLink(link.appId, alternative)
                    : new AppLink(link.appId, new string[0]))
                .ToArray();
            EditorUtility.SetDirty(hub);

            // Order of DayStage.
            texts.stageNames = new[] { "Manhã", "Tarde", "Evento", "Noite" };
            // Provisional screen while the catalog does not cover the 14 days.
            if (string.IsNullOrEmpty(texts.noEventsTitle)) texts.noEventsTitle = "FIM DO CATÁLOGO";
            if (string.IsNullOrEmpty(texts.noEventsBody))
                texts.noEventsBody = "AINDA NÃO HÁ EVENTOS PARA ESTE MOMENTO";
            EditorUtility.SetDirty(texts);

            AssetDatabase.SaveAssets();
            Debug.Log($"[Fluxo v0.1] Atualizados: {FlowPaths.Catalog}, {FlowPaths.HubConfig}, {FlowPaths.FlowTexts}.");
        }
    }
}
