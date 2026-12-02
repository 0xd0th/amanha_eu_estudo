using System;
using AmanhaEuEstudo.Core;
namespace AmanhaEuEstudo.Flow
{
    // Self-contained exam state. Time and answers cannot publish a second outcome.
    public sealed class ComputerExamRules
    {
        public int QuestionCount {get;}
        public int AnsweredCount {get;private set;}
        public float MaximumExam {get;}
        public float RemainingExam {get;private set;}
        public float MaximumFocus {get;}
        public float Focus {get;private set;}
        public QuizRoundTimer Timer {get;}
        public ExamSecondChance SecondChance {get;private set;}
        public bool IsSecondChance => SecondChance!=null;
        private bool secondChanceClosed;
        public bool CanOfferSecondChance => !secondChanceClosed && SecondChance==null && Outcome==BattleOutcome.Defeat;
        private readonly float damage,focusPenalty,bonus,penalty;
        public BattleOutcome Outcome => SecondChance!=null?SecondChance.Outcome:RemainingExam<=0?BattleOutcome.Victory
            : Focus<=0 || Timer.IsExpired || AnsweredCount>=QuestionCount?BattleOutcome.Defeat:BattleOutcome.None;
        public ComputerExamRules(int questions,float exam,float focus,float damage,float focusPenalty,float seconds,float bonus,float penalty)
        {
            if(questions<1||exam<=0||focus<=0||damage<=0)throw new ArgumentOutOfRangeException();
            QuestionCount=questions;MaximumExam=RemainingExam=exam;MaximumFocus=Focus=focus;
            this.damage=damage;this.focusPenalty=Math.Max(0,focusPenalty);
            this.bonus=Math.Max(0,bonus);this.penalty=Math.Max(0,penalty);Timer=new QuizRoundTimer(seconds);
        }
        public void Tick(float seconds){if(!IsSecondChance && Outcome==BattleOutcome.None)Timer.Tick(seconds);}
        public bool TryBeginSecondChance(int attempts=3)
        {
            if(!CanOfferSecondChance)return false;
            SecondChance=new ExamSecondChance(attempts);secondChanceClosed=true;return true;
        }
        public bool DeclineSecondChance()
        {
            if(!CanOfferSecondChance)return false;
            secondChanceClosed=true;return true;
        }
        public bool Answer(bool correct)
        {
            if(Outcome!=BattleOutcome.None)return false;
            if(SecondChance!=null)
            {
                bool accepted=SecondChance.Answer(correct);
                if(SecondChance.Outcome==BattleOutcome.Victory)RemainingExam=0;
                return accepted;
            }
            AnsweredCount++;
            if(correct){RemainingExam=Math.Max(0,RemainingExam-damage);Timer.Adjust(bonus);}
            else {Focus=Math.Max(0,Focus-focusPenalty);Timer.Adjust(-penalty);}
            return true;
        }
    }
}
