using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Vertical exercise bar (frames 42-49): red zone, level segments and a dashed target line.
    // Presentation only: it mirrors the value of the slider the minigame writes to.
    public class TubeBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform art;
        [SerializeField] private Image[] artParts;
        [SerializeField] private RectTransform inner;
        [SerializeField] private RectTransform redZone;
        [SerializeField] private Image[] segments;
        [SerializeField] private RectTransform targetLine;
        [SerializeField] private float height;
        [Range(0.1f, 1f)]
        [SerializeField] private float segmentFill;
        [SerializeField] private Color belowTargetColor;
        [SerializeField] private Color aboveTargetColor;

        private Slider source;
        private float red;
        private float target;

        public void Apply(TubeStyle style, Slider newSource, float redThreshold, float targetThreshold)
        {
            source = newSource;
            red = redThreshold;
            target = targetThreshold;

            art.sizeDelta = new Vector2(height * style.aspect, height);
            for (int i = 0; i < artParts.Length; i++)
            {
                bool used = style.parts != null && i < style.parts.Length;
                artParts[i].gameObject.SetActive(used);
                if (!used) continue;
                ArtBinding.Apply(artParts[i], style.parts[i].slot, style.parts[i].sprite);
                Place(artParts[i].rectTransform, style.parts[i].anchorMin, style.parts[i].anchorMax);
            }
            Place(inner, style.inner.min, style.inner.max);
            Place(redZone, Vector2.zero, new Vector2(1f, red));
            Place(targetLine, new Vector2(0f, target), new Vector2(1f, target));

            float step = (1f - red) / segments.Length;
            for (int i = 0; i < segments.Length; i++)
            {
                float bottom = red + i * step;
                Place(segments[i].rectTransform, new Vector2(0.2f, bottom + step * (1f - segmentFill)),
                    new Vector2(0.8f, bottom + step));
            }
            Render();
        }

        private void Update()
        {
            Render();
        }

        private void Render()
        {
            if (source == null) return;
            float level = source.value;
            var color = level >= target ? aboveTargetColor : belowTargetColor;
            float step = (1f - red) / segments.Length;
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].enabled = level > red + i * step;
                segments[i].color = color;
            }
        }

        // Anchors only: offsets stay zero, except the height of the dashed line.
        private static void Place(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            float keepHeight = min.y == max.y ? rect.sizeDelta.y : 0f;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, keepHeight);
        }
    }
}
