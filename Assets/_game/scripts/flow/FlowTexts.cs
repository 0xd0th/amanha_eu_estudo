using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Every text of the flow screens (storyboard frames 07, 08, 11, 60 and 62).
    [CreateAssetMenu(fileName = "FlowTexts", menuName = "Amanhã eu estudo/Flow Texts")]
    public class FlowTexts : ScriptableObject
    {
        [Header("Tela inicial (quadro 07)")]
        public string gameTitle;
        public string phoneDate;
        public string phoneClock;
        public string newGame;
        public string continueGame;

        [Header("Nome (quadro 08)")]
        public string back;
        public string namePrompt;
        public string start;
        public string defaultPlayerName;

        [Header("Perguntas")]
        [TextArea] public string overwritePrompt;
        public string savePrompt;
        public string saveFailed;
        public string yes;
        public string no;
        public string ok;

        [Header("Pausa (quadro 11)")]
        public string pauseMenu;
        public string pauseContinue;
        public string pauseOptions;

        [Header("Cartão de período: {0} = dia, {1} = período")]
        public string periodCardFormat;
        [Tooltip("Names of the stages, in the order of DayStage.")]
        public string[] stageNames;

        [Header("Catálogo sem eventos para o estágio (provisório)")]
        public string noEventsTitle;
        [TextArea] public string noEventsBody;

        [Header("Fim de partida (quadros 60 e 62)")]
        public string burnoutTitle;
        [TextArea] public string burnoutBody;
        public string finalDayTitle;
        public string backToMenu;
    }
}
