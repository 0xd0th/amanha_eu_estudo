using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Builds title_screen, choice_bubble and game_root prefabs. Positions come from storyboard frames
    // 07, 08 and 11, as offsets from the screen center at 1920x1080.
    public static class FlowScreensBuilder
    {
        private static TMP_FontAsset font;
        private static Sprite panel;
        private static Sprite bubble;
        private static Sprite circle;

        [MenuItem("Tools/Amanhã eu estudo/Fase 1/2 - Criar GameRoot e telas", priority = 102)]
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            bool exists = File.Exists(FlowPaths.TitlePrefab) || File.Exists(FlowPaths.BubblePrefab)
                || File.Exists(FlowPaths.GameRootPrefab);
            if (exists && !UiBuild.ConfirmOverwrite(
                    "title_screen, choice_bubble e game_root já existem. Depois, rode 'Criar cena 02_home' de novo."))
                return;
            if (!LoadShared()) return;

            var gameConfig = UiBuild.Load<GameConfig>(FlowPaths.GameConfig);
            var flowConfig = UiBuild.Load<FlowConfig>(FlowPaths.FlowConfig);
            var texts = UiBuild.Load<FlowTexts>(FlowPaths.FlowTexts);
            if (gameConfig == null || flowConfig == null || texts == null) return;

            UiBuild.EnsureFolder(FlowPaths.UiPrefabs);
            UiBuild.EnsureFolder(FlowPaths.GameRootFolder);
            if (!BuildTitle()) return;
            BuildBubble();
            BuildGameRoot(gameConfig, flowConfig, texts);
            AssetDatabase.SaveAssets();
            Debug.Log("[Fluxo] GameRoot e telas criados.");
        }

        private static bool LoadShared()
        {
            font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            panel = UiBuild.Load<Sprite>(FlowPaths.RoundedPanel);
            bubble = UiBuild.Load<Sprite>(FlowPaths.Bubble);
            circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            return font != null && panel != null && bubble != null;
        }

        private static void Save(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log($"[Fluxo] Salvo: {path}");
        }

        // ---------------------------------------------------------------- title (frames 07 and 08)

        private static bool BuildTitle()
        {
            var background = UiBuild.Load<Sprite>(FlowPaths.Art + "/screens/opening/splash_screen.png");
            var hand = UiBuild.Load<Sprite>(FlowPaths.Hud + "/elementos/mao_telefone_desbloqueado.png");
            var gear = UiBuild.Load<Sprite>(FlowPaths.Phone + "/opt_config.png");
            var exit = UiBuild.Load<Sprite>(FlowPaths.TitleArt + "/icone_sair.png");
            if (background == null || hand == null || gear == null || exit == null) return false;
            // Optional art: a tinted placeholder is used while it is missing (Docs/ASSETS-FALTANDO.md).
            var yellowButton = AssetDatabase.LoadAssetAtPath<Sprite>(FlowPaths.TitleArt + "/botao_amarelo.png");

            var root = new GameObject("TitleScreen", typeof(RectTransform), typeof(TitleScreenView));
            UiBuild.Stretch((RectTransform)root.transform);
            var view = root.GetComponent<TitleScreenView>();

            var back = UiBuild.Image(UiBuild.Rect("Background", root.transform, Vector2.zero, UiBuild.Reference),
                background, Color.white, true);
            var fit = back.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = background.rect.width / background.rect.height;

            var composition = UiBuild.Rect("Composition", root.transform, Vector2.zero, UiBuild.Reference);
            var phone = UiBuild.Image(UiBuild.Rect("HandPhone", composition, new Vector2(87, -282),
                new Vector2(668, 1025)), hand, Color.white);
            phone.preserveAspect = true;

            // Neon title: cyan and magenta copies behind the indigo one.
            var layers = new[]
            {
                TitleLayer(composition, "TitleCyan", new Vector2(0, 371), new Color32(0x00, 0xE5, 0xFF, 0xFF)),
                TitleLayer(composition, "TitleMagenta", new Vector2(0, 385), new Color32(0xFF, 0x2B, 0xD6, 0xFF)),
                TitleLayer(composition, "TitleMain", new Vector2(0, 378), new Color32(0x1E, 0x0F, 0xA8, 0xFF)),
            };

            var home = UiBuild.Stretched("HomePage", composition);
            var date = UiBuild.Text("Date", home, new Vector2(15, 174), new Vector2(320, 30), font, 19, Color.white);
            var clock = UiBuild.Text("Clock", home, new Vector2(20, 92), new Vector2(320, 80), font, 60, Color.white);
            clock.rectTransform.localScale = new Vector3(1f, 1.35f, 1f);
            var newGame = Pill(home, "NewGameButton", new Vector2(10, -43), out var newGameLabel);
            var resume = Pill(home, "ContinueButton", new Vector2(12, -168), out var continueLabel);

            var gearBack = RoundIcon(home, "SettingsIcon", new Vector2(-101, -358), gear, 66, Color.white);
            gearBack.gameObject.AddComponent<CanvasGroup>().alpha = 0.75f;
            var quitBack = RoundIcon(home, "QuitButton", new Vector2(138, -358), null, 66,
                new Color(1, 1, 1, 0.5f));
            var exitImage = UiBuild.Image(UiBuild.Rect("Icon", quitBack.transform, Vector2.zero,
                new Vector2(40, 40)), exit, Color.white);
            exitImage.preserveAspect = true;
            var quit = UiBuild.Button(quitBack, new Color(1, 1, 1, 0.8f), Color.white);

            var name = UiBuild.Stretched("NamePage", composition);
            var backCircle = RoundIcon(name, "BackButton", new Vector2(-104, 150), null, 64,
                new Color(1, 1, 1, 0.45f));
            var backButton = UiBuild.Button(backCircle, new Color(1, 1, 1, 0.8f), Color.white);
            var backLabel = UiBuild.Text("Label", backCircle.transform, Vector2.zero, new Vector2(64, 64), font, 30,
                Color.white);
            var prompt = UiBuild.Text("NamePrompt", name, new Vector2(10, 24), new Vector2(320, 30), font, 16,
                Color.white);
            var field = NameField(name);

            var startRect = UiBuild.Rect("StartButton", name, new Vector2(12, -265), new Vector2(283, 78));
            Image startImage;
            if (yellowButton != null)
            {
                startImage = UiBuild.Image(startRect, yellowButton, Color.white);
            }
            else
            {
                startImage = UiBuild.Image(startRect, panel, new Color32(0xFC, 0xCF, 0x2B, 0xFF));
                var outline = startRect.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color32(0x47, 0x0C, 0x5E, 0xFF);
                outline.effectDistance = new Vector2(5, -5);
            }
            var start = UiBuild.Button(startImage, Color.white, new Color(1f, 0.93f, 0.7f, 1f));
            var startLabel = UiBuild.Text("Label", startRect, Vector2.zero, new Vector2(270, 60), font, 28,
                Color.black);
            name.gameObject.SetActive(false);

            UiBuild.Set(view, "homePage", home.gameObject);
            UiBuild.Set(view, "namePage", name.gameObject);
            UiBuild.SetArray(view, "titleLayers", layers[0], layers[1], layers[2]);
            UiBuild.Set(view, "dateLabel", date);
            UiBuild.Set(view, "clockLabel", clock);
            UiBuild.Set(view, "newGameButton", newGame);
            UiBuild.Set(view, "newGameLabel", newGameLabel);
            UiBuild.Set(view, "continueButton", resume);
            UiBuild.Set(view, "continueLabel", continueLabel);
            UiBuild.Set(view, "quitButton", quit);
            UiBuild.SetVector(view, "newGamePosition", new Vector2(10, -43));
            UiBuild.SetVector(view, "newGameAlonePosition", new Vector2(11, -105));
            UiBuild.Set(view, "backButton", backButton);
            UiBuild.Set(view, "backLabel", backLabel);
            UiBuild.Set(view, "namePromptLabel", prompt);
            UiBuild.Set(view, "nameField", field);
            UiBuild.Set(view, "startButton", start);
            UiBuild.Set(view, "startLabel", startLabel);

            // Editor preview; at runtime the view applies the texts again from the asset.
            var texts = AssetDatabase.LoadAssetAtPath<FlowTexts>(FlowPaths.FlowTexts);
            foreach (var layer in layers) layer.text = texts.gameTitle;
            date.text = texts.phoneDate;
            clock.text = texts.phoneClock;
            newGameLabel.text = texts.newGame;
            continueLabel.text = texts.continueGame;
            backLabel.text = texts.back;
            prompt.text = texts.namePrompt;
            startLabel.text = texts.start;

            Save(root, FlowPaths.TitlePrefab);
            return true;
        }

        private static TextMeshProUGUI TitleLayer(Transform parent, string name, Vector2 position, Color color)
        {
            var text = UiBuild.Text(name, parent, position, new Vector2(1800, 150), font, 90, color);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        private static Button Pill(Transform parent, string name, Vector2 position, out TextMeshProUGUI label)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, position, new Vector2(292, 108)), panel,
                new Color(1, 1, 1, 0.5f));
            var button = UiBuild.Button(image, new Color(1, 1, 1, 0.6f), Color.white);
            label = UiBuild.Text("Label", image.transform, Vector2.zero, new Vector2(282, 60), font, 24, Color.white);
            return button;
        }

        // A circle; when an icon is given it is clipped by the circle.
        private static Image RoundIcon(Transform parent, string name, Vector2 position, Sprite icon, float size,
            Color color)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, position, new Vector2(size, size)), circle, color);
            if (icon == null) return image;
            image.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            UiBuild.Image(UiBuild.Rect("Icon", image.transform, Vector2.zero, new Vector2(size, size)), icon,
                Color.white);
            return image;
        }

        private static TMP_InputField NameField(Transform parent)
        {
            var go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = "NameField";
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(10, -36);
            rect.sizeDelta = new Vector2(292, 72);

            var image = go.GetComponent<Image>();
            image.sprite = panel;
            image.type = Image.Type.Sliced;
            image.color = new Color(1, 1, 1, 0.3f);

            var field = go.GetComponent<TMP_InputField>();
            field.fontAsset = font;
            field.pointSize = 20;
            field.lineType = TMP_InputField.LineType.SingleLine;
            field.customCaretColor = true;
            field.caretColor = Color.white;
            field.caretWidth = 3;
            field.selectionColor = new Color(1f, 0.82f, 0.12f, 0.5f);
            foreach (var text in go.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                text.font = font;
                text.fontSize = 20;
                text.color = Color.white;
                text.alignment = TextAlignmentOptions.Center;
                text.fontStyle = FontStyles.Normal;
            }
            ((TextMeshProUGUI)field.placeholder).text = string.Empty;
            return field;
        }

        // ---------------------------------------------------------------- hub bubble

        private static void BuildBubble()
        {
            var root = new GameObject("ChoiceBubble", typeof(RectTransform), typeof(ChoiceBubbleView));
            var rect = (RectTransform)root.transform;
            rect.sizeDelta = new Vector2(624, 428);
            var image = UiBuild.Image(rect, bubble, Color.white);
            var button = UiBuild.Button(image, Color.white, new Color(1f, 0.93f, 0.6f, 1f));

            var label = UiBuild.Text("Label", rect, new Vector2(0, 14), new Vector2(560, 220), font, 48, Color.black);
            label.enableAutoSizing = true;
            label.fontSizeMin = 26;
            label.fontSizeMax = 48;
            label.lineSpacing = 40;
            var sub = UiBuild.Text("SubLabel", rect, new Vector2(0, -125), new Vector2(560, 40), font, 20,
                Color.black);
            sub.enableAutoSizing = true;
            sub.fontSizeMin = 14;
            sub.fontSizeMax = 22;

            var view = root.GetComponent<ChoiceBubbleView>();
            UiBuild.Set(view, "button", button);
            UiBuild.Set(view, "label", label);
            UiBuild.Set(view, "subLabel", sub);
            Save(root, FlowPaths.BubblePrefab);
        }

        // ---------------------------------------------------------------- game root

        private static void BuildGameRoot(GameConfig gameConfig, FlowConfig flowConfig, FlowTexts texts)
        {
            var root = new GameObject("game_root");
            var gameRoot = root.AddComponent<GameRoot>();
            var manager = root.AddComponent<GameManager>();
            var flow = root.AddComponent<GameFlowController>();
            var sceneFlow = root.AddComponent<SceneFlow>();

            var canvas = new GameObject("Overlays", typeof(RectTransform));
            canvas.transform.SetParent(root.transform, false);
            UiBuild.ScreenCanvas(canvas, 1000, true);
            var overlays = canvas.AddComponent<FlowOverlays>();

            // Sibling order is the draw order: the dialog above the other screens, the fade above all.
            var card = BuildPeriodCard(canvas.transform);
            var pause = BuildPause(canvas.transform);
            var end = BuildMatchEnd(canvas.transform);
            var confirm = BuildConfirm(canvas.transform);

            var fadeImage = UiBuild.Image(UiBuild.Stretched("Fade", canvas.transform), null, Color.black, true);
            var fade = fadeImage.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;

            UiBuild.Set(overlays, "periodCard", card);
            UiBuild.Set(overlays, "pause", pause);
            UiBuild.Set(overlays, "matchEnd", end);
            UiBuild.Set(overlays, "confirm", confirm);

            UiBuild.Set(manager, "config", gameConfig);
            UiBuild.Edit(manager, "startOnStart", p => p.boolValue = false);

            UiBuild.Set(sceneFlow, "config", flowConfig);
            UiBuild.Set(sceneFlow, "fade", fade);

            UiBuild.Set(flow, "manager", manager);
            UiBuild.Set(flow, "sceneFlow", sceneFlow);
            UiBuild.Set(flow, "overlays", overlays);
            UiBuild.Set(flow, "config", flowConfig);
            UiBuild.Set(flow, "texts", texts);
            // Kept when the Phase 2 data already exists, so rebuilding does not unlink the minigames.
            var catalog = AssetDatabase.LoadAssetAtPath<MinigameCatalog>(FlowPaths.Catalog);
            if (catalog != null) UiBuild.Set(flow, "minigames", catalog);

            var title = AssetDatabase.LoadAssetAtPath<GameObject>(FlowPaths.TitlePrefab);
            UiBuild.Set(gameRoot, "flow", flow);
            UiBuild.Set(gameRoot, "titleScreenPrefab", title.GetComponent<TitleScreenView>());

            Save(root, FlowPaths.GameRootPrefab);
        }

        private static Image FullScreen(Transform parent, string name, Color color)
        {
            return UiBuild.Image(UiBuild.Stretched(name, parent), null, color, true);
        }

        private static PeriodCardView BuildPeriodCard(Transform parent)
        {
            var screen = FullScreen(parent, "PeriodCard", new Color(0, 0, 0, 0.88f));
            var group = screen.gameObject.AddComponent<CanvasGroup>();
            var label = UiBuild.Text("Label", screen.transform, Vector2.zero, new Vector2(1700, 200), font, 64,
                UiBuild.Yellow);
            var view = screen.gameObject.AddComponent<PeriodCardView>();
            UiBuild.Set(view, "group", group);
            UiBuild.Set(view, "label", label);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static Button TextButton(Transform parent, string name, Vector2 position, float size,
            out TextMeshProUGUI label)
        {
            label = UiBuild.Text(name, parent, position, new Vector2(1300, size * 1.8f), font, size, Color.white);
            // Text color stays white; the button tint turns it yellow when selected.
            return UiBuild.Button(label, Color.white, UiBuild.Yellow);
        }

        private static PauseOverlayView BuildPause(Transform parent)
        {
            var screen = FullScreen(parent, "Pause", new Color(0, 0, 0, 0.75f));
            var menu = TextButton(screen.transform, "MenuButton", new Vector2(0, 198), 72, out var menuLabel);
            var resume = TextButton(screen.transform, "ContinueButton", new Vector2(0, 10), 72, out var resumeLabel);
            var options = TextButton(screen.transform, "OptionsButton", new Vector2(0, -180), 72,
                out var optionsLabel);
            var view = screen.gameObject.AddComponent<PauseOverlayView>();
            UiBuild.Set(view, "menuButton", menu);
            UiBuild.Set(view, "continueButton", resume);
            UiBuild.Set(view, "optionsButton", options);
            UiBuild.Set(view, "menuLabel", menuLabel);
            UiBuild.Set(view, "continueLabel", resumeLabel);
            UiBuild.Set(view, "optionsLabel", optionsLabel);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static MatchEndView BuildMatchEnd(Transform parent)
        {
            var screen = FullScreen(parent, "MatchEnd", Color.black);
            var title = UiBuild.Text("Title", screen.transform, new Vector2(0, 220), new Vector2(1700, 260), font, 80,
                new Color32(0xE0, 0x20, 0x20, 0xFF));
            var body = UiBuild.Text("Body", screen.transform, new Vector2(0, -20), new Vector2(1500, 220), font, 36,
                Color.white);
            body.lineSpacing = 40;
            var button = TextButton(screen.transform, "MenuButton", new Vector2(0, -320), 44, out var label);
            var view = screen.gameObject.AddComponent<MatchEndView>();
            UiBuild.Set(view, "title", title);
            UiBuild.Set(view, "body", body);
            UiBuild.Set(view, "button", button);
            UiBuild.Set(view, "buttonLabel", label);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static Button Answer(Transform parent, string name, Vector2 position, out TextMeshProUGUI label)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, position, new Vector2(340, 180)), bubble,
                Color.white);
            var button = UiBuild.Button(image, Color.white, UiBuild.Yellow);
            label = UiBuild.Text("Label", image.transform, Vector2.zero, new Vector2(300, 90), font, 44, Color.black);
            return button;
        }

        private static ConfirmDialogView BuildConfirm(Transform parent)
        {
            var screen = FullScreen(parent, "Confirm", new Color(0, 0, 0, 0.8f));
            var box = UiBuild.Image(UiBuild.Rect("Bubble", screen.transform, new Vector2(0, 130),
                new Vector2(1200, 520)), bubble, Color.white);
            var message = UiBuild.Text("Message", box.transform, Vector2.zero, new Vector2(1040, 400), font, 40,
                Color.black);
            message.lineSpacing = 50;
            var yes = Answer(screen.transform, "YesButton", new Vector2(-220, -290), out var yesLabel);
            var no = Answer(screen.transform, "NoButton", new Vector2(220, -290), out var noLabel);
            var view = screen.gameObject.AddComponent<ConfirmDialogView>();
            UiBuild.Set(view, "message", message);
            UiBuild.Set(view, "yesButton", yes);
            UiBuild.Set(view, "noButton", no);
            UiBuild.Set(view, "yesLabel", yesLabel);
            UiBuild.Set(view, "noLabel", noLabel);
            screen.gameObject.SetActive(false);
            return view;
        }
    }
}
