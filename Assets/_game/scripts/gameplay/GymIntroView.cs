using System;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Trainer greeting (frame 38) and machine choice (frame 40).
    public class GymIntroView : MonoBehaviour
    {
        [SerializeField] private GameObject greetingPage;
        [SerializeField] private TMP_Text greetingText;
        [SerializeField] private Button greetingButton;
        [SerializeField] private GameObject machinePage;
        [SerializeField] private TMP_Text chooseTitle;
        [SerializeField] private Button[] machineButtons;

        private Action<int> onChosen;
        private bool wired;

        public void Show(GymConfig config, string playerName, Action<int> chosen)
        {
            Wire();
            onChosen = chosen;
            greetingText.text = PlayerNameText.Apply(config.greeting, playerName);
            chooseTitle.text = config.chooseTitle;
            greetingPage.SetActive(true);
            machinePage.SetActive(false);
            gameObject.SetActive(true);
            Deselect();
        }

        private void Wire()
        {
            if (wired) return;
            wired = true;
            greetingButton.onClick.AddListener(() =>
            {
                greetingPage.SetActive(false);
                machinePage.SetActive(true);
                Deselect();
            });
            for (int i = 0; i < machineButtons.Length; i++)
            {
                int index = i;
                machineButtons[i].onClick.AddListener(() => Choose(index));
            }
        }

        private void Choose(int index)
        {
            // Nothing stays selected: the space bar must not press a button during the exercise.
            Deselect();
            gameObject.SetActive(false);
            onChosen?.Invoke(index);
        }

        private static void Deselect()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
