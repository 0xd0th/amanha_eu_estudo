using UnityEngine;
using UnityEngine.Video;
namespace AmanhaEuEstudo.Gameplay
{
    [CreateAssetMenu(menuName="Amanhã eu estudo/Transição noturna")]
    public sealed class NightVideoConfig : ScriptableObject
    {
        [Header("Reprodução")]
        public VideoClip clip;
        [InspectorName("Duração em segundos (0 = vídeo inteiro)")]
        [Tooltip("Tempo real de exibição, incluindo os fades. Não inclui a pausa preta final.")]
        [Min(0)] public float maximumDuration;
        [Range(.1f,3f)] public float playbackSpeed = 1f;
        [Min(0)] public float startTimeSeconds;
        public bool loop;
        public bool mute = true;
        [Range(0,1)] public float volume = .5f;

        [Header("Imagem e HUD")]
        [Range(0,1), Tooltip("0: imagem original. 1: vídeo totalmente preto. A HUD não é escurecida.")]
        public float darkness;
        public bool keepHudVisible = true;
        public bool fillScreen;

        [Header("Transições (segundos reais)")]
        [Min(0)] public float fadeInSeconds = 1f;
        [Min(0)] public float fadeOutSeconds = 2f;
        public AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0,0,1,1);
        [Min(0)] public float blackHoldSeconds = .4f;
    }
}
