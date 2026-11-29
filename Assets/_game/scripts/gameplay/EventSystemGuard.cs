using AmanhaEuEstudo.Flow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Leaves a single active EventSystem after a scene loads. Nothing is destroyed or saved.
    public static class EventSystemGuard
    {
        public static void Apply(Scene loaded)
        {
            var systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude);
            if (systems.Length <= 1) return;

            var candidates = new EventSystemCandidate[systems.Length];
            for (int i = 0; i < systems.Length; i++)
                candidates[i] = new EventSystemCandidate(systems[i].gameObject.scene == loaded,
                    systems[i].GetComponent<InputSystemUIInputModule>() != null);

            int keep = EventSystemPolicy.IndexToKeep(candidates);
            for (int i = 0; i < systems.Length; i++)
            {
                if (i == keep) continue;
                foreach (var module in systems[i].GetComponents<BaseInputModule>()) module.enabled = false;
                systems[i].enabled = false;
            }
        }
    }
}
