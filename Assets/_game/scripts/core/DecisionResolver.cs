using System;
using System.Collections.Generic;

namespace AmanhaEuEstudo.Core
{
    public struct Resolution
    {
        public EffectVector raw;
        public EffectVector result;
        public MeterBreach[] breaches;
    }

    // The math of one decision (mechanics v0.1, section 4):
    // raw = current + event + minigame + combo, all applied together; defeat is checked on the raw values.
    public static class DecisionResolver
    {
        public static EffectPart[] BuildParts(BalanceRules rules, CatalogData catalog,
            IReadOnlyList<DecisionRecord> history, int day, DayStage stage, AlternativeDefinition alternative,
            MinigameOutcome outcome)
        {
            var parts = new List<EffectPart>
            {
                new EffectPart(EffectSource.Event, alternative.id, alternative.effect),
            };

            // A minigame that was not played adds nothing.
            if (outcome.performed && outcome.kind == alternative.minigame
                && rules.TryGetBonus(outcome.kind, out var bonus))
            {
                parts.Add(new EffectPart(EffectSource.Minigame, bonus.id, bonus.Evaluate(outcome)));
            }

            if (stage == DayStage.Night)
            {
                var afternoon = Find(history, day, DayStage.Afternoon);
                if (afternoon != null && catalog.combos != null)
                {
                    foreach (var combo in catalog.combos)
                    {
                        if (afternoon.HasTag(combo.afternoonTag) && alternative.HasTag(combo.nightTag))
                            parts.Add(new EffectPart(EffectSource.Combo, combo.id, combo.effect));
                    }
                }
            }
            foreach (var rule in rules.repetitionRules ?? new RepetitionRule[0])
                if (rule != null && rule.Applies(history, stage, alternative))
                    parts.Add(new EffectPart(EffectSource.Repetition, rule.id, rule.effect));
            // Scale here so history, application and hover preview see the same effective effects.
            for(int i=0;i<parts.Count;i++)
            {
                var part=parts[i];
                part.effect=ScaleEffect(part.effect,rules.consequenceMultiplier);
                parts[i]=part;
            }
            return parts.ToArray();
        }

        public static EffectVector ScaleEffect(EffectVector effect,float factor)
        {
            double multiplier=float.IsNaN(factor)||float.IsInfinity(factor)?1:Math.Max(0,factor);
            return new EffectVector(Scale(effect.physical,multiplier),Scale(effect.psychological,multiplier),
                Scale(effect.social,multiplier),Scale(effect.study,multiplier));
        }

        private static int Scale(int value,double multiplier)
        {
            double scaled=Math.Round(value*multiplier,MidpointRounding.AwayFromZero);
            return (int)Math.Max(int.MinValue,Math.Min(int.MaxValue,scaled));
        }

        // Breaches are listed in the order F, P, S.
        public static Resolution Resolve(BalanceRules rules, EffectVector current, IReadOnlyList<EffectPart> parts)
        {
            var raw = current;
            foreach (var part in parts) raw += part.effect;

            var breaches = new List<MeterBreach>();
            for (int i = 0; i < Meters.Count; i++)
            {
                var meter = (Meter)i;
                if (!Meters.CausesDefeat(meter)) continue;
                if (raw[meter] <= rules.lowLimit) breaches.Add(new MeterBreach(meter, MeterSide.Low));
                else if (raw[meter] >= rules.highLimit) breaches.Add(new MeterBreach(meter, MeterSide.High));
            }

            // Study is clamped on every decision: wasted gains are not kept.
            var result = raw.With(Meter.Study, rules.Display(Meter.Study, raw.study));
            return new Resolution { raw = raw, result = result, breaches = breaches.ToArray() };
        }

        private static DecisionRecord Find(IReadOnlyList<DecisionRecord> history, int day, DayStage stage)
        {
            if (history == null) return null;
            for (int i = history.Count - 1; i >= 0; i--)
                if (history[i].day == day && history[i].stage == stage) return history[i];
            return null;
        }
    }
}
