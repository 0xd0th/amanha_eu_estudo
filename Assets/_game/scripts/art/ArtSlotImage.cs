using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Art
{
    // Shows an art slot on a UI Image. It uses overrideSprite, which is never saved: scenes and prefabs
    // keep no sprite reference.
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    public class ArtSlotImage : MonoBehaviour
    {
        private const string LabelName = "ArtSlotLabel";
        private const float LabelSize = 18f;

        [SerializeField] private ArtCatalog catalog;
        [SerializeField] private string slotId;

        private bool dirty;
        private TextMeshProUGUI label;

        public ArtCatalog Catalog => catalog;
        public string SlotId => slotId;

        public void SetSlot(ArtCatalog newCatalog, string newSlotId)
        {
            catalog = newCatalog;
            slotId = newSlotId;
            Apply();
        }

        // For new screens: the RectTransform is born with the size of the slot.
        public void SizeToSlot()
        {
            var slot = catalog != null ? catalog.Find(slotId) : null;
            if (slot != null) ((RectTransform)transform).sizeDelta = slot.size;
        }

        public void Apply()
        {
            var image = GetComponent<Image>();
            bool linked = catalog != null && !string.IsNullOrEmpty(slotId);
            image.overrideSprite = linked ? catalog.ResolveSprite(slotId) : null;
            UpdateLabel(linked && catalog.showLabels && !catalog.HasArt(slotId));
        }

        private void OnEnable()
        {
            Apply();
        }

        // Changing the sprite inside OnValidate is not allowed: apply on the next update.
        private void OnValidate()
        {
            dirty = true;
        }

        private void Update()
        {
            if (!dirty) return;
            dirty = false;
            Apply();
        }

        // Only while playing, so nothing is added to the scene being edited.
        private void UpdateLabel(bool visible)
        {
            if (!Application.isPlaying) return;
            if (!visible)
            {
                if (label != null) label.gameObject.SetActive(false);
                return;
            }
            if (label == null)
            {
                var host = new GameObject(LabelName, typeof(RectTransform));
                var rect = (RectTransform)host.transform;
                rect.SetParent(transform, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                label = host.AddComponent<TextMeshProUGUI>();
                label.fontSize = LabelSize;
                label.color = Color.black;
                label.alignment = TextAlignmentOptions.Center;
                label.raycastTarget = false;
            }
            label.text = slotId;
            label.gameObject.SetActive(true);
        }
    }
}
