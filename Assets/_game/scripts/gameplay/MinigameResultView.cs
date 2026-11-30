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
    // Score and the bars moving from the old to the new values; CONTINUAR appears when they stop.
    // No numbers on the meters: the movement of the bars is the feedback (mechanics v0.1).
    public class MinigameResultView : MonoBehaviour
    {
        [SerializeField] private HudConfig hudConfig;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private StatBarView[] bars;
        [Tooltip("Kept empty: the meter changes are not written as numbers.")]
        [SerializeField] private TMP_Text[] deltaTexts;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private float animationDelay;

        private Action onContinue;
        private int pending;
        private bool wired;

        public void Show(MinigameCatalog catalog, MinigameReport report, BalanceRules balance, Action continued)
        {
            if (!wired)
            {
                wired = true;
                continueButton.onClick.AddListener(HandleContinue);
            }
            SoundEffects.Play(report.Score >= .5f ? "result" : "failure");
            onContinue = continued;
            scoreText.text = string.Format(catalog.scoreFormat, ScoreMath.Percent(report.Score));
            continueLabel.text = catalog.continueLabel;
            continueButton.gameObject.SetActive(false);
            gameObject.SetActive(true);

            for (int i = 0; i < bars.Length; i++)
            {
                var meter = HudMeters.MeterOf(bars[i].Stat);
                bars[i].Configure(hudConfig, bars[i].Stat, balance.lowLimit, balance.highLimit);
                bars[i].SetDisplayName(HudMeters.NameOf(balance, meter));
                bars[i].SetInstant(balance.Display(meter, report.Before[meter]));
            }
            foreach (var delta in deltaTexts)
                if (delta != null) delta.text = string.Empty;
            StartCoroutine(Animate(report, balance));
        }

        private IEnumerator Animate(MinigameReport report, BalanceRules balance)
        {
            yield return new WaitForSecondsRealtime(animationDelay);
            pending = bars.Length;
            for (int i = 0; i < bars.Length; i++)
            {
                var bar = bars[i];
                var meter = HudMeters.MeterOf(bar.Stat);
                Action done = null;
                done = () =>
                {
                    bar.OnFillAnimationCompleted -= done;
                    if (--pending == 0) continueButton.gameObject.SetActive(true);
                };
                bar.OnFillAnimationCompleted += done;
                bar.AnimateTo(balance.Display(meter, report.After[meter]));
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
