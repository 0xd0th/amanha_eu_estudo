using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Gameplay
{
    // The choice waiting for the result of its minigame.
    public sealed class PendingMinigame
    {
        public string EventId { get; }
        public string AlternativeId { get; }
        public MinigameKind Kind { get; }

        public PendingMinigame(string eventId, string alternativeId, MinigameKind kind)
        {
            EventId = eventId;
            AlternativeId = alternativeId;
            Kind = kind;
        }
    }
}
