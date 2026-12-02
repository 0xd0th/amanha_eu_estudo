using System;
using System.Collections;
using System.Collections.Generic;
using AmanhaEuEstudo.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class NightVideoTransition : MonoBehaviour
    {
        [SerializeField] private NightVideoConfig settings;
        private VideoPlayer player;
        private RawImage picture;
        private Image black, dimmer;
        private bool failed, paused, skipRequested;
        private const int VideoOrder = 4700;
        private readonly List<HudLayer> hudLayers = new List<HudLayer>();
        private struct HudLayer
        {
            public Canvas canvas;
            public int order;
            public bool overrideSorting, added;
        }
        public bool IsPaused => paused;
        public float ElapsedSeconds { get; private set; }
        public static void Play(Transform parent, Action completed)
        {
            var config = Resources.Load<NightVideoConfig>("night_video_config");
            if (config == null || config.clip == null)
            {
                Debug.LogWarning("Vídeo noturno não configurado; continuando a escolha.");
                completed?.Invoke();return;
            }
            var host = new GameObject("NightVideoTransition", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            host.transform.SetParent(parent,false);
            var canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;canvas.sortingOrder = VideoOrder;
            var view = host.AddComponent<NightVideoTransition>();
            view.settings=config;
            view.Build();
            view.StartCoroutine(view.Run(completed));
        }
        private void Build()
        {
            Fullscreen<Image>("Background").color = Color.black;
            picture = Fullscreen<RawImage>("Video");picture.raycastTarget = false;
            var fitter = picture.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = settings.fillScreen ? AspectRatioFitter.AspectMode.EnvelopeParent : AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = settings.clip.height > 0 ? (float)settings.clip.width/settings.clip.height : 16f/9f;
            dimmer=Fullscreen<Image>("Darkness");dimmer.raycastTarget=false;
            dimmer.color=new Color(0,0,0,Mathf.Clamp01(settings.darkness));
            black = Fullscreen<Image>("Fade");black.color = Color.black;
            player = gameObject.AddComponent<VideoPlayer>();
            player.playOnAwake = false;player.isLooping = settings.loop;player.waitForFirstFrame = true;
            player.renderMode = VideoRenderMode.APIOnly;
            player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
            player.audioOutputMode = VideoAudioOutputMode.Direct;
            player.clip = settings.clip;player.errorReceived += Error;
            if(settings.keepHudVisible) RaiseHud();
        }
        private void RaiseHud()
        {
            foreach(var hud in FindObjectsByType<HudView>())
            {
                var canvas=hud.GetComponent<Canvas>();bool added=canvas==null;
                if(added) canvas=hud.gameObject.AddComponent<Canvas>();
                hudLayers.Add(new HudLayer {canvas=canvas,order=canvas.sortingOrder,overrideSorting=canvas.overrideSorting,added=added});
                canvas.overrideSorting=true;canvas.sortingOrder=VideoOrder+1;
            }
        }
        private void RestoreHud()
        {
            foreach(var layer in hudLayers)
            {
                if(layer.canvas==null)continue;
                if(layer.added)Destroy(layer.canvas);
                else {layer.canvas.sortingOrder=layer.order;layer.canvas.overrideSorting=layer.overrideSorting;}
            }
            hudLayers.Clear();
        }
        private T Fullscreen<T>(string name) where T : Graphic
        {
            var host = new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
            var rect = (RectTransform)host.transform;rect.SetParent(transform,false);
            rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            return host.GetComponent<T>();
        }
        private void Update()
        {
            if(player==null||settings==null)return;
            if(player.canSetPlaybackSpeed)player.playbackSpeed=Mathf.Clamp(settings.playbackSpeed,.1f,3f);
            player.isLooping=settings.loop;
            if(player.isPrepared)
                for(ushort track=0;track<player.audioTrackCount;track++)
                {player.SetDirectAudioMute(track,settings.mute);player.SetDirectAudioVolume(track,Mathf.Clamp01(settings.volume));}
            if(dimmer!=null)dimmer.color=new Color(0,0,0,Mathf.Clamp01(settings.darkness));
        }
        [ContextMenu("Pausar vídeo")]
        public void PauseVideo(){paused=true;if(player!=null)player.Pause();}
        [ContextMenu("Retomar vídeo")]
        public void ResumeVideo(){paused=false;if(player!=null&&player.isPrepared&&!skipRequested)player.Play();}
        [ContextMenu("Encerrar com fade-out")]
        public void SkipVideo(){skipRequested=true;paused=false;}
        private float Ease(float progress)
        {
            float value=Mathf.Clamp01(progress);
            return settings.fadeCurve!=null&&settings.fadeCurve.length>0
                ? Mathf.Clamp01(settings.fadeCurve.Evaluate(value)) : value;
        }
        private IEnumerator Run(Action completed)
        {
            player.Prepare();
            float deadline = Time.realtimeSinceStartup + 10;
            while (!failed && !skipRequested && !player.isPrepared && Time.realtimeSinceStartup < deadline) yield return null;
            if (player.isPrepared && !failed && !skipRequested)
            {
                float start=Mathf.Clamp(settings.startTimeSeconds,0,Mathf.Max(0,(float)settings.clip.length-.05f));
                player.time=start;
                if(!paused)player.Play();
                deadline = Time.realtimeSinceStartup + 5;
                while (!failed && !skipRequested && player.texture == null && Time.realtimeSinceStartup < deadline) yield return null;
                if (!failed && !skipRequested && player.texture != null)
                {
                    picture.texture=player.texture;
                    float naturalDuration=((float)settings.clip.length-start)/Mathf.Clamp(settings.playbackSpeed,.1f,3f);
                    if(naturalDuration<=0||float.IsInfinity(naturalDuration))naturalDuration=8;
                    float duration=settings.maximumDuration>0?settings.maximumDuration:naturalDuration;
                    float fadeIn=Mathf.Min(Mathf.Max(0,settings.fadeInSeconds),duration*.5f);
                    float fadeOut=Mathf.Min(Mathf.Max(0,settings.fadeOutSeconds),duration*.5f);
                    ElapsedSeconds=0;
                    while (!failed && ElapsedSeconds<duration)
                    {
                        if(paused){yield return null;continue;}
                        if(skipRequested)ElapsedSeconds=Mathf.Max(ElapsedSeconds,duration-fadeOut);
                        if(player.texture!=null)picture.texture=player.texture;
                        float alpha=fadeIn>0 && ElapsedSeconds<fadeIn ? 1-Ease(ElapsedSeconds/fadeIn)
                            : fadeOut>0 && ElapsedSeconds>=duration-fadeOut ? Ease((ElapsedSeconds-(duration-fadeOut))/fadeOut) : 0;
                        black.color=new Color(0,0,0,alpha);
                        ElapsedSeconds+=Time.unscaledDeltaTime;
                        yield return null;
                    }
                }
            }
            black.color=Color.black;player.Stop();
            yield return new WaitForSecondsRealtime(Mathf.Max(0,settings.blackHoldSeconds));
            // Restore the HUD before committing a decision that may switch scenes.
            RestoreHud();
            completed?.Invoke();
            Destroy(gameObject);
        }
        private void Error(VideoPlayer source,string message)
        {
            failed=true;Debug.LogWarning("Não foi possível reproduzir o vídeo noturno: "+message,this);
        }
        private void OnDestroy()
        {
            RestoreHud();
            if(player!=null){player.errorReceived-=Error;player.Stop();}
        }
    }
}
