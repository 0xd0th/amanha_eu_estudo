using System.Collections.Generic;
using System.Linq;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // Chooses the questions of a lesson so that none comes back while there is a new one: first the
    // unseen of the day, then any unseen, and only then the ones seen longest ago.
    public static class QuizPicker
    {
        // "seen" holds question ids, the oldest first. Ties keep the order of the catalog.
        public static List<QuizQuestion> Pick(IEnumerable<QuizQuestion> bank, int day, int count,
            IList<string> seen)
        {
            if (bank == null || count <= 0) return new List<QuizQuestion>();
            var age = new Dictionary<string, int>();
            for (int i = 0; seen != null && i < seen.Count; i++)
                if (seen[i] != null) age[seen[i]] = i;

            return bank.Where(question => question != null && question.id != null
                    && question.options != null && question.options.Length == QuizQuestion.OptionCount)
                .OrderBy(question => age.ContainsKey(question.id) ? 2 : question.day == day ? 0 : 1)
                .ThenBy(question => age.TryGetValue(question.id, out int when) ? when : 0)
                .Take(count)
                .ToList();
        }
    }
}
