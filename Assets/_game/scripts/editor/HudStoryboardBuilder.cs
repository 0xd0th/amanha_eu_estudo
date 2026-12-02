using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.EditorTools
{
    // Moves HUD.prefab to the left and applies the storyboard art (frames 14 and 09).
    public static class HudStoryboardBuilder
    {
        private struct BarSpec
        {
            public StatType stat;
            public string art;
            public float fillStart;
            public float top;
        }

        // Top to bottom: brain, people, heart. fillStart = fraction of the art taken by the icon.
        private static readonly BarSpec[] Bars =
        {
            new BarSpec { stat = StatType.Psychological, art = "barra_intel", fillStart = 0.32f, top = 51 },
            new BarSpec { stat = StatType.Intelligence, art = "barra_social", fillStart = 0.26f, top = 117 },
            new BarSpec { stat = StatType.Health, art = "barra_saude", fillStart = 0.24f, top = 182 },
        };

        private const float BarLeft = 66;
        private const float BarWidth = 212;
        private const int BarPixelSteps = 32;
        private static readonly Color EmptyTint = new Color(0.38f, 0.38f, 0.38f, 1f);

        // Menu disabled in phase 3B: it writes legacy data or fixed sprites. Re-enabled when adapted to art slots.
        public static void Build()
        {
            if (!UiBuild.CanRun()) return;
            if (!EditorUtility.DisplayDialog("Amanhã eu estudo",
                    "Aplicar o layout do storyboard em HUD.prefab e HudConfig.asset?\n\n" +
                    "Os dois são sobrescritos (o GUID é mantido). A cena de teste do B08 usa o mesmo HUD.",
                    "Aplicar", "Cancelar")) return;

            var config = UiBuild.Load<HudConfig>(FlowPaths.HudConfig);
            var font = UiBuild.Load<TMP_FontAsset>(FlowPaths.PixelFont);
            var calendar = UiBuild.Load<Sprite>(FlowPaths.Hud + "/calendario.png");
            var books = UiBuild.Load<Sprite>(FlowPaths.Hud + "/conteudo_acumulado.png");
            var tired = UiBuild.Load<Sprite>(FlowPaths.Hud + "/sinal_cansaco.png");
            if (UiBuild.Load<GameObject>(FlowPaths.HudPrefab) == null) return;
            if (config == null || font == null || calendar == null || books == null || tired == null) return;
            foreach (var spec in Bars)
                if (UiBuild.Load<Sprite>($"{FlowPaths.Hud}/{spec.art}.png") == null) return;

            ApplyConfig(config, tired);
            ApplyPrefab(font, calendar, books, tired);
            AssetDatabase.SaveAssets();
            Debug.Log("[Fluxo] HUD ajustado ao storyboard.");
        }

        private static Sprite Art(BarSpec spec)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{FlowPaths.Hud}/{spec.art}.png");
        }

        private static void ApplyConfig(HudConfig config, Sprite tired)
        {
            var serialized = new SerializedObject(config);
            serialized.FindProperty("barBackgroundColor").colorValue = EmptyTint;
            var bars = serialized.FindProperty("bars");
            for (int i = 0; i < bars.arraySize; i++)
            {
                var bar = bars.GetArrayElementAtIndex(i);
                foreach (var spec in Bars)
                {
                    if (bar.FindPropertyRelative("stat").enumValueIndex != (int)spec.stat) continue;
                    bar.FindPropertyRelative("barArt").objectReferenceValue = Art(spec);
                    bar.FindPropertyRelative("fillStart").floatValue = spec.fillStart;
                    bar.FindPropertyRelative("fillColor").colorValue = Color.white;
                    bar.FindPropertyRelative("pixelSteps").intValue = BarPixelSteps;
                }
            }
            var states = serialized.FindProperty("portraitStates");
            for (int i = 0; i < states.arraySize; i++)
            {
                var state = states.GetArrayElementAtIndex(i);
                state.FindPropertyRelative("sprite").objectReferenceValue = tired;
                state.FindPropertyRelative("tint").colorValue = Color.white;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
        }

        private static void ApplyPrefab(TMP_FontAsset font, Sprite calendarSprite, Sprite books, Sprite tired)
        {
            var root = PrefabUtility.LoadPrefabContents(FlowPaths.HudPrefab);
            try
            {
                // Above the phone screen (100), below the hub bubbles (120).
                root.GetComponent<Canvas>().sortingOrder = 110;

                foreach (var spec in Bars) ApplyBar(root.transform.Find($"StatBar_{spec.stat}"), spec);

                var calendar = (RectTransform)root.transform.Find("Calendar");
                UiBuild.TopLeft(calendar, new Vector2(96, 324), new Vector2(100, 100));
                var calendarImage = calendar.GetComponent<Image>();
                calendarImage.sprite = calendarSprite;
                calendarImage.preserveAspect = true;
                var number = calendar.Find("DaysNumber").GetComponent<TextMeshProUGUI>();
                number.font = font;
                number.fontSize = 32;
                number.color = Color.black;
                var numberRect = number.rectTransform;
                numberRect.anchorMin = Vector2.zero;
                numberRect.anchorMax = new Vector2(1f, 0.68f);
                numberRect.offsetMin = numberRect.offsetMax = Vector2.zero;
                // The storyboard calendar shows only the number.
                calendar.Find("Period").gameObject.SetActive(false);
                calendar.Find("DaysSupport").gameObject.SetActive(false);
                var calendarView = calendar.GetComponent<CalendarView>();
                UiBuild.Set(calendarView, "periodText", null);
                UiBuild.Set(calendarView, "supportText", null);

                var pile = (RectTransform)root.transform.Find("DebtPile");
                UiBuild.TopLeft(pile, new Vector2(72, 494), new Vector2(126, 128));
                foreach (var image in pile.GetComponentsInChildren<Image>(true))
                {
                    image.sprite = books;
                    image.preserveAspect = true;
                }

                var portrait = (RectTransform)root.transform.Find("Portrait");
                UiBuild.TopLeft(portrait, new Vector2(66, 678), new Vector2(184, 222));
                var portraitImage = portrait.GetComponent<Image>();
                portraitImage.sprite = tired;
                portraitImage.preserveAspect = true;
                var visibility = portrait.GetComponent<ExhaustedOnlyVisibility>();
                if (visibility == null) visibility = portrait.gameObject.AddComponent<ExhaustedOnlyVisibility>();
                UiBuild.Set(visibility, "target", portraitImage);

                PrefabUtility.SaveAsPrefabAsset(root, FlowPaths.HudPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void ApplyBar(Transform bar, BarSpec spec)
        {
            if (bar == null)
            {
                Debug.LogError($"[Fluxo] HUD.prefab sem StatBar_{spec.stat}.");
                return;
            }
            var art = Art(spec);
            float height = Mathf.Round(BarWidth * art.rect.height / art.rect.width);
            UiBuild.TopLeft((RectTransform)bar, new Vector2(BarLeft, spec.top), new Vector2(BarWidth, height));
            StyleBar(bar, art);
        }

        // Art of the bar of a stat (brain, people or heart).
        public static Sprite ArtFor(StatType stat)
        {
            foreach (var spec in Bars)
                if (spec.stat == stat) return Art(spec);
            return null;
        }

        // Turns a StatBar into the storyboard bar; also used by the minigame result screen.
        public static void StyleBar(Transform bar, Sprite art)
        {
            bar.Find("Icon").gameObject.SetActive(false);
            bar.Find("Value").gameObject.SetActive(false);
            // The icon is part of the bar art.
            UiBuild.Set(bar.GetComponent<StatBarView>(), "icon", null);

            var frame = (RectTransform)bar.Find("Frame");
            UiBuild.Stretch(frame);
            frame.pivot = new Vector2(0.5f, 0.5f);
            frame.GetComponent<Image>().enabled = false;

            var background = frame.Find("Background").GetComponent<Image>();
            UiBuild.Stretch(background.rectTransform);
            background.sprite = art;
            background.color = EmptyTint;

            var fill = frame.Find("Fill").GetComponent<Image>();
            UiBuild.Stretch(fill.rectTransform);
            fill.sprite = art;
            fill.color = Color.white;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        }
    }
}
