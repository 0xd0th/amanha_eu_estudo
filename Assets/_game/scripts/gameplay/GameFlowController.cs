using System;
using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Orchestrates the match: new game / continue, periods, saving, pause and match end.
    // Rules stay in the Core; this class only decides when to call them and which screen comes next.
    [DefaultExecutionOrder(-50)]
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private GameManager manager;
        [SerializeField] private SceneFlow sceneFlow;
        [SerializeField] private FlowOverlays overlays;
        [SerializeField] private FlowConfig config;
        [SerializeField] private FlowTexts texts;
        [SerializeField] private MinigameCatalog minigames;

        private readonly GameSession session = new GameSession();
        private readonly PlayerProfile profile = new PlayerProfile();
        private SaveStore store;
        private bool skipOpeningOnce;
        private bool periodCardShown;
        private int cardDay;
        private TimeOfDay cardPeriod;
        private ChoiceData pendingChoice;
        private string pendingScene;
        private bool resolving;
        private Action deferredEnd;
        private float timeScaleBeforePause = 1f;

        public GameManager Manager => manager;
        public FlowTexts Texts => texts;
        // Null until the Phase 2 data is built: every choice is then applied directly.
        public MinigameCatalog Minigames => minigames;
        public bool HasPendingMinigame => pendingChoice != null;
        public bool HasSession => session.IsActive;
        public string PlayerName => profile.Name;
        public bool IsDialogOpen => overlays.Confirm.IsOpen;
        // True while the player must not act on the screen below.
        public bool IsBlocked => sceneFlow.IsLoading || overlays.IsBlocking;
        public bool HasValidSave => Store.TryLoad(manager.Config, out _);

        private SaveStore Store =>
            store ?? (store = new SaveStore(Path.Combine(Application.persistentDataPath, config.saveFileName)));

        private void OnEnable()
        {
            manager.OnPeriodChanged += HandlePeriodChanged;
            manager.OnBurnout += HandleBurnout;
            manager.OnFinalDayReached += HandleFinalDayReached;
        }

        private void OnDisable()
        {
            if (manager == null) return;
            manager.OnPeriodChanged -= HandlePeriodChanged;
            manager.OnBurnout -= HandleBurnout;
            manager.OnFinalDayReached -= HandleFinalDayReached;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame || sceneFlow.IsLoading) return;

            if (overlays.Confirm.IsOpen) overlays.Confirm.Cancel();
            else if (overlays.Pause.IsOpen) ClosePause();
            else OpenPause();
        }

        // ---------------------------------------------------------------- start

        // The only place a new match starts (title screen, INICIAR). Erases the previous save.
        public void StartNewGame(string rawName)
        {
            Store.Delete();
            BeginSession(rawName);
        }

        // Editor shortcut: the hub opened directly, without a match. Keeps the save file.
        public void EnsureSession()
        {
            if (!session.IsActive) BeginSession(null);
        }

        private void BeginSession(string rawName)
        {
            profile.SetName(rawName, texts.defaultPlayerName, config.playerNameMaxLength);
            periodCardShown = false;
            ClearMinigame();
            session.Begin();
            manager.StartNewGame();
        }

        // NOVO JOGO over an existing save needs a confirmation.
        public void AskOverwrite(Action onConfirmed)
        {
            overlays.Confirm.Show(texts.overwritePrompt, texts.yes, onConfirmed, texts.no);
        }

        // CONTINUAR: loads the save and goes straight to the hub of the saved period.
        public bool ContinueGame()
        {
            if (!Store.TryLoad(manager.Config, out var data)) return false;
            profile.SetName(data.playerName, texts.defaultPlayerName, config.playerNameMaxLength);
            periodCardShown = false;
            ClearMinigame();
            session.Begin();
            if (!manager.LoadGame(data.state))
            {
                session.End();
                return false;
            }
            GoHome();
            return true;
        }

        public void GoHome()
        {
            sceneFlow.Load(config.homeScene);
        }

        // ---------------------------------------------------------------- periods

        // A choice with a minigame opens its scene and is only applied with the score. The others are
        // applied directly, with the neutral performance multiplier.
        public bool Choose(ChoiceData choice)
        {
            if (!session.IsActive || IsBlocked || pendingChoice != null) return false;
            if (!manager.GetAvailableChoices().Contains(choice)) return false;
            if (!HasMinigame(choice, out var scene)) return manager.ApplyChoice(choice);

            if (!sceneFlow.Load(scene)) return false;
            pendingChoice = choice;
            pendingScene = scene;
            return true;
        }

        public bool HasMinigame(ChoiceData choice, out string scene)
        {
            scene = null;
            return minigames != null && choice != null
                && MinigameRoutes.TryGetScene(minigames.routes, choice.Id, manager.State.day, out scene);
        }

        // "Dia X — Período", once for each period.
        public void ShowPeriodCard()
        {
            var state = manager.State;
            if (state == null || !session.IsActive) return;
            if (periodCardShown && cardDay == state.day && cardPeriod == state.period) return;
            periodCardShown = true;
            cardDay = state.day;
            cardPeriod = state.period;
            overlays.PeriodCard.Show(
                string.Format(texts.periodCardFormat, state.day, DisplayNames.Of(state.period)),
                config.periodCardDuration, config.periodCardFadeDuration);
        }

        // Fires at the start, after a load and after each period advance: the only save points.
        private void HandlePeriodChanged(TimeOfDay period)
        {
            session.CapturePeriodStart(profile.Name, manager.State);
        }

        // ---------------------------------------------------------------- minigame

        public bool TryGetPendingMinigame(string sceneName, out ChoiceData choice)
        {
            choice = session.IsActive && sceneName == pendingScene ? pendingChoice : null;
            return choice != null;
        }

        // Applies the pending choice with the score. Null when there is nothing to apply.
        public MinigameReport ResolveMinigame(float score)
        {
            var choice = pendingChoice;
            if (!session.IsActive || choice == null) return null;
            pendingChoice = null;

            var report = new MinigameReport
            {
                Score = score,
                Day = manager.State.day,
                Before = (int[])manager.State.stats.Clone(),
            };
            // A burnout or the final day reached here waits for the result screen.
            resolving = true;
            bool applied = manager.ApplyChoice(choice, score);
            resolving = false;
            if (!applied) return null;

            report.After = (int[])manager.State.stats.Clone();
            report.ExhaustionScreen = choice.LowScoreCausesExhaustion && score < choice.LowScoreThreshold
                && manager.State.phase != GamePhase.GameOver;
            return report;
        }

        // CONTINUAR on the result screen.
        public void FinishMinigame()
        {
            Time.timeScale = 1f;
            pendingScene = null;
            var end = deferredEnd;
            deferredEnd = null;
            if (end != null) end();
            else GoHome();
        }

        // The scene cannot be played: nothing is applied.
        public void AbortMinigame()
        {
            ClearMinigame();
            GoHome();
        }

        private void ClearMinigame()
        {
            pendingChoice = null;
            pendingScene = null;
            deferredEnd = null;
        }

        // ---------------------------------------------------------------- match end

        private void HandleBurnout(StatType stat)
        {
            if (!session.IsActive) return;
            Store.Delete();
            ShowMatchEnd(texts.burnoutTitle, texts.burnoutBody);
        }

        // Provisional until the boss fight exists: the match is not over, so the save is kept.
        private void HandleFinalDayReached()
        {
            if (!session.IsActive) return;
            ShowMatchEnd(texts.finalDayTitle, string.Empty);
        }

        private void ShowMatchEnd(string title, string body)
        {
            session.End();
            Action show = () =>
            {
                overlays.CloseAll();
                overlays.MatchEnd.Show(title, body, texts.backToMenu, ReturnToMenu);
            };
            if (resolving) deferredEnd = show;
            else show();
        }

        // ---------------------------------------------------------------- pause, save, quit

        public void OpenPause()
        {
            if (!session.IsActive || IsBlocked) return;
            if (!CanPauseHere()) return;
            timeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
            overlays.Pause.Show(texts, () => RequestReturnToMenu(), ClosePause);
        }

        public void ClosePause()
        {
            overlays.Pause.Hide();
            // A minigame may have been frozen by its intro screens before the pause.
            Time.timeScale = timeScaleBeforePause;
        }

        // The hub, or a running minigame whose scene has no pause of its own.
        private bool CanPauseHere()
        {
            string scene = SceneManager.GetActiveScene().name;
            if (scene == config.homeScene) return true;
            return pendingChoice != null && scene == pendingScene && FindAnyObjectByType<PauseManager>() == null;
        }

        // VOLTAR AO MENU: asks "SALVAR O JOGO?" while a match is in progress.
        public void RequestReturnToMenu(Action onCancelled = null)
        {
            AskToSave(ReturnToMenu, onCancelled);
        }

        public void RequestQuit()
        {
            AskToSave(Quit, null);
        }

        // True once: the opening scene skips splash and video when we come back from a match.
        public bool ConsumeSkipOpening()
        {
            bool skip = skipOpeningOnce;
            skipOpeningOnce = false;
            return skip;
        }

        private void AskToSave(Action leave, Action onCancelled)
        {
            if (!session.IsActive)
            {
                leave();
                return;
            }
            overlays.Confirm.Show(texts.savePrompt,
                texts.yes, () => SaveAndLeave(leave, onCancelled),
                texts.no, leave,
                onCancelled);
        }

        // If the file cannot be written the player stays in the game.
        private void SaveAndLeave(Action leave, Action onFailed)
        {
            if (Store.Write(session.GetPeriodStart()))
            {
                leave();
                return;
            }
            overlays.Confirm.Show(texts.saveFailed, texts.ok, onFailed, onCancel: onFailed);
        }

        private void ReturnToMenu()
        {
            overlays.CloseAll();
            Time.timeScale = 1f;
            // Static in the pause script: without this the next Esc there would "resume" a closed pause.
            PauseManager.isPaused = false;
            ClearMinigame();
            session.End();
            skipOpeningOnce = true;
            sceneFlow.Load(config.menuScene);
        }

        private void Quit()
        {
            session.End();
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
