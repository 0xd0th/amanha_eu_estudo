using System;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    [Serializable]
    public class SoundEffectEntry
    {
        public string id;
        public AudioClip clip;
        [Range(0, 1)] public float volume = .5f;
        [Min(0)] public float cooldown = .06f;
    }
    [CreateAssetMenu(fileName="sound_effects", menuName="Amanhã eu estudo/Efeitos sonoros")]
    public class SoundEffectsConfig : ScriptableObject
    {
        [Range(0, 1)] public float masterVolume = .6f;
        public bool muted;
        public SoundEffectEntry[] sounds = Array.Empty<SoundEffectEntry>();
    }
}
