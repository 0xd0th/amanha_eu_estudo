using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Flow;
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
    // The final exam: data, the screen of storyboard frame 62 and the ending scene. All art is a slot.
    public static class Phase6Builder
    {
        private const string BossData = "Assets/_game/data/boss";
        private const string EndingTextsPath = BossData + "/ending_texts.asset";
        private const string ResourcesFolder = "Assets/_game/data/Resources";
        private const string BossConfigPath = ResourcesFolder + "/" + BossConfig.ResourceName + ".asset";
        private const string IntroPrefabPath = FlowPaths.UiPrefabs + "/exam_intro.prefab";
        private const string EndingScene = FlowPaths.Scenes + "/09_ending.unity";

        [MenuItem("Tools/Amanhã eu estudo/Fase 6/1 - Criar dados e tela da prova", priority = 150)]
        public static void BuildData()
        {
            if (!UiBuild.CanRun()) return;
            bool exists = AssetDatabase.LoadAssetAtPath<BossConfig>(BossConfigPath) != null
                || AssetDatabase.LoadAssetAtPath<EndingTexts>(EndingTextsPath) != null;
            if (exists && !UiBuild.ConfirmOverwrite(
                    "Os dados da prova já existem. Valores e textos voltam ao padrão.")) return;
            var font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            var hud = UiBuild.Load<GameObject>(FlowPaths.HudPrefab);
            if (font == null || hud == null) return;

            ArtMenus.EnsureCatalog(out var catalog);
            UiBuild.EnsureFolder(BossData);
            UiBuild.EnsureFolder(ResourcesFolder);

            var endings = LoadOrCreate<EndingTexts>(EndingTextsPath);
            Fill(endings, catalog);
            EditorUtility.SetDirty(endings);

            var intro = BuildIntro(font, hud, catalog);

            var config = LoadOrCreate<BossConfig>(BossConfigPath);
            var defaults = ScriptableObject.CreateInstance<BossConfig>();
            EditorUtility.CopySerialized(defaults, config);
            Object.DestroyImmediate(defaults);
            config.name = BossConfig.ResourceName;
            config.bossArt = new ArtRef(catalog, "boss_nakara");
            config.introPrefab = intro;
            config.introTitle = "DIA DA AVALIAÇÃO MAIS TEMIDA";
            config.victoryLog = "VOCÊ VENCEU A PROVA!";
            config.defeatLog = "VOCÊ REPROVOU.";
            EditorUtility.SetDirty(config);

            AssetDatabase.SaveAssets();
            Debug.Log($"[Prova] Dados prontos: {BossConfigPath}, {EndingTextsPath}, {IntroPrefabPath}. "
                + "Agora: '2 - Criar cena 09_ending'.");
        }

        [MenuItem("Tools/Amanhã eu estudo/Fase 6/2 - Criar cena 09_ending", priority = 151)]
        public static void BuildEnding()
        {
            if (!UiBuild.CanRun()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(EndingScene) != null
                && !UiBuild.ConfirmOverwrite($"{EndingScene} já existe.")) return;
            if (UiBuild.Load<EndingTexts>(EndingTextsPath) == null
                || UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab) == null) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Loaded after NewScene: creating a scene can unload assets that nothing references yet.
            var rootPrefab = UiBuild.Load<GameObject>(FlowPaths.GameRootPrefab);
            var texts = UiBuild.Load<EndingTexts>(EndingTextsPath);
            var font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            var catalog = UiBuild.Load<ArtCatalog>(ArtMenus.CatalogPath);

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

            var canvas = new GameObject("EndingCanvas", typeof(RectTransform));
            UiBuild.ScreenCanvas(canvas, 0, true);

            var background = Slot(UiBuild.Stretched("Background", canvas.transform), catalog,
                "ending.victory_background", Color.white);
            Slot(UiBuild.Rect("Boss", canvas.transform, new Vector2(590, -30), new Vector2(520, 780)), catalog,
                "boss_nakara", Color.white);

            var shade = UiBuild.Image(UiBuild.Rect("TextShade", canvas.transform, new Vector2(-330, 0),
                new Vector2(1160, 1040)), null, new Color(0f, 0f, 0f, 0.72f));
            var title = UiBuild.Text("Title", shade.transform, new Vector2(0, 440), new Vector2(1080, 90), font, 56,
                UiBuild.Yellow);
            var body = UiBuild.Text("Body", shade.transform, new Vector2(0, 300), new Vector2(1060, 190), font, 22,
                Color.white);

            var scrollImage = UiBuild.Image(UiBuild.Rect("Summary", shade.transform, new Vector2(0, -90),
                new Vector2(1080, 560)), null, new Color(0f, 0f, 0f, 0.55f), true);
            var scroll = scrollImage.gameObject.AddComponent<ScrollRect>();
            var viewport = UiBuild.Stretched("Viewport", scrollImage.transform);
            viewport.offsetMin = new Vector2(24, 16);
            viewport.offsetMax = new Vector2(-24, -16);
            viewport.gameObject.AddComponent<RectMask2D>();
            var summary = UiBuild.Text("Content", viewport, Vector2.zero, Vector2.zero, font, 18, Color.white);
            summary.alignment = TextAlignmentOptions.TopLeft;
            summary.lineSpacing = 12f;
            var content = summary.rectTransform;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            var fitter = summary.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.scrollSensitivity = 40f;

            var playAgain = Button("PlayAgainButton", shade.transform, new Vector2(-270, -450), font, catalog,
                out var playAgainLabel);
            var menu = Button("MenuButton", shade.transform, new Vector2(270, -450), font, catalog,
                out var menuLabel);

            var controller = new GameObject("Ending", typeof(EndingController)).GetComponent<EndingController>();
            UiBuild.Set(controller, "texts", texts);
            UiBuild.Set(controller, "background", background);
            UiBuild.Set(controller, "title", title);
            UiBuild.Set(controller, "body", body);
            UiBuild.Set(controller, "summary", summary);
            UiBuild.Set(controller, "summaryScroll", scroll);
            UiBuild.Set(controller, "playAgainButton", playAgain);
            UiBuild.Set(controller, "playAgainLabel", playAgainLabel);
            UiBuild.Set(controller, "menuButton", menu);
            UiBuild.Set(controller, "menuLabel", menuLabel);

            EditorSceneManager.SaveScene(scene, EndingScene);
            Debug.Log($"[Prova] Criada: {EndingScene}. Agora: 'Registrar cenas na Scene List'.");
        }

        private static GameObject BuildIntro(TMP_FontAsset font, GameObject hudPrefab, ArtCatalog catalog)
        {
            var root = new GameObject("ExamIntro", typeof(RectTransform), typeof(ExamIntroView));
            UiBuild.ScreenCanvas(root, 900, true);

            var background = Slot(UiBuild.Stretched("Background", root.transform), catalog,
                "boss.final_day_background", Color.white);
            background.GetComponent<Image>().raycastTarget = true;

            // Frame 62: the HUD stays on the left, under a red veil.
            var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, root.transform);
            hud.name = "HUD";
            UiBuild.Stretch((RectTransform)hud.transform);
            hud.transform.localScale = Vector3.one;
            PrefabUtility.RecordPrefabInstancePropertyModifications(hud.transform);
            UiBuild.Image(UiBuild.Stretched("Veil", root.transform), null, new Color(0.91f, 0.2f, 0.22f, 0.4f));

            var title = UiBuild.Text("Title", root.transform, new Vector2(0, 410), new Vector2(1800, 110), font, 52,
                Color.white);
            UiBuild.Set(root.GetComponent<ExamIntroView>(), "title", title);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, IntroPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // An image born as an art slot: no sprite is stored.
        private static ArtSlotImage Slot(RectTransform rect, ArtCatalog catalog, string slotId, Color tint)
        {
            var image = UiBuild.Image(rect, null, tint);
            var slot = image.gameObject.AddComponent<ArtSlotImage>();
            slot.SetSlot(catalog, slotId);
            image.preserveAspect = false;
            return slot;
        }

        private static Button Button(string name, Transform parent, Vector2 position, TMP_FontAsset font,
            ArtCatalog catalog, out TextMeshProUGUI label)
        {
            var slot = Slot(UiBuild.Rect(name, parent, position, new Vector2(500, 100)), catalog,
                "ui.choice_bubble", Color.white);
            var button = UiBuild.Button(slot.GetComponent<Image>(), Color.white, UiBuild.Yellow);
            label = UiBuild.Text("Label", slot.transform, Vector2.zero, new Vector2(470, 70), font, 26, Color.black);
            return button;
        }

        private static void Fill(EndingTexts texts, ArtCatalog catalog)
        {
            texts.victory = new Ending
            {
                title = "APROVADO!",
                body = "O NAKARA LEU A PROVA DUAS VEZES, SUSPIROU E ASSINOU: \"DESTA VEZ PASSA\". "
                    + "[JOGADOR], VOCÊ COMEMOROU TÃO ALTO QUE PERDEU A CARONA.",
                background = new ArtRef(catalog, "ending.victory_background"),
            };
            texts.defeat = new Ending
            {
                title = "REPROVADO",
                body = "O NAKARA CARIMBOU \"ATÉ SEMESTRE QUE VEM\". [JOGADOR], PELO MENOS A MATÉRIA VOCÊ "
                    + "JÁ CONHECE. MAIS OU MENOS. AMANHÃ VOCÊ ESTUDA.",
                background = new ArtRef(catalog, "ending.defeat_background"),
            };
            texts.summary = new SummaryTexts
            {
                header = "RESUMO DOS 14 DIAS",
                lessons = "AULAS: {0}   FALTAS: {1}",
                quiz = "ACERTOS NO QUIZ: {0} DE {1}",
                study = "TARDES DE ESTUDO: {0}",
                workouts = "TREINOS: {0}   CONCLUÍDOS: {1}",
                social = "ENCONTROS E SAÍDAS: {0}",
                sleep = "NOITES DORMIDAS CEDO: {0}",
                combos = "REVISÕES INTERROMPIDAS: {0}",
                meters = "COMO VOCÊ CHEGOU NA PROVA",
                extras = "NOS DIAS COMPLICADOS",
                route = "SEU CAMINHO",
                routeDay = "DIA {0}: {1}",
            };
            texts.playAgain = "JOGAR DE NOVO";
            texts.backToMenu = "VOLTAR AO MENU";
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
