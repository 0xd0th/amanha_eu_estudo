using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    [CreateAssetMenu(fileName = "balance_config", menuName = "Amanhã eu estudo/Balance Config (v0.1)")]
    public class BalanceConfig : ScriptableObject
    {
        public BalanceRules rules = new BalanceRules();
    }
}
