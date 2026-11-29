using System.Collections;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Doomscroll of frames 53-54, on the same contract as the other minigames (MinigameBase).
    public class DoomscrollMinigame : MinigameBase
    {
        [SerializeField] private DoomscrollConfig config;
        [SerializeField] private Image symbol;
        [SerializeField] private Image missFlash;

        private DoomscrollRules rules;
        private bool playing;

        private void Start()
        {
            IniciarMinigame();
        }

        public override void IniciarMinigame()
        {
            float window = Dificuldade >= config.hardDifficultyLevel ? config.hardWindow : config.window;
            TempoDuracao = config.duration;
            rules = new DoomscrollRules(config.duration, config.minGap, config.maxGap, window,
                config.maxConsecutiveMisses, () => Random.value);
            symbol.enabled = false;
            missFlash.enabled = false;
            playing = true;
        }

        private void Update()
        {
            // Frozen during the instruction and the pause.
            if (!playing || Time.timeScale == 0f) return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame) React(rules.Press());
            React(rules.Tick(Time.deltaTime));
            symbol.enabled = rules.SymbolVisible;
            if (rules.IsOver) FinalizarMinigame();
        }

        public override void FinalizarMinigame()
        {
            if (!playing) return;
            playing = false;
            symbol.enabled = false;
            float score = rules.Score;
            OnMinigameCompleted?.Invoke(new MinigameResult
            {
                NormalizedScore = score,
                Recompensa = 0,
            });
        }

        private void React(DoomscrollEvent happened)
        {
            switch (happened)
            {
                case DoomscrollEvent.SymbolShown:
                    var positions = config.symbolPositions;
                    if (positions != null && positions.Length > 0)
                        symbol.rectTransform.anchoredPosition = positions[Random.Range(0, positions.Length)];
                    break;
                case DoomscrollEvent.Miss:
                case DoomscrollEvent.Lost:
                    StopAllCoroutines();
                    StartCoroutine(Flash());
                    break;
            }
        }

        private IEnumerator Flash()
        {
            missFlash.color = config.missFlash;
            missFlash.enabled = true;
            yield return new WaitForSeconds(config.missFlashDuration);
            missFlash.enabled = false;
        }
    }
}
