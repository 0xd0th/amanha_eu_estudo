using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core
{
    // Structural checks of a catalog. It does not require the 14 days to be complete.
    public static class CatalogValidator
    {
        public static List<string> Validate(CatalogData catalog, BalanceRules rules)
        {
            var errors = new List<string>();
            if (catalog == null || rules == null)
            {
                errors.Add("Catalog or balance rules missing.");
                return errors;
            }

            var tags = new HashSet<string>(catalog.tags ?? new string[0]);
            var eventIds = new HashSet<string>();
            var slots = new HashSet<(int, DayStage)>();
            foreach (var item in catalog.events ?? new EventDefinition[0])
            {
                if (item == null || string.IsNullOrWhiteSpace(item.id))
                {
                    errors.Add("An event has no id.");
                    continue;
                }
                if (!eventIds.Add(item.id)) errors.Add($"Duplicated event id '{item.id}'.");
                if (item.day < 1 || item.day > rules.totalDays) errors.Add($"{item.id}: day {item.day} out of range.");
                if (!Enum.IsDefined(typeof(DayStage), item.stage)) errors.Add($"{item.id}: unknown stage.");
                if (item.stage == DayStage.ExtraEvent && !rules.HasExtraEvent(item.day))
                    errors.Add($"{item.id}: day {item.day} has no extra event.");
                if (!slots.Add((item.day, item.stage)))
                    errors.Add($"{item.id}: there is already an event on day {item.day}, {item.stage}.");
                ValidateAlternatives(item, tags, rules, errors);
            }

            var comboIds = new HashSet<string>();
            foreach (var combo in catalog.combos ?? new ComboRule[0])
            {
                if (string.IsNullOrWhiteSpace(combo.id) || !comboIds.Add(combo.id))
                    errors.Add("Every combo rule needs a unique id.");
                if (!tags.Contains(combo.afternoonTag) || !tags.Contains(combo.nightTag))
                    errors.Add($"Combo '{combo.id}' uses a tag that is not listed in the catalog.");
            }
            return errors;
        }

        private static void ValidateAlternatives(EventDefinition item, HashSet<string> tags, BalanceRules rules,
            List<string> errors)
        {
            if (item.alternatives == null || item.alternatives.Length == 0)
            {
                errors.Add($"{item.id}: no alternatives.");
                return;
            }
            var ids = new HashSet<string>();
            bool hasLesson = false;
            foreach (var alternative in item.alternatives)
            {
                if (alternative == null || string.IsNullOrWhiteSpace(alternative.id) || !ids.Add(alternative.id))
                {
                    errors.Add($"{item.id}: every alternative needs a unique id.");
                    continue;
                }
                hasLesson |= alternative.minigame == MinigameKind.Lesson;
                foreach (string tag in alternative.tags ?? new string[0])
                    if (!tags.Contains(tag)) errors.Add($"{item.id}/{alternative.id}: unknown tag '{tag}'.");
            }
            if (item.stage == DayStage.Morning && rules.IsLessonMandatory(item.day) && !hasLesson)
                errors.Add($"{item.id}: the lesson is mandatory but there is no lesson alternative.");
        }
    }
}
