using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // The final exam: difficulty, baseline of the player, scenes and presentation. Loaded from Resources.
    [CreateAssetMenu(fileName = "boss_config", menuName = "Amanhã eu estudo/Boss Config")]
    public class BossConfig : ScriptableObject
    {
        public const string ResourceName = "boss_config";

        public ExamRules rules = new ExamRules();

        [Header("Linha de base do jogador, em % (PlayerStatus do combate)")]
        [Range(0f, 100f)] public float vitality = 100f;
        [Range(0f, 100f)] public float strength = 100f;
        [Range(0f, 100f)] public float intelligence = 100f;

        [Header("Cenas")]
        public string examScene = "Chefe";
        public string endingScene = "09_ending";

        [Header("Apresentação")]
        [Tooltip("Name of the boss image inside the exam scene.")]
        public string bossObjectName = "Chefe";
        public ArtRef bossArt;
        [Tooltip("Screen of storyboard frame 62.")]
        public GameObject introPrefab;
        [Min(0f)] public float introDuration = 3.5f;
        [Min(0f)] public float resultDelay = 2f;
        public string introTitle;
        public string victoryLog;
        public string defeatLog;
        public BossHudTexts hud = new BossHudTexts();
    }
}
