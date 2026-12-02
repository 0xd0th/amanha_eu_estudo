using System.Collections;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Connects the minigame of the loaded scene to the game, without editing that scene: instruction,
    // storyboard look, one outcome, GameManager.ApplyDecision and the result screen.
    public class MinigameBridge : MonoBehaviour
    {
        private GameFlowController flow;
        private PendingMinigame pending;
        private MinigameCatalog catalog;
        private MinigameInfo info;
        private MinigameDriver driver;
        private MinigameSkin skin;
        private MinigameOverlays screens;
        private bool completed;

        // Called right after the scene loads, before the Start of its scripts.
        public static void TryAttach(Scene scene, GameRoot root)
        {
            var flow = root.Flow;
            if (!flow.TryGetPendingMinigame(scene.name, out var minigame)) return;
            var host = new GameObject("MinigameBridge");
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<MinigameBridge>().Init(flow, scene, minigame);
        }

        private void Init(GameFlowController newFlow, Scene scene, PendingMinigame minigame)
        {
            flow = newFlow;
            pending = minigame;
            catalog = flow.Minigames;
            info = catalog.InfoFor(scene.name);
            driver = MinigameDriver.Attach(scene, transform);
            try
            {
                if (driver == null || !driver.Initialize(flow, scene, pending))
                {
                    Debug.LogError($"No minigame driver in {scene.name}; returning home.", this);
                    StartCoroutine(AbortWhenReady());
                    return;
                }
            }
            catch (System.ArgumentException error)
            {
                Debug.LogError("Invalid minigame data: " + error.Message, this);
                StartCoroutine(AbortWhenReady());
                return;
            }
            driver.Completed += Complete;

            if (info != null) Present(scene);
            screens = Instantiate(catalog.overlayPrefab, transform).GetComponent<MinigameOverlays>();
            screens.Initialize();
            // Frozen until the intro screens end.
            Time.timeScale = 0f;
        }

        // The scene is still loading during Init: a new load would be ignored.
        private IEnumerator AbortWhenReady()
        {
            yield return new WaitUntil(() => !flow.IsBlocked);
            flow.AbortMinigame();
        }

        private void Start()
        {
            if (screens != null) StartCoroutine(Intro());
        }

        private void OnDestroy()
        {
            if(driver!=null)driver.Completed-=Complete;
        }

        private void Present(Scene scene)
        {
            if (info.scaleSceneCanvas)
            {
                foreach (var scaler in SceneSearch.All<CanvasScaler>(scene))
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = info.sceneCanvasResolution;
                    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                }
            }

            if (info.skinPrefab != null) ApplySkin(scene);

            if (info.hud != MinigameHud.None && catalog.hudPrefab != null)
            {
                var hud = Instantiate(catalog.hudPrefab);
                SceneManager.MoveGameObjectToScene(hud, scene);
                if (info.hud == MinigameHud.Bars) KeepOnlyBars(hud);
            }

        }

        // The script keeps running the game; only the widgets it writes to are replaced.
        private void ApplySkin(Scene scene)
        {
            var sceneCanvases = SceneSearch.All<Canvas>(scene);
            var instance = Instantiate(info.skinPrefab);
            SceneManager.MoveGameObjectToScene(instance, scene);
            skin = instance.GetComponent<MinigameSkin>();

            if (!driver.ApplySkin(skin))
            {
                Debug.LogWarning($"No skin wiring for {scene.name}; keeping its original canvas.",this);
                Destroy(instance);skin=null;return;
            }
            foreach (var canvas in sceneCanvases) canvas.enabled = false;
        }

        private static void KeepOnlyBars(GameObject hud)
        {
            foreach (Transform child in hud.transform)
                if (child.GetComponent<StatBarView>() == null) child.gameObject.SetActive(false);
        }

        private IEnumerator Intro()
        {
            yield return driver.Prepare();

            if (info != null && !string.IsNullOrEmpty(info.firstLine))
            {
                screens.Instruction.Show(info);
                if (info.sceneWaitsDuringInstruction && driver.RunsDuringInstruction) Time.timeScale = 1f;
                // The countdown stops while the pause or a question is open.
                for (float elapsed = 0f; elapsed < info.instructionDuration;)
                {
                    yield return null;
                    if (!flow.IsBlocked) elapsed += Time.unscaledDeltaTime;
                }
                screens.Instruction.Hide();
            }
            yield return new WaitUntil(() => !flow.IsBlocked);
            driver.BeginPlay();
            Time.timeScale = 1f;
        }

        // Only the first result counts (ending the exercise early makes the script finish twice).
        private void Complete(MinigameOutcome outcome, float score)
        {
            if (completed) return;
            completed = true;
            StartCoroutine(Resolve(outcome, ScoreMath.Clamp(score)));
        }

        private IEnumerator Resolve(MinigameOutcome outcome, float score)
        {
            yield return new WaitForSecondsRealtime(catalog.resultDelay);
            yield return new WaitUntil(() => !flow.IsBlocked);

            var report = flow.ResolveMinigame(outcome, score);
            if (report == null)
            {
                flow.FinishMinigame();
                yield break;
            }
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            screens.Result.Show(catalog, report, flow.Manager.Balance, flow.FinishMinigame);
        }
    }
}
