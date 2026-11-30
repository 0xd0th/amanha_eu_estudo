using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // The screens shown over a minigame (below the pause of the GameRoot).
    public class MinigameOverlays : MonoBehaviour
    {
        [SerializeField] private MinigameInstructionView instruction;
        [SerializeField] private MinigameResultView result;

        private void Awake()
        {
            if(instruction!=null)instruction.gameObject.SetActive(false);
            if(result!=null)result.gameObject.SetActive(false);
        }
        // The prefab may be saved inactive while its design is being edited.
        // Activate its canvas before any child starts a coroutine.
        public void Initialize()
        {
            if (instruction != null) instruction.gameObject.SetActive(false);
            if (result != null) result.gameObject.SetActive(false);
            transform.localScale = Vector3.one;
            gameObject.SetActive(true);
        }

        public MinigameInstructionView Instruction => instruction;
        public MinigameResultView Result => result;
    }
}
