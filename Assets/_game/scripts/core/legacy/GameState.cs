using System;

namespace AmanhaEuEstudo.Core
{
    // Plain serializable data (JsonUtility friendly: no Dictionary). Rules live in GameRules.
    [Serializable]
    public class GameState
    {
        public int day = 1;
        public TimeOfDay period = TimeOfDay.Morning;
        public int[] stats = new int[EnumExtensions.StatCount];
        public bool exhaustedToday;
        // Set by a choice during the day, becomes exhaustedToday when the day turns.
        public bool exhaustedTomorrow;
        public GamePhase phase = GamePhase.Playing;
        // -1 while there is no burnout; otherwise a StatType value.
        public int burnoutStat = -1;
        // Study Debt: never below 0, no maximum (the HUD maximum is only visual). Read by combat.
        public int studyDebt;

        public int GetStat(StatType stat)
        {
            return stats[(int)stat];
        }

        public StatType? BurnoutStat => burnoutStat >= 0 ? (StatType?)burnoutStat : null;

        public GameState Clone()
        {
            var copy = new GameState();
            copy.CopyFrom(this);
            return copy;
        }

        // Deep copy: the stats array is never shared between two states.
        public void CopyFrom(GameState other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));
            day = other.day;
            period = other.period;
            stats = other.stats != null ? (int[])other.stats.Clone() : new int[EnumExtensions.StatCount];
            exhaustedToday = other.exhaustedToday;
            exhaustedTomorrow = other.exhaustedTomorrow;
            phase = other.phase;
            burnoutStat = other.burnoutStat;
            studyDebt = other.studyDebt;
        }

        // True only for a game still in progress whose values make sense for this config (used by saves).
        public bool CanResume(GameConfig config)
        {
            if (config == null) return false;
            if (phase != GamePhase.Playing || burnoutStat != -1 || studyDebt < 0) return false;
            if (day < 1 || day > config.TotalDays) return false;
            if (!Enum.IsDefined(typeof(TimeOfDay), period)) return false;
            if (stats == null || stats.Length != EnumExtensions.StatCount) return false;
            foreach (int value in stats)
            {
                // A bar at the minimum would already be a burnout.
                if (value <= config.MinValue || value > config.MaxValue) return false;
            }
            return true;
        }

        public void Reset(GameConfig config)
        {
            day = 1;
            period = TimeOfDay.Morning;
            // Always a fresh array: nobody may keep a reference to the previous game's values.
            stats = new int[EnumExtensions.StatCount];
            for (int i = 0; i < stats.Length; i++) stats[i] = config.InitialValue;
            exhaustedToday = false;
            exhaustedTomorrow = false;
            phase = GamePhase.Playing;
            burnoutStat = -1;
            studyDebt = 0;
        }
    }
}
