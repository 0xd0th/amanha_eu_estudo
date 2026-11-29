using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    // Global state that must not survive from one match, pause or minigame into the next one.
    public static class SessionReset
    {
        public static void Apply()
        {
            Time.timeScale = 1f;
        }
    }
}
