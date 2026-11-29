using System.IO;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.Gameplay;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace AmanhaEuEstudo.EditorTools
{
    // Writes the data of the flow: pixel font, timings, texts, hub layouts and phone profiles.
    // The values below are only the initial ones; after creation, edit the assets.
    public static class FlowDataBuilder
    {
        private const string Characters =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,:;!?()[]<>-—'\"%/" +
            "ÁÀÂÃÉÊÍÓÔÕÚÇáàâãéêíóôõúç";

        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            bool exists = File.Exists(FlowPaths.FlowConfig) || File.Exists(FlowPaths.FlowTexts)
                || File.Exists(FlowPaths.HubConfig);
            bool overwrite = exists && EditorUtility.DisplayDialog("Amanhã eu estudo",
                "Já existem dados do fluxo. Restaurar os valores padrão (textos, tempos, layout do hub)?",
                "Restaurar padrões", "Manter e criar só o que falta");

            UiBuild.EnsureFolder(FlowPaths.FlowData);
            UiBuild.EnsureFolder(FlowPaths.PhoneData);
            CreatePixelFont();
            CreateOrUpdate<FlowConfig>(FlowPaths.FlowConfig, overwrite, Fill);
            CreateOrUpdate<FlowTexts>(FlowPaths.FlowTexts, overwrite, Fill);

            var morning = Profile("home_morning", overwrite, "college", "settings", "accessibility", "exit");
            var afternoon = Profile("home_afternoon", overwrite, "college", "gym", "transport", "instagram",
                "tiktok", "spark", "settings", "accessibility", "exit");
            var night = Profile("home_night", overwrite, "college", "gym", "transport", "instagram",
                "tiktok", "spark", "settings", "accessibility", "exit");

            var home = UiBuild.Load<Sprite>(FlowPaths.Art + "/screens/home/cenario_casa_1.png");
            var college = UiBuild.Load<Sprite>(FlowPaths.Art + "/screens/college/cenario_facul_1.png");
            if (home == null || college == null) return;

            CreateOrUpdate<HubConfig>(FlowPaths.HubConfig, overwrite,
                hub => Fill(hub, home, college, morning, afternoon, night));

            AssetDatabase.SaveAssets();
            Debug.Log("[Fluxo] Dados do fluxo prontos em " + FlowPaths.FlowData);
        }

        private static void CreateOrUpdate<T>(string path, bool overwrite, System.Action<T> fill)
            where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null && !overwrite)
            {
                Debug.Log($"[Fluxo] Mantido: {path}");
                return;
            }
            bool isNew = asset == null;
            if (isNew) asset = ScriptableObject.CreateInstance<T>();
            fill(asset);
            if (isNew) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);
            Debug.Log($"[Fluxo] {(isNew ? "Criado" : "Atualizado")}: {path}");
        }

        private static void CreatePixelFont()
        {
            if (File.Exists(FlowPaths.PixelFont)) return;
            var source = UiBuild.Load<Font>(FlowPaths.PixelTtf);
            if (source == null) return;

            var font = TMP_FontAsset.CreateFontAsset(source, 48, 6, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic);
            AssetDatabase.CreateAsset(font, FlowPaths.PixelFont);
            font.material.name = "pressstart2p_tmp_material";
            AssetDatabase.AddObjectToAsset(font.material, font);
            foreach (var texture in font.atlasTextures)
            {
                texture.name = "pressstart2p_tmp_atlas";
                AssetDatabase.AddObjectToAsset(texture, font);
            }
            font.TryAddCharacters(Characters);
            EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Fluxo] Criada: {FlowPaths.PixelFont}");
        }

        private static void Fill(FlowConfig c)
        {
            c.menuScene = "00_opening";
            c.homeScene = "02_home";
            c.saveFileName = "save_slot_1.json";
            c.playerNameMaxLength = 12;
            c.fadeDuration = 0.35f;
            c.periodCardDuration = 1.4f;
            c.periodCardFadeDuration = 0.3f;
        }

        private static void Fill(FlowTexts t)
        {
            t.gameTitle = "amanhã eu estudo";
            t.phoneDate = "SEG. 1 ABRIL";
            t.phoneClock = "9:41";
            t.newGame = "NOVO JOGO";
            t.continueGame = "CONTINUAR";
            t.back = "<";
            t.namePrompt = "DIGITE SEU NOME";
            t.start = "INICIAR";
            t.defaultPlayerName = "Estudante";
            t.overwritePrompt = "JÁ EXISTE UM JOGO SALVO. COMEÇAR UM NOVO APAGA O SAVE. CONTINUAR?";
            t.savePrompt = "SALVAR O JOGO?";
            t.saveFailed = "NÃO FOI POSSÍVEL SALVAR O JOGO.";
            t.yes = "SIM";
            t.no = "NÃO";
            t.ok = "OK";
            t.pauseMenu = "VOLTAR AO MENU";
            t.pauseContinue = "CONTINUAR";
            t.pauseOptions = "OPÇÕES";
            t.periodCardFormat = "Dia {0} — {1}";
            t.burnoutTitle = "GAME OVER";
            t.burnoutBody = "VOCÊ TEVE UM BURNOUT E AGORA PRECISA SE CUIDAR";
            t.finalDayTitle = "DIA DA AVALIAÇÃO MAIS TEMIDA";
            t.backToMenu = "VOLTAR AO MENU";
        }

        private static PhoneAvailabilityProfile Profile(string id, bool overwrite, params string[] apps)
        {
            string path = $"{FlowPaths.PhoneData}/{id}.asset";
            CreateOrUpdate<PhoneAvailabilityProfile>(path, overwrite, p =>
            {
                p.contextId = id;
                p.availableAppIds.Clear();
                p.availableAppIds.AddRange(apps);
            });
            return AssetDatabase.LoadAssetAtPath<PhoneAvailabilityProfile>(path);
        }

        // Positions are offsets from the screen center at 1920x1080, taken from frames 28, 37 and 51.
        private static void Fill(HubConfig hub, Sprite home, Sprite college, PhoneAvailabilityProfile morning,
            PhoneAvailabilityProfile afternoon, PhoneAvailabilityProfile night)
        {
            hub.phoneScale = 0.95f;
            hub.exitAppId = "exit";
            hub.pauseAppId = "settings";
            hub.moreLabel = "MAIS >";
            hub.appLinks = new[]
            {
                new AppLink("college", "go_to_college", "go_tired"),
                new AppLink("gym", "gym"),
                new AppLink("instagram", "memes"),
                new AppLink("tiktok", "memes"),
                new AppLink("spark", "friends"),
                new AppLink("transport", "nightclub"),
            };
            hub.layouts = new[]
            {
                new HubPeriodLayout
                {
                    period = TimeOfDay.Morning,
                    background = home,
                    shade = Color.clear,
                    phoneProfile = morning,
                    phonePosition = new Vector2(-301, -111),
                    bubbles = new[]
                    {
                        new HubBubble("go_to_college", "IR PARA\nFACULDADE"),
                        new HubBubble("go_tired", "IR MESMO\nCANSADO"),
                        new HubBubble("skip_and_sleep", "FALTAR E\nDORMIR"),
                    },
                    bubblePositions = new[] { new Vector2(462, 260), new Vector2(462, -250) },
                },
                new HubPeriodLayout
                {
                    period = TimeOfDay.Afternoon,
                    background = college,
                    shade = new Color(0, 0, 0, 0.35f),
                    phoneProfile = afternoon,
                    phonePosition = new Vector2(298, -231),
                    bubbles = new[]
                    {
                        new HubBubble("gym", "ACADEMIA"),
                        new HubBubble("study", "ESTUDAR"),
                    },
                    bubblePositions = new[] { new Vector2(-272, 244), new Vector2(-272, -260) },
                },
                new HubPeriodLayout
                {
                    period = TimeOfDay.Night,
                    background = home,
                    shade = new Color(0, 0, 0, 0.55f),
                    phoneProfile = night,
                    phonePosition = new Vector2(-310, -96),
                    bubbles = new[]
                    {
                        new HubBubble("study", "ESTUDAR"),
                        new HubBubble("memes", "VER OS MEMES\nQUE MANDARAM", "(AMANHÃ EU ESTUDO)"),
                        new HubBubble("sleep_early", "DORMIR\nCEDO"),
                        new HubBubble("all_nighter", "VIRAR A\nNOITE"),
                    },
                    bubblePositions = new[] { new Vector2(366, 280), new Vector2(366, -232) },
                },
            };
        }
    }
}
