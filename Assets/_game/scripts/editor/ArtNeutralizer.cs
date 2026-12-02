using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Replaces every sprite placed by hand in OUR prefabs, scenes and data by an art slot, keeping
    // layout and GUIDs. No sprite file is changed or deleted. Colleagues' files are never opened.
    // Planned to run at the end of phase 5, after the screens have been rebuilt.
    public static class ArtNeutralizer
    {
        private const string Menu = "Tools/Amanhã eu estudo/Arte/";
        private const string ReportPath = "Docs/ARTE-NEUTRALIZACAO.md";
        private const string Prefabs = "Assets/_game/prefabs/";
        private const string Scenes = "Assets/_game/scenes/";
        private const string Data = "Assets/_game/data/";

        // Base prefabs first: the ones that nest them come later.
        private static readonly string[] OurPrefabs =
        {
            Prefabs + "ui/StatBar.prefab",
            Prefabs + "ui/choice_bubble.prefab",
            Prefabs + "ui/HUD.prefab",
            Prefabs + "ui/title_screen.prefab",
            Prefabs + "Resources/game_root.prefab",
            Prefabs + "minigames/skin_aula.prefab",
            Prefabs + "minigames/skin_academia.prefab",
            Prefabs + "minigames/minigame_overlays.prefab",
        };

        private static readonly string[] OurScenes =
        {
            Scenes + "02_home.unity",
            Scenes + "minigame_doomscroll.unity",
            Scenes + "b02_debug_scene.unity",
            Scenes + "b08_hud_test_scene.unity",
        };

        // (asset file or null, end of the object path or null, sprite file or sprite name, slot).
        // The first rule that matches wins.
        private static readonly (string asset, string path, string sprite, string slot)[] Rules =
        {
            ("StatBar.prefab", null, "white_pixel", "hud.bar_fill"),
            (null, null, "barra_saude", "hud.bar_physical"),
            (null, null, "barra_intel", "hud.bar_psychological"),
            (null, null, "barra_social", "hud.bar_social"),
            (null, null, "icon_saude_coracao", "hud.icon_physical"),
            (null, null, "icon_psicologico_cerebro", "hud.icon_psychological"),
            (null, null, "icon_social_pessoas", "hud.icon_social"),
            (null, null, "calendario", "hud.calendar"),
            ("HUD.prefab", null, "sinal_cansaco", "hud.portrait_0"),
            (null, null, "conteudo_acumulado", "hud.study_pile"),

            ("title_screen.prefab", "NameField", "rounded_panel", "title.name_field"),
            ("title_screen.prefab", "NewGameButton", "rounded_panel", "title.new_game"),
            ("title_screen.prefab", "ContinueButton", "rounded_panel", "title.continue"),
            ("title_screen.prefab", "StartButton", "rounded_panel", "title.start"),
            ("title_screen.prefab", null, "splash_screen", "title.background"),
            ("title_screen.prefab", null, "mao_telefone_desbloqueado", "title.hand_phone"),
            ("title_screen.prefab", "SettingsIcon/Icon", "opt_config", "title.icon_settings"),
            ("title_screen.prefab", "QuitButton/Icon", "icone_sair", "title.icon_exit"),

            ("game_root.prefab", "Confirm/Bubble", "botao_selecao", "ui.choice_bubble"),
            ("game_root.prefab", null, "botao_selecao", "ui.dialog_button"),
            (null, null, "botao_selecao", "ui.choice_bubble"),
            (null, null, "balao_dialogo", "ui.speech_balloon"),
            (null, null, "mao_telefone_desbloqueado", "ui.hand_phone"),

            (null, null, "cara_academia", "gym.trainer"),
            (null, null, "esteira", "gym.machine_treadmill"),
            (null, null, "voador", "gym.machine_fly"),
            (null, null, "halter", "gym.machine_dumbbell"),
            (null, null, "cenario_academia_1", "gym.room_background"),
            (null, null, "pov_fundo", "gym.pov_background"),
            (null, null, "pov_puxador", "gym.pov_hands"),
            (null, null, "pressionar_espaco_0", "gym.space_arrow"),
            (null, null, "pressionar_espaco_1", "gym.space_key"),

            ("skin_aula.prefab", null, "foco", "aula.focus_fill"),
            ("skin_aula.prefab", null, "barra", "aula.focus_track"),
            ("skin_aula.prefab", null, "cenario_facul_sala", "aula.background"),
            ("skin_aula.prefab", null, "computador", "aula.monitor"),

            ("02_home.unity", null, "cenario_casa_1", "home.bg_morning"),
            (null, null, "status_psi", "phone.status_psychological"),
            (null, null, "status_social", "phone.status_social"),
            (null, null, "status_saude", "phone.status_physical"),
            (null, null, "app_facul", "phone.app_college"),
            (null, null, "app_gym", "phone.app_gym"),
            (null, null, "app_uber", "phone.app_uber"),
            (null, null, "app_insta", "phone.app_instagram"),
            (null, null, "app_toktok", "phone.app_tiktok"),
            (null, null, "app_spark", "phone.app_spark"),
            (null, null, "opt_config", "phone.opt_settings"),
            (null, null, "opt_acess", "phone.opt_accessibility"),
            (null, null, "opt_sair", "phone.opt_exit"),

            (null, null, "fundo_doomscroll", "doom.background"),
            (null, null, "simbolo_zz", "doom.symbol"),
        };

        private sealed class Run
        {
            public bool apply;
            public ArtCatalog catalog;
            public readonly List<string> rows = new List<string>();
            public readonly List<string> unmapped = new List<string>();

            // True when the reference must be replaced.
            public bool Register(string file, string target, Sprite sprite, string slotId)
            {
                string old = AssetDatabase.GetAssetPath(sprite) + " (" + sprite.name + ")";
                if (slotId == null)
                {
                    unmapped.Add($"{file} | {target} | {old}");
                    return false;
                }
                rows.Add($"| {file} | {target} | {old} | `{slotId}` |");
                if (!apply) return false;
                var slot = catalog.Find(slotId);
                if (slot != null && slot.legacySprite == null)
                {
                    slot.legacySprite = sprite;
                    slot.size = new Vector2Int((int)sprite.rect.width, (int)sprite.rect.height);
                    EditorUtility.SetDirty(catalog);
                }
                return true;
            }
        }

        [MenuItem(Menu + "Neutralizar arte existente (simular)", priority = 180)]
        public static void Simulate()
        {
            if (!UiBuild.CanRun() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var run = Execute(apply: false);
            Debug.Log($"[Arte] Simulação: {run.rows.Count} referência(s) seriam trocadas, "
                + $"{run.unmapped.Count} sem mapeamento. Nada foi salvo.\n" + string.Join("\n", run.rows)
                + "\n--- sem mapeamento ---\n" + string.Join("\n", run.unmapped));
        }

        [MenuItem(Menu + "Neutralizar arte existente", priority = 181)]
        public static void Neutralize()
        {
            if (!UiBuild.CanRun()) return;
            if (!EditorUtility.DisplayDialog("Amanhã eu estudo",
                    "Trocar os sprites das NOSSAS cenas, prefabs e dados por slots com placeholder?\n\n"
                    + "Planejado para o fim da Fase 5. Faça um commit antes: é o ponto de volta.",
                    "Neutralizar", "Cancelar")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var run = Execute(apply: true);
            var report = new StringBuilder("# neutralização da arte\n\n| arquivo | objeto | sprite antigo | slot |\n"
                + "|---|---|---|---|\n");
            foreach (string row in run.rows) report.AppendLine(row);
            report.AppendLine($"\n## sem mapeamento ({run.unmapped.Count})\n");
            foreach (string row in run.unmapped) report.AppendLine("- " + row);
            File.WriteAllText(ReportPath, report.ToString());
            AssetDatabase.SaveAssets();
            Debug.Log($"[Arte] {run.rows.Count} troca(s). Relatório: {ReportPath}. "
                + $"Sem mapeamento: {run.unmapped.Count}.");
        }

        [MenuItem(Menu + "Listar sprites ainda fixos em cenas nossas", priority = 182)]
        public static void ListFixed()
        {
            if (!UiBuild.CanRun() || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var run = Execute(apply: false);
            var all = run.rows.Concat(run.unmapped).ToList();
            Debug.Log(all.Count == 0
                ? "[Arte] Nenhum sprite fixo nas nossas cenas, prefabs e dados."
                : $"[Arte] {all.Count} sprite(s) ainda fixo(s):\n" + string.Join("\n", all));
        }

        private static Run Execute(bool apply)
        {
            var run = new Run { apply = apply };
            if (apply)
            {
                ArtMenus.EnsureCatalog(out run.catalog);
                AssetDatabase.SaveAssets();
            }

            foreach (string path in OurPrefabs.Where(File.Exists))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    int before = run.rows.Count;
                    ProcessHierarchy(run, Path.GetFileName(path), root);
                    if (apply && run.rows.Count > before) PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            foreach (string path in OurScenes.Where(File.Exists))
            {
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                // Opening a scene can unload the catalog from memory.
                if (apply) run.catalog = AssetDatabase.LoadAssetAtPath<ArtCatalog>(ArtMenus.CatalogPath);
                int before = run.rows.Count;
                foreach (var root in scene.GetRootGameObjects())
                    ProcessHierarchy(run, Path.GetFileName(path), root);
                if (!apply || run.rows.Count == before) continue;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            if (apply) run.catalog = AssetDatabase.LoadAssetAtPath<ArtCatalog>(ArtMenus.CatalogPath);
            ProcessData(run);
            return run;
        }

        private static void ProcessHierarchy(Run run, string file, GameObject root)
        {
            foreach (var tile in root.GetComponentsInChildren<PhoneAppTile>(true))
                ProcessTile(run, file, tile);

            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                var sprite = image.sprite;
                if (!IsProjectSprite(sprite) || !IsOurs(image, "m_Sprite")) continue;
                var tile = image.GetComponentInParent<PhoneAppTile>(true);
                if (tile != null && tile.icon == image) continue;

                string target = PathOf(image.transform);
                string slotId = Match(file, target, sprite);
                if (!run.Register(file, target, sprite, slotId)) continue;
                var slot = image.GetComponent<ArtSlotImage>();
                if (slot == null) slot = image.gameObject.AddComponent<ArtSlotImage>();
                slot.SetSlot(run.catalog, slotId);
                image.sprite = null;
                Record(slot);
                Record(image);
            }

            foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var sprite = renderer.sprite;
                if (!IsProjectSprite(sprite) || !IsOurs(renderer, "m_Sprite")) continue;
                string target = PathOf(renderer.transform);
                string slotId = Match(file, target, sprite);
                if (!run.Register(file, target, sprite, slotId)) continue;
                var slot = renderer.GetComponent<ArtSlotRenderer>();
                if (slot == null) slot = renderer.gameObject.AddComponent<ArtSlotRenderer>();
                slot.SetSlot(run.catalog, slotId);
                renderer.sprite = null;
                Record(slot);
                Record(renderer);
            }
        }

        // Icons of a phone instance: the phone script owns the Image, so the slot goes to PhoneArtSlots.
        private static void ProcessTile(Run run, string file, PhoneAppTile tile)
        {
            var sprite = tile.iconSprite;
            if (!IsProjectSprite(sprite) || !IsOurs(tile, "iconSprite")) return;
            string target = PathOf(tile.transform) + " (ícone do app)";
            string slotId = Match(file, target, sprite);
            if (!run.Register(file, target, sprite, slotId)) return;

            var hub = tile.gameObject.scene.GetRootGameObjects()
                .Select(root => root.GetComponentInChildren<HubController>(true))
                .FirstOrDefault(found => found != null);
            if (hub == null)
            {
                Debug.LogError($"[Arte] {file}: sem HubController para receber os ícones do telefone.");
                return;
            }
            var holder = hub.GetComponent<PhoneArtSlots>();
            if (holder == null) holder = hub.gameObject.AddComponent<PhoneArtSlots>();
            var serialized = new SerializedObject(holder);
            var tiles = serialized.FindProperty("tiles");
            tiles.arraySize++;
            var entry = tiles.GetArrayElementAtIndex(tiles.arraySize - 1);
            entry.FindPropertyRelative("tile").objectReferenceValue = tile;
            SetRef(entry.FindPropertyRelative("art"), run.catalog, slotId);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            tile.iconSprite = null;
            Record(tile);
            if (tile.icon != null)
            {
                tile.icon.sprite = null;
                Record(tile.icon);
            }
        }

        private static void ProcessData(Run run)
        {
            Edit(run, Data + "game_rules/HudConfig.asset", (so, file) =>
            {
                var bars = so.FindProperty("bars");
                for (int i = 0; i < bars.arraySize; i++)
                {
                    var bar = bars.GetArrayElementAtIndex(i);
                    Move(run, file, bar, "icon", "iconSlot", null);
                    Move(run, file, bar, "barArt", "barSlot", null);
                }
                var states = so.FindProperty("portraitStates");
                for (int i = 0; i < states.arraySize; i++)
                    Move(run, file, states.GetArrayElementAtIndex(i), "sprite", "slot", $"hud.portrait_{i}");
            });
            Edit(run, Data + "flow/HubConfig.asset", (so, file) =>
            {
                var layouts = so.FindProperty("layouts");
                for (int i = 0; i < layouts.arraySize; i++)
                {
                    var layout = layouts.GetArrayElementAtIndex(i);
                    int period = layout.FindPropertyRelative("period").enumValueIndex;
                    string name = ((TimeOfDay)period).ToString().ToLowerInvariant();
                    Move(run, file, layout, "background", "backgroundSlot", $"home.bg_{name}");
                }
            });
            Edit(run, Data + "minigames/GymConfig.asset", (so, file) =>
            {
                var machines = so.FindProperty("machines");
                for (int m = 0; m < machines.arraySize; m++)
                {
                    var parts = machines.GetArrayElementAtIndex(m).FindPropertyRelative("tube.parts");
                    for (int p = 0; p < parts.arraySize; p++)
                        Move(run, file, parts.GetArrayElementAtIndex(p), "sprite", "slot", $"gym.tube_{m}_{p}");
                }
            });
            foreach (string name in new[] { "academia", "aula", "doomscroll", "quiz" })
            {
                Edit(run, $"{Data}minigames/minigame_{name}.asset", (so, file) =>
                {
                    Move(run, file, so, "icon", "iconSlot");
                    Move(run, file, so, "arrow", "arrowSlot");
                    Move(run, file, so, "key", "keySlot");
                });
            }
        }

        private static void Edit(Run run, string path, Action<SerializedObject, string> change)
        {
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (asset == null) return;
            var serialized = new SerializedObject(asset);
            change(serialized, Path.GetFileName(path));
            if (!run.apply) return;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void Move(Run run, string file, SerializedProperty parent, string spriteField,
            string slotField, string slotId)
        {
            Move(run, file, parent.propertyPath, parent.FindPropertyRelative(spriteField),
                parent.FindPropertyRelative(slotField), slotId);
        }

        private static void Move(Run run, string file, SerializedObject owner, string spriteField, string slotField)
        {
            Move(run, file, spriteField, owner.FindProperty(spriteField), owner.FindProperty(slotField), null);
        }

        private static void Move(Run run, string file, string target, SerializedProperty spriteProperty,
            SerializedProperty slotProperty, string slotId)
        {
            var sprite = spriteProperty.objectReferenceValue as Sprite;
            if (!IsProjectSprite(sprite)) return;
            slotId = slotId ?? Match(file, target, sprite);
            string label = $"{target}.{spriteProperty.name}";
            if (!run.Register(file, label, sprite, slotId)) return;
            SetRef(slotProperty, run.catalog, slotId);
            spriteProperty.objectReferenceValue = null;
        }

        private static void SetRef(SerializedProperty artRef, ArtCatalog catalog, string slotId)
        {
            artRef.FindPropertyRelative("catalog").objectReferenceValue = catalog;
            artRef.FindPropertyRelative("slotId").stringValue = slotId;
        }

        // Unity's built-in sprites are not art of the game.
        private static bool IsProjectSprite(Sprite sprite)
        {
            return sprite != null && AssetDatabase.GetAssetPath(sprite).StartsWith("Assets/", StringComparison.Ordinal);
        }

        // False for values inherited from a nested prefab: they are handled at their source, or belong to
        // a colleague's prefab (the phone).
        private static bool IsOurs(Component component, string property)
        {
            if (!PrefabUtility.IsPartOfPrefabInstance(component)) return true;
            if (PrefabUtility.IsAddedComponentOverride(component)) return true;
            var found = new SerializedObject(component).FindProperty(property);
            return found != null && found.prefabOverride;
        }

        private static string Match(string file, string target, Sprite sprite)
        {
            string spriteFile = Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(sprite));
            foreach (var rule in Rules)
            {
                if (rule.asset != null && rule.asset != file) continue;
                if (rule.path != null && !target.EndsWith(rule.path, StringComparison.Ordinal)) continue;
                if (rule.sprite != spriteFile && rule.sprite != sprite.name) continue;
                return rule.slot;
            }
            return null;
        }

        private static string PathOf(Transform transform)
        {
            return transform.parent == null ? transform.name : PathOf(transform.parent) + "/" + transform.name;
        }

        private static void Record(Component component)
        {
            EditorUtility.SetDirty(component);
            if (PrefabUtility.IsPartOfPrefabInstance(component))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
    }
}
