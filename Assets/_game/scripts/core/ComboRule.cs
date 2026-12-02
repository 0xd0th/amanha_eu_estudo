using System;

namespace AmanhaEuEstudo.Core
{
    // Extra effect applied to the night decision when the afternoon choice of the SAME day carries
    // afternoonTag and the night choice carries nightTag. Decided by tags only, never by text.
    [Serializable]
    public struct ComboRule
    {
        public string id;
        public string afternoonTag;
        public string nightTag;
        public EffectVector effect;
    }
}
