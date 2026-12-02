using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmanhaEuEstudo.Core
{
    // Every number of the preparation phase. Plain C#, stored inside the BalanceConfig asset.
    // The initial values below are the ones of mechanics v0.1.
    [Serializable]
    public class BalanceRules
    {
        [Header("Medidores [F, P, S, E]")]
        public EffectVector initialValues = new EffectVector(50, 50, 50, 30);
        [Tooltip("F, P or S at or below this raw value ends the match.")]
        public int lowLimit = 0;
        [Tooltip("F, P or S at or above this raw value ends the match.")]
        public int highLimit = 100;
        [Tooltip("Study is clamped to this range and never ends the match.")]
        public int studyMin = 0;
        public int studyMax = 100;

        [Header("Intensidade das consequências")]
        [Tooltip("1 = valores originais; 2.5 = mudanças 2,5 vezes maiores. Aplica a eventos, bônus, combos e repetição, incluindo estudo.")]
        [Min(0)] public float consequenceMultiplier = 1f;

        [Header("Quiz adaptativo")]
        public QuizRoundRules quiz = new QuizRoundRules();

        [Header("Consequências de rotina repetida")]
        public RepetitionRule[] repetitionRules = new RepetitionRule[0];

        [Header("Calendário")]
        [Min(1)] public int totalDays = 14;
        [Tooltip("Days with an extra decision between afternoon and night (no turn consumed).")]
        public int[] extraEventDays = { 3, 6, 9, 12 };
        [Tooltip("Days on which the lesson cannot be skipped.")]
        public int[] mandatoryLessonDays = { 1 };

        [Header("Bônus de minigame")]
        public MinigameBonusRule[] minigameBonuses =
        {
            new MinigameBonusRule
            {
                id = "lesson_quiz", kind = MinigameKind.Lesson,
                perCorrectAnswer = new EffectVector(0, 0, 0, 2), maxCorrectAnswers = 2,
            },
            new MinigameBonusRule
            {
                id = "gym_completed", kind = MinigameKind.Gym,
                onCompletion = new EffectVector(0, 2, 0, 0),
            },
        };

        [Header("Nomes provisórios, na ordem F, P, S, E")]
        public string[] meterNames = new string[Meters.Count];

        public bool HasExtraEvent(int day) => Contains(extraEventDays, day);

        public bool IsLessonMandatory(int day) => Contains(mandatoryLessonDays, day);

        // Value to show on screen: raw values outside the range appear at the limit.
        public int Display(Meter meter, int raw)
        {
            int min = meter == Meter.Study ? studyMin : lowLimit;
            int max = meter == Meter.Study ? studyMax : highLimit;
            return Math.Max(min, Math.Min(max, raw));
        }

        public bool TryGetBonus(MinigameKind kind, out MinigameBonusRule rule)
        {
            if (minigameBonuses != null)
            {
                foreach (var candidate in minigameBonuses)
                {
                    if (candidate.kind != kind) continue;
                    rule = candidate;
                    return true;
                }
            }
            rule = default;
            return false;
        }

        public List<DayStage> StagesOf(int day)
        {
            var stages = new List<DayStage> { DayStage.Morning, DayStage.Afternoon };
            if (HasExtraEvent(day)) stages.Add(DayStage.ExtraEvent);
            stages.Add(DayStage.Night);
            return stages;
        }

        // False after the night: the day is over.
        public bool TryGetNextStage(int day, DayStage stage, out DayStage next)
        {
            var stages = StagesOf(day);
            int index = stages.IndexOf(stage);
            bool has = index >= 0 && index + 1 < stages.Count;
            next = has ? stages[index + 1] : DayStage.Morning;
            return has;
        }

        // Every decision point of the preparation, in order.
        public List<(int day, DayStage stage)> Schedule()
        {
            var schedule = new List<(int, DayStage)>();
            for (int day = 1; day <= totalDays; day++)
                foreach (var stage in StagesOf(day))
                    schedule.Add((day, stage));
            return schedule;
        }

        private static bool Contains(int[] days, int day)
        {
            return days != null && Array.IndexOf(days, day) >= 0;
        }
    }
}
