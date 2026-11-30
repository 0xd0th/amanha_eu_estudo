using System;

namespace AmanhaEuEstudo.Core
{
    // Narrative part of the catalog. Nothing here changes the meters.
    [Serializable]
    public class CharacterDefinition
    {
        // Provisional code used by the mechanics document: A, B, C.
        public string code;
        public string name;
    }

    [Serializable]
    public class DialogueLine
    {
        // Character name, or [JOGADOR] for the player.
        public string speaker;
        [UnityEngine.TextArea] public string text;
    }

    [Serializable]
    public class ResponseDefinition
    {
        public string text;
        public DialogueLine[] lines = new DialogueLine[0];
    }

    // The short morning conversation of one day. Every response converges to the same closing lines.
    [Serializable]
    public class ConversationDefinition
    {
        public int day = 1;
        public DialogueLine[] lines = new DialogueLine[0];
        public ResponseDefinition[] responses = new ResponseDefinition[0];
        public DialogueLine[] closing = new DialogueLine[0];
    }

    [Serializable]
    public class QuizQuestion
    {
        // Every question of the quiz has exactly this many options.
        public const int OptionCount = 4;

        public string id;
        public int day = 1;
        [UnityEngine.TextArea] public string prompt;
        public string[] options = new string[0];
        [UnityEngine.Tooltip("Index of the right option, starting at 0.")]
        public int correct;
        public bool provisional;
    }
}
