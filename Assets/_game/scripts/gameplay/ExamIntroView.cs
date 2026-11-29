using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AmanhaEuEstudo.Gameplay
{
    // The day of the exam (storyboard frame 62). Ends by itself, or with a click or the space bar.
    public class ExamIntroView : MonoBehaviour
    {
        // A click that brought the player here must not skip the screen.
        private const float SkipDelay = 0.4f;

        [SerializeField] private TMP_Text title;

        private Action onDone;
        private float duration;
        private float elapsed;

        public void Show(string text, float seconds, Action done)
        {
            title.text = text;
            duration = seconds;
            elapsed = 0f;
            onDone = done;
        }

        private void Update()
        {
            if (onDone == null) return;
            elapsed += Time.unscaledDeltaTime;
            if (elapsed < duration && !(elapsed >= SkipDelay && SkipPressed())) return;
            var done = onDone;
            onDone = null;
            done();
        }

        private static bool SkipPressed()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            return (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        }
    }
}
