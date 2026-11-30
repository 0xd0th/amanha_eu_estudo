using System;
using System.Collections.Generic;
using System.IO;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // The questions already shown on this computer, the oldest first.
    [Serializable]
    public class QuizHistory
    {
        public List<string> seen = new List<string>();

        public void MarkSeen(IEnumerable<QuizQuestion> questions)
        {
            foreach (var question in questions)
            {
                seen.Remove(question.id);
                seen.Add(question.id);
            }
        }
    }

    // Kept outside the save: a burnout, the exam or a new game do not bring old questions back.
    // The path is injected so tests can use a temporary folder.
    public sealed class QuizHistoryStore
    {
        public const string FileName = "quiz_history.json";

        private readonly string path;

        public QuizHistoryStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("History path is empty.", nameof(path));
            this.path = path;
        }

        // A missing or damaged file is an empty history.
        public QuizHistory Load()
        {
            try
            {
                if (File.Exists(path))
                {
                    var history = JsonUtility.FromJson<QuizHistory>(File.ReadAllText(path));
                    if (history?.seen != null) return history;
                }
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                Debug.LogWarning($"Could not read the quiz history: {e.Message}");
            }
            return new QuizHistory();
        }

        public void Save(QuizHistory history)
        {
            if (history == null) return;
            try
            {
                string folder = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                File.WriteAllText(path, JsonUtility.ToJson(history));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not write the quiz history: {e.Message}");
            }
        }
    }
}
