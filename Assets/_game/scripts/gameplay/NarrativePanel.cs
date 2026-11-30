using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Shared presentation placeholder. No scene or phone prefab needs to be regenerated.
    public sealed class NarrativePanel : MonoBehaviour
    {
        private Text heading, body;
        private Image illustration;
        private RectTransform actions;
        private Font font;
        private GameObject previousSelection;
        public bool IsOpen => gameObject.activeSelf;

        public static NarrativePanel Create(Transform parent, Font font = null)
        {
            var host = new GameObject("NarrativePresentation", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            host.transform.SetParent(parent, false);
            var panel = host.AddComponent<NarrativePanel>();
            panel.font = font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            host.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            host.GetComponent<Canvas>().sortingOrder = 5000;
            var scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920,1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var backdrop = Rect("Backdrop",host.transform,Vector2.zero,Vector2.zero); Stretch(backdrop);
            backdrop.gameObject.AddComponent<Image>().color = new Color(0,0,0,.94f);
            var content = Rect("Content",backdrop,new Vector2(1200,940),Vector2.zero);
            panel.heading = panel.Label("Title",content,34,new Vector2(1120,80),new Vector2(0,390));
            panel.body = panel.Label("Body",content,27,new Vector2(1120,330),new Vector2(0,120));
            panel.body.alignment = TextAnchor.UpperLeft;
            var art = Rect("OptionalIllustration",content,new Vector2(900,150),new Vector2(0,-130));
            panel.illustration = art.gameObject.AddComponent<Image>(); panel.illustration.preserveAspect = true; panel.illustration.raycastTarget = false;
            var viewport = Rect("ResponseViewport",content,new Vector2(1120,250),new Vector2(0,-335));
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            var scroll = viewport.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false; scroll.viewport = viewport;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            panel.actions = Rect("Actions",viewport,Vector2.zero,Vector2.zero);
            panel.actions.anchorMin = new Vector2(0,1); panel.actions.anchorMax = Vector2.one; panel.actions.pivot = new Vector2(.5f,1);
            var layout = panel.actions.gameObject.AddComponent<VerticalLayoutGroup>(); layout.spacing = 12;
            layout.childControlHeight = true; layout.childControlWidth = true; layout.childForceExpandHeight = false;
            panel.actions.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = panel.actions;
            host.SetActive(false);
            return panel;
        }
        public void Show(string title, string text, Sprite sprite = null)
        {
            if (!IsOpen) previousSelection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            gameObject.SetActive(true);
            heading.text = title ?? ""; body.text = text ?? "";
            illustration.sprite = sprite; illustration.gameObject.SetActive(sprite != null);
            foreach (Transform child in actions) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        }
        public void AddButton(string label, Action selected)
        {
            var rect = Rect("ContinueOrResponse",actions,Vector2.zero,Vector2.zero);
            var image = rect.gameObject.AddComponent<Image>(); image.color = new Color(.2f,.24f,.32f);
            var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            var size = rect.gameObject.AddComponent<LayoutElement>(); size.minHeight = 64; size.preferredHeight = 76;
            var text = Label("Label",rect,22,Vector2.zero,Vector2.zero); text.text = label ?? "continuar"; Stretch(text.rectTransform);
            bool used = false;
            button.onClick.AddListener(() => { if (used) return; used = true; selected?.Invoke(); });
            if (EventSystem.current != null && actions.GetComponentsInChildren<Button>().Length == 1) button.Select();
        }
        public void Hide()
        {
            gameObject.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(previousSelection);
            previousSelection = null;
        }
        private Text Label(string name, Transform parent, int size, Vector2 dimensions, Vector2 position)
        {
            var text = Rect(name,parent,dimensions,position).gameObject.AddComponent<Text>();
            text.font = font; text.fontSize = size; text.color = Color.white; text.raycastTarget = false; text.supportRichText = false;
            text.alignment = TextAnchor.MiddleCenter; return text;
        }
        private static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 position)
        {
            var rect = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false); rect.sizeDelta = size; rect.anchoredPosition = position; return rect;
        }
        private static void Stretch(RectTransform rect) { rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero; }
    }
}
