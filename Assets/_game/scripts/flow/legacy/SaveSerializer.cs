using System;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    public static class SaveSerializer
    {
        public static string ToJson(SaveData data)
        {
            return JsonUtility.ToJson(data, true);
        }

        // Anything unreadable, from another version or impossible to resume counts as "no save".
        public static bool TryParse(string json, GameConfig config, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return false;

            SaveData parsed;
            try
            {
                parsed = JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception)
            {
                return false;
            }

            if (parsed == null || parsed.version != SaveData.CurrentVersion) return false;
            if (parsed.state == null || !parsed.state.CanResume(config)) return false;
            data = parsed;
            return true;
        }
    }
}
