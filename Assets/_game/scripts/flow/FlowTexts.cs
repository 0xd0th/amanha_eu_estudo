using System;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public sealed class ImbalanceEnding
    {
        public Meter meter;
        public MeterSide side;
        [TextArea(2,5)] public string body;
    }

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
        [Header("Finais por barra e extremo")]
        public ImbalanceEnding[] imbalanceEndings =
        {
            new ImbalanceEnding { meter=Meter.Psychological, side=MeterSide.High, body="VOCÊ RELAXOU DEMAIS, GOSTOU DA SENSAÇÃO E DECIDIU TRANCAR O CURSO PARA NUNCA MAIS SER PERTURBADO." },
            new ImbalanceEnding { meter=Meter.Psychological, side=MeterSide.Low, body="VOCÊ FICOU MEIO TRISTONHO E DECIDIU TRANCAR O CURSO PARA SE CUIDAR." },
            new ImbalanceEnding { meter=Meter.Social, side=MeterSide.Low, body="VOCÊ DESENVOLVEU MEDO DE PESSOAS E TRANCOU O CURSO PARA IR SE TRATAR." },
            new ImbalanceEnding { meter=Meter.Social, side=MeterSide.High, body="VOCÊ SAIU E FALTOU TANTO QUE REPROVOU POR FALTA." },
            new ImbalanceEnding { meter=Meter.Physical, side=MeterSide.High, body="VOCÊ DESISTIU DO CURSO PARA VIRAR MAROMBEIRO." },
            new ImbalanceEnding { meter=Meter.Physical, side=MeterSide.Low, body="VOCÊ TEVE BURNOUT." },
        };

        public string ImbalanceMessage(Meter meter, MeterSide side)
        {
            foreach(var ending in imbalanceEndings ?? Array.Empty<ImbalanceEnding>())
                if(ending!=null && ending.meter==meter && ending.side==side && !string.IsNullOrWhiteSpace(ending.body))
                    return ending.body;
            return burnoutBody;
        }
        public string finalDayTitle;
        public string backToMenu;
    }
}
