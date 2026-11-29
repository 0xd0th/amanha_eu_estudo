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

        public static MinigameOutcome Gym(bool completed)
        {
            return new MinigameOutcome { kind = MinigameKind.Gym, performed = true, completed = completed };
        }
    }
}
