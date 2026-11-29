using System;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public class PlayerProfile
    {
        [SerializeField] private string name = string.Empty;

        public string Name => name;

        public void SetName(string raw, string fallback, int maxLength)
        {
            name = PlayerNameText.Sanitize(raw, fallback, maxLength);
        }
    }
}
