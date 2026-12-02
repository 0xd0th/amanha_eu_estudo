using System.Collections.Generic;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    // A persistent 2D SFX source; global AudioListener volume still controls these effects.
    public sealed class SoundEffects : MonoBehaviour
    {
        private static SoundEffects instance;
        private SoundEffectsConfig config;
        private AudioSource source;
        private AudioSource speech;
        private AudioSource statusChange;
        private readonly HashSet<Object> statusOwners = new HashSet<Object>();
        private readonly HashSet<Object> typingOwners = new HashSet<Object>();
        private readonly Dictionary<string,float> lastPlayed = new Dictionary<string,float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { instance = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (instance != null) return;
            var settings = Resources.Load<SoundEffectsConfig>("sound_effects");
            if (settings == null) return;
            var host = new GameObject("SoundEffects");
            instance = host.AddComponent<SoundEffects>();
            instance.config = settings;
            instance.source = host.AddComponent<AudioSource>();
            instance.source.playOnAwake = false;
            instance.source.spatialBlend = 0;
            instance.source.ignoreListenerPause = true;
            instance.speech = host.AddComponent<AudioSource>();
            instance.speech.playOnAwake = false;
            instance.speech.spatialBlend = 0;
            instance.speech.loop = true;
            instance.statusChange = host.AddComponent<AudioSource>();
            instance.statusChange.playOnAwake = false;
            instance.statusChange.spatialBlend = 0;
            instance.statusChange.loop = true;
            DontDestroyOnLoad(host);
        }

        // The 70 ms speaking clip repeats only while text is being revealed.
        public static void SetTyping(Object owner, bool typing)
        {
            if (!Application.isPlaying) return;
            if (typing && instance == null) Boot();
            if (instance == null) return;
            if (typing) instance.typingOwners.Add(owner);
            else instance.typingOwners.Remove(owner);
            instance.RefreshSpeech();
        }

        // One shared loop for all moving bars, rather than overlapping one clip per bar.
        public static void SetStatusChanging(Object owner, bool changing)
        {
            if (!Application.isPlaying) return;
            if (changing && instance == null) Boot();
            if (instance == null) return;
            if (changing) instance.statusOwners.Add(owner);
            else instance.statusOwners.Remove(owner);
            instance.RefreshStatus();
        }

        private void Update()
        {
            typingOwners.RemoveWhere(owner => owner == null);
            statusOwners.RemoveWhere(owner => owner == null);
            RefreshSpeech();
            RefreshStatus();
        }

        private void RefreshSpeech() => RefreshLoop(speech, typingOwners, "dialogue");
        private void RefreshStatus() => RefreshLoop(statusChange, statusOwners, "status_change");
        private void RefreshLoop(AudioSource channel, HashSet<Object> owners, string id)
        {
            if (owners.Count == 0 || config.muted)
            {
                channel.Stop();
                return;
            }
            foreach (var entry in config.sounds)
            {
                if (entry == null || entry.id != id || entry.clip == null) continue;
                if (channel.clip != entry.clip) channel.clip = entry.clip;
                channel.volume = Mathf.Clamp01(entry.volume * config.masterVolume);
                if (!channel.isPlaying) channel.Play();
                return;
            }
            channel.Stop();
        }

        // A scene-owned channel lets a presentation stop its sound when it ends.
        public static void PlayOn(AudioSource channel, string id)
        {
            if (!Application.isPlaying || channel == null) return;
            channel.Stop();
            if (instance == null) Boot();
            if (instance == null || instance.config.muted) return;
            foreach (var sound in instance.config.sounds)
            {
                if (sound == null || sound.id != id || sound.clip == null) continue;
                channel.clip = sound.clip;
                channel.loop = false;
                channel.volume = Mathf.Clamp01(sound.volume * instance.config.masterVolume);
                channel.Play();
                return;
            }
        }

        public static void Play(string id)
        {
            if (!Application.isPlaying) return;
            if (instance == null) Boot();
            if (instance == null || instance.config.muted) return;
            foreach (var sound in instance.config.sounds)
            {
                if (sound == null || sound.id != id || sound.clip == null) continue;
                float now = Time.unscaledTime;
                if (instance.lastPlayed.TryGetValue(id, out float last) && now-last < sound.cooldown) return;
                instance.lastPlayed[id] = now;
                instance.source.PlayOneShot(sound.clip, Mathf.Clamp01(sound.volume * instance.config.masterVolume));
                return;
            }
        }
        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }
    }
}
