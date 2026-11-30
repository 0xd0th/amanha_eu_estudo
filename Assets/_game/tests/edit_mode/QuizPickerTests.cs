using System.Collections.Generic;
using System.IO;
using System.Linq;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    // New questions on every lesson, across stages, matches and runs of the game.
    public class QuizPickerTests
    {
        private const int Days = 14;
        private const int PerDay = 12;
        private const int PerLesson = 4;

        private static List<QuizQuestion> Bank()
        {
            var bank = new List<QuizQuestion>();
            for (int day = 1; day <= Days; day++)
            for (int i = 1; i <= PerDay; i++)
                bank.Add(Question($"d{day}_{i}", day));
            return bank;
        }

        private static QuizQuestion Question(string id, int day, int options = 4)
        {
            return new QuizQuestion { id = id, day = day, options = new string[options] };
        }

        private static string[] Lesson(List<QuizQuestion> bank, int day, QuizHistory history)
        {
            var picked = QuizPicker.Pick(bank, day, PerLesson, history.seen);
            history.MarkSeen(picked);
            return picked.Select(question => question.id).ToArray();
        }

        [Test]
        public void TheQuestionsOfTheDayComeFirst()
        {
            var history = new QuizHistory();
            CollectionAssert.AreEqual(new[] { "d3_1", "d3_2", "d3_3", "d3_4" }, Lesson(Bank(), 3, history));
            CollectionAssert.AreEqual(new[] { "d3_5", "d3_6", "d3_7", "d3_8" }, Lesson(Bank(), 3, history));
        }

        [Test]
        public void ThreeFullMatches_NeverRepeat()
        {
            var bank = Bank();
            var history = new QuizHistory();
            var shown = new List<string>();
            for (int match = 0; match < PerDay / PerLesson; match++)
            for (int day = 1; day <= Days; day++)
                shown.AddRange(Lesson(bank, day, history));

            Assert.AreEqual(Days * PerDay, shown.Count);
            CollectionAssert.AllItemsAreUnique(shown);
        }

        [Test]
        public void TheSameDayOverAndOver_UsesTheWholeBankBeforeRepeating()
        {
            var bank = Bank();
            var history = new QuizHistory();
            var shown = new List<string>();
            for (int i = 0; i < bank.Count / PerLesson; i++) shown.AddRange(Lesson(bank, 1, history));

            CollectionAssert.AllItemsAreUnique(shown);
        }

        [Test]
        public void WithNothingNew_TheOldestComesBack()
        {
            var bank = Bank();
            var history = new QuizHistory();
            for (int i = 0; i < bank.Count / PerLesson; i++) Lesson(bank, 1, history);

            CollectionAssert.AreEqual(new[] { "d1_1", "d1_2", "d1_3", "d1_4" }, Lesson(bank, 9, history));
            CollectionAssert.AreEqual(new[] { "d1_5", "d1_6", "d1_7", "d1_8" }, Lesson(bank, 9, history));
        }

        [Test]
        public void SmallOrEmptyBank_GivesWhatThereIs()
        {
            var one = new[] { Question("only", 1) };
            Assert.AreEqual(1, QuizPicker.Pick(one, 2, PerLesson, null).Count);
            Assert.AreEqual(0, QuizPicker.Pick(null, 1, PerLesson, null).Count);
            Assert.AreEqual(0, QuizPicker.Pick(one, 1, 0, null).Count);
        }

        [Test]
        public void QuestionsWithoutFourOptions_AreNeverPicked()
        {
            var bank = new[] { Question("three", 1, 3), Question("four", 1), Question("five", 1, 5) };
            var picked = QuizPicker.Pick(bank, 1, PerLesson, null);
            CollectionAssert.AreEqual(new[] { "four" }, picked.Select(question => question.id).ToArray());
        }

        [Test]
        public void History_SurvivesTheStore_AndADamagedFileIsEmpty()
        {
            string folder = Path.Combine(Path.GetTempPath(), "aee_quiz_" + System.Guid.NewGuid().ToString("N"));
            var store = new QuizHistoryStore(Path.Combine(folder, QuizHistoryStore.FileName));
            try
            {
                Assert.AreEqual(0, store.Load().seen.Count);

                var history = new QuizHistory();
                history.MarkSeen(Bank().Take(3));
                store.Save(history);
                CollectionAssert.AreEqual(new[] { "d1_1", "d1_2", "d1_3" }, store.Load().seen);

                File.WriteAllText(Path.Combine(folder, QuizHistoryStore.FileName), "not a history");
                UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning,
                    new System.Text.RegularExpressions.Regex("quiz history"));
                Assert.AreEqual(0, store.Load().seen.Count);
            }
            finally
            {
                if (Directory.Exists(folder)) Directory.Delete(folder, true);
            }
        }
    }
}
