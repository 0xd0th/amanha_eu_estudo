using System;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    public static class MatchSaveSerializer
    {
        public static string ToJson(MatchSave data)
        {
            return JsonUtility.ToJson(data, true);
        }

        // Anything unreadable, from another version (format 1 included) or impossible to resume counts
        // as "no save". Never throws.
        public static bool TryParse(string json, BalanceRules rules, out MatchSave data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return false;

            MatchSave parsed;
            try
            {
                parsed = JsonUtility.FromJson<MatchSave>(json);
            }
            catch (Exception)
            {
                return false;
            }

            if (parsed == null || parsed.version != MatchSave.CurrentVersion) return false;
            if (parsed.state == null || !parsed.state.CanResume(rules)) return false;
            data = parsed;
            return true;
        }
    }
}
