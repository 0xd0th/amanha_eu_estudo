using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    // One scene-local overlay, shared by mouse hover and keyboard focus.
    public sealed class ChoiceImpactHint : MonoBehaviour
    {
        private static ChoiceImpactHint instance;
        private Image[] icons;
        private ChoiceImpactHover owner;
        private ChoiceHintConfig config;
        public static void Show(ChoiceImpactHover source, int mask)
        {
            if (mask == 0) { Hide(source); return; }
            if (instance == null)
            {
                var settings = Resources.Load<ChoiceHintConfig>("choice_hint_config");
                if (settings == null) return;
                var host = new GameObject("ChoiceImpactHint", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(host, source.gameObject.scene);
                instance = host.AddComponent<ChoiceImpactHint>();
                instance.config = settings;
                var canvas = host.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 4600;
                var scaler = host.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920,1080);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
                instance.icons = new Image[3];
                Sprite[] sprites = { settings.psychological, settings.social, settings.physical };
                for (int i = 0; i < 3; i++)
                {
                    var icon = new GameObject("StatusIcon" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
                    icon.transform.SetParent(host.transform, false);
                    icon.sprite = sprites[i]; icon.preserveAspect = true; icon.raycastTarget = false;
                    var rect = icon.rectTransform;
                    rect.anchorMin = rect.anchorMax = new Vector2(.5f,0);
                    rect.pivot = new Vector2(.5f,0);
                    rect.sizeDelta = Vector2.one * settings.iconSize;
                    instance.icons[i] = icon;
                }
            }
            instance.owner = source;
            int count = 0;
            for (int i = 0; i < 3; i++) if ((mask & (1 << i)) != 0) count++;
            int index = 0;
            for (int i = 0; i < 3; i++)
            {
                bool visible = (mask & (1 << i)) != 0;
                instance.icons[i].gameObject.SetActive(visible);
                if (!visible) continue;
                instance.icons[i].rectTransform.anchoredPosition = new Vector2(
                    (index++ - (count - 1) * .5f) * (instance.config.iconSize + instance.config.spacing), instance.config.bottomMargin);
            }
        }
        public static void Hide(ChoiceImpactHover source)
        {
            if (instance == null || instance.owner != source) return;
            instance.owner = null;
            foreach (var icon in instance.icons) icon.gameObject.SetActive(false);
        }
        private void OnDestroy() { if (instance == this) instance = null; }
    }
}
