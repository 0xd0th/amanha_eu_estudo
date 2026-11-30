using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AmanhaEuEstudo.Gameplay
{
    // Plays one gym exercise on the gym screen: reads the keys, moves the bar and reports the end once.
    public class GymExercise : MinigameBase
    {
        private const float StatusFontSize = 32f;
        private static readonly Vector2 StatusSize = new Vector2(1400f, 60f);

        private GymExerciseRules rules;
        private GymExerciseTexts texts;
        private MinigameSkin skin;
        private bool running;
        private bool ended;

        public bool Completed => rules != null && rules.Completed;

        public void Setup(GymExerciseRules newRules, GymExerciseTexts newTexts, MinigameSkin newSkin)
        {
            rules = newRules;
            texts = newTexts;
            skin = newSkin;
            if (skin.TimeText != null)
            {
                skin.TimeText.rectTransform.sizeDelta = StatusSize;
                skin.TimeText.fontSize = StatusFontSize;
            }
            Render();
        }

        // Called by the bridge when the instruction ends.
        public override void IniciarMinigame()
        {
            running = rules != null && !ended;
        }

        public override void FinalizarMinigame()
        {
            if (ended || rules == null) return;
            ended = true;
            running = false;
            OnMinigameCompleted?.Invoke(new MinigameResult
            {
                NormalizedScore = rules.Score,
                Recompensa = Mathf.RoundToInt(rules.Score * 10),
            });
        }

        private void Update()
        {
            if (!running) return;
            // No time passes while paused, and the rules ignore the keys then.
            rules.Tick(Time.deltaTime, ReadKeys());
            Render();
            if (rules.Finished) FinalizarMinigame();
        }

        private static GymInput ReadKeys()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return default;
            return new GymInput
            {
                holdHeld = keyboard.spaceKey.isPressed,
                holdPressed = keyboard.spaceKey.wasPressedThisFrame,
                leftPressed = keyboard.aKey.wasPressedThisFrame,
                rightPressed = keyboard.dKey.wasPressedThisFrame,
            };
        }

        private void Render()
        {
            if (skin.Slider != null) skin.Slider.value = rules.Level;
            skin.ShowZone(rules.ZoneMin, rules.ZoneMax);
            if (skin.TimeText != null)
                skin.TimeText.text = string.Format(texts.status, Mathf.CeilToInt(rules.TimeLeft), rules.Progress,
                    rules.Target, rules.Mistakes);
        }
    }
}
