using System;
using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Orchestrates the match: new game / continue, stages, minigames, saving, pause and match end.
    // Rules stay in the Core; this class only decides when to call them and which screen comes next.
    // The save file changes only when the player confirms "salvar?".
    [DefaultExecutionOrder(-50)]
    public class GameFlowController : MonoBehaviour
    {
        [SerializeField] private GameManager manager;
        [SerializeField] private SceneFlow sceneFlow;
        [SerializeField] private FlowOverlays overlays;
        [SerializeField] private FlowConfig config;
        [SerializeField] private FlowTexts texts;
        [SerializeField] private MinigameCatalog minigames;

        private readonly MatchSession session = new MatchSession();
        private readonly PlayerProfile profile = new PlayerProfile();
        private readonly ExamGate exam = new ExamGate();
        private MatchSaveStore store;
        private BossConfig boss;
        private bool introOpen;
        private bool skipOpeningOnce;
        private bool periodCardShown;
        private int cardDay;
        private DayStage cardStage;
        private PendingMinigame pending;
        private string minigameScene;
        private bool resolving;
        private Action deferredEnd;
        private float timeScaleBeforePause = 1f;
        private bool presentationOpen;
        private bool tutorialPending, tutorialOpen;
        private bool choosingAtCollege;
        private NarrativePanel narrative;
        private string minigameConsequence;
        public PresentationProgress Presentation { get; private set; } = new PresentationProgress();
        public event Action PresentationEnded;
        public NarrativePanel Narrative
        {
            get
            {
                if (narrative == null)
                {
                    narrative = NarrativePanel.Create(transform);
                }
                return narrative;
            }
        }
        public bool TryBeginPresentation()
        {
            if (!HasSession || IsBlocked) return false;
            presentationOpen = true;
            return true;
        }
        public void EndPresentation()
        {
            if (!presentationOpen) return;
            presentationOpen = false;
            PresentationEnded?.Invoke();
        }
        public void CapturePresentation()
        {
            if (HasSession) session.Capture(profile.Name, CatalogId, manager.Match, Presentation);
        }
        public string FormatNarrative(string text)
        {
            string value = PlayerNameText.Apply(text, PlayerName);
            foreach (var character in manager.Catalog.characters ?? new CharacterDefinition[0])
                if (character != null && !string.IsNullOrEmpty(character.code))
                    value = value.Replace("{" + character.code + "}", character.name ?? character.code);
            return value;
        }
        public string NarrativeSpeaker(string speaker)
        {
            if (speaker == PlayerNameText.Token) return PlayerName;
            foreach (var character in manager.Catalog.characters ?? new CharacterDefinition[0])
                if (character != null && character.code == speaker) return character.name ?? speaker;
            return FormatNarrative(speaker);
        }
        private void ShowConsequence(string text, Action next)
        {
            if (string.IsNullOrWhiteSpace(text)) { next(); return; }
            presentationOpen = true;
            Narrative.Show("consequência", FormatNarrative(text));
            Narrative.AddButton("continuar", () => next());
        }
        private void FinishDirectDecision()
        {
            var end = deferredEnd;
            deferredEnd = null;
            if (end != null)
            {
                Narrative.Hide();EndPresentation();end();
            }
            else if (SceneManager.GetActiveScene().name == config.collegeScene)
            {
                Narrative.Hide();EndPresentation();GoHome();
            }
            else sceneFlow.Transition(() =>
            {
                Narrative.Hide();
                EndPresentation();
            });
        }


        public GameManager Manager => manager;
        public FlowTexts Texts => texts;
        public MinigameCatalog Minigames => minigames;
        public bool HasPendingMinigame => pending != null;
        public bool HasSession => session.IsActive;
        public string PlayerName => profile.Name;
        public bool IsDialogOpen => overlays.Confirm.IsOpen;
        // True while the player must not act on the screen below.
        public bool IsBlocked => sceneFlow.IsLoading || overlays.IsBlocking || introOpen || presentationOpen || tutorialOpen;
        // Null until the Phase 6 data is built.
        public BossConfig Boss => boss != null ? boss : boss = Resources.Load<BossConfig>(BossConfig.ResourceName);
        public bool IsExamRunning => exam.IsRunning;
        public BattleOutcome ExamResult => exam.Result;
        public bool HasValidSave => Store.TryLoad(manager.Balance, out _);

        private MatchSaveStore Store =>
            store ?? (store = new MatchSaveStore(
                Path.Combine(Application.persistentDataPath, config.saveFileName)));

        private string CatalogId => manager.Catalog?.catalogId;

        private void OnEnable()
        {
            manager.OnStageChanged += HandleStageChanged;
            manager.OnImbalance += HandleImbalance;
            manager.OnFinalDayReached += HandleFinalDayReached;
        }

        private void OnDisable()
        {
            if (manager == null) return;
            manager.OnStageChanged -= HandleStageChanged;
            manager.OnImbalance -= HandleImbalance;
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

        // The only place a new match starts (title screen, INICIAR). The save file is not touched.
        public void StartNewGame(string rawName)
        {
            store=null;
            BeginSession(rawName);
        }

        // Editor shortcut: the hub opened directly, without a match.
        public void EnsureSession()
        {
            if (!session.IsActive) BeginSession(null);
        }

        private void BeginSession(string rawName)
        {
            profile.SetName(rawName, texts.defaultPlayerName, config.playerNameMaxLength);
            ResetScreens();
            session.Begin();
            manager.StartNewGame();
            tutorialPending = true;
        }

        // Explicit development entry point. Neutral history permits jumping to a real catalog event.
        public bool BeginDebugSession(int day,DayStage stage,bool startExam=false,bool includeTutorial=false)
        {
            if(!Application.isEditor&&!Debug.isDebugBuild)return false;
            StopAllCoroutines();
            store=new MatchSaveStore(Path.Combine(Application.persistentDataPath,"debug_"+config.saveFileName));
            BeginSession("DEBUG");
            tutorialPending=includeTutorial;
            var tutorial=Resources.Load<TutorialDefinition>("opening_tutorial");
            if(tutorial!=null)
                foreach(var section in tutorial.sections??Array.Empty<TutorialSection>())
                    if(section!=null)Presentation.CompleteTutorial(section.id);
            foreach(var ev in manager.Catalog.events)Presentation.CompleteContext(ev.id);
            var state=manager.Match.Clone();
            state.day=Mathf.Clamp(day,1,manager.Balance.totalDays);state.stage=stage;
            state.phase=startExam?MatchPhase.PreparationFinished:MatchPhase.Playing;
            if(startExam){state.day=manager.Balance.totalDays;state.stage=DayStage.Night;}
            state.history.Clear();
            foreach(var slot in manager.Balance.Schedule())
            {
                if(!startExam && slot.day==state.day && slot.stage==state.stage)break;
                var ev=manager.Catalog.EventAt(slot.day,slot.stage);
                if(ev==null||ev.alternatives.Length==0)return false;
                state.history.Add(new DecisionRecord {day=slot.day,stage=slot.stage,eventId=ev.id,
                    alternativeId=ev.alternatives[0].id,stateBefore=state.Values,stateAfter=state.Values,rawAfter=state.Values});
            }
            return manager.LoadGame(state);
        }

        // CONTINUAR: loads the save and goes straight to the hub of the saved stage.
        public bool ContinueGame()
        {
            store=null;
            if (!Store.TryLoad(manager.Balance, out var data)) return false;
            profile.SetName(data.playerName, texts.defaultPlayerName, config.playerNameMaxLength);
            ResetScreens();
            Presentation = (data.presentation ?? new PresentationProgress()).Clone();
            session.Begin();
            if (!manager.LoadGame(data.state))
            {
                session.End();
                return false;
            }
            // A finished preparation goes straight to the exam, started by OnFinalDayReached.
            if (!exam.IsRunning) GoHome();
            return true;
        }

        public bool NeedsTutorial => tutorialPending && TutorialRule.AppliesTo(manager.Match);

        // Tutorial from esqueleto-jogo: consumed only by its scene, never by Continue.
        public bool ConsumeTutorial()
        {
            bool show = tutorialPending && TutorialRule.AppliesTo(manager.Match);
            tutorialPending = false;
            return show;
        }
        public bool BeginTutorial()
        {
            if (!HasSession || IsBlocked) return false;
            tutorialOpen = true;
            return true;
        }
        public void EndTutorial()
        {
            tutorialOpen = false;
            PresentationEnded?.Invoke();
        }

        public void GoHome()
        {
            sceneFlow.Load(NeedsTutorial ? config.tutorialScene : config.homeScene);
        }

        // Leftovers of a previous match: pause, time scale, overlays and pending minigame.
        private void ResetScreens()
        {
            overlays.CloseAll();
            if (narrative != null) narrative.Hide();
            presentationOpen = false;
            Presentation = new PresentationProgress();
            SessionReset.Apply();
            // Static in the pause script: without this the next Esc would "resume" a closed pause.
            PauseManager.isPaused = false;
            periodCardShown = false;
            tutorialPending = false;
            tutorialOpen = false;
            introOpen = false;
            exam.Reset();
            ClearMinigame();
        }

        // ---------------------------------------------------------------- stages

        // A choice with a minigame opens its scene and is only applied with the result. The others are
        // applied directly. The event id comes from the screen, so a late click cannot hit the next one.
        public bool Choose(string eventId, string alternativeId)
        {
            if (!session.IsActive || IsBlocked || pending != null) return false;
            var current = manager.CurrentEvent;
            if (current == null || current.id != eventId) return false;
            var alternative = manager.GetAvailableAlternatives().Find(item => item.id == alternativeId);
            if (alternative == null) return false;
            SoundEffects.Play("choice");

            if (manager.Match.stage == DayStage.Morning && !choosingAtCollege)
                return sceneFlow.Load(config.collegeScene);

            if (!ActivityRoutes.TryGetScene(minigames != null ? minigames.activityRoutes : null,
                    alternative.minigame, out string scene))
            {
                if (alternative.minigame != MinigameKind.None)
                    Debug.LogWarning($"No scene for the {alternative.minigame} minigame: run 'Fase 3 > " +
                        "3 - Atualizar dados do fluxo'. Applying without it.", this);
                if (manager.Match.stage == DayStage.Night && !alternative.HasTag("sono"))
                {
                    presentationOpen = true;
                    NightVideoTransition.Play(transform, () =>
                    {
                        presentationOpen = false;
                        if (HasSession && manager.CurrentEvent?.id == eventId)
                            ApplyDirectDecision(eventId, alternativeId, alternative.consequence);
                    });
                    return true;
                }
                return ApplyDirectDecision(eventId, alternativeId, alternative.consequence);
            }

            if (!sceneFlow.Load(scene)) return false;
            pending = new PendingMinigame(eventId, alternativeId, alternative.minigame);
            minigameScene = scene;
            return true;
        }

        private bool ApplyDirectDecision(string eventId, string alternativeId, string consequence)
        {
            var report = new MinigameReport { Before = manager.Match.Values };
            resolving = true;
            bool applied;
            try { applied = manager.ApplyDecision(eventId, alternativeId); }
            finally { resolving = false; }
            if (applied)
            {
                report.After = manager.Match.Values;
                ShowActivityResult(report, consequence);
            }
            return applied;
        }

        private void ShowActivityResult(MinigameReport report,string consequence)
        {
            if(minigames==null||minigames.overlayPrefab==null)
            {ShowConsequence(consequence,FinishDirectDecision);return;}
            presentationOpen=true;
            var instance=Instantiate(minigames.overlayPrefab,transform);
            var screens=instance.GetComponent<MinigameOverlays>();
            if(screens==null)
            {Destroy(instance);presentationOpen=false;ShowConsequence(consequence,FinishDirectDecision);return;}
            screens.Initialize();
            screens.Result.Show(minigames,report,manager.Balance,()=>
            {
                Destroy(instance);
                if(string.IsNullOrWhiteSpace(consequence))
                {FinishDirectDecision();}
                else ShowConsequence(consequence,FinishDirectDecision);
            },showScore:false);
        }

        public bool ChooseCollegeActivity(string eventId, string alternativeId)
        {
            if (manager.Match == null || manager.Match.stage != DayStage.Morning) return false;
            choosingAtCollege = true;
            try { return Choose(eventId, alternativeId); }
            finally { choosingAtCollege = false; }
        }

        // Show only the day number at the start of each stage.
        public void ShowPeriodCard()
        {
            var state = manager.Match;
            if (state == null || !session.IsActive || state.phase != MatchPhase.Playing) return;
            if (overlays.MatchEnd.IsOpen || presentationOpen || tutorialOpen) return;
            if (periodCardShown && cardDay == state.day && cardStage == state.stage) return;
            periodCardShown = true;
            cardDay = state.day;
            cardStage = state.stage;
            overlays.PeriodCard.Show(
                string.Format(texts.periodCardFormat, state.day),
                config.periodCardDuration, config.periodCardFadeDuration);
        }

        private string StageName(DayStage stage)
        {
            int index = (int)stage;
            return texts.stageNames != null && index < texts.stageNames.Length
                ? texts.stageNames[index]
                : stage.ToString();
        }

        // Fires at the start, after a load and after each decision: the save points.
        private void HandleStageChanged(DayStage stage)
        {
            session.Capture(profile.Name, CatalogId, manager.Match, Presentation);
        }

        // ---------------------------------------------------------------- minigame

        public bool TryGetPendingMinigame(string sceneName, out PendingMinigame minigame)
        {
            minigame = session.IsActive && sceneName == minigameScene ? pending : null;
            return minigame != null;
        }

        // Applies the pending choice with the result. Null when there is nothing to apply.
        public MinigameReport ResolveMinigame(MinigameOutcome outcome, float score)
        {
            var choice = pending;
            if (!session.IsActive || choice == null) return null;
            pending = null;

            minigameConsequence = manager.CurrentEvent?.Find(choice.AlternativeId)?.consequence;
            var report = new MinigameReport { Score = score, Before = manager.Match.Values };
            // A defeat or the final day reached here waits for the result screen.
            resolving = true;
            bool applied = manager.ApplyDecision(choice.EventId, choice.AlternativeId, outcome);
            resolving = false;
            if (!applied) return null;

            report.After = manager.Match.Values;
            return report;
        }

        // CONTINUAR on the result screen.
        public void FinishMinigame()
        {
            if (presentationOpen) return;
            string text = minigameConsequence;
            minigameConsequence = null;
            ShowConsequence(text, FinishMinigameAfterMessage);
        }

        private void FinishMinigameAfterMessage()
        {
            Narrative.Hide();
            EndPresentation();
            SessionReset.Apply();
            minigameScene = null;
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
            pending = null;
            minigameConsequence = null;
            minigameScene = null;
            deferredEnd = null;
        }

        // ---------------------------------------------------------------- match end

        // Defeat: the match is over and the save file stays as it was.
        private void HandleImbalance(Meter meter, MeterSide side)
        {
            if (!session.IsActive) return;
            session.End();
            ShowEnd(texts.burnoutTitle, texts.ImbalanceMessage(meter, side), ReturnToMenu, gameOver:true);
        }

        // The preparation is over: the match goes on, and can still be saved, until the exam result.
        private void HandleFinalDayReached()
        {
            if (!session.IsActive) return;
            session.Capture(profile.Name, CatalogId, manager.Match, Presentation);
            if (Boss == null)
            {
                Debug.LogWarning("No exam data: run 'Tools > Amanhã eu estudo > Fase 6'.", this);
                ShowEnd(texts.finalDayTitle, string.Empty, () => RequestReturnToMenu());
                return;
            }
            // After a minigame the exam waits for the result screen.
            if (resolving) deferredEnd = StartExam;
            else StartExam();
        }

        // ---------------------------------------------------------------- exam

        // Frame 62 and then the exam scene, only once per match. The calendar is frozen: the finished
        // preparation accepts no decision.
        private void StartExam()
        {
            if (!exam.Start()) return;
            overlays.CloseAll();
            if (Boss.introPrefab == null)
            {
                LoadExam();
                return;
            }
            introOpen = true;
            var intro = Instantiate(Boss.introPrefab).GetComponent<ExamIntroView>();
            intro.Show(Boss.introTitle, Boss.introDuration, LoadExam);
        }

        private void LoadExam()
        {
            introOpen = false;
            // A scene may still be fading (loading a finished save): wait for it.
            StartCoroutine(LoadWhenFree(Boss.examScene, AbortExam));
        }

        private System.Collections.IEnumerator LoadWhenFree(string scene, Action failed)
        {
            yield return new WaitUntil(() => !sceneFlow.IsLoading);
            if (!sceneFlow.Load(scene)) failed();
        }

        // The single result of the exam: the match is over, the save is erased and the ending is shown.
        public void FinishExam(BattleOutcome outcome)
        {
            if (!session.IsActive || !exam.Publish(outcome)) return;
            Store.Delete();
            session.End();
            overlays.CloseAll();
            if (narrative != null) narrative.Hide();
            presentationOpen = false;
            Presentation = new PresentationProgress();
            SessionReset.Apply();
            string title = outcome.ToString();
            StartCoroutine(LoadWhenFree(Boss.endingScene,
                () => overlays.MatchEnd.Show(title, string.Empty, texts.backToMenu, ReturnToMenu)));
        }

        // The exam scene cannot be played: nothing is decided and the save is kept.
        public void AbortExam()
        {
            ReturnToMenu();
        }

        // "Jogar de novo" on the ending: a new match with the same name, straight to the hub.
        public void PlayAgain()
        {
            if (IsBlocked) return;
            BeginSession(profile.Name);
            GoHome();
        }

        // Provisional: the catalog in use has no event for the current stage.
        public void ShowCatalogEnd()
        {
            if (!session.IsActive || overlays.MatchEnd.IsOpen) return;
            ShowEnd(texts.noEventsTitle, texts.noEventsBody, () => RequestReturnToMenu());
        }

        private void ShowEnd(string title, string body, Action leave, bool gameOver = false)
        {
            Action show = () =>
            {
                overlays.CloseAll();
                overlays.MatchEnd.Show(title, body, texts.backToMenu, leave, gameOver);
            };
            if (resolving) deferredEnd = show;
            else show();
        }

        // ---------------------------------------------------------------- pause, save, quit

        public void OpenPause()
        {
            // Esc may open the pause over the tutorial, as its PAUSA page explains.
            if (!session.IsActive || sceneFlow.IsLoading || overlays.IsBlocking || introOpen || presentationOpen) return;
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
            if (scene == config.homeScene || scene == config.tutorialScene) return true;
            if (exam.IsRunning && scene == Boss.examScene) return true;
            return pending != null && scene == minigameScene && FindAnyObjectByType<PauseManager>() == null;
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
            if (!session.CanSave)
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
            if (Store.Write(session.GetSnapshot()))
            {
                leave();
                return;
            }
            // On the end screen the failed save must not close it.
            overlays.Confirm.Show(texts.saveFailed, texts.ok, onFailed, onCancel: onFailed);
        }

        private void ReturnToMenu()
        {
            if (sceneFlow.IsLoading) return;
            ResetScreens();
            session.End();
            store=null;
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
