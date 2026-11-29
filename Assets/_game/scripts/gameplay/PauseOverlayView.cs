using System;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Storyboard frame 11. OPÇÕES stays disabled until the options screens exist.
    public class PauseOverlayView : MonoBehaviour
    {
        [SerializeField] private Button menuButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private TMP_Text menuLabel;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private TMP_Text optionsLabel;

        private Action onMenu;
        private Action onContinue;
        private bool wired;

        public bool IsOpen => gameObject.activeSelf;

        public void Show(FlowTexts texts, Action onMenu, Action onContinue)
        {
            Wire();
            this.onMenu = onMenu;
            this.onContinue = onContinue;
            menuLabel.text = texts.pauseMenu;
            continueLabel.text = texts.pauseContinue;
            optionsLabel.text = texts.pauseOptions;
            optionsButton.interactable = false;
            gameObject.SetActive(true);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Wire()
        {
            if (wired) return;
            wired = true;
            menuButton.onClick.AddListener(() => onMenu?.Invoke());
            continueButton.onClick.AddListener(() => onContinue?.Invoke());
        }
    }
}
