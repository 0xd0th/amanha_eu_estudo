using AmanhaEuEstudo.Gameplay;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Builds the 02_home hub (storyboard frames 14, 20-28, 37 and 51).
    public static class HomeSceneBuilder
    {
        private static readonly string[,] AppIcons =
        {
            { "college", "app_facul" }, { "gym", "app_gym" }, { "transport", "app_uber" },
            { "instagram", "app_insta" }, { "tiktok", "app_toktok" }, { "spark", "app_spark" },
            { "settings", "opt_config" }, { "accessibility", "opt_acess" }, { "exit", "opt_sair" },
        };

        // Phone order: brain, people, heart.
        private static readonly string[] StatusIcons = { "status_psi", "status_social", "status_saude" };

        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(FlowPaths.HomeScene) != null
                && !UiBuild.ConfirmOverwrite($"{FlowPaths.HomeScene} já existe.")) return;
            if (!HasPrerequisites()) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Loaded after NewScene: creating a scene can unload assets that nothing references yet.
            var rootPrefab = UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab);
            var bubblePrefab = UiBuild.Load<GameObject>(FlowPaths.BubblePrefab);
            var hudPrefab = UiBuild.Load<GameObject>(FlowPaths.HudPrefab);
            var phonePrefab = UiBuild.Load<GameObject>(FlowPaths.PhonePrefab);
            var hubConfig = UiBuild.Load<HubConfig>(FlowPaths.HubConfig);
            var font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            var bubbleSprite = UiBuild.Load<Sprite>(FlowPaths.Bubble);
            if (!hubConfig.TryGetLayout(AmanhaEuEstudo.Core.TimeOfDay.Morning, out var morning))
            {
                Debug.LogError("[Fluxo] HubConfig sem o layout da manhã.");
                return;
            }

            var camera = new GameObject("MainCamera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0, -10);
            var cam = camera.GetComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var ensurer = new GameObject("GameRootEnsurer", typeof(GameRootEnsurer));
            UiBuild.Set(ensurer.GetComponent<GameRootEnsurer>(), "prefab", rootPrefab.GetComponent<GameRoot>());

            // Background
            var backCanvas = new GameObject("BackgroundCanvas", typeof(RectTransform));
            UiBuild.ScreenCanvas(backCanvas, -10, false);
            var background = UiBuild.Image(UiBuild.Rect("Background", backCanvas.transform, Vector2.zero,
                UiBuild.Reference), morning.background, Color.white);
            var fitter = background.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = morning.background.rect.width / morning.background.rect.height;
            var shade = UiBuild.Image(UiBuild.Stretched("Shade", backCanvas.transform), null, morning.shade);

            // Phone (Said's prefab; changes stay in this instance)
            var phone = (GameObject)PrefabUtility.InstantiatePrefab(phonePrefab, scene);
            phone.name = "PhoneHome";
            var composition = AdjustPhone(phone);
            composition.anchoredPosition = morning.phonePosition;
            composition.localScale = Vector3.one * hubConfig.phoneScale;
            RecordOverrides(phone);

            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, scene);
            hud.name = "HUD";

            // Bubbles
            var hubCanvas = new GameObject("HubCanvas", typeof(RectTransform));
            UiBuild.ScreenCanvas(hubCanvas, 120, true);
            var bubbles = new Object[2];
            for (int i = 0; i < bubbles.Length; i++)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(bubblePrefab, hubCanvas.transform);
                instance.name = i == 0 ? "ChoiceBubbleTop" : "ChoiceBubbleBottom";
                ((RectTransform)instance.transform).anchoredPosition = morning.bubblePositions[i];
                instance.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
                bubbles[i] = instance.GetComponent<ChoiceBubbleView>();
            }
            var moreImage = UiBuild.Image(UiBuild.Rect("MoreButton", hubCanvas.transform, new Vector2(790, -460),
                new Vector2(250, 120)), bubbleSprite, Color.white);
            var more = UiBuild.Button(moreImage, Color.white, UiBuild.Yellow);
            var moreLabel = UiBuild.Text("Label", moreImage.transform, Vector2.zero, new Vector2(230, 60), font, 28,
                Color.black);
            moreLabel.text = hubConfig.moreLabel;
            more.gameObject.SetActive(false);

            // Controller
            var hub = new GameObject("Hub", typeof(HubController), typeof(PhoneHomeAdapter));
            var adapter = hub.GetComponent<PhoneHomeAdapter>();
            UiBuild.Set(adapter, "phone", phone.GetComponent<PhoneHomeController>());
            UiBuild.Set(adapter, "composition", composition);
            var controller = hub.GetComponent<HubController>();
            UiBuild.Set(controller, "config", hubConfig);
            UiBuild.Set(controller, "background", background);
            UiBuild.Set(controller, "backgroundFitter", fitter);
            UiBuild.Set(controller, "shade", shade);
            UiBuild.Set(controller, "phone", adapter);
            UiBuild.SetArray(controller, "bubbles", bubbles);
            UiBuild.Set(controller, "moreButton", more);
            UiBuild.Set(controller, "moreLabel", moreLabel);

            EditorSceneManager.SaveScene(scene, FlowPaths.HomeScene);
            Debug.Log($"[Fluxo] Criada: {FlowPaths.HomeScene}");
        }

        private static bool HasPrerequisites()
        {
            return UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab) != null
                && UiBuild.Load<GameObject>(FlowPaths.BubblePrefab) != null
                && UiBuild.Load<GameObject>(FlowPaths.HudPrefab) != null
                && UiBuild.Load<GameObject>(FlowPaths.PhonePrefab) != null
                && UiBuild.Load<HubConfig>(FlowPaths.HubConfig) != null
                && UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont) != null;
        }

        private static RectTransform AdjustPhone(GameObject phone)
        {
            var root = phone.transform;
            // The hub draws its own background per period.
            root.Find("Background").gameObject.SetActive(false);
            root.Find("BackgroundShade").gameObject.SetActive(false);

            var circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            foreach (var tile in phone.GetComponentsInChildren<PhoneAppTile>(true)) AdjustTile(tile, circle);

            var status = root.Find("Composition/PhoneScreen/StatusPanel");
            for (int i = 0; i < StatusIcons.Length; i++)
            {
                var holder = status.Find($"StatusPlaceholder{i + 1}");
                var image = holder.GetComponent<Image>();
                image.sprite = circle;
                image.color = new Color(1, 1, 1, 0.55f);
                holder.gameObject.AddComponent<Mask>().showMaskGraphic = true;
                holder.Find("Placeholder").gameObject.SetActive(false);
                var icon = UiBuild.Image(UiBuild.Rect("Icon", holder, Vector2.zero, new Vector2(92, 92)),
                    Phone(StatusIcons[i]), new Color(1, 1, 1, 0.75f));
                icon.preserveAspect = true;
            }
            return (RectTransform)root.Find("Composition");
        }

        private static Sprite Phone(string name)
        {
            return UiBuild.Load<Sprite>($"{FlowPaths.Phone}/{name}.png");
        }

        private static void AdjustTile(PhoneAppTile tile, Sprite circle)
        {
            Sprite sprite = null;
            for (int i = 0; i < AppIcons.GetLength(0); i++)
                if (AppIcons[i, 0] == tile.appId) sprite = Phone(AppIcons[i, 1]);
            if (sprite == null) return;

            tile.iconSprite = sprite;
            tile.icon.sprite = sprite;
            tile.icon.enabled = true;
            tile.icon.preserveAspect = false;
            tile.icon.rectTransform.sizeDelta = new Vector2(100, 100);
            tile.placeholder.gameObject.SetActive(false);

            // Rounded tile: the background clips the square icon art.
            var background = (Image)tile.button.targetGraphic;
            background.color = Color.white;
            if (background.GetComponent<Mask>() == null)
                background.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            // Notification dots (frame 14).
            if (tile.appId == "instagram" || tile.appId == "tiktok")
                UiBuild.Image(UiBuild.Rect("NotificationDot", tile.transform, new Vector2(46, 62),
                    new Vector2(32, 32)), circle, new Color32(0xFF, 0x30, 0x30, 0xFF));
        }

        // Without this, property changes made by code on a prefab instance are lost when saving.
        private static void RecordOverrides(GameObject instance)
        {
            foreach (var transform in instance.GetComponentsInChildren<Transform>(true))
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(transform.gameObject);
                foreach (var component in transform.GetComponents<Component>())
                    PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            }
        }
    }
}
