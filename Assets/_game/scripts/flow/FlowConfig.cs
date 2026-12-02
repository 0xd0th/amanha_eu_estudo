using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Flow settings: scene names, save slot and timings. Values are written by the editor builder.
    [CreateAssetMenu(fileName = "FlowConfig", menuName = "Amanhã eu estudo/Flow Config")]
    public class FlowConfig : ScriptableObject
    {
        public string menuScene;
        public string homeScene;
        public string tutorialScene = "01_tutorial";
        public string collegeScene = "03_college_interaction";
        public string saveFileName;
        [Min(1)] public int playerNameMaxLength;
        [Min(0f)] public float fadeDuration;
        [Tooltip("Fade entre atividades que permanecem na mesma cena, por direção.")]
        [Min(0f)] public float activityFadeDuration = .18f;
        [Min(0f)] public float periodCardDuration;
        [Min(0f)] public float periodCardFadeDuration;
    }
}
