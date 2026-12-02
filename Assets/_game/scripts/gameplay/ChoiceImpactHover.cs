using System;
using AmanhaEuEstudo.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class ChoiceImpactHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        ISelectHandler, IDeselectHandler, IPointerClickHandler
    {
        private Button button;
        private Func<int> impacts;
        private Func<bool> allowed;
        private bool hovered, focused;
        public static void Bind(Button button, GameFlowController flow, string alternativeId, bool campusArrival = false, bool duringPresentation = false)
        {
            if (button == null) return;
            var view = button.GetComponent<ChoiceImpactHover>() ?? button.gameObject.AddComponent<ChoiceImpactHover>();
            view.button = button;
            view.allowed = () => flow != null && (duringPresentation || !flow.IsBlocked);
            view.impacts = () =>
            {
                if (campusArrival || flow.Manager.Match == null) return 0;
                var alternative = flow.Manager.CurrentEvent?.Find(alternativeId);
                if (alternative == null) return 0;
                var state = flow.Manager.Match;
                var balance = flow.Manager.Balance;
                var parts = DecisionResolver.BuildParts(balance, flow.Manager.Catalog, state.history,
                    state.day, state.stage, alternative, MinigameOutcome.None);
                var effect = EffectVector.Zero;
                foreach (var part in parts) effect += part.effect;
                int mask = Mask(effect);
                // Bonuses depend on performance: hint at potentially affected areas, without signs or values.
                if (alternative.minigame != MinigameKind.None && balance.TryGetBonus(alternative.minigame, out var bonus))
                    mask |= Mask(DecisionResolver.ScaleEffect(bonus.onCompletion,balance.consequenceMultiplier))
                        | Mask(DecisionResolver.ScaleEffect(bonus.perCorrectAnswer,balance.consequenceMultiplier));
                return mask;
            };
            view.Refresh();
        }
        private static int Mask(EffectVector effect) => (effect.psychological != 0 ? 1 : 0)
            | (effect.social != 0 ? 2 : 0) | (effect.physical != 0 ? 4 : 0);
        private void Refresh()
        {
            if ((hovered || focused) && button != null && button.IsInteractable() && allowed != null && allowed())
                ChoiceImpactHint.Show(this, impacts != null ? impacts() : 0);
            else ChoiceImpactHint.Hide(this);
        }
        private void Update() { if (hovered || focused) Refresh(); }
        private void OnDisable() { hovered = focused = false; ChoiceImpactHint.Hide(this); }
        public void OnPointerEnter(PointerEventData data) { hovered = true; Refresh(); }
        public void OnPointerExit(PointerEventData data) { hovered = false; Refresh(); }
        public void OnSelect(BaseEventData data) { focused = true; Refresh(); }
        public void OnDeselect(BaseEventData data) { focused = false; Refresh(); }
        public void OnPointerClick(PointerEventData data) { hovered = focused = false; ChoiceImpactHint.Hide(this); }
    }
}
