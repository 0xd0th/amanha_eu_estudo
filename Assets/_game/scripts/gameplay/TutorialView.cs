using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Tutorial over the home or the exam: an almost opaque screen hides the busy background and one card
    // holds the text. On the pages about the HUD, the HUD stays lit with a caption beside each element and the card
    // moves aside. Built in code, so no scene or prefab changes. It blocks the clicks below; the pause (a
    // higher canvas) still opens over it.
    public class TutorialView : MonoBehaviour
    {
        // Above the home canvases and below the GameRoot overlays.
        private const int SortingOrder = 500;
        private const float FadeSeconds = 0.25f;
        private const float CaptionGap = 28f;
        private const float CaptionHeight = 44f;
        // Horizontal center of the card while the HUD is lit, so the captions fit on the left.
        private const float CardAside = 440f;
        private static readonly Vector2 CardSize = new Vector2(860f, 640f);
        private static readonly Color Dim = new Color32(0x07, 0x08, 0x12, 0xF2);
        private static readonly Color CardColor = new Color32(0x15, 0x17, 0x2B, 0xFF);
        private static readonly Color CaptionColor = new Color32(0x15, 0x17, 0x2B, 0xE6);
        private static readonly Color Yellow = new Color32(0xF9, 0xDA, 0x10, 0xFF);
        private static readonly Color Muted = new Color32(0x8A, 0x8F, 0xA8, 0xFF);

        private readonly List<Image> dots = new List<Image>();
        private TutorialConfig config;
        private HudView highlightedHud;
        private TMP_FontAsset font;
        private RectTransform root;
        private CanvasGroup group;
        private RectTransform card;
        private RectTransform captions;
        private TMP_Text title;
        private TMP_Text body;
        private TMP_Text nextText;
        private RectTransform nextButton;
        private RectTransform skipButton;
        private Canvas hudCanvas;
        private int hudOrder;
        private int page;

        public static TutorialView Show(TutorialConfig config, TMP_FontAsset font, Transform sceneParent = null, HudView hud = null)
        {
            var host = new GameObject("Tutorial", typeof(RectTransform));
            if (sceneParent != null) host.transform.SetParent(sceneParent, false);
            var view = host.AddComponent<TutorialView>();
            view.highlightedHud = hud;
            view.Build(config, font);
            return view;
        }

        private int PageCount => config.pages != null ? config.pages.Length : 0;

        private void Build(TutorialConfig newConfig, TMP_FontAsset newFont)
        {
            SoundEffects.Play("tutorial_open");
            config = newConfig;
            font = newFont;
            if (PageCount == 0)
            {
                Destroy(gameObject);
                return;
            }

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            root = (RectTransform)transform;

            Stretch(Box("Dim", root, Dim).rectTransform);
            BuildCard();
            BuildCaptions();
            Render();
        }

        private void BuildCard()
        {
            // A yellow frame with the dark card inside.
            card = Box("Card", root, Yellow).rectTransform;
            Center(card, Vector2.zero, CardSize + new Vector2(8f, 8f));
            Center(Box("Inside", card, CardColor).rectTransform, Vector2.zero, CardSize);

            Label("Header", card, config.title, new Vector2(0f, 272f), new Vector2(760f, 36f), 22f, Muted);
            title = Label("Title", card, string.Empty, new Vector2(0f, 210f), new Vector2(760f, 70f), 48f, Yellow);
            AutoSize(title, 28f);
            Center(Box("Line", card, Yellow).rectTransform, new Vector2(0f, 162f), new Vector2(160f, 6f));
            body = Label("Body", card, string.Empty, new Vector2(0f, -15f), new Vector2(760f, 320f), 32f,
                Color.white);
            AutoSize(body, 20f);
            body.lineSpacing = 12f;

            for (int i = 0; i < PageCount; i++)
            {
                var dot = Box($"Dot{i}", card, Muted);
                Center(dot.rectTransform, new Vector2((i - (PageCount - 1) * 0.5f) * 36f, -208f),
                    new Vector2(16f, 16f));
                dots.Add(dot);
            }

            skipButton = Button("Skip", config.skipLabel, new Vector2(240f, 70f), Color.clear, Muted, Close, out _);
            skipButton.anchoredPosition = new Vector2(-260f, -266f);
            nextButton = Button("Next", config.nextLabel, new Vector2(300f, 70f), Yellow, CardColor, Advance,
                out nextText);
        }

        private void Update()
        {
            if (group != null && group.alpha < 1f)
                group.alpha = Mathf.Min(1f, group.alpha + Time.unscaledDeltaTime / FadeSeconds);
        }

        private void Advance()
        {
            SoundEffects.Play("tutorial_click");
            page++;
            if (page >= PageCount) Close();
            else Render();
        }

        private void Close()
        {
            SoundEffects.Play("tutorial_click");
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            LightHud(false);
        }

        private void Render()
        {
            var current = config.pages[page];
            title.text = current.title;
            body.text = current.text;
            card.anchoredPosition = new Vector2(current.showHud && captions != null ? CardAside : 0f, 0f);
            for (int i = 0; i < dots.Count; i++) dots[i].color = i == page ? Yellow : Muted;

            bool last = page == PageCount - 1;
            nextText.text = last ? config.startLabel : config.nextLabel;
            skipButton.gameObject.SetActive(!last);
            nextButton.anchoredPosition = new Vector2(last ? 0f : 230f, -266f);

            LightHud(current.showHud);
            // Nothing stays selected: the space bar must not press a button.
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        // Draws the HUD above the dimmed screen, or back below it.
        private void LightHud(bool lit)
        {
            if (hudCanvas != null) hudCanvas.sortingOrder = lit ? SortingOrder + 1 : hudOrder;
            if (captions != null) captions.gameObject.SetActive(lit);
        }

        // One caption beside each bar and the calendar, on a layer above the lit HUD.
        private void BuildCaptions()
        {
            var hud = highlightedHud != null ? highlightedHud : FindAnyObjectByType<HudView>();
            if (hud == null) return;
            var canvas = hud.GetComponentInParent<Canvas>();
            if (canvas == null) return;
            hudCanvas = canvas.rootCanvas;
            hudOrder = hudCanvas.sortingOrder;

            captions = Child("Captions", root);
            Stretch(captions);
            var layer = captions.gameObject.AddComponent<Canvas>();
            layer.overrideSorting = true;
            layer.sortingOrder = SortingOrder + 2;
            Canvas.ForceUpdateCanvases();

            foreach (var bar in hud.GetComponentsInChildren<StatBarView>())
                Caption((RectTransform)bar.transform, CaptionOf(HudMeters.MeterOf(bar.Stat)));
            var calendar = hud.GetComponentInChildren<CalendarView>();
            if (calendar != null) Caption((RectTransform)calendar.transform, config.daysLabel);
        }

        private string CaptionOf(Meter meter)
        {
            switch (meter)
            {
                case Meter.Physical: return config.physicalLabel;
                case Meter.Psychological: return config.psychologicalLabel;
                default: return config.socialLabel;
            }
        }

        private void Caption(RectTransform target, string text)
        {
            // Measured on what is drawn: the root rect of a HUD element may be empty.
            var graphics = target.GetComponentsInChildren<Graphic>();
            if (graphics.Length == 0) return;
            var corners = new Vector3[4];
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            foreach (var graphic in graphics)
            {
                graphic.rectTransform.GetWorldCorners(corners);
                foreach (Vector2 corner in corners)
                {
                    min = Vector2.Min(min, corner);
                    max = Vector2.Max(max, corner);
                }
            }
            // Overlay canvases: world corners are screen pixels.
            var rightMiddle = new Vector2(max.x, (min.y + max.y) * 0.5f);
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(captions, rightMiddle, null,
                    out var point)) return;

            var box = Box("Caption", captions, CaptionColor).rectTransform;
            var label = Label("Text", box, text, Vector2.zero, Vector2.zero, 22f, Color.white);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            var size = new Vector2(label.GetPreferredValues(text).x + 32f, CaptionHeight);
            Center(box, point + new Vector2(CaptionGap, 0f), size);
            box.pivot = new Vector2(0f, 0.5f);
            label.rectTransform.sizeDelta = size;
            // A small yellow mark pointing to the element.
            var mark = Box("Mark", box, Yellow).rectTransform;
            Center(mark, Vector2.zero, new Vector2(6f, CaptionHeight));
            mark.anchorMin = mark.anchorMax = new Vector2(0f, 0.5f);
        }

        private RectTransform Button(string name, string text, Vector2 size, Color back, Color front,
            UnityEngine.Events.UnityAction clicked, out TMP_Text label)
        {
            var image = Box(name, card, back);
            image.raycastTarget = true;
            Center(image.rectTransform, Vector2.zero, size);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(clicked);
            label = Label("Text", image.rectTransform, text, Vector2.zero, size, 30f, front);
            return image.rectTransform;
        }

        private TMP_Text Label(string name, RectTransform parent, string text, Vector2 position, Vector2 size,
            float fontSize, Color color)
        {
            var rect = Child(name, parent);
            Center(rect, position, size);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }

        private static void AutoSize(TMP_Text label, float smallest)
        {
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = smallest;
            label.enableAutoSizing = true;
        }

        private static Image Box(string name, RectTransform parent, Color color)
        {
            var image = Child(name, parent).gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static RectTransform Child(string name, RectTransform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Center(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
