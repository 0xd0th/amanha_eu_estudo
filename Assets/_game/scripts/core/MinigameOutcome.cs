using System;

namespace AmanhaEuEstudo.Core
{
    // What happened in the minigame of a decision. The default value means "not played".
    [Serializable]
    public struct MinigameOutcome
    {
        public MinigameKind kind;
        public bool performed;
        public int correctAnswers;
        public int totalQuestions;
        public bool completed;

        public static MinigameOutcome None => default;

        public static MinigameOutcome Lesson(int correctAnswers)
        {
            return new MinigameOutcome
            {
                kind = MinigameKind.Lesson,
                performed = true,
                correctAnswers = correctAnswers,
                completed = true,
            };
        }

        public static MinigameOutcome Lesson(int correctAnswers, int totalQuestions)
        {
            if (totalQuestions <= 0) throw new ArgumentOutOfRangeException(nameof(totalQuestions));
            var outcome = Lesson(Math.Max(0, Math.Min(correctAnswers, totalQuestions)));
            outcome.totalQuestions = totalQuestions;
            return outcome;
        }

        public static MinigameOutcome Gym(bool completed)
        {
            return new MinigameOutcome { kind = MinigameKind.Gym, performed = true, completed = completed };
        }
    }
}
