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

        public Slider Slider => slider;
        public TMP_Text TimeText => timeText;
        public TMP_Text ScoreText => scoreText;

    }
}
