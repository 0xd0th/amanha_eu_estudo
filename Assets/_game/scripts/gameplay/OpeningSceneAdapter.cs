using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Puts the storyboard title screen over the menu panel of the opening scene without editing it.
    // The opening still controls when the panel appears; if anything is missing, the old menu stays.
    public static class OpeningSceneAdapter
    {
        private const string MenuPanelName = "MainMenuPanel";
        private const string SplashPanelName = "SplashPanel";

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

            foreach (Transform child in menu) child.gameObject.SetActive(false);
            var veil = menu.GetComponent<Image>();
            if (veil != null) veil.enabled = false;

            var view = Object.Instantiate(root.TitleScreenPrefab, menu, false);
            view.Bind(root.Flow, cutscene);
            cutscene.CompletionOverride = root.Flow.GoHome;

            if (!root.Flow.ConsumeSkipOpening()) return;
            // Disabled before its Start runs, so splash and video do not play again.
            opening.enabled = false;
            var splash = SceneSearch.Transform(scene, SplashPanelName);
            if (splash != null) splash.gameObject.SetActive(false);
            menu.gameObject.SetActive(true);
        }
    }
}
