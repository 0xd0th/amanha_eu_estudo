using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // The screens shown over a minigame (below the pause of the GameRoot).
    public class MinigameOverlays : MonoBehaviour
    {
        [SerializeField] private MinigameInstructionView instruction;
        [SerializeField] private GymIntroView gym;
        [SerializeField] private DoomResultView doom;
        [SerializeField] private MinigameResultView result;

        public MinigameInstructionView Instruction => instruction;
        public GymIntroView Gym => gym;
        public DoomResultView Doom => doom;
        public MinigameResultView Result => result;
    }
}
