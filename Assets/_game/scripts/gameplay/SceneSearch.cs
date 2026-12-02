using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AmanhaEuEstudo.Gameplay
{
    // Lookups inside one loaded scene, inactive objects included.
    public static class SceneSearch
    {
        public static List<T> All<T>(Scene scene) where T : Component
        {
            var result = new List<T>();
            foreach (var root in scene.GetRootGameObjects())
                result.AddRange(root.GetComponentsInChildren<T>(true));
            return result;
        }

        public static T First<T>(Scene scene) where T : Component
        {
            var all = All<T>(scene);
            return all.Count > 0 ? all[0] : null;
        }

        public static Transform Transform(Scene scene, string objectName)
        {
            foreach (var transform in All<Transform>(scene))
                if (transform.name == objectName) return transform;
            return null;
        }
    }
}
