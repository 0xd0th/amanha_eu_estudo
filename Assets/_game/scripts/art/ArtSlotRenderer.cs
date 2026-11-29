using UnityEngine;

namespace AmanhaEuEstudo.Art
{
    // Shows an art slot on a SpriteRenderer. The sprite is only assigned while playing, so it is never
    // saved in a scene or prefab.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public class ArtSlotRenderer : MonoBehaviour
    {
        [SerializeField] private ArtCatalog catalog;
        [SerializeField] private string slotId;

        public ArtCatalog Catalog => catalog;
        public string SlotId => slotId;

        public void SetSlot(ArtCatalog newCatalog, string newSlotId)
        {
            catalog = newCatalog;
            slotId = newSlotId;
            Apply();
        }

        public void Apply()
        {
            if (catalog == null || string.IsNullOrEmpty(slotId)) return;
            GetComponent<SpriteRenderer>().sprite = catalog.ResolveSprite(slotId);
        }

        private void OnEnable()
        {
            if (Application.isPlaying) Apply();
        }
    }
}
