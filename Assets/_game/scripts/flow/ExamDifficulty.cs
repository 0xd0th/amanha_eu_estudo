using System;
using AmanhaEuEstudo.Core;

namespace AmanhaEuEstudo.Flow
{
    // How study changes the exam (mechanics v0.1, section 13: formula open). Decisão G03: the health of
    // the boss is multiplied by a linear interpolation between two values. F, P and S do not count.
    [Serializable]
    public class ExamRules
    {
        [UnityEngine.Tooltip("Boss health multiplier with no study at all. The exam must stay winnable.")]
        public float multiplierAtNoStudy = 1.7f;
        [UnityEngine.Tooltip("Multiplier with full study. Easier, never an automatic win.")]
        public float multiplierAtFullStudy = 1.45f;
    }

    public static class ExamDifficulty
    {
        public static float Multiplier(ExamRules rules, BalanceRules balance, int study)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (balance == null) throw new ArgumentNullException(nameof(balance));
            int range = balance.studyMax - balance.studyMin;
            float amount = range <= 0 ? 0f : (float)(study - balance.studyMin) / range;
            amount = Math.Max(0f, Math.Min(1f, amount));
            return rules.multiplierAtNoStudy
                + (rules.multiplierAtFullStudy - rules.multiplierAtNoStudy) * amount;
        }
    }
}
