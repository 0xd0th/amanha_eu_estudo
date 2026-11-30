using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    // A persistent 2D SFX source; global AudioListener volume still controls these effects.
    public sealed class SoundEffects : MonoBehaviour
    {
        private static SoundEffects instance;
        private SoundEffectsConfig config;
        private AudioSource source;
        private readonly Dictionary<string,float> lastPlayed = new Dictionary<string,float>();
        private readonly HashSet<Button> wired = new HashSet<Button>();
        private float nextScan;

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
            DontDestroyOnLoad(host);
            SceneManager.sceneLoaded += instance.OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { ScanButtons(); }
        private void Update()
        {
            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + .25f;
            ScanButtons();
        }
        private void ScanButtons()
        {
            wired.RemoveWhere(button => button == null);
            foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include))
                if (wired.Add(button)) button.onClick.AddListener(Click);
        }
        private static void Click() { Play("click"); }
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
            SceneManager.sceneLoaded -= OnSceneLoaded;
            foreach (var button in wired) if (button != null) button.onClick.RemoveListener(Click);
            if (instance == this) instance = null;
        }
    }
}
