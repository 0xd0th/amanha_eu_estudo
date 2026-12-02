using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Asset paths shared by the flow builders.
    public static class FlowPaths
    {
        public const string Art = "Assets/_game/art";
        public const string TitleArt = Art + "/ui/menus/title";
        public const string Hud = Art + "/ui/hud";
        public const string Phone = Hud + "/phone";
        public const string PixelTtf = Art + "/fonts/pressstart2p.ttf";
        public const string PixelFont = Art + "/fonts/pressstart2p_tmp.asset";
        public const string RoundedPanel = Phone + "/rounded_panel.png";
        public const string Bubble = Hud + "/elementos/botao_selecao.png";

        public const string FlowData = "Assets/_game/data/flow";
        public const string FlowConfig = FlowData + "/FlowConfig.asset";
        public const string FlowTexts = FlowData + "/FlowTexts.asset";
        public const string HubConfig = FlowData + "/HubConfig.asset";
        public const string PhoneData = "Assets/_game/data/phone";
        public const string GameConfig = "Assets/_game/data/game_rules/GameConfig.asset";
        public const string HudConfig = "Assets/_game/data/game_rules/HudConfig.asset";

        public const string UiPrefabs = "Assets/_game/prefabs/ui";
        public const string TitlePrefab = UiPrefabs + "/title_screen.prefab";
        public const string BubblePrefab = UiPrefabs + "/choice_bubble.prefab";
        public const string HudPrefab = UiPrefabs + "/HUD.prefab";
        public const string PhonePrefab = UiPrefabs + "/phone_home.prefab";
        public const string GameRootFolder = "Assets/_game/prefabs/Resources";
        public const string GameRootPrefab = GameRootFolder + "/game_root.prefab";

        public const string Scenes = "Assets/_game/scenes";
        public const string HomeScene = Scenes + "/02_home.unity";
        public const string DoomScene = Scenes + "/minigame_doomscroll.unity";

        public const string MinigameData = "Assets/_game/data/minigames";
        public const string Catalog = MinigameData + "/MinigameCatalog.asset";
        public const string GymConfig = MinigameData + "/GymConfig.asset";
        public const string DoomConfig = MinigameData + "/DoomscrollConfig.asset";
        public const string MinigamePrefabs = "Assets/_game/prefabs/minigames";
        public const string StatBarPrefab = UiPrefabs + "/StatBar.prefab";
        public const string Gym = Art + "/screens/gym";
        public const string Doom = Art + "/minigames/procrastinacao";
        public const string Hand = Hud + "/elementos/mao_telefone_desbloqueado.png";
    }

    // Small helpers to build uGUI hierarchies from code.
    public static class UiBuild
    {
        public static readonly Vector2 Reference = new Vector2(1920, 1080);
        public static readonly Color Yellow = new Color32(0xFF, 0xD2, 0x1F, 0xFF);

        public static bool CanRun()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode) return true;
            Debug.LogError("[Fluxo] Saia do modo Play antes de rodar este menu.");
            return false;
        }

        public static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Debug.LogError($"[Fluxo] Não encontrado: {path}. Rode os menus anteriores, na ordem.");
            return asset;
        }

        public static bool ConfirmOverwrite(string what)
        {
            return EditorUtility.DisplayDialog("Amanhã eu estudo",
                $"{what}\n\nSobrescrever? Ajustes manuais nesses arquivos serão perdidos (o GUID é mantido).",
                "Sobrescrever", "Cancelar");
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        // Centered anchors; position is an offset from the parent center.
        public static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static RectTransform Stretched(string name, Transform parent)
        {
            var rect = Rect(name, parent, Vector2.zero, Vector2.zero);
            Stretch(rect);
            return rect;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        public static void TopLeft(RectTransform rect, Vector2 fromTopLeft, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(fromTopLeft.x, -fromTopLeft.y);
            rect.sizeDelta = size;
        }

        public static Image Image(RectTransform rect, Sprite sprite, Color color, bool raycast = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            if (sprite != null && sprite.border != Vector4.zero) image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        public static TextMeshProUGUI Text(string name, Transform parent, Vector2 position, Vector2 size,
            TMP_FontAsset font, float fontSize, Color color)
        {
            var text = Rect(name, parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        public static Button Button(Graphic target, Color normal, Color highlighted)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            var colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = highlighted;
            colors.selectedColor = highlighted;
            colors.pressedColor = highlighted * new Color(.85f, .85f, .85f, 1f);
            colors.disabledColor = new Color(.5f, .5f, .5f, .6f);
            button.colors = colors;
            return button;
        }

        public static void ScreenCanvas(GameObject go, int sortingOrder, bool raycaster)
        {
            var canvas = go.GetComponent<Canvas>();
            if (canvas == null) canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Reference;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (raycaster) go.AddComponent<GraphicRaycaster>();
        }

        public static void Set(Object target, string field, Object value)
        {
            Edit(target, field, p => p.objectReferenceValue = value);
        }

        public static void SetVector(Object target, string field, Vector2 value)
        {
            Edit(target, field, p => p.vector2Value = value);
        }

        public static void SetArray(Object target, string field, params Object[] values)
        {
            Edit(target, field, p =>
            {
                p.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            });
        }

        public static void Edit(Object target, string field, System.Action<SerializedProperty> change)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Fluxo] Campo '{field}' não existe em {target.GetType().Name}.");
                return;
            }
            change(property);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
