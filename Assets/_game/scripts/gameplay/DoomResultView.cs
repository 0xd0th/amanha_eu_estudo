using System;
using System.Collections;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // "SÓ MAIS UM..." (frames 55 and 56). A click continues, after a minimum time.
    public class DoomResultView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text clock;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject phone;
        [SerializeField] private Button continueButton;

        private Action onContinue;
        private bool wired;

        public void Show(DoomscrollConfig config, DoomResultVariant variant, Action continued)
        {
            if (!wired)
            {
                wired = true;
                continueButton.onClick.AddListener(() => onContinue?.Invoke());
            }
            onContinue = continued;
            title.text = config.resultTitle;
            clock.text = config.resultClock;
            body.text = variant.body;
            phone.SetActive(variant.showPhone);
            continueButton.interactable = false;
            gameObject.SetActive(true);
            StartCoroutine(Enable(config.resultMinSeconds));
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private IEnumerator Enable(float seconds)
        {
            yield return new WaitForSecondsRealtime(seconds);
            continueButton.interactable = true;
        }
    }
}
