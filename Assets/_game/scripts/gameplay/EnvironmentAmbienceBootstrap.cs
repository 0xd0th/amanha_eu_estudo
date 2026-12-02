using UnityEngine;
using UnityEngine.SceneManagement;
namespace AmanhaEuEstudo.Gameplay
{
    public static class EnvironmentAmbienceBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= SceneLoaded;
            SceneManager.sceneLoaded += SceneLoaded;
        }

        private static void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!Application.isPlaying) return;
            var config = Resources.Load<EnvironmentAmbienceConfig>("environment_ambience");
            if (config == null) return;
            foreach (var route in config.routes)
            {
                if (route == null || route.sceneName != scene.name || route.clip == null) continue;
                Apply(scene,route.clip,route.volume,route.filterByStage,route.stage);
                return;
            }
        }
        public static void PlayAfterLesson(Scene scene)
        {
            var config=Resources.Load<EnvironmentAmbienceConfig>("environment_ambience");
            if(config!=null && config.afterLessonClip!=null)
                Apply(scene,config.afterLessonClip,config.afterLessonVolume,false,AmanhaEuEstudo.Core.DayStage.Morning);
        }
        private static void Apply(Scene scene,AudioClip clip,float volume,bool filter,AmanhaEuEstudo.Core.DayStage stage)
        {
            foreach(var root in scene.GetRootGameObjects())
            {
                var existing=root.GetComponentInChildren<EnvironmentAmbience>(true);
                if(existing==null)continue;
                existing.SetEnvironment(clip,volume,filter,stage);return;
            }
            var host=new GameObject("EnvironmentAmbience");
            SceneManager.MoveGameObjectToScene(host,scene);
            host.AddComponent<EnvironmentAmbience>().SetEnvironment(clip,volume,filter,stage);
        }
    }
}
