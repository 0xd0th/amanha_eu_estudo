using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // The 09_ending scene: one of the two endings of the exam and the summary of the match.
    public class EndingController : MonoBehaviour
    {
        [SerializeField] private EndingTexts texts;
        [SerializeField] private ArtSlotImage background;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private TMP_Text summary;
        [SerializeField] private ScrollRect summaryScroll;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private TMP_Text playAgainLabel;
        [SerializeField] private Button menuButton;
        [SerializeField] private TMP_Text menuLabel;
        [Tooltip("Ending shown when the scene is opened without a match.")]
        [SerializeField] private BattleOutcome preview = BattleOutcome.Victory;

        private GameFlowController flow;

        private void Start()
        {
            if (GameRoot.Instance == null)
            {
                Debug.LogError("EndingController needs the GameRoot (add a GameRootEnsurer to the scene).", this);
                return;
            }
            flow = GameRoot.Instance.Flow;
            var outcome = flow.ExamResult != BattleOutcome.None ? flow.ExamResult : preview;
            var ending = texts.For(outcome);

            if (ending.background.IsSet)
                background.SetSlot(ending.background.catalog, ending.background.slotId);
            title.text = ending.title;
            body.text = PlayerNameText.Apply(ending.body, flow.PlayerName);

            var manager = flow.Manager;
            summary.text = MatchSummary.Build(manager.Match, manager.Catalog, manager.Balance)
                .ToText(texts.summary, manager.Balance);
            Canvas.ForceUpdateCanvases();
            summaryScroll.verticalNormalizedPosition = 1f;

            playAgainLabel.text = texts.playAgain;
            menuLabel.text = texts.backToMenu;
            playAgainButton.onClick.AddListener(() => flow.PlayAgain());
            menuButton.onClick.AddListener(() => { if (!flow.IsBlocked) flow.RequestReturnToMenu(); });
        }
    }
}
