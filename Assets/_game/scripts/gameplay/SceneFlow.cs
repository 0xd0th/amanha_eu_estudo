using System;
using System.Collections;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Loads scenes by name (Single mode) with a fade.
    public class SceneFlow : MonoBehaviour
    {
        [SerializeField] private FlowConfig config;
        [SerializeField] private CanvasGroup fade;

        public bool IsLoading { get; private set; }

        public bool Load(string sceneName)
        {
            if (IsLoading) return false;
            if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"Scene '{sceneName}' is not in the Scene List.", this);
                return false;
            }
            StartCoroutine(Run(sceneName));
            return true;
        }

        // Change the current turn under black even when no scene needs to load.
        public bool Transition(Action atBlack)
        {
            if (IsLoading) return false;
            StartCoroutine(TransitionRoutine(atBlack));
            return true;
        }
        private IEnumerator TransitionRoutine(Action atBlack)
        {
            IsLoading=true;
            fade.blocksRaycasts=true;
            yield return Fade(1f,config.activityFadeDuration);
            atBlack?.Invoke();
            // Let the refreshed UI settle before revealing the next turn.
            yield return null;
            yield return Fade(0f,config.activityFadeDuration);
            fade.blocksRaycasts=false;
            IsLoading=false;
        }

        private IEnumerator Run(string sceneName)
        {
            IsLoading = true;
            fade.blocksRaycasts = true;
            yield return Fade(1f);
            Time.timeScale = 1f;
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            // The new scene is ready from here on, even while the screen is still fading in.
            IsLoading = false;
            yield return Fade(0f);
            fade.blocksRaycasts = false;
        }

        private IEnumerator Fade(float target) => Fade(target,config.fadeDuration);

        private IEnumerator Fade(float target,float duration)
        {
            float start = fade.alpha;
            duration = Mathf.Max(0,duration);
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }
            fade.alpha = target;
        }
    }
}
