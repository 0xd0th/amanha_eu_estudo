using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Which choice opens which minigame, and the shared minigame settings.
    [CreateAssetMenu(fileName = "MinigameCatalog", menuName = "Amanhã eu estudo/Minigame Catalog")]
    public class MinigameCatalog : ScriptableObject
    {
        [Tooltip("Mechanics v0.1: scene opened by the minigame of an alternative.")]
        public ActivityRoute[] activityRoutes;
        [Tooltip("Legacy routes by choice id.")]
        public MinigameRoute[] routes;
        public MinigameInfo[] minigames;

        [Header("Manhã")]
        [Tooltip("On: a rested morning goes straight to the minigame. Off: the hub shows the bubble (frame 28).")]
        public bool morningAutoStart;
        [Min(0f)] public float morningAutoStartDelay;

        [Header("Dificuldade e resultado")]
        [Tooltip("Value written to MinigameBase.Dificuldade when the choice forces maximum difficulty.")]
        public int maxDifficultyLevel;
        public string scoreFormat;
        public string continueLabel;
        [Min(0f)] public float resultDelay;
        public DoomscrollConfig doomscroll;

        [Header("Prefabs")]
        public GameObject overlayPrefab;
        public GameObject hudPrefab;

        public MinigameInfo InfoFor(string sceneName)
        {
            if (minigames == null) return null;
            foreach (var info in minigames)
                if (info != null && info.sceneName == sceneName) return info;
            return null;
        }
    }
}
