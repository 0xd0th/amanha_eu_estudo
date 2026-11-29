using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // Orchestrator. Knows nothing about HUD, minigames or combat: they subscribe to the events.
    // Instance is set in Awake (execution order -100) so other scripts can use it in OnEnable/Start.
    //
    // Rules in use: with a GameConfig assigned, the legacy rules (legacy/GameManager.Legacy.cs);
    // otherwise mechanics v0.1 (MatchRules, event order documented there) with the data of CoreData.
    [DefaultExecutionOrder(-100)]
    public partial class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Tooltip("Off on the persistent GameRoot: the game flow decides when a game starts or is loaded.")]
        [SerializeField] private bool startOnStart = true;
        [Tooltip("Data of the v0.1 rules. Empty = the core_data asset in Resources.")]
        [SerializeField] private CoreData coreData;

        private MatchRules match;
        private bool gameStarted;

        // Shared by both rule sets.
        public event Action<int> OnDayStarted;
        public event Action OnFinalDayReached;
        public event Action OnGameRestarted;

        // Mechanics v0.1.
        public event Action<Meter, int, int> OnMeterChanged;
        public event Action<DecisionRecord> OnDecisionResolved;
        public event Action<Meter, MeterSide> OnImbalance;
        public event Action<DayStage> OnStageChanged;

        public BalanceRules Balance => match?.Balance;
        public CatalogData Catalog => match?.Catalog;
        // Exposed for reading (HUD, save system). Mutate only through the methods below.
        public MatchState Match => match?.State;
        public EventDefinition CurrentEvent => match?.CurrentEvent;

        // Domain reload is disabled in this project: statics must be cleared on every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("More than one GameManager in the scene; destroying the extra one.", this);
                Destroy(this);
                return;
            }
            bool ready = UsesLegacyRules
                ? SetupLegacy()
                : Setup(coreData != null ? coreData : Resources.Load<CoreData>(CoreData.ResourceName));
            if (ready) Instance = this;
        }

        // Builds the v0.1 rules once. Called by Awake; tests call it directly.
        public bool Setup(CoreData data)
        {
            if (UsesLegacyRules || match != null) return false;
            if (data == null || !data.IsComplete)
            {
                Debug.LogError("GameManager has no core data: run 'Tools > Amanhã eu estudo > Fase 3 > " +
                    "1 - Criar dados do Core v2'.", this);
                return false;
            }
            var errors = CatalogValidator.Validate(data.catalog.data, data.balance.rules);
            if (errors.Count > 0)
            {
                Debug.LogError($"Invalid event catalog:\n{string.Join("\n", errors)}", data.catalog);
                return false;
            }

            match = new MatchRules(data.balance.rules, data.catalog.data);
            match.OnMeterChanged += (m, o, n) => OnMeterChanged?.Invoke(m, o, n);
            match.OnDecisionResolved += r => OnDecisionResolved?.Invoke(r);
            match.OnImbalance += (m, s) => OnImbalance?.Invoke(m, s);
            match.OnDayStarted += d => OnDayStarted?.Invoke(d);
            match.OnStageChanged += s => OnStageChanged?.Invoke(s);
            match.OnFinalDayReached += () => OnFinalDayReached?.Invoke();
            match.OnGameRestarted += () => OnGameRestarted?.Invoke();
            return true;
        }

        // Runs before other scripts' Start (execution order -100). Listeners must subscribe in OnEnable
        // to receive the initial events; objects created later should read the state when they spawn.
        private void Start()
        {
            if (startOnStart && !gameStarted) StartNewGame();
        }

        // First call starts the game; later calls restart it (OnGameRestarted fires first).
        public void StartNewGame()
        {
            if (UsesLegacyRules)
            {
                StartLegacyGame();
                return;
            }
            if (match == null) return;
            bool restart = gameStarted;
            gameStarted = true;
            if (restart) match.Restart();
            else match.StartGame();
        }

        public void RestartGame()
        {
            if (UsesLegacyRules)
            {
                if (rules == null) return;
                gameStarted = true;
                rules.Restart();
                return;
            }
            if (match == null) return;
            gameStarted = true;
            match.Restart();
        }

        // Resumes a saved match without reapplying anything.
        public bool LoadGame(MatchState saved)
        {
            if (match == null || !match.Load(saved)) return false;
            gameStarted = true;
            return true;
        }

        public List<AlternativeDefinition> GetAvailableAlternatives()
        {
            return match != null ? match.GetAvailableAlternatives() : new List<AlternativeDefinition>();
        }

        public bool ApplyDecision(string eventId, string alternativeId, MinigameOutcome outcome = default)
        {
            return match != null && match.ApplyDecision(eventId, alternativeId, outcome);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
