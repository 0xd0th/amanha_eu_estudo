using System;
using System.Collections.Generic;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // A readable exam screen built over the combat, which keeps its own rules: boss on top, the last
    // messages in the middle, the player at the bottom left and the three actions beside them. The actions
    // stay locked until the messages of the turn have been shown.
    public class BossHudView : MonoBehaviour
    {
        private const int SortingOrder = 50;
        private const int MessageLines = 4;
        // The boss answers one second after the player.
        private const float TurnSeconds = 1.2f;
        private const float MessageSeconds = 0.8f;
        private static readonly Color Panel = new Color32(0x12, 0x14, 0x26, 0xE8);
        private static readonly Color Empty = new Color32(0x30, 0x33, 0x4A, 0xFF);
        private static readonly Color Yellow = new Color32(0xF9, 0xDA, 0x10, 0xFF);
        private static readonly Color Muted = new Color32(0x9A, 0x9F, 0xB8, 0xFF);
        private static readonly Color Red = new Color32(0xE0, 0x3C, 0x3C, 0xFF);
        private static readonly Color Blue = new Color32(0x3C, 0x8C, 0xEB, 0xFF);

        private sealed class Bar
        {
            public RectTransform fill;
            public TMP_Text label;

            public void Set(string name, float value, float max)
            {
                fill.anchorMax = new Vector2(max > 0f ? Mathf.Clamp01(value / max) : 0f, 1f);
                label.text = $"{name}  {Mathf.CeilToInt(Mathf.Max(0f, value))} / {Mathf.CeilToInt(max)}";
            }
        }

        private readonly List<string> messages = new List<string>();
        private readonly List<Button> actions = new List<Button>();
        private TurnBasedManager combat;
        private BossHudTexts texts;
        private TMP_FontAsset font;
        // The combat writes its messages here, one at a time.
        private TextMeshProUGUI source;
        private TMP_Text log;
        private TMP_Text status;
        private GameObject actionRow;
        private Bar bossHealth;
        private Bar health;
        private Bar focus;
        private string lastMessage = string.Empty;
        private float readyAt;
        private bool ended;

        // Call before the Start of the combat.
        public void Build(TurnBasedManager newCombat, BossHudTexts newTexts, Sprite background, Sprite boss)
        {
            combat = newCombat;
            texts = newTexts;
            font = combat.healthText != null ? combat.healthText.font : null;

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            var root = (RectTransform)transform;

            BuildBackground(root, background);

            Label(root, texts.bossName, new Vector2(0f, 490f), new Vector2(900f, 60f), 48f, Yellow);
            bossHealth = BuildBar(root, new Vector2(0f, 430f), new Vector2(900f, 46f), Red);
            if (boss != null)
            {
                var picture = Box("Boss", root, Color.white, new Vector2(0f, 205f), new Vector2(380f, 380f));
                picture.sprite = boss;
                picture.preserveAspect = true;
            }

            var logPanel = Box("Log", root, Panel, new Vector2(0f, -125f), new Vector2(1400f, 230f));
            log = Label(logPanel.rectTransform, string.Empty, Vector2.zero, new Vector2(1340f, 200f), 30f,
                Color.white);

            var player = Box("Player", root, Panel, new Vector2(-640f, -390f), new Vector2(540f, 250f))
                .rectTransform;
            Label(player, texts.playerName, new Vector2(0f, 92f), new Vector2(500f, 44f), 34f, Yellow);
            health = BuildBar(player, new Vector2(0f, 38f), new Vector2(490f, 40f), Red);
            focus = BuildBar(player, new Vector2(0f, -14f), new Vector2(490f, 40f), Blue);
            status = Label(player, string.Empty, new Vector2(0f, -76f), new Vector2(500f, 66f), 24f, Color.white);

            var row = Child("Actions", root);
            Center(row, new Vector2(290f, -365f), new Vector2(1240f, 200f));
            actionRow = row.gameObject;
            AddAction(row, -420f, texts.attack, texts.attackHelp, combat.ActionAttack);
            AddAction(row, 0f, texts.concentrate, texts.concentrateHelp, combat.ActionSkillFocus);
            AddAction(row, 420f, texts.cleanMind, texts.cleanMindHelp, combat.ActionSkillCleanMind);

            Label(root, texts.hint, new Vector2(290f, -495f), new Vector2(1240f, 44f), 22f, Muted);

            // An invisible text receives the messages of the combat.
            source = Label(root, string.Empty, Vector2.zero, new Vector2(10f, 10f), 10f, Color.clear);
            combat.battleLogText = source;
            combat.messageDisplayDelay = MessageSeconds;
        }

        // The battle is over: no more actions.
        public void End()
        {
            ended = true;
            if (actionRow != null) actionRow.SetActive(false);
        }

        private void Update()
        {
            if (combat == null) return;
            bossHealth.Set(texts.health, combat.bossCurrentHealth, combat.bossMaxHealth);
            health.Set(texts.health, combat.currentHealth, combat.maxHealth);
            focus.Set(texts.focus, combat.currentFocus, combat.maxFocus);

            bool distracted = combat.isPlayerStunnedByDistraction;
            bool doubt = combat.hasNegativeStatus;
            status.text = distracted ? texts.distracted : doubt ? texts.doubt : texts.normal;
            status.color = distracted || doubt ? Yellow : Muted;

            ReadMessage();
            if (ended) return;
            bool ready = Time.time >= readyAt;
            foreach (var action in actions) action.interactable = ready;
        }

        private void ReadMessage()
        {
            string message = source.text;
            if (string.IsNullOrEmpty(message) || message == lastMessage) return;
            lastMessage = message;
            messages.Add(message);
            if (messages.Count > MessageLines) messages.RemoveAt(0);

            var lines = new string[messages.Count];
            for (int i = 0; i < lines.Length; i++)
                lines[i] = i == lines.Length - 1 ? messages[i] : $"<color=#8A8FA8>{messages[i]}</color>";
            log.text = string.Join("\n", lines);
            // The next message of the queue comes after this time: wait for it before the next action.
            readyAt = Mathf.Max(readyAt, Time.time + MessageSeconds + 0.1f);
        }

        // Scaled time: the pause also holds the actions.
        private void Act(Action action)
        {
            if (ended || Time.time < readyAt) return;
            readyAt = Time.time + TurnSeconds;
            action();
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        private void AddAction(RectTransform parent, float x, string title, string help, Action action)
        {
            var image = Box(title, parent, Color.white, new Vector2(x, 0f), new Vector2(390f, 180f));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.normalColor = Panel;
            colors.highlightedColor = new Color32(0x33, 0x38, 0x66, 0xFF);
            colors.pressedColor = new Color32(0x4A, 0x50, 0x8C, 0xFF);
            colors.selectedColor = Panel;
            colors.disabledColor = new Color32(0x12, 0x14, 0x26, 0x70);
            button.colors = colors;
            button.onClick.AddListener(() => Act(action));
            actions.Add(button);

            Label(image.rectTransform, title, new Vector2(0f, 38f), new Vector2(370f, 60f), 38f, Yellow);
            Label(image.rectTransform, help, new Vector2(0f, -36f), new Vector2(350f, 80f), 24f, Color.white);
        }

        private static void BuildBackground(RectTransform root, Sprite background)
        {
            var back = Box("Background", root, background != null ? Color.white : Panel, Vector2.zero, Vector2.zero);
            Stretch(back.rectTransform);
            // Blocks clicks on anything below.
            back.raycastTarget = true;
            if (background != null)
            {
                back.sprite = background;
                var fitter = back.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectRatio = background.rect.width / background.rect.height;
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            }
            Stretch(Box("Shade", root, new Color(0f, 0f, 0f, 0.5f), Vector2.zero, Vector2.zero).rectTransform);
        }

        private Bar BuildBar(RectTransform parent, Vector2 position, Vector2 size, Color color)
        {
            var back = Box("Bar", parent, Empty, position, size).rectTransform;
            var fill = Box("Fill", back, color, Vector2.zero, Vector2.zero).rectTransform;
            Stretch(fill);
            return new Bar
            {
                fill = fill,
                label = Label(back, string.Empty, Vector2.zero, size, size.y * 0.58f, Color.white),
            };
        }

        private TextMeshProUGUI Label(RectTransform parent, string text, Vector2 position, Vector2 size, float fontSize,
            Color color)
        {
            var rect = Child("Text", parent);
            Center(rect, position, size);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) label.font = font;
            label.text = text;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            label.fontSize = fontSize;
            label.fontSizeMax = fontSize;
            label.fontSizeMin = fontSize * 0.6f;
            label.enableAutoSizing = true;
            return label;
        }

        private static Image Box(string name, RectTransform parent, Color color, Vector2 position, Vector2 size)
        {
            var rect = Child(name, parent);
            Center(rect, position, size);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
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
