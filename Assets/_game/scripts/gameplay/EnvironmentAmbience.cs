using System.Collections;
using AmanhaEuEstudo.Core;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class EnvironmentAmbience : MonoBehaviour
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0, 1)] private float volume = .2f;
        private AudioSource source;
        private Coroutine loading;
        private bool filterByStage;
        private DayStage allowedStage;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.loop = true;
            source.ignoreListenerPause = false;
        }

        private void OnEnable() { Restart(); }
        private void OnDisable()
        {
            if (loading != null) StopCoroutine(loading);
            loading = null;
            if (source != null) source.Stop();
        }

        public void SetEnvironment(AudioClip audio, float gain = .2f, bool filter = false, DayStage stage = DayStage.Morning)
        {
            clip = audio;
            filterByStage=filter;allowedStage=stage;
            volume = Mathf.Clamp01(gain);
            RefreshStageMute();
            if (isActiveAndEnabled) Restart();
        }

        private void Update() => RefreshStageMute();
        private void RefreshStageMute()
        {
            if(source==null)return;
            var state=GameManager.Instance!=null?GameManager.Instance.Match:null;
            source.mute=filterByStage && (state==null || state.stage!=allowedStage);
        }
        public void StopPlayback()
        {
            if(loading!=null)StopCoroutine(loading);
            loading=null;
            if(source!=null)source.Stop();
        }

        private void Restart()
        {
            if (loading != null) StopCoroutine(loading);
            source.Stop();
            if (clip != null) loading = StartCoroutine(Begin());
        }

        private IEnumerator Begin()
        {
            var selected = clip;
            if (selected.loadState == AudioDataLoadState.Unloaded && !selected.LoadAudioData())
            {
                Debug.LogWarning("Não foi possível carregar a ambientação: " + selected.name, this);
                yield break;
            }
            while (selected.loadState == AudioDataLoadState.Loading) yield return null;
            if (selected.loadState != AudioDataLoadState.Loaded)
            {
                Debug.LogWarning("Falha ao carregar a ambientação: " + selected.name, this);
                yield break;
            }
            source.clip = selected;
            source.volume = volume;
            source.timeSamples = selected.samples > 1 ? Random.Range(0, selected.samples) : 0;
            source.Play();
        }
    }
}
