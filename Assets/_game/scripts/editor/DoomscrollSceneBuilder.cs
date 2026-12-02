using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Builds the doomscroll scene (frames 53-54).
    public static class DoomscrollSceneBuilder
    {
        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowPaths.DoomScene) != null
                && !UiBuild.ConfirmOverwrite($"{FlowPaths.DoomScene} já existe.")) return;
            if (UiBuild.Load<DoomscrollConfig>(FlowPaths.DoomConfig) == null
                || UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab) == null) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Loaded after NewScene: creating a scene can unload assets that nothing references yet.
            var config = UiBuild.Load<DoomscrollConfig>(FlowPaths.DoomConfig);
            var rootPrefab = UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab);
            var rope = UiBuild.Load<Sprite>(FlowPaths.Doom + "/fundo_doomscroll.png");
            var zz = UiBuild.Load<Sprite>(FlowPaths.Doom + "/simbolo_zz.png");
            var hand = UiBuild.Load<Sprite>(FlowPaths.Hand);

            var camera = new GameObject("MainCamera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0, -10);
            var cam = camera.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var ensurer = new GameObject("GameRootEnsurer", typeof(GameRootEnsurer));
            UiBuild.Set(ensurer.GetComponent<GameRootEnsurer>(), "prefab", rootPrefab.GetComponent<GameRoot>());

            var canvas = new GameObject("Canvas", typeof(RectTransform));
            UiBuild.ScreenCanvas(canvas, 0, false);
            UiBuild.Image(UiBuild.Stretched("Black", canvas.transform), null, Color.black);
            Picture(canvas.transform, "Rope", rope, new Vector2(0, 275), new Vector2(1920, 1296));
            Picture(canvas.transform, "HandPhone", hand, new Vector2(-18, -131), new Vector2(780, 1196));
            var symbol = Picture(canvas.transform, "Symbol", zz, config.symbolPositions[0], new Vector2(112, 96));
            symbol.enabled = false;
            var flash = UiBuild.Image(UiBuild.Stretched("MissFlash", canvas.transform), null, config.missFlash);
            flash.enabled = false;

            var game = new GameObject("DoomscrollMinigame", typeof(DoomscrollMinigame))
                .GetComponent<DoomscrollMinigame>();
            game.NomeMinigame = "Doomscroll";
            game.TempoDuracao = config.duration;
            UiBuild.Set(game, "config", config);
            UiBuild.Set(game, "symbol", symbol);
            UiBuild.Set(game, "missFlash", flash);

            EditorSceneManager.SaveScene(scene, FlowPaths.DoomScene);
            Debug.Log($"[Minigames] Criada: {FlowPaths.DoomScene}. Agora: 'Registrar cenas na Scene List'.");
        }

        private static Image Picture(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, position, size), sprite, Color.white);
            image.preserveAspect = true;
            return image;
        }
    }
}
