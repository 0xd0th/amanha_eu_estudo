using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Provisional end screen (text of storyboard frames 60 and 62).
    public class MatchEndView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text buttonLabel;

        private Action onClick;
        private bool wired;

        public bool IsOpen => gameObject.activeSelf;

        public void Show(string titleText, string bodyText, string buttonText, Action onClick)
        {
            if (!wired)
            {
                wired = true;
                button.onClick.AddListener(() => this.onClick?.Invoke());
            }
            this.onClick = onClick;
            title.text = titleText;
            body.text = bodyText;
            buttonLabel.text = buttonText;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
