using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    public enum QuestionDifficulty { Easy, Medium, Hard }

    public sealed class QuizRound
    {
        public readonly QuizQuestion[] Questions;
        // Legacy name kept for compatibility with existing integrations. The budget is for the whole round.
        public readonly float SecondsPerQuestion;
        public float InitialSeconds => SecondsPerQuestion;
        public readonly int StudyDebt;

        public QuizRound(QuizQuestion[] questions, float seconds, int debt)
        { Questions = questions; SecondsPerQuestion = seconds; StudyDebt = debt; }
    }

    [Serializable]
    public sealed class QuizRoundRules
    {
        [Min(1)] public int questionsPerRound = 6;
        [Min(1)] public float baseSeconds = 30;
        [Min(1)] public float minimumSeconds = 18;
        [Min(1)] public int debtForMaximumPenalty = 4;
        [Min(0)] public int debtPerSkippedLesson = 1;
        [Min(0)] public int debtRecoveredByStudy = 1;
        [Range(0, 1)] public float baseHardWeight = .15f;
        [Range(0, 1)] public float studyHardIncrease = .35f;
        [Range(0, 1)] public float debtHardIncrease = .35f;
        [Range(0, 1)] public float baseEasyWeight = .50f;
        [Range(0, 1)] public float studyEasyDecrease = .35f;
        [Range(0, 1)] public float debtEasyDecrease = .30f;

        public int ResolveDebt(int currentDebt, DayStage stage, AlternativeDefinition choice)
        {
            int debt = Math.Max(0, currentDebt);
            if (choice == null) return debt;
            if (stage == DayStage.Morning && choice.HasTag("faltar"))
                return (int)Math.Min(int.MaxValue, (long)debt + Math.Max(0, debtPerSkippedLesson));
            if (choice.HasTag("estudo")) return Math.Max(0, debt - Math.Max(0, debtRecoveredByStudy));
            return debt;
        }

        public double[] DifficultyWeights(int study, int debt)
        {
            double knowledge = Math.Max(0, Math.Min(100, study)) / 100.0;
            double pressure = Math.Max(0, Math.Min(1, debt / (double)Math.Max(1, debtForMaximumPenalty)));
            double hard = Math.Max(.05, Math.Min(.85, baseHardWeight + studyHardIncrease * knowledge + debtHardIncrease * pressure));
            double easy = Math.Max(.05, Math.Min(1 - hard - .05, baseEasyWeight - studyEasyDecrease * knowledge - debtEasyDecrease * pressure));
            return new[] { easy, 1 - easy - hard, hard };
        }

        public float QuestionSeconds(int debt) => RoundSeconds(debt);

        public float RoundSeconds(int debt)
        {
            float maximum = Math.Max(1, baseSeconds);
            float minimum = Math.Max(1, Math.Min(maximum, minimumSeconds));
            float pressure = Math.Max(0, Math.Min(1, debt / (float)Math.Max(1, debtForMaximumPenalty)));
            return maximum + (minimum - maximum) * pressure;
        }

        public QuizRound Draw(IReadOnlyList<QuizQuestion> bank, int study, int debt, System.Random random)
        {
            if (bank == null || random == null) throw new ArgumentNullException(bank == null ? nameof(bank) : nameof(random));
            if (questionsPerRound < 1 || bank.Count < questionsPerRound)
                throw new ArgumentException("O banco deve conter pelo menos uma rodada completa de perguntas.");
            if (bank.Any(q => q == null || string.IsNullOrEmpty(q.id) || q.options == null || q.options.Length < 3 || q.options.Length > 4
                || q.correct < 0 || q.correct >= q.options.Length || !Enum.IsDefined(typeof(QuestionDifficulty), q.difficulty))
                || bank.Select(q => q.id).Distinct().Count() != bank.Count)
                throw new ArgumentException("Banco de perguntas inválido ou com IDs repetidos.");

            var groups = new List<QuizQuestion>[3];
            for (int i = 0; i < groups.Length; i++) groups[i] = new List<QuizQuestion>();
            foreach (var question in bank) groups[(int)question.difficulty].Add(question);
            var weights = DifficultyWeights(study, debt);
            var picked = new QuizQuestion[questionsPerRound];
            for (int n = 0; n < picked.Length; n++)
            {
                double total = 0;
                for (int i = 0; i < groups.Length; i++) if (groups[i].Count > 0) total += weights[i];
                double roll = random.NextDouble() * total;
                int selected = -1;
                for (int i = 0; i < groups.Length; i++)
                {
                    if (groups[i].Count == 0) continue;
                    selected = i;
                    roll -= weights[i];
                    if (roll < 0) break;
                }
                var group = groups[selected];
                int index = random.Next(group.Count);
                picked[n] = ShuffleAnswers(group[index], random);
                group.RemoveAt(index);
            }
            Shuffle(picked, random);
            return new QuizRound(picked, RoundSeconds(debt), Math.Max(0, debt));
        }

        private static QuizQuestion ShuffleAnswers(QuizQuestion question, System.Random random)
        {
            int[] indices = Enumerable.Range(0, question.options.Length).ToArray();
            Shuffle(indices, random);
            return new QuizQuestion
            {
                id = question.id, day = question.day, difficulty = question.difficulty,
                prompt = question.prompt, provisional = question.provisional,
                options = indices.Select(i => question.options[i]).ToArray(),
                correct = Array.IndexOf(indices, question.correct),
            };
        }

        private static void Shuffle<T>(T[] values, System.Random random)
        {
            for (int i = values.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T item = values[i]; values[i] = values[j]; values[j] = item;
            }
        }
    }
}
