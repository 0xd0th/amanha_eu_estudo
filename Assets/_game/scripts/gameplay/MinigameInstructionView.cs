using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Instruction screen before each minigame (frames 42, 49 and 53). Content and layout come from data.
    public class MinigameInstructionView : MonoBehaviour
    {
        [SerializeField] private TMP_Text firstLine;
        [SerializeField] private TMP_Text secondLine;
        [SerializeField] private Image icon;
        [SerializeField] private Image arrow;
        [SerializeField] private Image key;

        public void Show(MinigameInfo info)
        {
            SetText(firstLine, info.firstLine, info.firstLinePosition);
            SetText(secondLine, info.secondLine, info.secondLinePosition);
            SetImage(icon, info.icon, info.iconArea);
            SetImage(arrow, info.arrow, info.arrowArea);
            SetImage(key, info.key, info.keyArea);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private static void SetText(TMP_Text label, string text, Vector2 position)
        {
            label.text = text;
            label.rectTransform.anchoredPosition = position;
        }

        // area: x/y = offset of the image center from the screen center; width/height = size.
        private static void SetImage(Image image, Sprite sprite, Rect area)
        {
            image.gameObject.SetActive(sprite != null);
            if (sprite == null) return;
            image.sprite = sprite;
            image.rectTransform.anchoredPosition = area.position;
            image.rectTransform.sizeDelta = area.size;
        }
    }
}
