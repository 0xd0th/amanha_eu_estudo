using System;
using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.UI
{
    // One bar: icon + fill + number. Reusable on its own (HUD, pause menu, minigame result): put the
    // StatBar prefab anywhere, call Configure(...) (or set config/stat in the inspector), then SetInstant/AnimateTo.
    // The number follows the animated value, so bar and number never disagree.
    public class StatBarView : MonoBehaviour
    {
        [SerializeField] private HudConfig config;
        [SerializeField] private StatType stat;
        [SerializeField] private int minValue = 0;
        [SerializeField] private int maxValue = 100;

        [SerializeField] private Image icon;
        [SerializeField] private Image frame;
        [SerializeField] private Image background;
        [SerializeField] private Image fill;
        [SerializeField] private TMP_Text valueText;
        [Tooltip("Optional. When assigned it shows DisplayNames.Of(stat).")]
        [SerializeField] private TMP_Text nameText;

        [SerializeField] private SegmentedBarFill segments;
        private bool segmented;
        private BarFillAnimation animation;
        private Color fillColor = Color.white;
        private int pixelSteps;
        private float fillStart;
        private bool warning;
        private int shownValue = int.MinValue;
        private string displayName;

        // Fires when an AnimateTo finishes (also immediately when there is nothing to animate).
        public event Action OnFillAnimationCompleted;

        public StatType Stat => stat;
        public bool IsAnimating => Anim.IsAnimating;
        public int DisplayedValue => Mathf.RoundToInt(Anim.Current);

        private BarFillAnimation Anim
        {
            get
            {
                if (animation == null)
                    animation = new BarFillAnimation(config != null ? config.FillDuration : 0.4f,
                        config == null || config.EaseOut);
                return animation;
            }
        }

        private void OnEnable()
        {
            ApplyConfig();
            Render();
        }

        public void Configure(HudConfig newConfig, StatType newStat, int min, int max)
        {
            config = newConfig;
            stat = newStat;
            minValue = min;
            maxValue = max <= min ? min + 1 : max;
            ApplyConfig();
            Render();
        }

        private void ApplyConfig()
        {
            ApplyName();
            segmented = false;
            if (config == null) return;

            Anim.Duration = config.FillDuration;
            Anim.EaseOut = config.EaseOut;
            if (background != null) background.color = config.BarBackgroundColor;
            if (frame != null) frame.color = config.BarFrameColor;
            if (config.TryGetBar(stat, out var visual))
            {
                segmented = visual.segmented;
                if (segmented && background != null)
                {
                    if (segments == null)
                    {
                        var host = new GameObject("Segments",typeof(RectTransform),typeof(SegmentedBarFill));
                        host.transform.SetParent(background.transform,false);
                        var rt = (RectTransform)host.transform;rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;
                        segments=host.GetComponent<SegmentedBarFill>();segments.BuildCells();
                    }
                    segments.Configure(visual.segmentArea,visual.fillColor);
                    background.color=Color.white;
                }
                fillColor = visual.fillColor;
                pixelSteps = visual.pixelSteps;
                // A placeholder has no icon drawn in it: an empty bar must look empty.
                fillStart = visual.barSlot.ShowsArt(visual.barArt) ? visual.fillStart : 0f;
                if (visual.barSlot.IsSet || visual.barArt != null)
                {
                    ArtBinding.Apply(fill, visual.barSlot, visual.barArt);
                    ArtBinding.Apply(background, visual.barSlot, visual.barArt);
                }
                if (icon != null)
                {
                    ArtBinding.Apply(icon, visual.iconSlot, visual.icon);
                    icon.enabled = visual.iconSlot.IsSet || visual.icon != null;
                }
            }
            else
            {
                Debug.LogWarning($"HudConfig has no visual for {stat}.", this);
            }
            if (segments != null) segments.gameObject.SetActive(segmented);
            if (fill != null)
            {
                fill.enabled = !segmented;
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            }
        }

        // Name shown by nameText; it comes from the balance data.
        public void SetDisplayName(string newName)
        {
            displayName = newName;
            ApplyName();
        }

        private void ApplyName()
        {
            if (nameText != null && !string.IsNullOrEmpty(displayName)) nameText.text = displayName;
        }

        public void SetInstant(int value)
        {
            Anim.Snap(Mathf.Clamp(value,minValue,maxValue));
            Render();
        }

        public void AnimateTo(int value)
        {
            AnimateTo(value, config != null ? config.FillDuration : 0.4f);
        }

        // Result screens can use a slower transition without changing the in-game HUD.
        public void AnimateTo(int value, float duration)
        {
            Anim.Duration = Mathf.Max(0, duration);
            Anim.SetTarget(Mathf.Clamp(value,minValue,maxValue));
            Render();
            if (!Anim.IsAnimating) OnFillAnimationCompleted?.Invoke();
        }

        private void Update()
        {
            bool finished = Anim.Tick(Time.unscaledDeltaTime);
            if (!Anim.IsAnimating && !warning && !finished) return;
            Render();
            if (finished) OnFillAnimationCompleted?.Invoke();
        }

        private void Render()
        {
            int shown = Mathf.RoundToInt(Anim.Current);
            float range = Mathf.Max(1, maxValue - minValue);
            float normalized = Mathf.Clamp01((Anim.Current - minValue) / range);
            float amount = segmented ? normalized : PixelSnap.Quantize(normalized, pixelSteps);

            float margin = config != null ? Mathf.Clamp(config.LowThreshold / 100f, 0, .49f) : 0;
            warning = config != null && (normalized <= margin || normalized >= 1f - margin);
            float brightness = 1f;
            Color color = fillColor;
            if (warning)
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * config.BlinkSpeed * Mathf.PI * 2f);
                brightness = Mathf.Lerp(config.LowMinBrightness, 1f, wave);
                color = new Color(fillColor.r * brightness, fillColor.g * brightness, fillColor.b * brightness, fillColor.a);
            }

            // Tint the track/icon too: an empty bar must still be visibly blinking.
            if (config != null)
            {
                Color track = segmented ? Color.white : config.BarBackgroundColor;
                if (background != null) background.color = new Color(track.r*brightness,track.g*brightness,track.b*brightness,track.a);
                if (icon != null) icon.color = new Color(brightness,brightness,brightness,1);
                Color border = config.BarFrameColor;
                if (frame != null) frame.color = new Color(border.r*brightness,border.g*brightness,border.b*brightness,border.a);
            }
            if (segmented && segments != null) segments.SetAmount(amount,color);
            if (fill != null && !segmented)
            {
                fill.fillAmount = BarFill.Remap(amount, fillStart);
                fill.color = color;
            }
            if (valueText != null && shown != shownValue)
            {
                shownValue = shown;
                valueText.text = shown.ToString();
            }
        }
    }
}
