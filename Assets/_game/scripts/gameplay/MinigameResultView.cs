using System;
using System.Collections;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Score and the three bars moving from the old to the new values; CONTINUAR appears when they stop.
    public class MinigameResultView : MonoBehaviour
    {
        [SerializeField] private HudConfig hudConfig;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private StatBarView[] bars;
        [Tooltip("Same order as the bars.")]
        [SerializeField] private TMP_Text[] deltaTexts;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private float animationDelay;
        [SerializeField] private Color gainColor;
        [SerializeField] private Color lossColor;

        private Action onContinue;
        private int pending;
        private bool wired;

        public void Show(MinigameCatalog catalog, MinigameReport report, GameConfig gameConfig, Action continued)
        {
            if (!wired)
            {
                wired = true;
                continueButton.onClick.AddListener(HandleContinue);
            }
            onContinue = continued;
            scoreText.text = string.Format(catalog.scoreFormat, ScoreMath.Percent(report.Score));
            continueLabel.text = catalog.continueLabel;
            continueButton.gameObject.SetActive(false);
            gameObject.SetActive(true);

            for (int i = 0; i < bars.Length; i++)
            {
                var stat = bars[i].Stat;
                bars[i].Configure(hudConfig, stat, gameConfig.MinValue, gameConfig.MaxValue);
                bars[i].SetInstant(report.Before[(int)stat]);
                deltaTexts[i].text = string.Empty;
            }
            StartCoroutine(Animate(report));
        }

        private IEnumerator Animate(MinigameReport report)
        {
            yield return new WaitForSecondsRealtime(animationDelay);
            pending = bars.Length;
            for (int i = 0; i < bars.Length; i++)
            {
                int index = (int)bars[i].Stat;
                int delta = report.After[index] - report.Before[index];
                deltaTexts[i].text = delta > 0 ? "+" + delta : delta.ToString();
                deltaTexts[i].color = delta < 0 ? lossColor : gainColor;

                var bar = bars[i];
                Action done = null;
                done = () =>
                {
                    bar.OnFillAnimationCompleted -= done;
                    if (--pending == 0) continueButton.gameObject.SetActive(true);
                };
                bar.OnFillAnimationCompleted += done;
                bar.AnimateTo(report.After[index]);
            }
        }

        private void HandleContinue()
        {
            var next = onContinue;
            onContinue = null;
            next?.Invoke();
        }
    }
}
