using UnityEngine;
using TMPro;

namespace AmanhaEuEstudo.Gameplay
{
    [CreateAssetMenu(fileName="phone_tutorial", menuName="Amanhã eu estudo/Tutorial do telefone")]
    public sealed class PhoneTutorialDefinition : ScriptableObject
    {
        public GameObject phonePrefab;
        public Sprite background;
        public TMP_FontAsset font;
        public Sprite[] indicatorSprites;
        public string[] indicatorLabels;
        [TextArea(3,8)] public string[] pages;
        [Min(0)] public float charactersPerSecond = 35;
    }
}
