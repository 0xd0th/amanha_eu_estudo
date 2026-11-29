using System;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // Extra effect granted by a minigame (mechanics v0.1, section 6). Added on top of the event effect.
    [Serializable]
    public struct MinigameBonusRule
    {
        public string id;
        public MinigameKind kind;
        public EffectVector perCorrectAnswer;
        [Tooltip("Answers above this number are ignored.")]
        public int maxCorrectAnswers;
        public EffectVector onCompletion;

        public EffectVector Evaluate(MinigameOutcome outcome)
        {
            if (!outcome.performed || outcome.kind != kind) return EffectVector.Zero;
            int correct = Math.Max(0, Math.Min(outcome.correctAnswers, maxCorrectAnswers));
            var total = perCorrectAnswer * correct;
            if (outcome.completed) total += onCompletion;
            return total;
        }
    }
}
