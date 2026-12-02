using System;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public class TutorialPage
    {
        public string title;
        [TextArea(2, 6)] public string text;
        [Tooltip("Lights the HUD and writes the captions beside it.")]
        public bool showHud;

        public TutorialPage()
        {
        }

        public TutorialPage(string title, string text, bool showHud)
        {
            this.title = title;
            this.text = text;
            this.showHud = showHud;
        }
    }

    // Texts of the tutorial (storyboard frames 09 and 10, without the mechanics that no longer exist).
    // The values below apply while no asset exists in Resources.
    [CreateAssetMenu(fileName = ResourceName, menuName = "Amanhã eu estudo/Tutorial")]
    public class TutorialConfig : ScriptableObject
    {
        public const string ResourceName = "tutorial";

        public string title = "TUTORIAL";

        [Header("Legendas do HUD")]
        public string physicalLabel = "SAÚDE FÍSICA";
        public string psychologicalLabel = "SAÚDE PSICOLÓGICA";
        public string socialLabel = "SAÚDE SOCIAL";
        public string daysLabel = "DIAS RESTANTES";

        [Header("Telas")]
        public TutorialPage[] pages =
        {
            new TutorialPage("SEU PAINEL",
                "AS BARRAS MOSTRAM COMO VOCÊ ESTÁ. O CALENDÁRIO MOSTRA QUANTOS DIAS FALTAM.", true),
            new TutorialPage("EQUILÍBRIO",
                "NÃO DEIXE NENHUMA BARRA ESVAZIAR NEM ENCHER.\n\nSE ISSO ACONTECER, VOCÊ TEM UM <color=#F9DA10>BURNOUT</color> E O JOGO ACABA.", true),
            new TutorialPage("ESCOLHAS E ESTUDO",
                "O EFEITO DE CADA ESCOLHA SÓ APARECE DEPOIS.\n\nEM 14 DIAS VEM A PROVA: QUANTO MAIS <color=#F9DA10>ESTUDO</color>, MAIS FÁCIL ELA FICA.", false),
            new TutorialPage("PAUSA",
                "PRESSIONE <color=#F9DA10>ESC</color> A QUALQUER MOMENTO PARA ACESSAR O <color=#F9DA10>MENU PRINCIPAL</color>.", false),
        };

        [Header("Botões")]
        public string nextLabel = "PRÓXIMO";
        public string skipLabel = "PULAR";
        public string startLabel = "COMEÇAR";

        public static TutorialConfig LoadOrDefault()
        {
            var asset = Resources.Load<TutorialConfig>(ResourceName);
            return asset != null ? asset : CreateInstance<TutorialConfig>();
        }
    }
}
