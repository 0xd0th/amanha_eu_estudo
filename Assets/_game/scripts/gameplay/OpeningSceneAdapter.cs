using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // The opening owns the intro and title; the current menu prefab is mounted only when they finish.
    public static class OpeningSceneAdapter
    {
        private const string MenuPanelName = "MainMenuPanel";

        public static void TryAttach(Scene scene, GameRoot root)
        {
            var opening = SceneSearch.First<OpeningController>(scene);
            if (opening == null) return;

            var cutscene = SceneSearch.First<NewGameCutsceneController>(scene);
            var menu = SceneSearch.Transform(scene, MenuPanelName);
            if (cutscene == null || menu == null || root.TitleScreenPrefab == null)
            {
                Debug.LogError("Title screen not attached: missing cutscene, MainMenuPanel or title prefab.");
                return;
            }

            cutscene.CompletionOverride = root.Flow.GoHome;
            menu.gameObject.SetActive(false);
            opening.MainMenuReady += () => AttachMenu(menu, cutscene, scene, root);
            if (root.Flow.ConsumeSkipOpening()) opening.SkipToMainMenu();
        }

        private static void AttachMenu(Transform menu, NewGameCutsceneController cutscene, Scene scene, GameRoot root)
        {
            foreach (Transform child in menu) child.gameObject.SetActive(false);
            var veil = menu.GetComponent<Image>();
            if (veil != null) veil.enabled = false;

            var view = Object.Instantiate(root.TitleScreenPrefab, menu, false);
            var settings = SceneSearch.Transform(scene, "SettingsPage");
            if (settings != null)
            {
                var page = Object.Instantiate(settings.gameObject, view.transform, false);
                var rect = (RectTransform)page.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
                rect.anchoredPosition = new Vector2(10, -100);
                rect.sizeDelta = new Vector2(320, 660);
                view.ConfigureSettingsPage(page);
            }
            view.Bind(root.Flow, cutscene, settings != null ? (System.Action)view.ShowSettingsPage : null);
        }
    }
}
