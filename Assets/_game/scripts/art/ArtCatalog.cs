using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AmanhaEuEstudo.Art
{
    // Every art slot of the game. Swapping art = dragging a sprite onto a slot here; no scene or prefab.
    [CreateAssetMenu(fileName = "ArtCatalog", menuName = "Amanhã eu estudo/Art Catalog")]
    public class ArtCatalog : ScriptableObject
    {
        [Tooltip("Writes the slot id over each placeholder while playing.")]
        public bool showLabels;
        [Tooltip("Shows the old sprite on slots that are still empty.")]
        public bool showLegacyWhenEmpty;
        public List<ArtSlot> slots = new List<ArtSlot>();

        private static readonly Vector2Int UnknownSize = new Vector2Int(64, 64);

        public ArtSlot Find(string id)
        {
            if (slots == null) return null;
            foreach (var slot in slots)
                if (slot != null && slot.id == id) return slot;
            return null;
        }

        // True when the final art of the slot is in place.
        public bool HasArt(string id)
        {
            var slot = Find(id);
            return slot != null && slot.sprite != null;
        }

        // Never null: an unknown id shows a magenta square, so the mistake is visible.
        public Sprite ResolveSprite(string id)
        {
            var slot = Find(id);
            if (slot == null)
            {
                Debug.LogWarning($"{name}: unknown art slot '{id}'.", this);
                return ArtPlaceholder.Get(Color.magenta, UnknownSize);
            }
            switch (ArtSlotRules.Choose(slot.sprite != null, slot.legacySprite != null, showLegacyWhenEmpty))
            {
                case ArtSource.Sprite: return slot.sprite;
                case ArtSource.Legacy: return slot.legacySprite;
                default: return ArtPlaceholder.Get(slot.placeholderColor, slot.size);
            }
        }

        public List<string> ValidateIds()
        {
            return ArtSlotRules.IdProblems((slots ?? new List<ArtSlot>()).Select(slot => slot?.id));
        }

        private void OnValidate()
        {
            foreach (string problem in ValidateIds()) Debug.LogWarning($"{name}: {problem}", this);
        }
    }
}
