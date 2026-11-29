using System;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Art
{
    // A slot referenced from data (ScriptableObjects). While it is empty, the old Sprite field of the
    // data is still used.
    [Serializable]
    public struct ArtRef
    {
        public ArtCatalog catalog;
        public string slotId;

        public ArtRef(ArtCatalog catalog, string slotId)
        {
            this.catalog = catalog;
            this.slotId = slotId;
        }

        public bool IsSet => catalog != null && !string.IsNullOrEmpty(slotId);

        // True when what will be shown is real art (and not a placeholder).
        public bool ShowsArt(Sprite fallback)
        {
            return IsSet ? catalog.HasArt(slotId) : fallback != null;
        }

        public Sprite Resolve(Sprite fallback)
        {
            return IsSet ? catalog.ResolveSprite(slotId) : fallback;
        }
    }

    // The single way for a view to put a sprite coming from data on an Image.
    public static class ArtBinding
    {
        public static void Apply(Image image, ArtRef art, Sprite fallback)
        {
            if (image == null) return;
            var slot = image.GetComponent<ArtSlotImage>();
            if (art.IsSet && slot != null) slot.SetSlot(art.catalog, art.slotId);
            else image.sprite = art.Resolve(fallback);
        }
    }
}
