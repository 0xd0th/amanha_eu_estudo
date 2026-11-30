using AmanhaEuEstudo.Gameplay;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    public static class NarrativeMenus
    {
        [MenuItem("Tools/Amanhã eu estudo/Apresentação/Selecionar tutorial")]
        public static void SelectTutorial()
        {
            Selection.activeObject = Resources.Load<PhoneTutorialDefinition>("phone_tutorial");
            if (Selection.activeObject != null) EditorGUIUtility.PingObject(Selection.activeObject);
        }
        [MenuItem("Tools/Amanhã eu estudo/Apresentação/Validar conteúdo da partida")]
        public static void Review()
        {
            var data = Resources.Load<CoreData>(CoreData.ResourceName);
            if (data == null || !data.IsComplete) { Debug.LogError("CoreData incompleto."); return; }
            var errors = NarrativeReview.Review(data.catalog.data,data.balance.rules);
            foreach (var error in errors) Debug.LogWarning("[Conteúdo] " + error);
            Debug.Log($"[Conteúdo] Catálogo ativo: {data.catalog.data.catalogId}. {errors.Count} pendência(s). Nenhum dado foi alterado.");
        }
    }
}
