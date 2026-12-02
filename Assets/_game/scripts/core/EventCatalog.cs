using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    [CreateAssetMenu(fileName = "event_catalog", menuName = "Amanhã eu estudo/Event Catalog (v0.1)")]
    public class EventCatalog : ScriptableObject
    {
        public CatalogData data = new CatalogData();
    }
}
