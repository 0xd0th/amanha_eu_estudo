using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // The data the GameManager loads from Resources: one asset pointing to the balance and the catalog.
    [CreateAssetMenu(fileName = "core_data", menuName = "Amanhã eu estudo/Core Data (v0.1)")]
    public class CoreData : ScriptableObject
    {
        public const string ResourceName = "core_data";

        public BalanceConfig balance;
        public EventCatalog catalog;

        public bool IsComplete => balance != null && catalog != null;
    }
}
