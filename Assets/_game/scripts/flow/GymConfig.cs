using System;
using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // One sprite of the bar art, placed by its rectangle inside the original image (0..1).
    [Serializable]
    public struct TubePart
    {
        public Sprite sprite;
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        [Tooltip("Art slot. When set it replaces sprite.")]
        public ArtRef slot;
    }

    [Serializable]
    public class TubeStyle
    {
        public TubePart[] parts;
        [Tooltip("Inside of the tube, in 0..1 of the original image.")]
        public Rect inner;
        [Tooltip("Width / height of the original image.")]
        public float aspect;
    }

    [Serializable]
    public class GymMachine
    {
        public string name;
        public Sprite background;
        public TubeStyle tube;
    }

    // Storyboard frames 38-50. Machines are visual only; the order matches the buttons.
    [CreateAssetMenu(fileName = "GymConfig", menuName = "Amanhã eu estudo/Gym Config")]
    public class GymConfig : ScriptableObject
    {
        [TextArea] public string greeting;
        public string chooseTitle;
        public GymMachine[] machines;
    }
}
