namespace AmanhaEuEstudo.Core
{
    // The four meters of mechanics v0.1. Values index MatchState.meters: keep them contiguous from 0.
    public enum Meter
    {
        Physical = 0,
        Psychological = 1,
        Social = 2,
        Study = 3,
    }

    public enum MeterSide
    {
        Low = 0,
        High = 1,
    }

    // Order of a day. ExtraEvent only exists on some days and does not consume a turn.
    public enum DayStage
    {
        Morning = 0,
        Afternoon = 1,
        ExtraEvent = 2,
        Night = 3,
    }

    public enum MinigameKind
    {
        None = 0,
        Lesson = 1,
        Gym = 2,
    }

    public enum MatchPhase
    {
        Playing = 0,
        Imbalance = 1,
        PreparationFinished = 2,
    }

    public static class Meters
    {
        public const int Count = 4;

        // Study never ends the match.
        public static bool CausesDefeat(Meter meter)
        {
            return meter != Meter.Study;
        }
    }
}
