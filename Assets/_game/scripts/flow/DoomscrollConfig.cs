using System;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Result screen of a night lost on the phone (frames 55 and 56).
    [Serializable]
    public struct DoomResultVariant
    {
        [TextArea] public string body;
        public bool showPhone;
    }

    [CreateAssetMenu(fileName = "DoomscrollConfig", menuName = "Amanhã eu estudo/Doomscroll Config")]
    public class DoomscrollConfig : ScriptableObject
    {
        [Header("Regras")]
        [Min(1f)] public float duration;
        [Min(0f)] public float minGap;
        [Min(0f)] public float maxGap;
        [Min(0.1f)] public float window;
        [Tooltip("Window used from the hard difficulty level on.")]
        [Min(0.1f)] public float hardWindow;
        public int hardDifficultyLevel;
        [Min(1)] public int maxConsecutiveMisses;

        [Header("Visual")]
        [Tooltip("Where the symbol may appear, as offsets from the screen center (1920x1080).")]
        public Vector2[] symbolPositions;
        public Color missFlash;
        [Min(0f)] public float missFlashDuration;

        [Header("Resultado com nota baixa")]
        public string resultTitle;
        public string resultClock;
        [Tooltip("Alternate by day.")]
        public DoomResultVariant[] resultVariants;
        [Tooltip("Seconds before the result screen accepts a click.")]
        [Min(0f)] public float resultMinSeconds;
    }
}
