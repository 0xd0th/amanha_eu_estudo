using AmanhaEuEstudo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Covers the scenes we do not edit (opening, minigames, boss): after each scene loads it makes sure
    // the GameRoot exists and attaches the runtime adapters. Scenes that bring their own GameManager
    // (B02/B08 debug scenes) are left alone.
    public static class GameRootBootstrap
    {
        public const string ResourceName = "game_root";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            PauseManager.isPaused = false;
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        // Runs after Awake/OnEnable of the scene objects and before their Start.
        private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!Application.isPlaying) return;
            EventSystemGuard.Apply(scene);
            if (GameRoot.Instance == null)
            {
                if (Object.FindAnyObjectByType<GameManager>() != null) return;
                var prefab = Resources.Load<GameRoot>(ResourceName);
                if (prefab == null)
                {
                    Debug.LogWarning("GameRoot prefab not built yet: run 'Tools > Amanhã eu estudo > Fase 1'.");
                    return;
                }
                Object.Instantiate(prefab).name = prefab.name;
            }

            var root = GameRoot.Instance;
            if (root == null) return;
            OpeningSceneAdapter.TryAttach(scene, root);
            PauseMenuAdapter.Attach(scene, root);
            MinigameBridge.TryAttach(scene, root);
            BossBridge.TryAttach(scene, root);
        }
    }
}
