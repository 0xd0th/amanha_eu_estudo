using System;
using System.Collections.Generic;
using System.Text;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // What happened in a match, counted from its history. Choices are recognised by their tags.
    public sealed class MatchSummary
    {
        public int lessons;
        public int skippedLessons;
        public int rightAnswers;
        public int possibleAnswers;
        public int studySessions;
        public int workouts;
        public int completedWorkouts;
        public int socialMoments;
        public int nightsOfSleep;
        public int combos;
        public EffectVector meters;
        // Labels chosen in the extra events, in order.
        public readonly List<string> extraChoices = new List<string>();
        // Labels of every decision, grouped by day.
        public readonly List<(int day, List<string> choices)> route = new List<(int, List<string>)>();

        public static MatchSummary Build(MatchState state, CatalogData catalog, BalanceRules balance)
        {
            var summary = new MatchSummary();
            if (state == null || balance == null) return summary;
            for (int i = 0; i < Meters.Count; i++)
            {
                var meter = (Meter)i;
                summary.meters = summary.meters.With(meter, balance.Display(meter, state.Get(meter)));
            }
            int perLesson = balance.TryGetBonus(MinigameKind.Lesson, out var lesson) ? lesson.maxCorrectAnswers : 0;

            foreach (var record in state.history)
            {
                if (record.HasTag("aula")) summary.lessons++;
                if (record.HasTag("faltar")) summary.skippedLessons++;
                if (record.HasTag("estudo")) summary.studySessions++;
                if (record.HasTag("academia")) summary.workouts++;
                if (record.HasTag("encontro") || record.HasTag("social")) summary.socialMoments++;
                if (record.HasTag("sono")) summary.nightsOfSleep++;

                var outcome = record.outcome;
                if (outcome.performed && outcome.kind == MinigameKind.Lesson)
                {
                    summary.possibleAnswers += perLesson;
                    summary.rightAnswers += Math.Max(0, Math.Min(outcome.correctAnswers, perLesson));
                }
                if (outcome.performed && outcome.kind == MinigameKind.Gym && outcome.completed)
                    summary.completedWorkouts++;

                foreach (var part in record.parts)
                    if (part.source == EffectSource.Combo) summary.combos++;

                string label = Label(catalog, record);
                if (record.stage == DayStage.ExtraEvent) summary.extraChoices.Add(label);
                if (summary.route.Count == 0 || summary.route[summary.route.Count - 1].day != record.day)
                    summary.route.Add((record.day, new List<string>()));
                summary.route[summary.route.Count - 1].choices.Add(label);
            }
            return summary;
        }

        public string ToText(SummaryTexts texts, BalanceRules balance)
        {
            var text = new StringBuilder();
            text.AppendLine(texts.header).AppendLine();
            text.AppendLine(string.Format(texts.lessons, lessons, skippedLessons));
            text.AppendLine(string.Format(texts.quiz, rightAnswers, possibleAnswers));
            text.AppendLine(string.Format(texts.study, studySessions));
            text.AppendLine(string.Format(texts.workouts, workouts, completedWorkouts));
            text.AppendLine(string.Format(texts.social, socialMoments));
            text.AppendLine(string.Format(texts.sleep, nightsOfSleep));
            text.AppendLine(string.Format(texts.combos, combos));

            text.AppendLine().AppendLine(texts.meters);
            for (int i = 0; i < Meters.Count; i++)
            {
                var names = balance?.meterNames;
                string name = names != null && i < names.Length && !string.IsNullOrEmpty(names[i])
                    ? names[i].ToUpperInvariant() : ((Meter)i).ToString();
                text.AppendLine($"{name}: {meters[(Meter)i]}");
            }

            if (extraChoices.Count > 0)
            {
                text.AppendLine().AppendLine(texts.extras);
                foreach (string choice in extraChoices) text.AppendLine(choice);
            }

            text.AppendLine().AppendLine(texts.route);
            foreach (var (day, choices) in route)
                text.AppendLine(string.Format(texts.routeDay, day, string.Join(", ", choices)));
            return text.ToString();
        }

        // The label of the catalog, or the id when the catalog no longer has it.
        private static string Label(CatalogData catalog, DecisionRecord record)
        {
            var alternative = catalog?.EventAt(record.day, record.stage)?.Find(record.alternativeId);
            return alternative != null && !string.IsNullOrEmpty(alternative.text)
                ? alternative.text : record.alternativeId;
        }
    }
}
