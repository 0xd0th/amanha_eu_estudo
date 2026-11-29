using AmanhaEuEstudo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.UI
{
    // Shows a graphic (the portrait, storyboard frame 09 "EXAUSTO") only while the player is exhausted.
    public class ExhaustedOnlyVisibility : MonoBehaviour
    {
        [SerializeField] private Graphic target;

        private GameManager manager;

        private void OnEnable()
        {
            manager = GameManager.Instance;
            if (manager == null) return;
            manager.OnDayStarted += HandleDayStarted;
            manager.OnGameRestarted += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (manager == null) return;
            manager.OnDayStarted -= HandleDayStarted;
            manager.OnGameRestarted -= Refresh;
            manager = null;
        }

        private void HandleDayStarted(int day)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (target == null) return;
            var state = manager != null ? manager.State : null;
            target.enabled = state != null && state.exhaustedToday;
        }
    }
}
