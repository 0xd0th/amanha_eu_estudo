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
    // storyboard look, one score from 0 to 1, GameManager.ApplyChoice and the result screens.
    public class MinigameBridge : MonoBehaviour
    {
        private GameFlowController flow;
        private MinigameCatalog catalog;
        private MinigameInfo info;
        private MinigameBase game;
        private QuizManager quiz;
        private MinigameSkin skin;
        private MinigameOverlays screens;
        private RedZoneRule redZone;
        private bool completed;
        private bool failed;

        // Called right after the scene loads, before the Start of its scripts.
        public static void TryAttach(Scene scene, GameRoot root)
        {
            var flow = root.Flow;
            if (!flow.TryGetPendingMinigame(scene.name, out var choice)) return;
            var host = new GameObject("MinigameBridge");
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<MinigameBridge>().Init(flow, scene, choice);
        }

        private void Init(GameFlowController newFlow, Scene scene, ChoiceData choice)
        {
            flow = newFlow;
            catalog = flow.Minigames;
            info = catalog.InfoFor(scene.name);
            game = SceneSearch.First<MinigameBase>(scene);
            quiz = SceneSearch.First<QuizManager>(scene);
            if (game == null && quiz == null)
            {
                Debug.LogError($"No minigame found in {scene.name}; going back home.", this);
                StartCoroutine(AbortWhenReady());
                return;
            }

            if (game != null)
            {
                game.OnMinigameCompleted += HandleResult;
                // Hook: minigames that read Dificuldade get the harder version.
                if (flow.Manager.IsMaxDifficultyForced(choice)) game.Dificuldade = catalog.maxDifficultyLevel;
            }
            else
            {
                quiz.OnQuizCompleted += HandleQuizResult;
            }

            if (info != null) Present(scene);
            screens = Instantiate(catalog.overlayPrefab, transform).GetComponent<MinigameOverlays>();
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
            if (game != null) game.OnMinigameCompleted -= HandleResult;
            if (quiz != null) quiz.OnQuizCompleted -= HandleQuizResult;
        }

        private void Update()
        {
            if (redZone == null || completed || skin == null || skin.Slider == null) return;
            if (!redZone.Update(skin.Slider.value)) return;
            failed = true;
            game.FinalizarMinigame();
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

            if (info.failsInRed && game != null) redZone = new RedZoneRule(info.redThreshold);
        }

        // The script keeps running the game; only the widgets it writes to are replaced.
        private void ApplySkin(Scene scene)
        {
            var sceneCanvases = SceneSearch.All<Canvas>(scene);
            var instance = Instantiate(info.skinPrefab);
            SceneManager.MoveGameObjectToScene(instance, scene);
            skin = instance.GetComponent<MinigameSkin>();

            switch (game)
            {
                case MinigameAula lesson:
                    lesson.textoInstrucao = null;
                    lesson.textoTempo = skin.TimeText;
                    lesson.textoScore = skin.ScoreText;
                    lesson.barraFoco = skin.Slider;
                    break;
                case MinigameAcademia gym:
                    gym.textoInstrucao = null;
                    gym.textoTempo = skin.TimeText;
                    gym.textoScore = skin.ScoreText;
                    gym.sliderProgresso = skin.Slider;
                    break;
                default:
                    Debug.LogWarning($"No skin wiring for {scene.name}; keeping the original screen.", this);
                    Destroy(instance);
                    skin = null;
                    return;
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
            if (info != null && info.gym != null)
            {
                int machine = -1;
                screens.Gym.Show(info.gym, flow.PlayerName, picked => machine = picked);
                yield return new WaitUntil(() => machine >= 0);
                if (skin != null && machine < info.gym.machines.Length)
                    skin.ShowMachine(info.gym.machines[machine].tube, info);
            }

            if (info != null && !string.IsNullOrEmpty(info.firstLine))
            {
                screens.Instruction.Show(info);
                if (info.sceneWaitsDuringInstruction) Time.timeScale = 1f;
                // The countdown stops while the pause or a question is open.
                for (float elapsed = 0f; elapsed < info.instructionDuration;)
                {
                    yield return null;
                    if (!flow.IsBlocked) elapsed += Time.unscaledDeltaTime;
                }
                screens.Instruction.Hide();
            }
            yield return new WaitUntil(() => !flow.IsBlocked);
            Time.timeScale = 1f;
        }

        private void HandleResult(MinigameResult result)
        {
            Complete(result.NormalizedScore);
        }

        private void HandleQuizResult(int hits, int total)
        {
            Complete(ScoreMath.Ratio(hits, total));
        }

        // Only the first score counts (ending the exercise early makes the script finish twice).
        private void Complete(float score)
        {
            if (completed) return;
            completed = true;
            StartCoroutine(Resolve(failed ? 0f : ScoreMath.Clamp(score)));
        }

        private IEnumerator Resolve(float score)
        {
            yield return new WaitForSecondsRealtime(catalog.resultDelay);
            yield return new WaitUntil(() => !flow.IsBlocked);

            var report = flow.ResolveMinigame(score);
            if (report == null)
            {
                flow.FinishMinigame();
                yield break;
            }
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

            var doom = catalog.doomscroll;
            if (report.ExhaustionScreen && doom != null && doom.resultVariants.Length > 0)
            {
                bool seen = false;
                var variant = doom.resultVariants[MinigameRoutes.Rotation(report.Day, doom.resultVariants.Length)];
                screens.Doom.Show(doom, variant, () => seen = true);
                yield return new WaitUntil(() => seen);
                screens.Doom.Hide();
            }

            screens.Result.Show(catalog, report, flow.Manager.Config, flow.FinishMinigame);
        }
    }
}
