using System;

namespace AmanhaEuEstudo.Core
{
    [Serializable]
    public class AlternativeDefinition
    {
        [UnityEngine.Tooltip("Unique inside its event.")]
        public string id;
        public string text;
        public string subtext;
        public EffectVector effect;
        [UnityEngine.Tooltip("Minigame played before the effects are applied.")]
        public MinigameKind minigame;
        [UnityEngine.Tooltip("Used by the combo rules. Every tag must be listed in the catalog.")]
        public string[] tags = new string[0];
        [UnityEngine.TextArea] public string consequence;
        [UnityEngine.Tooltip("The effect values are not the author's final ones.")]
        public bool provisional;
        [UnityEngine.Tooltip("Never offered to the player.")]
        public bool hidden;

        public bool HasTag(string tag) => tags != null && Array.IndexOf(tags, tag) >= 0;
    }

    // One decision point: a day and a stage.
    [Serializable]
    public class EventDefinition
    {
        [UnityEngine.Tooltip("Unique in the catalog, for example d03_extra.")]
        public string id;
        public int day = 1;
        public DayStage stage;
        [UnityEngine.TextArea] public string context;
        public string[] characters = new string[0];
        public AlternativeDefinition[] alternatives = new AlternativeDefinition[0];

        public AlternativeDefinition Find(string alternativeId)
        {
            if (alternatives == null) return null;
            foreach (var alternative in alternatives)
                if (alternative != null && alternative.id == alternativeId) return alternative;
            return null;
        }
    }

    // The editable script of the game: events, effect values, tags and combo rules.
    [Serializable]
    public class CatalogData
    {
        public string catalogId;
        public string[] tags = new string[0];
        public ComboRule[] combos = new ComboRule[0];
        public EventDefinition[] events = new EventDefinition[0];
        public CharacterDefinition[] characters = new CharacterDefinition[0];
        public ConversationDefinition[] conversations = new ConversationDefinition[0];
        public QuizQuestion[] questions = new QuizQuestion[0];

        public ConversationDefinition ConversationOf(int day)
        {
            if (conversations == null) return null;
            foreach (var conversation in conversations)
                if (conversation != null && conversation.day == day) return conversation;
            return null;
        }

        // Questions of the lesson of a day, in catalog order.
        public System.Collections.Generic.List<QuizQuestion> QuestionsOf(int day)
        {
            var result = new System.Collections.Generic.List<QuizQuestion>();
            if (questions == null) return result;
            foreach (var question in questions)
                if (question != null && question.day == day) result.Add(question);
            return result;
        }

        public EventDefinition EventAt(int day, DayStage stage)
        {
            if (events == null) return null;
            foreach (var candidate in events)
                if (candidate != null && candidate.day == day && candidate.stage == stage) return candidate;
            return null;
        }
    }
}
