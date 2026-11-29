using System.Collections;
using TMPro;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // Full screen "Dia X — Período" card; blocks clicks while visible.
    public class PeriodCardView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private TMP_Text label;

        public bool IsOpen => gameObject.activeSelf;

        public void Show(string text, float holdDuration, float fadeDuration)
        {
            label.text = text;
            group.alpha = 1f;
            gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(Run(holdDuration, fadeDuration));
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private IEnumerator Run(float holdDuration, float fadeDuration)
        {
            yield return new WaitForSecondsRealtime(holdDuration);
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                group.alpha = 1f - elapsed / fadeDuration;
                yield return null;
            }
            Hide();
        }
    }
}
