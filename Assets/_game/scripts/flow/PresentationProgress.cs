using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Flow
{
    // Presentation only: never changes the calendar, choices or meters.
    [Serializable]
    public sealed class PresentationProgress
    {
        public List<string> completedTutorials = new List<string>();
        public List<int> completedConversations = new List<int>();
        public List<string> completedContexts = new List<string>();
        public bool HasTutorial(string id) => completedTutorials != null && completedTutorials.Contains(id);
        public bool HasConversation(int day) => completedConversations != null && completedConversations.Contains(day);
        public bool HasContext(string eventId) => completedContexts != null && completedContexts.Contains(eventId);
        public void CompleteContext(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId)) return;
            if (completedContexts == null) completedContexts = new List<string>();
            if (!completedContexts.Contains(eventId)) completedContexts.Add(eventId);
        }
        public void CompleteTutorial(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            if (completedTutorials == null) completedTutorials = new List<string>();
            if (!completedTutorials.Contains(id)) completedTutorials.Add(id);
        }
        public void CompleteConversation(int day)
        {
            if (completedConversations == null) completedConversations = new List<int>();
            if (!completedConversations.Contains(day)) completedConversations.Add(day);
        }
        public PresentationProgress Clone() => new PresentationProgress
        {
            completedTutorials = completedTutorials != null ? new List<string>(completedTutorials) : new List<string>(),
            completedConversations = completedConversations != null ? new List<int>(completedConversations) : new List<int>(),
            completedContexts = completedContexts != null ? new List<string>(completedContexts) : new List<string>()
        };
    }
}
