using System;
using AmanhaEuEstudo.Core;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    [Serializable]
    public class EnvironmentAmbienceRoute
    {
        public string sceneName;
        public AudioClip clip;
        public bool filterByStage;
        public DayStage stage;
        [Range(0, 1)] public float volume = .2f;
    }

    [CreateAssetMenu(fileName="environment_ambience", menuName="Amanhã eu estudo/Ambientação")]
    public sealed class EnvironmentAmbienceConfig : ScriptableObject
    {
        public AudioClip afterLessonClip;
        [Range(0,1)] public float afterLessonVolume=.2f;
        public EnvironmentAmbienceRoute[] routes = Array.Empty<EnvironmentAmbienceRoute>();
    }
}
