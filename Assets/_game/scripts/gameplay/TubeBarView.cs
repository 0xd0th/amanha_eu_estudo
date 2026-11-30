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

        private static readonly Color32 ZoneColor = new Color32(0x2E, 0xCC, 0x40, 0xC0);
        private const float MarkerHeight = 12f;

        private Slider source;
        private float red;
        private float target;
        private bool zoneMode;
        private Vector2 zone;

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
            PlaceSegments();
            Render();
        }

        // Gym exercises: a green zone instead of the red one, and the line follows the level.
        public void ShowZone(float min, float max)
        {
            if (!zoneMode)
            {
                zoneMode = true;
                red = 0f;
                PlaceSegments();
                var zoneImage = redZone.GetComponent<Image>();
                if (zoneImage != null) zoneImage.color = ZoneColor;
                foreach (var dash in targetLine.GetComponentsInChildren<Image>(true)) dash.color = Color.white;
                targetLine.sizeDelta = new Vector2(0f, MarkerHeight);
                targetLine.SetAsLastSibling();
            }
            zone = new Vector2(min, max);
            Place(redZone, new Vector2(0f, min), new Vector2(1f, max));
            Render();
        }

        private void PlaceSegments()
        {
            float step = (1f - red) / segments.Length;
            for (int i = 0; i < segments.Length; i++)
            {
                float bottom = red + i * step;
                Place(segments[i].rectTransform, new Vector2(0.2f, bottom + step * (1f - segmentFill)),
                    new Vector2(0.8f, bottom + step));
            }
        }

        private void Update()
        {
            Render();
        }

        private void Render()
        {
            if (source == null) return;
            float level = source.value;
            bool good = zoneMode ? level >= zone.x && level <= zone.y : level >= target;
            var color = good ? aboveTargetColor : belowTargetColor;
            if (zoneMode) Place(targetLine, new Vector2(0f, level), new Vector2(1f, level));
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
