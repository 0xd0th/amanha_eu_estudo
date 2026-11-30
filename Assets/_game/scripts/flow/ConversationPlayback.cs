using System;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // Opening -> one response branch -> common closing. No gameplay side effects.
    public sealed class ConversationPlayback
    {
        private readonly ConversationDefinition definition;
        private readonly Queue<DialogueLine> lines = new Queue<DialogueLine>();
        private bool responseChosen;
        public DialogueLine Current { get; private set; }
        public bool IsChoosing => Current == null && !responseChosen && ResponseCount > 0;
        public bool IsComplete => Current == null && !IsChoosing;
        public int ResponseCount => definition.responses?.Length ?? 0;
        public ResponseDefinition ResponseAt(int index) => definition.responses[index];

        public ConversationPlayback(ConversationDefinition definition)
        {
            this.definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Enqueue(definition.lines);
            if (ResponseCount == 0) { responseChosen = true; Enqueue(definition.closing); }
            NextLine();
        }
        public bool Advance()
        {
            if (Current == null) return false;
            NextLine();
            return true;
        }
        public bool Choose(int index)
        {
            if (!IsChoosing || index < 0 || index >= ResponseCount) return false;
            responseChosen = true;
            Enqueue(definition.responses[index]?.lines);
            Enqueue(definition.closing);
            NextLine();
            return true;
        }
        private void Enqueue(DialogueLine[] values)
        {
            if (values == null) return;
            foreach (var line in values)
                if (line != null && !string.IsNullOrWhiteSpace(line.text)) lines.Enqueue(line);
        }
        private void NextLine() => Current = lines.Count > 0 ? lines.Dequeue() : null;
    }
}
