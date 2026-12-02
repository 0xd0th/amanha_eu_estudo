using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.UI
{
    // Provisional bridge between the three bars of the current HUD and the meters of mechanics v0.1:
    // heart = physical, brain = psychological, people = social. Study gets its own place in the HUD phase.
    public static class HudMeters
    {
        public static Meter MeterOf(StatType bar)
        {
            switch (bar)
            {
                case StatType.Health: return Meter.Physical;
                case StatType.Psychological: return Meter.Psychological;
                default: return Meter.Social;
            }
        }

        // Backgrounds and calendar only know three periods: the extra event happens in the afternoon.
        public static TimeOfDay PeriodOf(DayStage stage)
        {
            switch (stage)
            {
                case DayStage.Morning: return TimeOfDay.Morning;
                case DayStage.Night: return TimeOfDay.Night;
                default: return TimeOfDay.Afternoon;
            }
        }

        // Name from the balance data; empty when the data has none.
        public static string NameOf(BalanceRules balance, Meter meter)
        {
            var names = balance?.meterNames;
            int index = (int)meter;
            return names != null && index < names.Length ? names[index] : string.Empty;
        }
    }
}
