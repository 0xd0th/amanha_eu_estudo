using System.IO;
using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Builds the Phase 2 data, skins and overlay screens, and links the catalog to the game_root.
    // Positions are offsets from the screen center at 1920x1080, taken from frames 36-56.
    public static class MinigameBuilder
    {
        private const string Yellow = "<color=#FFD21F>";
        private const string Red = "<color=#FF0000>";
        private const string End = "</color>";
        private static readonly Color Blue = new Color32(0x07, 0x3C, 0x6A, 0xFF);

        private static TMP_FontAsset font;

        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            if (File.Exists(FlowPaths.Catalog) && !UiBuild.ConfirmOverwrite(
                    "Os dados, skins e telas dos minigames já existem. Os valores voltam ao padrão.")) return;
            if (!HasPrerequisites()) return;

            UiBuild.EnsureFolder(FlowPaths.MinigameData);
            UiBuild.EnsureFolder(FlowPaths.MinigamePrefabs);

            var gym = Asset<GymConfig>(FlowPaths.GymConfig, Fill);
            var doom = Asset<DoomscrollConfig>(FlowPaths.DoomConfig, Fill);
            var lessonSkin = BuildLessonSkin();
            var gymSkin = BuildGymSkin();
            var overlays = BuildOverlays();

            var infos = new[]
            {
                Info("minigame_aula", i => FillLesson(i, lessonSkin)),
                Info("minigame_quiz", FillQuiz),
                Info("minigame_academia", i => FillGym(i, gymSkin, gym)),
                Info("minigame_doomscroll", FillDoom),
            };
            var hud = UiBuild.Load<GameObject>(FlowPaths.HudPrefab);
            var catalog = Asset<MinigameCatalog>(FlowPaths.Catalog, c => Fill(c, infos, doom, overlays, hud));
            AssetDatabase.SaveAssets();

            LinkToGameRoot(catalog);
            Debug.Log("[Minigames] Dados e telas prontos. Agora: '2 - Criar cena minigame_doomscroll'.");
        }

        private static bool HasPrerequisites()
        {
            font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            bool ok = font != null;
            foreach (string path in new[]
                     {
                         FlowPaths.GameRootPrefab, FlowPaths.HudPrefab, FlowPaths.StatBarPrefab,
                         FlowPaths.HudConfig, FlowPaths.Gym + "/pov_fundo.png", FlowPaths.Gym + "/pov_puxador.png",
                         FlowPaths.Doom + "/fundo_doomscroll.png", FlowPaths.Doom + "/simbolo_zz.png",
                     })
                ok &= UiBuild.Load<Object>(path) != null;
            foreach (StatType stat in new[] { StatType.Health, StatType.Intelligence, StatType.Psychological })
                ok &= HudStoryboardBuilder.ArtFor(stat) != null;
            return ok;
        }

        private static Sprite Art(string relative)
        {
            return UiBuild.Load<Sprite>($"{FlowPaths.Art}/{relative}.png");
        }

        // One slice of a sprite sheet, by name.
        private static Sprite Slice(string relative, string name)
        {
            string path = $"{FlowPaths.Art}/{relative}.png";
            var sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault(s => s.name == name);
            if (sprite == null) Debug.LogError($"[Minigames] Sprite '{name}' não encontrado em {path}.");
            return sprite;
        }

        private static Sprite SpaceArrow => Slice("screens/gym/tutorial/pressionar_espaco", "pressionar_espaco_0");
        private static Sprite SpaceKey => Slice("screens/gym/tutorial/pressionar_espaco", "pressionar_espaco_1");

        private static T Asset<T>(string path, System.Action<T> fill) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<T>();
            fill(asset);
            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);
            Debug.Log($"[Minigames] {(isNew ? "Criado" : "Atualizado")}: {path}");
            return asset;
        }

        private static MinigameInfo Info(string name, System.Action<MinigameInfo> fill)
        {
            return Asset($"{FlowPaths.MinigameData}/{name}.asset", fill);
        }

        private static GameObject Save(GameObject root, string name)
        {
            string path = $"{FlowPaths.MinigamePrefabs}/{name}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log($"[Minigames] Salvo: {path}");
            return prefab;
        }

        private static void LinkToGameRoot(MinigameCatalog catalog)
        {
            var root = PrefabUtility.LoadPrefabContents(FlowPaths.GameRootPrefab);
            try
            {
                UiBuild.Set(root.GetComponent<GameFlowController>(), "minigames", catalog);
                PrefabUtility.SaveAsPrefabAsset(root, FlowPaths.GameRootPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // ---------------------------------------------------------------- data

        private static TubeStyle Tube(string art, string[] slices, Rect inner)
        {
            var parts = slices.Select(name =>
            {
                var sprite = Slice(art, name);
                var size = new Vector2(sprite.texture.width, sprite.texture.height);
                return new TubePart
                {
                    sprite = sprite,
                    anchorMin = sprite.rect.min / size,
                    anchorMax = sprite.rect.max / size,
                };
            }).ToArray();
            var texture = parts[0].sprite.texture;
            return new TubeStyle { parts = parts, inner = inner, aspect = (float)texture.width / texture.height };
        }

        private static void Fill(GymConfig gym)
        {
            const string folder = "ui/hud/minigame/academia/";
            var weights = Tube(folder + "barra_musculacao", new[] { "barra_musculacao_0" },
                Rect.MinMaxRect(0.2783f, 0.0265f, 0.7087f, 0.751f));
            var cardio = Tube(folder + "barra_cardio", new[] { "barra_cardio_0", "barra_cardio_1" },
                Rect.MinMaxRect(0.339f, 0.026f, 0.6525f, 0.722f));

            gym.greeting = "E AÍ, [JOGADOR]!\nQUAL TREINO DE\nHOJE?";
            gym.chooseTitle = "ESCOLHA A MÁQUINA";
            // Same order as the buttons.
            gym.machines = new[]
            {
                new GymMachine { name = "puxador", tube = weights },
                new GymMachine { name = "esteira", tube = cardio, background = Art("screens/gym/fundo_esteira") },
                new GymMachine { name = "halteres", tube = weights, background = Art("screens/gym/fundo_halteres") },
            };
        }

        private static void Fill(DoomscrollConfig c)
        {
            c.duration = 30f;
            c.minGap = 1.2f;
            c.maxGap = 2.5f;
            c.window = 0.9f;
            c.hardWindow = 0.6f;
            c.hardDifficultyLevel = 3;
            c.maxConsecutiveMisses = 3;
            c.symbolPositions = new[]
            {
                new Vector2(-510, 366), new Vector2(480, 300), new Vector2(-456, -180), new Vector2(432, -132),
            };
            c.missFlash = new Color(1f, 0f, 0f, 0.25f);
            c.missFlashDuration = 0.15f;
            c.resultTitle = "SÓ MAIS UM...";
            c.resultClock = "03:00";
            c.resultVariants = new[]
            {
                new DoomResultVariant
                {
                    body = $"VOCÊ PASSOU A NOITE\nVENDO VÍDEOS E\nACORDARÁ {Yellow}EXAUSTO{End}",
                    showPhone = true,
                },
                new DoomResultVariant
                {
                    body = $"VOCÊ PASSOU A NOITE\nSCROLLANDO E ACORDARÁ\n{Yellow}EXAUSTO{End}",
                    showPhone = false,
                },
            };
            c.resultMinSeconds = 1.5f;
        }

        private static void Base(MinigameInfo i, string scene)
        {
            i.sceneName = scene;
            i.firstLine = i.secondLine = string.Empty;
            i.icon = i.arrow = i.key = null;
            i.instructionDuration = 3f;
            i.sceneWaitsDuringInstruction = false;
            i.firstLinePosition = new Vector2(0, 330);
            i.secondLinePosition = new Vector2(0, 156);
            i.iconArea = i.arrowArea = i.keyArea = new Rect();
            i.hud = MinigameHud.None;
            i.skinPrefab = null;
            i.scaleSceneCanvas = false;
            i.sceneCanvasResolution = new Vector2(800, 600);
            i.gym = null;
            i.failsInRed = false;
            i.redThreshold = 0.25f;
            i.targetThreshold = 0.65f;
        }

        private static void SpaceBar(MinigameInfo i)
        {
            i.arrow = SpaceArrow;
            i.key = SpaceKey;
            i.arrowArea = new Rect(0, -126, 132, 205);
            i.keyArea = new Rect(0, -354, 660, 180);
        }

        private static void FillLesson(MinigameInfo i, GameObject skin)
        {
            Base(i, "minigame_aula");
            i.firstLine = $"CLIQUE NA {Yellow}RESPOSTA CERTA{End}";
            i.firstLinePosition = new Vector2(0, 60);
            i.hud = MinigameHud.Full;
            // The scene contains its own skin_aula instance and quiz widgets.
            // Do not instantiate another skin or disable its canvas at runtime.
        }

        private static void FillQuiz(MinigameInfo i)
        {
            Base(i, "minigame_quiz");
            i.firstLine = $"CLIQUE NA {Yellow}RESPOSTA CERTA{End}";
            i.firstLinePosition = new Vector2(0, 60);
            i.hud = MinigameHud.Full;
            i.scaleSceneCanvas = true;
        }

        private static void FillGym(MinigameInfo i, GameObject skin, GymConfig gym)
        {
            Base(i, "minigame_academia");
            i.firstLine = $"APERTE {Yellow}ESPAÇO{End} PARA MANTER A\nBARRA CHEIA";
            i.secondLine = $"CASO O NÍVEL CHEGUE NO {Red}VERMELHO{End},\nO EXERCÍCIO FALHA";
            SpaceBar(i);
            i.sceneWaitsDuringInstruction = true;
            i.hud = MinigameHud.Bars;
            i.skinPrefab = skin;
            i.gym = gym;
            i.failsInRed = true;
        }

        private static void FillDoom(MinigameInfo i)
        {
            Base(i, "minigame_doomscroll");
            i.firstLine = $"APERTE {Yellow}ESPAÇO{End} QUANDO AVISTAR O\nSÍMBOLO";
            i.secondLine = "CASO PERCA 3 SEGUIDOS, VOCÊ\nPERDERÁ O JOGO";
            i.icon = Art("minigames/procrastinacao/simbolo_zz");
            i.arrow = SpaceArrow;
            i.key = SpaceKey;
            i.firstLinePosition = new Vector2(0, 402);
            i.secondLinePosition = new Vector2(0, -114);
            i.iconArea = new Rect(72, 144, 270, 228);
            i.arrowArea = new Rect(-24, -282, 78, 120);
            i.keyArea = new Rect(-24, -420, 395, 108);
        }

        private static void Fill(MinigameCatalog c, MinigameInfo[] infos, DoomscrollConfig doom, GameObject overlays,
            GameObject hud)
        {
            c.routes = new[]
            {
                new MinigameRoute("go_to_college", "minigame_aula", "minigame_quiz"),
                new MinigameRoute("go_tired", "minigame_aula", "minigame_quiz"),
                new MinigameRoute("study", "minigame_quiz"),
                new MinigameRoute("gym", "minigame_academia"),
                new MinigameRoute("memes", "minigame_doomscroll"),
            };
            c.minigames = infos;
            c.morningAutoStart = true;
            c.morningAutoStartDelay = 0.4f;
            c.maxDifficultyLevel = 3;
            c.scoreFormat = "NOTA {0}%";
            c.continueLabel = "CONTINUAR";
            c.resultDelay = 0.8f;
            c.doomscroll = doom;
            c.overlayPrefab = overlays;
            c.hudPrefab = hud;
        }

        // ---------------------------------------------------------------- skins

        private static Image Picture(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, position, size), sprite, Color.white);
            image.preserveAspect = true;
            return image;
        }

        private static Image Cover(Transform parent, string name, Sprite sprite)
        {
            var image = UiBuild.Image(UiBuild.Rect(name, parent, Vector2.zero, UiBuild.Reference), sprite,
                Color.white);
            var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
            return image;
        }

        private static GameObject SkinRoot(string name)
        {
            var root = new GameObject(name, typeof(RectTransform));
            UiBuild.ScreenCanvas(root, 0, false);
            root.AddComponent<MinigameSkin>();
            return root;
        }

        // Slider with no handle; images are optional (the gym only needs the value).
        private static Slider BuildSlider(Transform parent, Vector2 position, Vector2 size, Sprite back, Sprite fill)
        {
            var rect = UiBuild.Rect("Slider", parent, position, size);
            var slider = rect.gameObject.AddComponent<Slider>();
            slider.transition = Selectable.Transition.None;
            slider.interactable = false;
            if (back != null) UiBuild.Image(UiBuild.Stretched("Background", rect), back, Color.white);
            if (fill != null)
            {
                var area = UiBuild.Stretched("FillArea", rect);
                area.offsetMin = new Vector2(14, 14);
                area.offsetMax = new Vector2(-14, -14);
                var image = UiBuild.Image(UiBuild.Stretched("Fill", area), fill, Color.white);
                image.type = Image.Type.Simple;
                slider.fillRect = image.rectTransform;
            }
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;
            return slider;
        }

        private static void WireSkin(GameObject root, Slider slider, Vector2 timePosition)
        {
            var time = UiBuild.Text("Time", root.transform, timePosition, new Vector2(700, 60), font, 40,
                Color.white);
            // Receives the script's end text; invisible on purpose.
            var score = UiBuild.Text("ScriptScore", root.transform, Vector2.zero, new Vector2(10, 10), font, 10,
                Color.clear);
            var skin = root.GetComponent<MinigameSkin>();
            UiBuild.Set(skin, "slider", slider);
            UiBuild.Set(skin, "timeText", time);
            UiBuild.Set(skin, "scoreText", score);
        }

        // Frame 36: computer room with the monitor in front.
        private static GameObject BuildLessonSkin()
        {
            var root = SkinRoot("SkinAula");
            root.AddComponent<GraphicRaycaster>();
            Cover(root.transform, "Background", Art("screens/college/cenario_facul_sala"));
            UiBuild.Image(UiBuild.Stretched("Shade", root.transform), null, new Color(0, 0, 0, 0.35f));
            Picture(root.transform, "Monitor", Art("ui/hud/elementos/computador"), new Vector2(264, -102),
                new Vector2(1138, 900));
            var slider = BuildSlider(root.transform, new Vector2(267, -60), new Vector2(760, 90),
                Slice("minigames/aula/barra", "Barra_0"), Slice("minigames/aula/foco", "Foco_0"));
            WireSkin(root, slider, new Vector2(267, 120));
            return Save(root, "skin_aula");
        }

        // Frames 39 (room) and 50 (point of view with the vertical bar).
        private static GameObject BuildGymSkin()
        {
            var root = SkinRoot("SkinAcademia");
            var intro = UiBuild.Stretched("RoomLayer", root.transform);
            Cover(intro, "Background", Art("screens/gym/cenario_academia_1"));

            var machine = UiBuild.Stretched("MachineLayer", root.transform);
            var machineBackground = Cover(machine, "Background", Art("screens/gym/pov_fundo"));
            var machineHands = Picture(machine, "Hands", Art("screens/gym/pov_puxador"), new Vector2(0, 102), new Vector2(1920, 1453));
            var tube = BuildTube(machine);
            Picture(machine, "Arrow", SpaceArrow, new Vector2(-682, -230), new Vector2(80, 124));
            Picture(machine, "SpaceKey", SpaceKey, new Vector2(-682, -380), new Vector2(380, 104));
            machine.gameObject.SetActive(false);

            var slider = BuildSlider(root.transform, Vector2.zero, new Vector2(10, 10), null, null);
            WireSkin(root, slider, new Vector2(0, 495));
            var view = root.AddComponent<GymMachineView>();
            UiBuild.Set(view, "introLayer", intro.gameObject);
            UiBuild.Set(view, "machineLayer", machine.gameObject);
            UiBuild.Set(view, "tube", tube);
            UiBuild.Set(view, "machineBackground", machineBackground);
            UiBuild.Set(view, "machineForeground", machineHands.gameObject);
            return Save(root, "skin_academia");
        }

        private static TubeBarView BuildTube(Transform parent)
        {
            var root = UiBuild.Rect("Tube", parent, new Vector2(0, 20), new Vector2(240, 834));
            var view = root.gameObject.AddComponent<TubeBarView>();
            var parts = new Object[2];
            for (int i = 0; i < parts.Length; i++)
                parts[i] = UiBuild.Image(UiBuild.Rect($"Art{i}", root, Vector2.zero, Vector2.zero), null,
                    Color.white);

            var inner = UiBuild.Rect("Inner", root, Vector2.zero, Vector2.zero);
            var red = UiBuild.Image(UiBuild.Rect("RedZone", inner, Vector2.zero, Vector2.zero), null,
                new Color32(0xFF, 0x00, 0x00, 0xFF));
            var segments = new Object[10];
            for (int i = 0; i < segments.Length; i++)
                segments[i] = UiBuild.Image(UiBuild.Rect($"Segment{i}", inner, Vector2.zero, Vector2.zero), null,
                    Blue);
            var line = UiBuild.Rect("TargetLine", inner, Vector2.zero, new Vector2(0, 5));
            const int dashes = 7;
            for (int i = 0; i < dashes; i++)
            {
                var dash = UiBuild.Stretched($"Dash{i}", line);
                dash.anchorMin = new Vector2(i / (float)dashes, 0f);
                dash.anchorMax = new Vector2((i + 0.65f) / dashes, 1f);
                UiBuild.Image(dash, null, Blue);
            }

            UiBuild.Set(view, "art", root);
            UiBuild.SetArray(view, "artParts", parts);
            UiBuild.Set(view, "inner", inner);
            UiBuild.Set(view, "redZone", red.rectTransform);
            UiBuild.SetArray(view, "segments", segments);
            UiBuild.Set(view, "targetLine", line);
            UiBuild.Edit(view, "height", p => p.floatValue = 834f);
            UiBuild.Edit(view, "segmentFill", p => p.floatValue = 0.7f);
            UiBuild.Edit(view, "belowTargetColor", p => p.colorValue = new Color32(0x51, 0xAB, 0xF9, 0xFF));
            UiBuild.Edit(view, "aboveTargetColor", p => p.colorValue = new Color32(0xF9, 0xDA, 0x10, 0xFF));
            return view;
        }

        // ---------------------------------------------------------------- overlays

        private static GameObject BuildOverlays()
        {
            var root = new GameObject("MinigameOverlays", typeof(RectTransform));
            UiBuild.ScreenCanvas(root, 500, true);
            var overlays = root.AddComponent<MinigameOverlays>();
            var instruction = BuildInstruction(root.transform);
            var result = BuildResult(root.transform);
            UiBuild.Set(overlays, "instruction", instruction);
            UiBuild.Set(overlays, "result", result);
            return Save(root, "minigame_overlays");
        }

        private static TextMeshProUGUI Line(Transform parent, string name, Vector2 position, Vector2 size,
            float fontSize, Color color)
        {
            var text = UiBuild.Text(name, parent, position, size, font, fontSize, color);
            text.lineSpacing = 40;
            return text;
        }

        private static Image Shade(Transform parent, string name, float alpha)
        {
            return UiBuild.Image(UiBuild.Stretched(name, parent), null, new Color(0, 0, 0, alpha), true);
        }

        private static MinigameInstructionView BuildInstruction(Transform parent)
        {
            var screen = Shade(parent, "Instruction", 0.77f).transform;
            var first = Line(screen, "FirstLine", Vector2.zero, new Vector2(1800, 160), 38, Color.white);
            var second = Line(screen, "SecondLine", Vector2.zero, new Vector2(1800, 160), 38, Color.white);
            var icon = Picture(screen, "Icon", null, Vector2.zero, new Vector2(100, 100));
            var arrow = Picture(screen, "Arrow", null, Vector2.zero, new Vector2(100, 100));
            var key = Picture(screen, "Key", null, Vector2.zero, new Vector2(100, 100));
            var view = screen.gameObject.AddComponent<MinigameInstructionView>();
            UiBuild.Set(view, "firstLine", first);
            UiBuild.Set(view, "secondLine", second);
            UiBuild.Set(view, "icon", icon);
            UiBuild.Set(view, "arrow", arrow);
            UiBuild.Set(view, "key", key);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static GymIntroView BuildGymIntro(Transform parent)
        {
            var screen = UiBuild.Stretched("GymIntro", parent);

            var greeting = Shade(screen, "GreetingPage", 0.35f);
            var advance = UiBuild.Button(greeting, greeting.color, greeting.color);
            advance.transition = Selectable.Transition.None;
            Picture(greeting.transform, "Balloon", Art("ui/hud/elementos/balao_dialogo"), new Vector2(-75, 0),
                new Vector2(1074, 478));
            var speech = Line(greeting.transform, "Greeting", new Vector2(-75, 45), new Vector2(940, 300), 46,
                Color.black);
            speech.fontStyle = FontStyles.UpperCase;
            speech.enableAutoSizing = true;
            speech.fontSizeMin = 28;
            speech.fontSizeMax = 46;
            Picture(greeting.transform, "Trainer", Art("characters/cara_academia"), new Vector2(618, -300),
                new Vector2(660, 476));

            var machines = Shade(screen, "MachinePage", 0.2f).transform;
            var title = Line(machines, "Title", new Vector2(0, 414), new Vector2(1800, 100), 60, UiBuild.Yellow);
            var buttons = new Object[]
            {
                Machine(machines, "voador", new Vector2(-108, -15), new Vector2(336, 370)),
                Machine(machines, "esteira", new Vector2(645, -90), new Vector2(414, 375)),
                Machine(machines, "halter", new Vector2(-138, -405), new Vector2(264, 139)),
            };

            var view = screen.gameObject.AddComponent<GymIntroView>();
            UiBuild.Set(view, "greetingPage", greeting.gameObject);
            UiBuild.Set(view, "greetingText", speech);
            UiBuild.Set(view, "greetingButton", advance);
            UiBuild.Set(view, "machinePage", machines.gameObject);
            UiBuild.Set(view, "chooseTitle", title);
            UiBuild.SetArray(view, "machineButtons", buttons);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static Button Machine(Transform parent, string art, Vector2 position, Vector2 size)
        {
            var image = Picture(parent, art, Art("screens/gym/elementos/" + art), position, size);
            return UiBuild.Button(image, Color.white, new Color(1f, 0.9f, 0.45f, 1f));
        }

        private static DoomResultView BuildDoomResult(Transform parent)
        {
            var screen = UiBuild.Image(UiBuild.Stretched("DoomResult", parent), null, Color.black, true);
            var button = UiBuild.Button(screen, Color.black, Color.black);
            button.transition = Selectable.Transition.None;
            var phone = Picture(screen.transform, "Phone", UiBuild.Load<Sprite>(FlowPaths.Hand),
                new Vector2(-18, -131), new Vector2(780, 1196));
            phone.color = new Color(1, 1, 1, 0.22f);
            var title = Line(screen.transform, "Title", new Vector2(0, 378), new Vector2(1600, 90), 52, Color.white);
            var clock = Line(screen.transform, "Clock", new Vector2(-30, 192), new Vector2(900, 90), 56,
                UiBuild.Yellow);
            var body = Line(screen.transform, "Body", new Vector2(-40, -132), new Vector2(1700, 360), 44,
                Color.white);
            var view = screen.gameObject.AddComponent<DoomResultView>();
            UiBuild.Set(view, "title", title);
            UiBuild.Set(view, "clock", clock);
            UiBuild.Set(view, "body", body);
            UiBuild.Set(view, "phone", phone.gameObject);
            UiBuild.Set(view, "continueButton", button);
            screen.gameObject.SetActive(false);
            return view;
        }

        private static MinigameResultView BuildResult(Transform parent)
        {
            var screen = Shade(parent, "Result", 0.9f).transform;
            var score = Line(screen, "Score", new Vector2(0, 380), new Vector2(1600, 100), 64, UiBuild.Yellow);
            var barPrefab = UiBuild.Load<GameObject>(FlowPaths.StatBarPrefab);
            var hudConfig = UiBuild.Load<HudConfig>(FlowPaths.HudConfig);

            // Same order as the HUD: brain, people, heart.
            var stats = new[] { StatType.Psychological, StatType.Intelligence, StatType.Health };
            var bars = new Object[stats.Length];
            var deltas = new Object[stats.Length];
            for (int i = 0; i < stats.Length; i++)
            {
                float y = 160 - i * 180;
                var art = HudStoryboardBuilder.ArtFor(stats[i]);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(barPrefab, screen);
                instance.name = $"ResultBar_{stats[i]}";
                var rect = (RectTransform)instance.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(-120, y);
                rect.sizeDelta = new Vector2(520, Mathf.Round(520 * art.rect.height / art.rect.width));
                HudStoryboardBuilder.StyleBar(instance.transform, art);

                var value = instance.transform.Find("Value").GetComponent<TextMeshProUGUI>();
                value.gameObject.SetActive(true);
                value.font = font;
                value.fontSize = 40;
                value.color = Color.white;
                var valueRect = value.rectTransform;
                valueRect.anchorMin = valueRect.anchorMax = new Vector2(1f, 0.5f);
                valueRect.pivot = new Vector2(0f, 0.5f);
                valueRect.anchoredPosition = new Vector2(40, 0);
                valueRect.sizeDelta = new Vector2(160, 60);

                var view = instance.GetComponent<StatBarView>();
                int index = (int)stats[i];
                UiBuild.Edit(view, "stat", p => p.enumValueIndex = index);
                foreach (var component in instance.GetComponentsInChildren<Component>(true))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                foreach (var child in instance.GetComponentsInChildren<Transform>(true))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(child.gameObject);
                bars[i] = view;
                deltas[i] = Line(screen, $"Delta_{stats[i]}", new Vector2(480, y), new Vector2(220, 60), 36,
                    Color.white);
            }

            var label = Line(screen, "ContinueButton", new Vector2(0, -400), new Vector2(900, 100), 52, Color.white);
            var button = UiBuild.Button(label, Color.white, UiBuild.Yellow);

            var result = screen.gameObject.AddComponent<MinigameResultView>();
            UiBuild.Set(result, "hudConfig", hudConfig);
            UiBuild.Set(result, "scoreText", score);
            UiBuild.SetArray(result, "bars", bars);
            UiBuild.SetArray(result, "deltaTexts", deltas);
            UiBuild.Set(result, "continueButton", button);
            UiBuild.Set(result, "continueLabel", label);
            UiBuild.Edit(result, "animationDelay", p => p.floatValue = 0.6f);
            UiBuild.Edit(result, "gainColor", p => p.colorValue = new Color32(0x57, 0xD9, 0x57, 0xFF));
            UiBuild.Edit(result, "lossColor", p => p.colorValue = new Color32(0xFF, 0x50, 0x50, 0xFF));
            screen.gameObject.SetActive(false);
            return result;
        }
    }
}
