using System.Collections;
using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class ComputerExamController : MonoBehaviour
    {
        [SerializeField] private TMP_Text phaseText,questionText,speechText,feedbackText,timerText;
        [SerializeField] private Image examFill,focusFill;
        [SerializeField] private Button[] answers;
        [SerializeField] private TMP_Text[] answerLabels;
        [SerializeField] private Button back;
        [SerializeField] private TMP_Text focusLabel;
        [SerializeField,Min(1)] private int secondChanceAttempts=3;
        [SerializeField] private Color optionColor=new Color(.28f,.28f,.30f,1);
        [Header("Balanceamento da prova")]
        [SerializeField,Min(1)] private int questionCount=6;
        [SerializeField,Min(1)] private float baseExam=100,focusMaximum=100,correctDamage=40;
        [SerializeField,Min(0)] private float wrongFocusPenalty=20,initialSeconds=60,fullStudyExtraSeconds=30;
        [SerializeField,Min(0)] private float correctTimeBonus=2,wrongTimePenalty=3,answerFeedbackSeconds=.75f;
        [Header("Feedback das respostas")]
        [SerializeField] private Image answerFlash;
        [SerializeField,Min(.01f)] private float flashDuration=.25f;
        [SerializeField] private Color correctFlash=new Color(.1f,1,.25f,.25f);
        [SerializeField] private Color wrongFlash=new Color(1,.05f,.05f,.3f);
        private GameFlowController flow;
        private ComputerExamRules rules;
        private QuizQuestion[] questions;
        private bool feedback,published,offeringSecondChance;
        private int QuestionIndex => rules.IsSecondChance?rules.SecondChance.AttemptsUsed:rules.AnsweredCount;
        private IEnumerator Start()
        {
            yield return null;
            if(GameRoot.Instance==null){Debug.LogError("A prova precisa do GameRoot.",this);yield break;}
            flow=GameRoot.Instance.Flow;
            back.onClick.AddListener(()=>flow.RequestReturnToMenu());
            if(flow.ExamResult!=BattleOutcome.None){ShowEnding(flow.ExamResult);yield break;}
            if(!flow.IsExamRunning)
            {
                // Opening this scene directly in the Editor creates an isolated debug exam.
                flow.BeginDebugSession(14,DayStage.Night,true);yield break;
            }
            back.gameObject.SetActive(false);
            int study=flow.Manager.Match.Get(Meter.Study);
            float knowledge=Mathf.InverseLerp(flow.Manager.Balance.studyMin,flow.Manager.Balance.studyMax,study);
            var source=flow.Manager.Balance.quiz ?? new QuizRoundRules();
            var draw=new QuizRoundRules {questionsPerRound=questionCount,
                baseHardWeight=source.baseHardWeight,studyHardIncrease=source.studyHardIncrease,
                debtHardIncrease=source.debtHardIncrease,baseEasyWeight=source.baseEasyWeight,
                studyEasyDecrease=source.studyEasyDecrease,debtEasyDecrease=source.debtEasyDecrease};
            // In the final exam, preparation makes the question mix easier.
            questions=draw.Draw(flow.Manager.Catalog.questions,Mathf.RoundToInt((1-knowledge)*100),0,new System.Random()).Questions;
            float exam=baseExam*ExamDifficulty.Multiplier(flow.Boss.rules,flow.Manager.Balance,study);
            rules=new ComputerExamRules(questions.Length,exam,focusMaximum,correctDamage,wrongFocusPenalty,
                initialSeconds+knowledge*fullStudyExtraSeconds,correctTimeBonus,wrongTimePenalty);
            for(int i=0;i<answers.Length;i++){int index=i;answers[i].onClick.AddListener(()=>Answer(index));}
            while(flow.IsBlocked)yield return null;
            ShowQuestion();Render();
        }
        private void Update()
        {
            if(rules==null||published||feedback||offeringSecondChance||flow==null||flow.IsBlocked)return;
            rules.Tick(Time.deltaTime);Render();
            if(rules.Outcome!=BattleOutcome.None){if(rules.Timer.IsExpired)SoundEffects.Play("timeout");StartCoroutine(Finish());}
        }
        private void ShowQuestion()
        {
            var q=questions[QuestionIndex];int phase=Mathf.Min(2,QuestionIndex*3/questions.Length);
            phaseText.text=$"{QuestionIndex+1}/{questions.Length}";
            questionText.text=q.prompt;
            speechText.text=phase==0?"Essa eu expliquei no primeiro dia.":phase==1?"Agora quero ver a justificativa.":"É só aplicar o que vocês já sabem.";
            if(rules.IsSecondChance)speechText.text="Um acerto basta. Não desperdice.";
            feedbackText.text=rules.IsSecondChance?"Acerte uma questão para ser aprovado.":"Escolha uma resposta.";
            for(int i=0;i<answers.Length;i++)
            {
                answers[i].gameObject.SetActive(i<q.options.Length);answers[i].interactable=true;
                answers[i].targetGraphic.color=optionColor;
                if(i<q.options.Length){answerLabels[i].text=$"{(char)('A'+i)}) {q.options[i]}";answerLabels[i].color=new Color(1,.9f,.2f);}
            }
        }
        private void Answer(int index)
        {
            if(rules==null||published||feedback||flow.IsBlocked)return;
            if(offeringSecondChance)
            {
                if(index==0)AcceptSecondChance();
                else if(index==1){rules.DeclineSecondChance();offeringSecondChance=false;StartCoroutine(Finish());}
                return;
            }
            bool correct=index==questions[QuestionIndex].correct;
            if(!rules.Answer(correct))return;
            feedback=true;foreach(var button in answers)button.interactable=false;
            answerLabels[index].color=correct?new Color(.3f,1,.4f):new Color(1,.3f,.3f);
            SoundEffects.Play(correct?"boss_hit_correct":"boss_hit_wrong");
            if(answerFlash!=null)answerFlash.color=correct?correctFlash:wrongFlash;
            StartCoroutine(FlashAnswer(correct?correctFlash:wrongFlash));
            speechText.text=correct?"Não fez mais que sua obrigação.":"Isso estava no slide.";
            feedbackText.text=rules.IsSecondChance
                ? correct?"Um acerto bastou. Aprovado!":$"Restam {rules.SecondChance.RemainingAttempts} tentativas."
                : correct?$"Correto! +{correctTimeBonus:0.#}s":$"Incorreto! −{wrongTimePenalty:0.#}s";
            if(rules.IsSecondChance)speechText.text=correct?"Tá aprovado. Não espalha.":"Eu estou tentando te ajudar.";
            StartCoroutine(AfterAnswer());
        }
        private IEnumerator FlashAnswer(Color tint)
        {
            if(answerFlash==null)yield break;
            float peakAlpha=tint.a;
            for(float elapsed=0;elapsed<flashDuration;elapsed+=Time.deltaTime)
            {
                tint.a=peakAlpha*(1-Mathf.Clamp01(elapsed/Mathf.Max(.01f,flashDuration)));
                answerFlash.color=tint;
                yield return null;
            }
            answerFlash.color=Color.clear;
        }
        private void OnDisable()
        {
            if(answerFlash!=null)answerFlash.color=Color.clear;
        }
        private IEnumerator AfterAnswer()
        {
            float oldExam=examFill.fillAmount,oldFocus=focusFill.fillAmount;
            if(!Mathf.Approximately(oldExam,ExamAmount))SoundEffects.Play("boss_proof_change");
            if(!Mathf.Approximately(oldFocus,FocusAmount))SoundEffects.Play("boss_focus_change");
            for(float t=0;t<answerFeedbackSeconds;t+=Time.deltaTime)
            {
                float p=Mathf.Clamp01(t/Mathf.Max(.01f,answerFeedbackSeconds));
                examFill.fillAmount=Mathf.Lerp(oldExam,ExamAmount,p);
                focusFill.fillAmount=Mathf.Lerp(oldFocus,FocusAmount,p);
                RenderClock();yield return null;
            }
            feedback=false;Render();
            if(rules.Outcome!=BattleOutcome.None)yield return Finish();else ShowQuestion();
        }
        private void Render()
        {
            examFill.fillAmount=ExamAmount;focusFill.fillAmount=FocusAmount;RenderClock();
        }
        private float ExamAmount => rules.IsSecondChance?(rules.Outcome==BattleOutcome.Victory?0:1):rules.RemainingExam/rules.MaximumExam;
        private float FocusAmount => rules.IsSecondChance?(float)rules.SecondChance.RemainingAttempts/rules.SecondChance.MaximumAttempts:rules.Focus/rules.MaximumFocus;
        private void RenderClock(){timerText.text=rules.IsSecondChance?$"{rules.SecondChance.RemainingAttempts}/{rules.SecondChance.MaximumAttempts}":Clock(rules.Timer.RemainingSeconds);}
        private void OfferSecondChance()
        {
            offeringSecondChance=true;
            phaseText.text=$"0/{secondChanceAttempts}";
            speechText.text=$"Vou dar mais {secondChanceAttempts} tentativas. Um acerto e eu te aprovo.";
            questionText.text="Aceitar a segunda chance do Nakara?";
            feedbackText.text=$"{secondChanceAttempts} questões extras, sem cronômetro. Um acerto basta.";
            for(int i=0;i<answers.Length;i++)
            {
                answers[i].gameObject.SetActive(i<2);answers[i].interactable=i<2;
                answers[i].targetGraphic.color=optionColor;answerLabels[i].color=new Color(1,.9f,.2f);
            }
            answerLabels[0].text="ACEITAR SEGUNDA CHANCE";answerLabels[1].text="ENCERRAR PROVA";
        }
        private void AcceptSecondChance()
        {
            var used=questions.Select(q=>q.id).ToHashSet();
            var bank=flow.Manager.Catalog.questions.Where(q=>!used.Contains(q.id)).ToArray();
            if(bank.Length<secondChanceAttempts)bank=flow.Manager.Catalog.questions;
            var extra=new QuizRoundRules {questionsPerRound=secondChanceAttempts}.Draw(bank,0,0,new System.Random());
            if(!rules.TryBeginSecondChance(secondChanceAttempts))return;
            questions=extra.Questions;offeringSecondChance=false;
            if(focusLabel!=null)focusLabel.text="TENTATIVAS";
            ShowQuestion();Render();
        }
        private static string Clock(float seconds){int total=Mathf.CeilToInt(seconds);return $"{total/60:00}:{total%60:00}";}
        private IEnumerator Finish()
        {
            if(published||offeringSecondChance)yield break;
            if(rules.CanOfferSecondChance){OfferSecondChance();yield break;}
            published=true;
            foreach(var button in answers)button.interactable=false;
            feedbackText.text=rules.Outcome==BattleOutcome.Victory?"Prova concluída!":"A prova terminou.";
            yield return new WaitForSeconds(1.2f);
            flow.FinishExam(rules.Outcome);
        }
        private void ShowEnding(BattleOutcome outcome)
        {
            bool won=outcome==BattleOutcome.Victory;
            foreach(var ambience in FindObjectsByType<EnvironmentAmbience>())ambience.StopPlayback();
            phaseText.text=won?"APROVADO!":"REPROVADO";
            questionText.text=won?"Você encarou Nakara e concluiu a prova. Amanhã você descansa.":"Nakara recolheu a prova. Amanhã eu estudo… de recuperação.";
            speechText.text=won?"Não fez mais que sua obrigação.":"Nos vemos no próximo semestre.";
            feedbackText.text="Fim da partida.";timerText.text="";
            examFill.fillAmount=won?0:1;focusFill.fillAmount=won?1:0;
            foreach(var answer in answers)answer.gameObject.SetActive(false);
            back.gameObject.SetActive(true);
            if(!won)SoundEffects.Play("gameover");
        }
    }
}
