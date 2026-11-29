using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // Orchestrator. Knows nothing about HUD, minigames or combat: they subscribe to the events.
    // Instance is set in Awake (execution order -100) so other scripts can use it in OnEnable/Start.
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private GameConfig config;
        [Tooltip("Off on the persistent GameRoot: the game flow decides when a game starts or is loaded.")]
        [SerializeField] private bool startOnStart = true;

        private GameRules rules;
        private bool gameStarted;

        public event Action<StatType, int, int> OnStatChanged;
        public event Action<int, int> OnStudyDebtChanged;
        public event Action<TimeOfDay> OnPeriodChanged;
        public event Action<int> OnDayStarted;
        public event Action<int> OnDayEnded;
        public event Action<StatType> OnBurnout;
        public event Action OnFinalDayReached;
        public event Action OnGameRestarted;

        public GameConfig Config => config;
        // Exposed for reading (HUD, save system). Mutate only through the methods below.
        public GameState State => rules?.State;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("More than one GameManager in the scene; destroying the extra one.", this);
                Destroy(this);
                return;
            }
            if (config == null)
            {
                Debug.LogError("GameManager has no GameConfig assigned.", this);
                return;
            }

            Instance = this;
            rules = new GameRules(config);
            rules.OnStatChanged += (s, o, n) => OnStatChanged?.Invoke(s, o, n);
            rules.OnStudyDebtChanged += (o, n) => OnStudyDebtChanged?.Invoke(o, n);
            rules.OnPeriodChanged += p => OnPeriodChanged?.Invoke(p);
            rules.OnDayStarted += d => OnDayStarted?.Invoke(d);
            rules.OnDayEnded += d => OnDayEnded?.Invoke(d);
            rules.OnBurnout += s => OnBurnout?.Invoke(s);
            rules.OnFinalDayReached += () => OnFinalDayReached?.Invoke();
            rules.OnGameRestarted += () => OnGameRestarted?.Invoke();
        }

        // Runs before other scripts' Start (execution order -100). Listeners must subscribe in OnEnable
        // to receive the initial events; objects created later should read State when they spawn.
        private void Start()
        {
            if (startOnStart && !gameStarted) StartNewGame();
        }

        // First call starts the game; later calls restart it (OnGameRestarted fires first).
        public void StartNewGame()
        {
            if (rules == null) return;
            if (gameStarted)
            {
                rules.Restart();
                return;
            }
            gameStarted = true;
            rules.StartGame();
        }

        // Resumes a saved game: same initial events as a new one, without OnGameRestarted.
        public bool LoadGame(GameState saved)
        {
            if (rules == null || !rules.Load(saved)) return false;
            gameStarted = true;
            return true;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public List<ChoiceData> GetAvailableChoices()
        {
            return rules != null ? rules.GetAvailableChoices() : new List<ChoiceData>();
        }

        // performanceMultiplier scales positive deltas only (see GameRules.ApplyChoice).
        public bool ApplyChoice(ChoiceData choice, float performanceMultiplier = 1f)
        {
            return rules != null && rules.ApplyChoice(choice, performanceMultiplier);
        }

        // Hook for the minigames: true when this choice must be played at maximum difficulty.
        public bool IsMaxDifficultyForced(ChoiceData choice)
        {
            return rules != null && rules.IsMaxDifficultyForced(choice);
        }

        public void RestartGame()
        {
            if (rules == null) return;
            gameStarted = true;
            rules.Restart();
        }
    }
}
