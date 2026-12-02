using System.Collections;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class DialoguePanelAnimation : MonoBehaviour
    {
        [SerializeField, Min(0)] private float duration = 0.18f;
        [SerializeField, Min(0)] private float distance = 18f;
        private Coroutine animationRoutine;
        private CanvasGroup group;
        private RectTransform rect;
        private Vector2 restingPosition;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            rect = (RectTransform)transform;
            restingPosition = rect.anchoredPosition;
        }
        public void Play()
        {
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            if (duration <= 0) { Restore(); return; }
            animationRoutine = StartCoroutine(Animate());
        }
        private IEnumerator Animate()
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                float progress = Mathf.SmoothStep(0, 1, elapsed / duration);
                group.alpha = progress;
                rect.anchoredPosition = restingPosition + Vector2.down * (distance * (1 - progress));
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            Restore();
            animationRoutine = null;
        }
        private void Restore()
        {
            if (group != null) group.alpha = 1;
            if (rect != null) rect.anchoredPosition = restingPosition;
        }
        private void OnDisable()
        {
            if (animationRoutine != null) StopCoroutine(animationRoutine);
            animationRoutine = null;
            Restore();
        }
    }
}
