using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // The persistent object: GameManager (Core), game flow, scene loading and overlays. Born once.
    // Runs before the GameManager so a duplicate is switched off before anything else wakes up.
    [DefaultExecutionOrder(-200)]
    [DisallowMultipleComponent]
    public class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance { get; private set; }

        [SerializeField] private GameFlowController flow;
        [SerializeField] private TitleScreenView titleScreenPrefab;

        public GameFlowController Flow => flow;
        public TitleScreenView TitleScreenPrefab => titleScreenPrefab;

        // Domain reload is disabled in this project: statics must be cleared on every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
