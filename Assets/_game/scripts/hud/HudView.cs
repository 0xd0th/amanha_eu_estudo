using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.UI
{
    // Orchestrates the HUD views. No rules here: everything is driven by GameManager events.
    // Subscribes in OnEnable (before any Start) so it also receives the opening event sequence.
    public class HudView : MonoBehaviour
    {
        [SerializeField] private HudConfig config;
        [SerializeField] private StatBarView[] bars = new StatBarView[0];
        [Tooltip("Débito acumulado ao matar aula e reduzido por atividades com a tag estudo.")]
        [SerializeField] private DebtPileView debtPile;
        [SerializeField] private CalendarView calendar;
        [SerializeField] private PortraitView portrait;

        private GameManager manager;

        public DebtPileView DebtPile => debtPile;

        public StatBarView GetBar(StatType stat)
        {
            for (int i = 0; i < bars.Length; i++)
                if (bars[i] != null && bars[i].Stat == stat) return bars[i];
            return null;
        }

        private void OnEnable()
        {
            var current = GameManager.Instance;
            if (current == null || current.Balance == null)
            {
                Debug.LogWarning("HudView needs a GameManager with data in the scene; disabling.", this);
                enabled = false;
                return;
            }

            Unsubscribe();
            manager = current;
            ConfigureViews();
            manager.OnMeterChanged += HandleMeterChanged;
            manager.OnDecisionResolved += HandleDecisionResolved;
            manager.OnDayStarted += HandleDayStarted;
            manager.OnStageChanged += HandleStageChanged;
            manager.OnGameRestarted += ApplyStateInstant;
            ApplyStateInstant();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            if (manager == null) return;
            manager.OnMeterChanged -= HandleMeterChanged;
            manager.OnDecisionResolved -= HandleDecisionResolved;
            manager.OnDayStarted -= HandleDayStarted;
            manager.OnStageChanged -= HandleStageChanged;
            manager.OnGameRestarted -= ApplyStateInstant;
            manager = null;
        }

        private void ConfigureViews()
        {
            var balance = manager.Balance;
            for (int i = 0; i < bars.Length; i++)
            {
                if (bars[i] == null) continue;
                bars[i].Configure(config, bars[i].Stat, balance.lowLimit, balance.highLimit);
                bars[i].SetDisplayName(HudMeters.NameOf(balance, HudMeters.MeterOf(bars[i].Stat)));
            }
            if (debtPile != null) debtPile.Configure(config);
            if (portrait != null) portrait.Configure(config);
        }

        // Reads the full state once, without animation (enable and restart).
        private void ApplyStateInstant()
        {
            var state = manager != null ? manager.Match : null;
            if (state == null) return;
            var balance = manager.Balance;

            for (int i = 0; i < bars.Length; i++)
            {
                if (bars[i] == null) continue;
                var meter = HudMeters.MeterOf(bars[i].Stat);
                bars[i].SetInstant(balance.Display(meter, state.Get(meter)));
            }
            if (debtPile != null) debtPile.SetDebtInstant(state.studyDebt);
            if (calendar != null)
            {
                calendar.SetDay(state.day, balance.totalDays);
                calendar.SetPeriod(HudMeters.PeriodOf(state.stage));
            }
        }

        private void HandleDecisionResolved(DecisionRecord record)
        {
            if (debtPile != null) debtPile.SetDebt(record.studyDebtAfter);
        }

        private void HandleMeterChanged(Meter meter, int oldValue, int newValue)
        {
            for (int i = 0; i < bars.Length; i++)
            {
                if (bars[i] == null || HudMeters.MeterOf(bars[i].Stat) != meter) continue;
                // old == new is a value announced by the Core (new or loaded game): no animation.
                if (oldValue == newValue) bars[i].SetInstant(newValue);
                else bars[i].AnimateTo(newValue);
            }
        }

        private void HandleDayStarted(int day)
        {
            if (calendar != null) calendar.SetDay(day, manager.Balance.totalDays);
        }

        private void HandleStageChanged(DayStage stage)
        {
            if (calendar != null) calendar.SetPeriod(HudMeters.PeriodOf(stage));
        }
    }
}
