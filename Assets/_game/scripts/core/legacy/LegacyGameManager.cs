using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // LEGACY: the orchestrator of the B02/B12 rules (three bars, daily decay, study debt, exhaustion),
    // revoked by mechanics v0.1. No scene of the game uses it; kept so that code is not lost.
    [DefaultExecutionOrder(-100)]
    public class LegacyGameManager : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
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
        // Exposed for reading. Mutate only through the methods below.
        public GameState State => rules?.State;

        private void Awake()
        {
            if (config == null)
            {
                Debug.LogError("LegacyGameManager has no GameConfig assigned.", this);
                return;
            }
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
