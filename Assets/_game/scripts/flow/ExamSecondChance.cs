using System;
namespace AmanhaEuEstudo.Flow
{
    public sealed class ExamSecondChance
    {
        public int MaximumAttempts {get;}
        public int AttemptsUsed {get;private set;}
        public int RemainingAttempts => MaximumAttempts-AttemptsUsed;
        public BattleOutcome Outcome {get;private set;}
        public ExamSecondChance(int attempts=3)
        {
            if(attempts<1)throw new ArgumentOutOfRangeException(nameof(attempts));
            MaximumAttempts=attempts;
        }
        public bool Answer(bool correct)
        {
            if(Outcome!=BattleOutcome.None)return false;
            AttemptsUsed++;
            if(correct)Outcome=BattleOutcome.Victory;
            else if(AttemptsUsed>=MaximumAttempts)Outcome=BattleOutcome.Defeat;
            return true;
        }
    }
}
