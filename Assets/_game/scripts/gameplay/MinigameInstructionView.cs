using AmanhaEuEstudo.Art;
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
            SetImage(icon, info.iconSlot, info.icon, info.iconArea);
            SetImage(arrow, info.arrowSlot, info.arrow, info.arrowArea);
            SetImage(key, info.keySlot, info.key, info.keyArea);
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
        private static void SetImage(Image image, ArtRef art, Sprite sprite, Rect area)
        {
            bool used = art.IsSet || sprite != null;
            image.gameObject.SetActive(used);
            if (!used) return;
            ArtBinding.Apply(image, art, sprite);
            image.rectTransform.anchoredPosition = area.position;
            image.rectTransform.sizeDelta = area.size;
        }
    }
}
