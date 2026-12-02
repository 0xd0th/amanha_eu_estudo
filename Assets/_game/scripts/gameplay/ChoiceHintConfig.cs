using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    [CreateAssetMenu(menuName = "Amanhã eu estudo/Pistas de escolha")]
    public sealed class ChoiceHintConfig : ScriptableObject
    {
        public Sprite psychological, physical, social;
        public float iconSize = 68;
        public float spacing = 24;
        public float bottomMargin = 32;
    }
}
