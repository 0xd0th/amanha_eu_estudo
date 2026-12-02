using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // White pixel bubble with a choice.
    public class ChoiceBubbleView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text subLabel;

        private Action onClick;
        private bool wired;

        public void Show(string text, string subtext, Vector2 position, Action onClick)
        {
            if (!wired)
            {
                wired = true;
                button.onClick.AddListener(() => this.onClick?.Invoke());
            }
            this.onClick = onClick;
            label.text = text;
            subLabel.text = subtext;
            subLabel.gameObject.SetActive(!string.IsNullOrEmpty(subtext));
            ((RectTransform)transform).anchoredPosition = position;
            gameObject.SetActive(true);
        }

        public Button Button => button;

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
