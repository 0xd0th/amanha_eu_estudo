using System;
using TMPro;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    [Serializable] public class CollegePortrait
    {
        public string speaker;
        public Sprite portrait;
        public Sprite responsePortrait;
    }
    [CreateAssetMenu(fileName="college_interaction",menuName="Amanhã eu estudo/Interação na faculdade")]
    public sealed class CollegeInteractionDefinition : ScriptableObject
    {
        [Tooltip("Artes de referência. Os fundos usados na apresentação ficam nos objetos do BackgroundCanvas da cena.")]
        public Sprite arrivalBackground, conversationBackground;
        public Sprite bubble;
        public GameObject hudPrefab;
        public TMP_FontAsset font;
        public CollegePortrait[] portraits;
        public CollegeEventBackgrounds[] backgroundsByEvent = Array.Empty<CollegeEventBackgrounds>();
        [Min(0)] public float arrivalDuration=1.2f, charactersPerSecond=32;
        public Sprite PortraitFor(string speaker,bool responded)
        {
            foreach(var item in portraits??Array.Empty<CollegePortrait>())
                if(item!=null&&string.Equals(item.speaker,speaker,StringComparison.OrdinalIgnoreCase))
                    return responded&&item.responsePortrait!=null?item.responsePortrait:item.portrait;
            return null;
        }
    }
}
