using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.UI
{
    // LEGACY: the exhausted portrait of storyboard frame 09. Exhaustion was revoked by mechanics v0.1,
    // so the graphic stays hidden. The component remains because HUD.prefab references it.
    public class ExhaustedOnlyVisibility : MonoBehaviour
    {
        [SerializeField] private Graphic target;

        private void OnEnable()
        {
            if (target != null) target.enabled = false;
        }
    }
}
