using System.Collections;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // The 02_home scene: background per period, choice bubbles and the phone.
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
            StartCoroutine(AutoStartMorning());
        }

        private void OnDestroy()
        {
            if (phone != null) phone.AppClicked -= HandleApp;
        }

        private void Refresh()
        {
            var manager = flow.Manager;
            var state = manager.State;
            if (!config.TryGetLayout(state.period, out var layout))
            {
                Debug.LogError($"HubConfig has no layout for {state.period}.", this);
                return;
            }

            background.sprite = layout.background;
            if (layout.background != null)
                backgroundFitter.aspectRatio = layout.background.rect.width / layout.background.rect.height;
            shade.color = layout.shade;

            available.Clear();
            foreach (var choice in manager.GetAvailableChoices()) available.Add(choice.Id);

            var options = HubOptions.VisibleBubbles(layout.bubbles, available);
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

            phone.Apply(layout, config, available, state, manager.Config);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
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

        private void Pick(string choiceId)
        {
            ChoiceData picked = null;
            foreach (var choice in flow.Manager.GetAvailableChoices())
                if (choice.Id == choiceId) picked = choice;
            if (picked == null || !flow.Choose(picked)) return;

            // A minigame is loading; or burnout / final day, with the match end screen already on top.
            if (flow.HasPendingMinigame || !flow.HasSession) return;
            page = 0;
            Refresh();
            flow.ShowPeriodCard();
            StartCoroutine(AutoStartMorning());
        }

        // A rested morning has one thing to do: go straight to its minigame after the day card.
        private IEnumerator AutoStartMorning()
        {
            yield return null;
            var catalog = flow.Minigames;
            if (catalog == null || !catalog.morningAutoStart) yield break;
            var state = flow.Manager.State;
            if (state.period != TimeOfDay.Morning || state.exhaustedToday) yield break;

            yield return new WaitUntil(() => !flow.IsBlocked);
            yield return new WaitForSecondsRealtime(catalog.morningAutoStartDelay);
            yield return new WaitUntil(() => !flow.IsBlocked);
            if (!flow.HasSession || flow.HasPendingMinigame) yield break;

            var choices = flow.Manager.GetAvailableChoices();
            if (choices.Count == 1 && flow.HasMinigame(choices[0], out _)) Pick(choices[0].Id);
        }
    }
}
