using System;

namespace AmanhaEuEstudo.Core
{
    // A change (or a set of values) of the four meters, in the order [F, P, S, E] of the mechanics document.
    [Serializable]
    public struct EffectVector : IEquatable<EffectVector>
    {
        public int physical;
        public int psychological;
        public int social;
        public int study;

        public EffectVector(int physical, int psychological, int social, int study)
        {
            this.physical = physical;
            this.psychological = psychological;
            this.social = social;
            this.study = study;
        }

        public static EffectVector Zero => default;

        public int this[Meter meter]
        {
            get
            {
                switch (meter)
                {
                    case Meter.Physical: return physical;
                    case Meter.Psychological: return psychological;
                    case Meter.Social: return social;
                    case Meter.Study: return study;
                    default: throw new ArgumentOutOfRangeException(nameof(meter));
                }
            }
        }

        // A copy with one meter replaced.
        public EffectVector With(Meter meter, int value)
        {
            var copy = this;
            switch (meter)
            {
                case Meter.Physical: copy.physical = value; break;
                case Meter.Psychological: copy.psychological = value; break;
                case Meter.Social: copy.social = value; break;
                case Meter.Study: copy.study = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(meter));
            }
            return copy;
        }

        public static EffectVector operator +(EffectVector a, EffectVector b)
        {
            return new EffectVector(a.physical + b.physical, a.psychological + b.psychological,
                a.social + b.social, a.study + b.study);
        }

        public static EffectVector operator *(EffectVector a, int times)
        {
            return new EffectVector(a.physical * times, a.psychological * times, a.social * times, a.study * times);
        }

        public static bool operator ==(EffectVector a, EffectVector b) => a.Equals(b);
        public static bool operator !=(EffectVector a, EffectVector b) => !a.Equals(b);

        public bool Equals(EffectVector other)
        {
            return physical == other.physical && psychological == other.psychological
                && social == other.social && study == other.study;
        }

        public override bool Equals(object obj) => obj is EffectVector other && Equals(other);

        public override int GetHashCode()
        {
            return ((physical * 397 ^ psychological) * 397 ^ social) * 397 ^ study;
        }

        public override string ToString() => $"[{physical}, {psychological}, {social}, {study}]";
    }
}
