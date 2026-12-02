using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    public enum MinigameHud
    {
        None,
        Bars,
        Full,
    }

    // Everything the flow needs to present one minigame scene.
    [CreateAssetMenu(fileName = "MinigameInfo", menuName = "Amanhã eu estudo/Minigame Info")]
    public class MinigameInfo : ScriptableObject
    {
        public string sceneName;

        [Header("Instrução (rich text do TMP para os destaques)")]
        [TextArea] public string firstLine;
        [TextArea] public string secondLine;
        public Sprite icon;
        public Sprite arrow;
        public Sprite key;
        [Tooltip("Art slots. When set they replace the sprites above.")]
        public ArtRef iconSlot;
        public ArtRef arrowSlot;
        public ArtRef keySlot;
        [Min(0f)] public float instructionDuration;
        [Tooltip("On when the minigame script already waits by itself at the start: the instruction covers that wait.")]
        public bool sceneWaitsDuringInstruction;

        [Header("Posição da instrução (deslocamento do centro, 1920x1080)")]
        public Vector2 firstLinePosition;
        public Vector2 secondLinePosition;
        public Rect iconArea;
        public Rect arrowArea;
        public Rect keyArea;

        [Header("Apresentação")]
        public MinigameHud hud;
        [Tooltip("Optional. Replaces the scene canvas with the storyboard look.")]
        public GameObject skinPrefab;
        [Tooltip("Scales the original scene canvas instead of replacing it.")]
        public bool scaleSceneCanvas;
        public Vector2 sceneCanvasResolution;
        public GymConfig gym;

        [Header("Barra")]
        public bool failsInRed;
        [Range(0f, 1f)] public float redThreshold;
        [Range(0f, 1f)] public float targetThreshold;
    }
}
