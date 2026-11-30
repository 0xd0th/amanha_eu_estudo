using System;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Texts of the exam screen.
    [Serializable]
    public class BossHudTexts
    {
        public string bossName = "A PROVA";
        public string playerName = "VOCÊ";
        public string health = "VIDA";
        public string focus = "MENTE";

        [Header("Botões")]
        public string attack = "ATACAR";
        public string attackHelp = "Causa dano na prova";
        public string concentrate = "FOCAR";
        public string concentrateHelp = "+10 de mente e mais chance de crítico e esquiva";
        public string cleanMind = "LIMPAR MENTE";
        public string cleanMindHelp = "Remove a Dúvida";

        [Header("Situação")]
        public string normal = "Tudo normal";
        public string doubt = "COM DÚVIDA: use LIMPAR MENTE";
        public string distracted = "DISTRAÍDO: sua próxima ação será perdida";
        public string hint = "De 2 em 2 turnos a prova lança um feitiço. Com a MENTE acima de 30 você resiste.";

        [Header("Tutorial ao entrar na prova")]
        public string tutorialTitle = "PROVA FINAL";
        public string tutorialStart = "LUTAR";
        [Tooltip("{0} study, {1} health of the exam, {2} health of the player, {3} mind of the player.")]
        public TutorialPage[] tutorial =
        {
            new TutorialPage("O QUE VIROU O QUÊ",
                "SEU ESTUDO: <color=#F9DA10>{0}</color>  >>  VIDA DA PROVA: <color=#F9DA10>{1}</color>\nQUANTO MAIS ESTUDO, MENOS VIDA ELA TEM.\n\nVOCÊ COMEÇA COM {2} DE VIDA E {3} DE MENTE. AS OUTRAS BARRAS DOS 14 DIAS NÃO MUDAM A LUTA.",
                false),
            new TutorialPage("COMO FUNCIONA",
                "A LUTA É POR TURNOS: VOCÊ ESCOLHE UMA AÇÃO E A PROVA RESPONDE.\n\nZERE A <color=#F9DA10>VIDA DA PROVA</color> PARA PASSAR. SE A SUA VIDA ACABAR, VOCÊ REPROVA.",
                false),
            new TutorialPage("SUAS AÇÕES",
                "<color=#F9DA10>ATACAR</color>: causa dano na prova, que às vezes se esquiva.\n\n<color=#F9DA10>FOCAR</color>: +10 de mente e mais chance de crítico e de esquiva.\n\n<color=#F9DA10>LIMPAR MENTE</color>: remove a Dúvida.",
                false),
            new TutorialPage("FEITIÇOS DA PROVA",
                "DE 2 EM 2 TURNOS ELA TENTA UM FEITIÇO. SUA MENTE BLOQUEIA, MAS É GASTA.\n\n<color=#F9DA10>DÚVIDA</color> (gasta 20): sem bloqueio, você perde crítico e esquiva.\n\n<color=#F9DA10>DISTRAÇÃO</color> (gasta 30): sem bloqueio, você perde a próxima ação.",
                false),
            new TutorialPage("DICA",
                "SÓ ATACAR NÃO BASTA.\n\n<color=#F9DA10>FOQUE</color> ALGUMAS VEZES NO COMEÇO (MAIS SE ESTUDOU POUCO) E LIMPE A MENTE QUANDO APARECER DÚVIDA.",
                false),
        };
    }
}
