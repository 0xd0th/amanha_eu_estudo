using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    // Visual prototype: independent from the production exam and the player's saved match.
    public sealed class ComputerExamPrototype : MonoBehaviour
    {
        [SerializeField] private TMP_Text phaseText, questionText, speechText, feedbackText;
        [SerializeField] private Image examFill, focusFill;
        [SerializeField] private Button[] answers;
        [SerializeField] private TMP_Text[] answerLabels;
        [SerializeField] private Button nextPhase, restart, back;
        private int phase;
        private bool answered;
        private float exam=1, focus=1;
        private Coroutine animationRoutine;
        private readonly string[] phases={"ISSO É REVISÃO","AGORA JUSTIFIQUE","ÚLTIMA QUESTÃO"};
        private readonly string[] prompts={
            "O que significa a sigla RGB?",
            "Qual etapa transforma primitivas em fragmentos?",
            "Quantos pontos de controle tem uma curva de Bézier cúbica?"
        };
        private readonly string[][] options={
            new[]{"Red, Green, Blue","Raster, Grid, Bitmap","Render, Geometry, Buffer","Rotation, Gamma, Brightness"},
            new[]{"Modelagem","Rasterização","Recorte","Iluminação"},
            new[]{"Dois","Três","Quatro","Seis"}
        };
        private void Start()
        {
            for(int i=0;i<answers.Length;i++){int index=i;answers[i].onClick.AddListener(()=>Answer(index));}
            nextPhase.onClick.AddListener(()=>{phase=(phase+1)%3;ShowQuestion();});
            restart.onClick.AddListener(ResetPreview);
            back.onClick.AddListener(()=>SceneManager.LoadSceneAsync(DebugSceneController.SceneName));
            ResetPreview();
        }
        private void ResetPreview()
        {
            if(animationRoutine!=null)StopCoroutine(animationRoutine);
            phase=0;exam=focus=1;examFill.fillAmount=focusFill.fillAmount=1;ShowQuestion();
        }
        private void ShowQuestion()
        {
            answered=false;
            phaseText.text=$"{phase+1}/3  •  {phases[phase]}";
            questionText.text=prompts[phase];
            speechText.text=phase==0?"Essa eu expliquei no primeiro dia.":phase==1?"Agora quero ver a justificativa.":"É só aplicar o que vocês já sabem.";
            feedbackText.text="Selecione uma alternativa no computador.";
            for(int i=0;i<answers.Length;i++)
            {
                answers[i].interactable=true;
                answers[i].targetGraphic.color=new Color(.76f,.81f,.84f);
                answerLabels[i].text=$"{(char)('A'+i)}) {options[phase][i]}";
            }
        }
        private void Answer(int index)
        {
            if(answered)return;answered=true;
            bool correct=index==phase;
            foreach(var answer in answers)answer.interactable=false;
            answers[index].targetGraphic.color=correct?new Color(.35f,.85f,.45f):new Color(1,.35f,.35f);
            exam=correct?Mathf.Max(0,exam-.34f):exam;
            focus=correct?focus:Mathf.Max(0,focus-.15f);
            speechText.text=correct?"Não fez mais que sua obrigação.":"Isso estava no slide.";
            feedbackText.text=exam<=0?"Prova concluída!":correct?"Resposta correta. Parte da prova resolvida.":"Resposta incorreta. Concentração reduzida.";
            if(animationRoutine!=null)StopCoroutine(animationRoutine);
            animationRoutine=StartCoroutine(AnimateBars());
        }
        private IEnumerator AnimateBars()
        {
            float oldExam=examFill.fillAmount,oldFocus=focusFill.fillAmount;
            for(float t=0;t<.4f;t+=Time.unscaledDeltaTime)
            {
                float p=Mathf.SmoothStep(0,1,t/.4f);
                examFill.fillAmount=Mathf.Lerp(oldExam,exam,p);focusFill.fillAmount=Mathf.Lerp(oldFocus,focus,p);
                yield return null;
            }
            examFill.fillAmount=exam;focusFill.fillAmount=focus;animationRoutine=null;
        }
    }
}
