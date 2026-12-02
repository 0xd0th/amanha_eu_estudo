using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AmanhaEuEstudo.EditorTools
{
    // Registers the game scenes in the Scene List, showing the change before applying it.
    public static class SceneListBuilder
    {
        // Order of the build; 00_opening must stay first. 01_init_screen is out of the flow but kept.
        private static readonly string[] Scenes =
        {
            "00_opening", "01_tutorial", "02_home", "03_college_interaction", "minigame_aula", "minigame_quiz", "minigame_academia",
            "minigame_procrastinacao", "minigame_doomscroll", "chefe", "09_ending", "01_init_screen",
        };

        [MenuItem("Tools/Amanhã eu estudo/Registrar cenas na Scene List", priority = 105)]
        public static void Register()
        {
            if (!UiBuild.CanRun()) return;
            var paths = Scenes.Select(name => $"{FlowPaths.Scenes}/{name}.unity").ToList();
            var missing = paths.Where(path => !File.Exists(path)).ToList();
            if (missing.Count > 0)
            {
                Debug.LogError("[Fluxo] Cenas ausentes (nada foi alterado): " + string.Join(", ", missing));
                return;
            }

            var current = EditorBuildSettings.scenes;
            // Anything someone else registered stays, after ours.
            foreach (var scene in current)
                if (!paths.Contains(scene.path)) paths.Add(scene.path);

            if (current.Select(s => s.path).SequenceEqual(paths) && current.All(s => s.enabled))
            {
                Debug.Log("[Fluxo] Scene List já está correta.");
                return;
            }

            if (!EditorUtility.DisplayDialog("Amanhã eu estudo",
                    "Scene List atual:\n" + Describe(current.Select(s => s.path)) +
                    "\nNova Scene List:\n" + Describe(paths), "Aplicar", "Cancelar")) return;

            EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[Fluxo] Scene List atualizada:\n" + Describe(paths));
        }

        private static string Describe(IEnumerable<string> paths)
        {
            return string.Concat(paths.Select((p, i) => $"  {i}  {Path.GetFileNameWithoutExtension(p)}\n"));
        }
    }
}
