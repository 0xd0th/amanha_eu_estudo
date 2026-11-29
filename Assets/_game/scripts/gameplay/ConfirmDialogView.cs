using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // A question in a storyboard bubble with one or two answers.
    public class ConfirmDialogView : MonoBehaviour
    {
        [SerializeField] private TMP_Text message;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;
        [SerializeField] private TMP_Text yesLabel;
        [SerializeField] private TMP_Text noLabel;

        private Action onYes;
        private Action onNo;
        private Action onCancel;
        private bool wired;

        public bool IsOpen => gameObject.activeSelf;

        // noText == null shows a single button. onCancel runs when the dialog is dismissed with Esc.
        public void Show(string text, string yesText, Action onYes, string noText = null, Action onNo = null,
            Action onCancel = null)
        {
            Wire();
            this.onYes = onYes;
            this.onNo = onNo;
            this.onCancel = onCancel;
            message.text = text;
            yesLabel.text = yesText;
            noButton.gameObject.SetActive(noText != null);
            if (noText != null) noLabel.text = noText;
            gameObject.SetActive(true);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        public void Cancel()
        {
            Close(onCancel);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Wire()
        {
            if (wired) return;
            wired = true;
            yesButton.onClick.AddListener(() => Close(onYes));
            noButton.onClick.AddListener(() => Close(onNo));
        }

        // Closes first: the answer may open another dialog.
        private void Close(Action answer)
        {
            if (!IsOpen) return;
            Hide();
            answer?.Invoke();
        }
    }
}
