using System.Collections;
using System.IO;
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
        private MinigameBase game;
        private QuizManager quiz;
        private MinigameSkin skin;
        private MinigameOverlays screens;
        private RedZoneRule redZone;
        private bool completed;
        private bool failed;
        // The gym plays one exercise per machine instead of the scene script.
        private bool replacesGym;
        private MinigameInfo exerciseInfo;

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
            game = SceneSearch.First<MinigameBase>(scene);
            quiz = SceneSearch.First<QuizManager>(scene);
            if (game == null && quiz == null)
            {
                Debug.LogError($"No minigame found in {scene.name}; going back home.", this);
                StartCoroutine(AbortWhenReady());
                return;
            }

            if (game != null) game.OnMinigameCompleted += HandleResult;
            else quiz.OnQuizCompleted += HandleQuizResult;

            if (quiz != null && pending.Kind == MinigameKind.Lesson) DrawQuestions();

            if (info != null) Present(scene);
            screens = Instantiate(catalog.overlayPrefab, transform).GetComponent<MinigameOverlays>();
            // Frozen until the intro screens end.
            Time.timeScale = 0f;
        }

        // Questions not seen yet, handed over before the Start of the quiz. Without a full set in the bank
        // the scene keeps its own questions.
        private void DrawQuestions()
        {
            if (!flow.Manager.Balance.TryGetBonus(MinigameKind.Lesson, out var lesson)) return;
            var store = new QuizHistoryStore(
                Path.Combine(Application.persistentDataPath, QuizHistoryStore.FileName));
            var history = store.Load();
            var questions = QuizPicker.Pick(flow.Manager.Catalog?.questions, flow.Manager.Match.day,
                lesson.maxCorrectAnswers, history.seen);
            if (questions.Count < lesson.maxCorrectAnswers) return;

            quiz.UsarPerguntas(questions.ConvertAll(question => new QuizManager.PerguntaQuiz
            {
                enunciado = question.prompt,
                alternativas = question.options,
                respostaCorreta = question.correct,
            }));
            history.MarkSeen(questions);
            store.Save(history);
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
            if (exerciseInfo != null) Destroy(exerciseInfo);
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

            replacesGym = skin != null && info.gym != null && pending.Kind == MinigameKind.Gym
                          && game is MinigameAcademia;
            // Disabled before its Start: the scene script never runs.
            if (replacesGym) game.enabled = false;
            else if (info.failsInRed && game != null) redZone = new RedZoneRule(info.redThreshold);
        }

        // Swaps the scene script for the exercise of the chosen machine, with its own instruction.
        private GymExercise PrepareExercise(int machine)
        {
            var config = GymExercisesConfig.LoadOrDefault();
            var kind = (GymExerciseKind)Mathf.Clamp(machine, 0, (int)GymExerciseKind.Dumbbells);
            var rules = config.CreateRules(kind);
            var texts = config.TextsOf(kind);

            game.OnMinigameCompleted -= HandleResult;
            var exercise = gameObject.AddComponent<GymExercise>();
            exercise.Setup(rules, texts, skin);
            exercise.OnMinigameCompleted += HandleResult;
            game = exercise;
            skin.ShowSpaceHint(kind != GymExerciseKind.Treadmill);

            exerciseInfo = Instantiate(info);
            exerciseInfo.firstLine = string.Format(texts.firstLine, rules.Target, rules.MistakeLimit);
            exerciseInfo.secondLine = string.Format(texts.secondLine, rules.Target, rules.MistakeLimit);
            exerciseInfo.instructionDuration = config.instructionDuration;
            // The exercise only starts after the instruction.
            exerciseInfo.sceneWaitsDuringInstruction = false;
            if (kind == GymExerciseKind.Treadmill)
            {
                exerciseInfo.arrow = exerciseInfo.key = null;
                exerciseInfo.arrowSlot = exerciseInfo.keySlot = default;
            }
            return exercise;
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
            var shown = info;
            GymExercise exercise = null;
            if (info != null && info.gym != null)
            {
                int machine = -1;
                screens.Gym.Show(info.gym, flow.PlayerName, picked => machine = picked);
                yield return new WaitUntil(() => machine >= 0);
                if (skin != null && machine < info.gym.machines.Length)
                    skin.ShowMachine(info.gym.machines[machine].tube, info);
                if (replacesGym)
                {
                    exercise = PrepareExercise(machine);
                    shown = exerciseInfo;
                }
            }

            if (shown != null && !string.IsNullOrEmpty(shown.firstLine))
            {
                screens.Instruction.Show(shown);
                if (shown.sceneWaitsDuringInstruction) Time.timeScale = 1f;
                // The countdown stops while the pause or a question is open.
                for (float elapsed = 0f; elapsed < shown.instructionDuration;)
                {
                    yield return null;
                    if (!flow.IsBlocked) elapsed += Time.unscaledDeltaTime;
                }
                screens.Instruction.Hide();
            }
            yield return new WaitUntil(() => !flow.IsBlocked);
            Time.timeScale = 1f;
            if (exercise != null) exercise.IniciarMinigame();
        }

        private void HandleResult(MinigameResult result)
        {
            float score = failed ? 0f : ScoreMath.Clamp(result.NormalizedScore);
            // Only the gym turns a finished exercise into an outcome; a lesson needs quiz answers.
            var outcome = MinigameOutcome.None;
            if (game is GymExercise exercise) outcome = MinigameOutcome.Gym(exercise.Completed);
            else if (pending.Kind == MinigameKind.Gym)
                outcome = MinigameOutcome.Gym(WorkoutRule.IsCompleted(redZone != null,
                    redZone != null && redZone.Armed, failed));
            Complete(outcome, score);
        }

        private void HandleQuizResult(int hits, int total)
        {
            var outcome = pending.Kind == MinigameKind.Lesson
                ? MinigameOutcome.Lesson(hits)
                : MinigameOutcome.None;
            Complete(outcome, ScoreMath.Ratio(hits, total));
        }

        // Only the first result counts (ending the exercise early makes the script finish twice).
        private void Complete(MinigameOutcome outcome, float score)
        {
            if (completed) return;
            completed = true;
            StartCoroutine(Resolve(outcome, score));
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
