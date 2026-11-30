using AmanhaEuEstudo.Flow;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Optional: creates the asset to tune the gym exercises. Without it the game uses the same values.
    public static class GymExercisesMenu
    {
        private const string Folder = "Assets/_game/data/Resources";
        private const string AssetPath = Folder + "/" + GymExercisesConfig.ResourceName + ".asset";

        [MenuItem("Tools/Amanhã eu estudo/Academia - Criar dados dos exercícios", priority = 148)]
        public static void Create()
        {
            if (!UiBuild.CanRun()) return;
            var asset = AssetDatabase.LoadAssetAtPath<GymExercisesConfig>(AssetPath);
            if (asset != null && !UiBuild.ConfirmOverwrite($"{AssetPath} já existe (volta aos valores padrão).")) return;

            var standard = ScriptableObject.CreateInstance<GymExercisesConfig>();
            if (asset == null)
            {
                UiBuild.EnsureFolder(Folder);
                AssetDatabase.CreateAsset(standard, AssetPath);
                asset = standard;
            }
            else
            {
                standard.name = asset.name;
                EditorUtility.CopySerialized(standard, asset);
                Object.DestroyImmediate(standard);
            }
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Academia] Dados dos exercícios em {AssetPath}.", asset);
        }
    }
}
