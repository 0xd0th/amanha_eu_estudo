using System;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // Connects the phone home screen to the game: lit apps, status percentages and app clicks.
    public class PhoneHomeAdapter : MonoBehaviour
    {
        [SerializeField] private PhoneHomeController phone;
        [SerializeField] private RectTransform composition;

        public event Action<string> AppClicked;

        private void OnEnable()
        {
            phone.AppSelected += HandleAppSelected;
        }

        private void OnDisable()
        {
            if (phone != null) phone.AppSelected -= HandleAppSelected;
        }

        public void Apply(HubPeriodLayout layout, HubConfig config, ICollection<string> availableChoiceIds,
            MatchState state, BalanceRules balance)
        {
            composition.anchoredPosition = layout.phonePosition;
            composition.localScale = Vector3.one * config.phoneScale;
            var profile = layout.phoneProfile;
            phone.SetAvailableApps(HubOptions.LitApps(
                profile != null ? profile.availableAppIds : null, config.appLinks, availableChoiceIds));
            // Order on the phone: brain, people, heart.
            phone.SetStatusPercentages(
                Percent(state, balance, Meter.Psychological),
                Percent(state, balance, Meter.Social),
                Percent(state, balance, Meter.Physical));
        }

        private static float Percent(MatchState state, BalanceRules balance, Meter meter)
        {
            return Mathf.InverseLerp(balance.lowLimit, balance.highLimit, state.Get(meter)) * 100f;
        }

        private void HandleAppSelected(string appId)
        {
            AppClicked?.Invoke(appId);
        }
    }
}
