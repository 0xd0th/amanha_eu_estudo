using System;
namespace AmanhaEuEstudo.Core
{
    // Created once per round. Moving to another question never creates or resets this clock.
    public sealed class QuizRoundTimer
    {
        public float InitialSeconds { get; }
        public float RemainingSeconds { get; private set; }
        public bool IsExpired => RemainingSeconds <= 0;
        public float Fill => Math.Max(0,Math.Min(1,RemainingSeconds/InitialSeconds));
        public QuizRoundTimer(float initialSeconds)
        {
            if (initialSeconds<=0 || float.IsNaN(initialSeconds) || float.IsInfinity(initialSeconds))
                throw new ArgumentOutOfRangeException(nameof(initialSeconds));
            InitialSeconds=RemainingSeconds=initialSeconds;
        }
        public void Tick(float elapsed)
        {
            if (IsExpired || float.IsNaN(elapsed)) return;
            RemainingSeconds=Math.Max(0,RemainingSeconds-Math.Max(0,elapsed));
        }
        public void Adjust(float seconds)
        {
            if(IsExpired || float.IsNaN(seconds) || float.IsInfinity(seconds))return;
            RemainingSeconds=Math.Max(0,RemainingSeconds+seconds);
        }
    }
}
