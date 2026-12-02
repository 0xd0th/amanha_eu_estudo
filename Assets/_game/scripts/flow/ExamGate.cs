namespace AmanhaEuEstudo.Flow
{
    public enum BattleOutcome
    {
        None = 0,
        Victory = 1,
        Defeat = 2,
    }

    public static class BattleWatch
    {
        // The player's attack lands before the boss turn, so a defeated boss wins the tie.
        public static BattleOutcome Check(float playerHealth, float bossHealth)
        {
            if (bossHealth <= 0f) return BattleOutcome.Victory;
            return playerHealth <= 0f ? BattleOutcome.Defeat : BattleOutcome.None;
        }
    }

    // The exam of a match: it starts once and publishes one result.
    public sealed class ExamGate
    {
        public bool IsRunning { get; private set; }
        public BattleOutcome Result { get; private set; }

        // False when the exam of this match has already started.
        public bool Start()
        {
            if (IsRunning || Result != BattleOutcome.None) return false;
            IsRunning = true;
            return true;
        }

        // True only for the first result of a running exam.
        public bool Publish(BattleOutcome outcome)
        {
            if (!IsRunning || outcome == BattleOutcome.None) return false;
            IsRunning = false;
            Result = outcome;
            return true;
        }

        public void Reset()
        {
            IsRunning = false;
            Result = BattleOutcome.None;
        }
    }
}
