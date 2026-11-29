using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // The overlay screens that live on the GameRoot canvas.
    public class FlowOverlays : MonoBehaviour
    {
        [SerializeField] private PeriodCardView periodCard;
        [SerializeField] private PauseOverlayView pause;
        [SerializeField] private MatchEndView matchEnd;
        [SerializeField] private ConfirmDialogView confirm;

        public PeriodCardView PeriodCard => periodCard;
        public PauseOverlayView Pause => pause;
        public MatchEndView MatchEnd => matchEnd;
        public ConfirmDialogView Confirm => confirm;

        public bool IsBlocking => periodCard.IsOpen || pause.IsOpen || matchEnd.IsOpen || confirm.IsOpen;

        public void CloseAll()
        {
            periodCard.Hide();
            pause.Hide();
            matchEnd.Hide();
            confirm.Hide();
        }
    }
}
