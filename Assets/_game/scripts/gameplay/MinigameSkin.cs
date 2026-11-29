using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Storyboard look of a minigame, with the widgets handed to the minigame script.
    public class MinigameSkin : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private TMP_Text timeText;
        [Tooltip("Receives the script's own end text; kept invisible, the result screen replaces it.")]
        [SerializeField] private TMP_Text scoreText;

        [Header("Academia")]
        [SerializeField] private GameObject introLayer;
        [SerializeField] private GameObject machineLayer;
        [SerializeField] private TubeBarView tube;

        public Slider Slider => slider;
        public TMP_Text TimeText => timeText;
        public TMP_Text ScoreText => scoreText;

        // After the machine is chosen: point of view background and the vertical bar.
        public void ShowMachine(TubeStyle style, MinigameInfo info)
        {
            if (introLayer != null) introLayer.SetActive(false);
            if (machineLayer != null) machineLayer.SetActive(true);
            if (tube != null) tube.Apply(style, slider, info.redThreshold, info.targetThreshold);
        }
    }
}
