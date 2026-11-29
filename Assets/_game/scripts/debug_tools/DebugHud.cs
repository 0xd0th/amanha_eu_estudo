using System;
using System.Text;
using AmanhaEuEstudo.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmanhaEuEstudo.DebugTools
{
    // Throwaway test UI built entirely from code. Not the real HUD: it only listens to GameManager events.
    // It shows the effects of every alternative, which the game itself must never do.
    public class DebugHud : MonoBehaviour
    {
        private GameManager manager;
        private Text statusText;
        private Text messageText;
        private RectTransform choicesRoot;
        private bool dirty = true;
        private Font font;

        // Layout only. Defaults fill the screen (B02 scene); the B08 scene moves the panel to the
        // bottom/center so it does not cover the HUD.
        [SerializeField] private Vector2 panelAnchorMin = Vector2.zero;
        [SerializeField] private Vector2 panelAnchorMax = Vector2.one;

        private void Awake()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureEventSystem();
            BuildLayout();
        }

        private void OnEnable()
        {
            manager = GameManager.Instance;
            if (manager == null)
            {
                Debug.LogError("DebugHud needs a GameManager with data in the scene.", this);
                return;
            }
            manager.OnStageChanged += HandleStageChanged;
            manager.OnDecisionResolved += HandleDecision;
            manager.OnImbalance += HandleImbalance;
            manager.OnFinalDayReached += HandleFinalDay;
            manager.OnGameRestarted += HandleRestarted;
            dirty = true;
        }

        private void OnDisable()
        {
            if (manager == null) return;
            manager.OnStageChanged -= HandleStageChanged;
            manager.OnDecisionResolved -= HandleDecision;
            manager.OnImbalance -= HandleImbalance;
            manager.OnFinalDayReached -= HandleFinalDay;
            manager.OnGameRestarted -= HandleRestarted;
            manager = null;
        }

        private void LateUpdate()
        {
            if (!dirty || manager == null || manager.Match == null) return;
            dirty = false;
            Refresh();
        }

        private void HandleStageChanged(DayStage stage) { dirty = true; }
        private void HandleDecision(DecisionRecord record) { dirty = true; }

        private void HandleImbalance(Meter meter, MeterSide side)
        {
            messageText.text = $"DESEQUILÍBRIO: {NameOf(meter)} no extremo {(side == MeterSide.Low ? "baixo" : "alto")}.";
            dirty = true;
        }

        private void HandleFinalDay()
        {
            messageText.text = "Dia final alcançado (OnFinalDayReached). A prova entra aqui.";
            dirty = true;
        }

        private void HandleRestarted()
        {
            messageText.text = "";
            dirty = true;
        }

        private void Refresh()
        {
            var state = manager.Match;
            var sb = new StringBuilder();
            sb.AppendLine($"Dia {state.day} / {manager.Balance.totalDays}   |   {state.stage}   |   {state.phase}");
            for (int i = 0; i < Meters.Count; i++)
            {
                var meter = (Meter)i;
                sb.AppendLine($"{NameOf(meter)}: {state.Get(meter)}");
            }
            if (state.history.Count > 0)
            {
                var last = state.history[state.history.Count - 1];
                sb.Append($"Última: {last.eventId}/{last.alternativeId}");
                foreach (var part in last.parts) sb.Append($"   {part.source} {part.effect}");
            }
            statusText.text = sb.ToString();

            for (int i = choicesRoot.childCount - 1; i >= 0; i--)
            {
                var old = choicesRoot.GetChild(i);
                old.SetParent(null); // Destroy is deferred; detach so layout ignores it this frame
                Destroy(old.gameObject);
            }

            string eventId = manager.CurrentEvent?.id;
            var alternatives = manager.GetAvailableAlternatives();
            foreach (var alternative in alternatives)
                CreateAlternativeRow(eventId, alternative);
            if (state.phase == MatchPhase.Playing && alternatives.Count == 0)
                messageText.text = "O catálogo não tem evento para este estágio.";
        }

        private void CreateAlternativeRow(string eventId, AlternativeDefinition alternative)
        {
            string id = alternative.id;
            string description = $"{alternative.text}   {alternative.effect}   {string.Join(",", alternative.tags)}";
            Action<MinigameOutcome> apply = outcome => manager.ApplyDecision(eventId, id, outcome);
            switch (alternative.minigame)
            {
                case MinigameKind.Lesson:
                    CreateChoiceRow(choicesRoot, description,
                        ("0 acertos", () => apply(MinigameOutcome.Lesson(0))),
                        ("1 acerto", () => apply(MinigameOutcome.Lesson(1))),
                        ("2 acertos", () => apply(MinigameOutcome.Lesson(2))));
                    break;
                case MinigameKind.Gym:
                    CreateChoiceRow(choicesRoot, description,
                        ("concluiu", () => apply(MinigameOutcome.Gym(true))),
                        ("não concluiu", () => apply(MinigameOutcome.Gym(false))));
                    break;
                default:
                    CreateChoiceRow(choicesRoot, description, ("escolher", () => apply(MinigameOutcome.None)));
                    break;
            }
        }

        private string NameOf(Meter meter)
        {
            var names = manager.Balance.meterNames;
            int index = (int)meter;
            return names != null && index < names.Length && !string.IsNullOrEmpty(names[index])
                ? names[index]
                : meter.ToString();
        }

        private static void EnsureEventSystem()
        {
            var es = FindAnyObjectByType<EventSystem>();
            if (es == null)
                es = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();

            // The project uses the new Input System only; the legacy module would throw.
            var legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null) Destroy(legacy);
            if (es.GetComponent<InputSystemUIInputModule>() == null)
                es.gameObject.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildLayout()
        {
            var canvasGo = new GameObject("DebugCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(VerticalLayoutGroup));
            panel.transform.SetParent(canvasGo.transform, false);
            var panelRt = (RectTransform)panel.transform;
            panelRt.anchorMin = panelAnchorMin;
            panelRt.anchorMax = panelAnchorMax;
            panelRt.offsetMin = new Vector2(30, 30);
            panelRt.offsetMax = new Vector2(-30, -30);
            var layout = panel.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            statusText = CreateText(panel.transform, 22, Color.white, 160);
            messageText = CreateText(panel.transform, 24, new Color(1f, 0.4f, 0.4f), 34);

            var choices = new GameObject("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choices.transform.SetParent(panel.transform, false);
            choicesRoot = (RectTransform)choices.transform;
            var cl = choices.GetComponent<VerticalLayoutGroup>();
            cl.spacing = 8;
            cl.childControlWidth = true;
            cl.childControlHeight = true;
            cl.childForceExpandWidth = true;
            cl.childForceExpandHeight = false;
            choices.AddComponent<LayoutElement>().flexibleHeight = 1;

            CreateButton(panel.transform, "Reiniciar", () => manager?.RestartGame());
        }

        private Text CreateText(Transform parent, int size, Color color, float height)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            go.GetComponent<LayoutElement>().preferredHeight = height;
            return t;
        }

        // One row per alternative: description on the left, one button per result on the right.
        private void CreateChoiceRow(Transform parent, string description,
            params (string label, UnityEngine.Events.UnityAction onClick)[] buttons)
        {
            var row = new GameObject("ChoiceRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            row.GetComponent<LayoutElement>().preferredHeight = 40;
            var h = row.GetComponent<HorizontalLayoutGroup>();
            h.spacing = 6;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;

            var textGo = new GameObject("Description", typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            textGo.transform.SetParent(row.transform, false);
            var t = textGo.GetComponent<Text>();
            t.font = font;
            t.fontSize = 14;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleLeft;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.text = description;
            t.raycastTarget = false;
            textGo.GetComponent<LayoutElement>().flexibleWidth = 1;

            foreach (var (label, onClick) in buttons) CreateRowButton(row.transform, label, onClick);
        }

        private void CreateRowButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            var button = CreateButton(parent, label, onClick);
            var le = button.GetComponent<LayoutElement>();
            le.preferredHeight = -1;
            le.preferredWidth = 150;
            var text = button.GetComponentInChildren<Text>();
            text.fontSize = 15;
            text.alignment = TextAnchor.MiddleCenter;
        }

        private Button CreateButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = new Color(0.25f, 0.25f, 0.3f);
            go.GetComponent<LayoutElement>().preferredHeight = 48;
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(onClick);

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var rt = (RectTransform)textGo.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(12, 0);
            rt.offsetMax = new Vector2(-12, 0);
            var t = textGo.GetComponent<Text>();
            t.font = font;
            t.fontSize = 22;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleLeft;
            t.text = label;
            return button;
        }
    }
}
