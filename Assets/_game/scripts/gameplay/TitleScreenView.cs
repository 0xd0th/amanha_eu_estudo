using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Title screen (storyboard frame 07) and name entry (frame 08), shown over the opening menu panel.
    public class TitleScreenView : MonoBehaviour
    {
        [Header("Páginas")]
        [SerializeField] private GameObject homePage;
        [SerializeField] private GameObject namePage;

        [Header("Tela inicial")]
        [SerializeField] private TMP_Text[] titleLayers;
        [SerializeField] private TMP_Text dateLabel;
        [SerializeField] private TMP_Text clockLabel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private TMP_Text newGameLabel;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField] private Button quitButton;
        [Tooltip("Position of NOVO JOGO when CONTINUAR is also visible.")]
        [SerializeField] private Vector2 newGamePosition;
        [Tooltip("Position of NOVO JOGO when there is no save.")]
        [SerializeField] private Vector2 newGameAlonePosition;

        [Header("Nome")]
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;
        [SerializeField] private TMP_Text namePromptLabel;
        [SerializeField] private TMP_InputField nameField;
        [SerializeField] private Button startButton;
        [SerializeField] private TMP_Text startLabel;

        [SerializeField] private Button settingsButton;

        private GameObject settingsPage;

        private GameFlowController flow;
        private NewGameCutsceneController cutscene;
        private bool starting;
        private int nameShownFrame;

        public void Bind(GameFlowController newFlow, NewGameCutsceneController newCutscene, System.Action showSettings = null)
        {
            flow = newFlow;
            cutscene = newCutscene;
            ApplyTexts(flow.Texts);
            newGameButton.onClick.AddListener(HandleNewGame);
            continueButton.onClick.AddListener(HandleContinue);
            quitButton.onClick.AddListener(() => { if (!flow.IsBlocked) { SoundEffects.Play("menu_click"); flow.RequestQuit(); } });
            backButton.onClick.AddListener(() => { SoundEffects.Play("menu_click"); ShowHome(); });
            startButton.onClick.AddListener(HandleStart);
            nameField.onSubmit.AddListener(_ => HandleStart());
            if (settingsButton != null)
            {
                settingsButton.interactable = showSettings != null;
                settingsButton.onClick.AddListener(() => { if (!flow.IsBlocked) { SoundEffects.Play("menu_click"); showSettings?.Invoke(); } });
            }
            ShowHome();
        }

        public void ConfigureSettingsPage(GameObject page)
        {
            settingsPage = page;
            page.SetActive(false);
            foreach (var button in page.GetComponentsInChildren<Button>(true))
                if (button.name == "BackButton")
                {
                    button.onClick = new Button.ButtonClickedEvent();
                    button.onClick.AddListener(() => { SoundEffects.Play("menu_click"); page.SetActive(false); ShowHome(); });
                }
        }

        public void ShowSettingsPage()
        {
            if (settingsPage == null) return;
            homePage.SetActive(false);
            namePage.SetActive(false);
            settingsPage.SetActive(true);
        }

        // The opening hides and shows the menu panel: refresh CONTINUAR every time it comes back.
        private void OnEnable()
        {
            if (flow != null) ShowHome();
        }

        private void Update()
        {
            if (flow == null || !namePage.activeSelf || flow.IsDialogOpen) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ShowHome();
        }

        private void ApplyTexts(FlowTexts texts)
        {
            foreach (var layer in titleLayers) layer.text = texts.gameTitle;
            dateLabel.text = texts.phoneDate;
            clockLabel.text = texts.phoneClock;
            newGameLabel.text = texts.newGame;
            continueLabel.text = texts.continueGame;
            backLabel.text = texts.back;
            namePromptLabel.text = texts.namePrompt;
            startLabel.text = texts.start;
        }

        private void ShowHome()
        {
            if (settingsPage != null) settingsPage.SetActive(false);
            namePage.SetActive(false);
            homePage.SetActive(true);
            bool hasSave = flow.HasValidSave;
            continueButton.gameObject.SetActive(true);
            continueButton.interactable = hasSave;
            ((RectTransform)newGameButton.transform).anchoredPosition =
                hasSave ? newGamePosition : newGameAlonePosition;
            // Nothing preselected: both buttons look the same, as in frame 07.
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        // A new game does not touch the save: it only changes when the player confirms "salvar?".
        private void HandleNewGame()
        {
            if (!flow.IsBlocked) { SoundEffects.Play("menu_click"); ShowNamePage(); }
        }

        private void ShowNamePage()
        {
            homePage.SetActive(false);
            namePage.SetActive(true);
            nameShownFrame = Time.frameCount;
            nameField.text = string.Empty;
            nameField.Select();
            nameField.ActivateInputField();
        }

        private void HandleContinue()
        {
            if (flow.IsBlocked) return;
            SoundEffects.Play("menu_click");
            if (!flow.ContinueGame()) ShowHome();
        }

        private void StartCutscene()
        {
            cutscene.BeginNewGame();
            if (cutscene.Stage == NewGameCutsceneController.CutsceneStage.Idle) flow.GoHome();
        }

        private void HandleStart()
        {
            if (starting || flow.IsBlocked || !namePage.activeSelf) return;
            // The Enter that opened this page must not submit it right away.
            if (Time.frameCount <= nameShownFrame + 1) return;
            SoundEffects.Play("menu_click");
            starting = true;
            flow.StartNewGame(nameField.text);
            namePage.SetActive(false);
            homePage.SetActive(false);
            StartCutscene();
        }
    }
}
