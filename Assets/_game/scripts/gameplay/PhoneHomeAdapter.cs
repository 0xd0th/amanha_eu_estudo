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
            GameState state, GameConfig gameConfig)
        {
            composition.anchoredPosition = layout.phonePosition;
            composition.localScale = Vector3.one * config.phoneScale;
            var profile = layout.phoneProfile;
            phone.SetAvailableApps(HubOptions.LitApps(
                profile != null ? profile.availableAppIds : null, config.appLinks, availableChoiceIds));
            // Order on the phone: brain, people, heart.
            phone.SetStatusPercentages(
                Percent(state, gameConfig, StatType.Psychological),
                Percent(state, gameConfig, StatType.Intelligence),
                Percent(state, gameConfig, StatType.Health));
        }

        private static float Percent(GameState state, GameConfig config, StatType stat)
        {
            return Mathf.InverseLerp(config.MinValue, config.MaxValue, state.GetStat(stat)) * 100f;
        }

        private void HandleAppSelected(string appId)
        {
            AppClicked?.Invoke(appId);
        }
    }
}
