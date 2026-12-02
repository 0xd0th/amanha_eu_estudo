using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // Placed in every new scene: creates the GameRoot before any other script wakes up, so the HUD
    // finds the GameManager in OnEnable even when the scene is opened directly in the editor.
    [DefaultExecutionOrder(-200)]
    public class GameRootEnsurer : MonoBehaviour
    {
        [SerializeField] private GameRoot prefab;

        private void Awake()
        {
            if (GameRoot.Instance != null) return;
            if (prefab == null)
            {
                Debug.LogError("GameRootEnsurer has no GameRoot prefab assigned.", this);
                return;
            }
            Instantiate(prefab).name = prefab.name;
        }
    }
}
