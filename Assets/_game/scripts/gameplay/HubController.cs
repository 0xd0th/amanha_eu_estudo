using System.Collections;
using System.Collections.Generic;
using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // The 02_home scene: background per period, the alternatives of the current event and the phone.
    public class HubController : MonoBehaviour
    {
        [SerializeField] private HubConfig config;
        [SerializeField] private Image background;
        [SerializeField] private AspectRatioFitter backgroundFitter;
        [SerializeField] private Image shade;
        [SerializeField] private PhoneHomeAdapter phone;
        [SerializeField] private ChoiceBubbleView[] bubbles;
        [SerializeField] private Button moreButton;
        [SerializeField] private TMP_Text moreLabel;

        private GameFlowController flow;
        private readonly HashSet<string> available = new HashSet<string>();
        private string shownEventId;
        private int page;

        private void Start()
        {
            if (GameRoot.Instance == null)
            {
                Debug.LogError("HubController needs the GameRoot (add a GameRootEnsurer to the scene).", this);
                return;
            }
            flow = GameRoot.Instance.Flow;
            flow.EnsureSession();
            phone.AppClicked += HandleApp;
            moreButton.onClick.AddListener(HandleMore);
            moreLabel.text = config.moreLabel;
            Refresh();
            flow.ShowPeriodCard();
            if (flow.ConsumeTutorial()) StartCoroutine(ShowTutorial());
        }

        // After the "Dia 1" card.
        private IEnumerator ShowTutorial()
        {
            yield return new WaitUntil(() => !flow.IsBlocked);
            TutorialView.Show(TutorialConfig.LoadOrDefault(), moreLabel.font);
        }

        private void OnDestroy()
        {
            if (phone != null) phone.AppClicked -= HandleApp;
        }

        private void Refresh()
        {
            var manager = flow.Manager;
            var state = manager.Match;
            if (state == null)
            {
                Debug.LogError("The GameManager has no data: run 'Tools > Amanhã eu estudo > Fase 3'.", this);
                return;
            }
            var period = HudMeters.PeriodOf(state.stage);
            if (!config.TryGetLayout(period, out var layout))
            {
                Debug.LogError($"HubConfig has no layout for {period}.", this);
                return;
            }

            ArtBinding.Apply(background, layout.backgroundSlot, layout.background);
            var art = layout.backgroundSlot.Resolve(layout.background);
            if (art != null) backgroundFitter.aspectRatio = art.rect.width / art.rect.height;
            shade.color = layout.shade;

            var alternatives = manager.GetAvailableAlternatives();
            shownEventId = manager.CurrentEvent?.id;
            available.Clear();
            var options = new List<HubBubble>();
            foreach (var alternative in alternatives)
            {
                available.Add(alternative.id);
                options.Add(new HubBubble(alternative.id, alternative.text, alternative.subtext));
            }

            int perPage = Mathf.Min(bubbles.Length, layout.bubblePositions.Length);
            var visible = HubOptions.Page(options, page, perPage);
            for (int i = 0; i < bubbles.Length; i++)
            {
                if (i >= visible.Count)
                {
                    bubbles[i].Hide();
                    continue;
                }
                var option = visible[i];
                bubbles[i].Show(
                    PlayerNameText.Apply(option.text, flow.PlayerName),
                    PlayerNameText.Apply(option.subtext, flow.PlayerName),
                    layout.bubblePositions[i],
                    () => Pick(option.choiceId));
            }
            moreButton.gameObject.SetActive(HubOptions.PageCount(options.Count, perPage) > 1);

            phone.Apply(layout, config, available, state, manager.Balance);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (state.phase == MatchPhase.Playing && options.Count == 0) flow.ShowCatalogEnd();
        }

        private void HandleMore()
        {
            if (flow.IsBlocked) return;
            page++;
            Refresh();
        }

        private void HandleApp(string appId)
        {
            if (flow.IsBlocked) return;
            if (appId == config.exitAppId)
            {
                flow.RequestReturnToMenu();
                return;
            }
            if (appId == config.pauseAppId)
            {
                flow.OpenPause();
                return;
            }
            string choiceId = HubOptions.ChoiceForApp(appId, config.appLinks, available);
            if (choiceId != null) Pick(choiceId);
        }

        private void Pick(string alternativeId)
        {
            if (!flow.Choose(shownEventId, alternativeId)) return;

            // A minigame is loading; or the match was lost, with the end screen already on top.
            if (flow.HasPendingMinigame || !flow.HasSession) return;
            page = 0;
            Refresh();
            flow.ShowPeriodCard();
        }
    }
}
