using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    public sealed class QuizMinigameDriver : MinigameDriver
    {
        private QuizManager quiz;
        private MinigameKind kind;

        public override bool Initialize(GameFlowController flow, Scene scene, PendingMinigame pending)
        {
            quiz = SceneSearch.First<QuizManager>(scene);
            kind = pending.Kind;
            var state = flow.Manager.Match;
            var rules = flow.Manager.Balance.quiz ?? new QuizRoundRules();
            var round = rules.Draw(flow.Manager.Catalog.questions, state.Get(Meter.Study), state.studyDebt, new System.Random());
            quiz.ConfigureRound(round);
            quiz.OnQuizCompleted += Result;
            return true;
        }

        public override bool ApplySkin(MinigameSkin skin) => false;

        private void Result(int hits, int total)
        {
            Publish(kind == MinigameKind.Lesson ? MinigameOutcome.Lesson(hits, total) : MinigameOutcome.None,
                ScoreMath.Ratio(hits, total));
        }

        private void OnDestroy() { if (quiz != null) quiz.OnQuizCompleted -= Result; }
    }
}
