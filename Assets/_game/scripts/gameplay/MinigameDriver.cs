using System;
using System.Collections;
using AmanhaEuEstudo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace AmanhaEuEstudo.Gameplay
{
    public abstract class MinigameDriver : MonoBehaviour
    {
        public event Action<MinigameOutcome,float> Completed;
        public abstract bool Initialize(GameFlowController flow,Scene scene,PendingMinigame pending);
        public abstract bool ApplySkin(MinigameSkin skin);
        public virtual bool RunsDuringInstruction=>true;
        public virtual IEnumerator Prepare(){yield break;}
        public virtual void BeginPlay(){}
        protected void Publish(MinigameOutcome outcome,float score)=>Completed?.Invoke(outcome,score);
        public static MinigameDriver Attach(Scene scene,Transform host)
        {
            if(SceneSearch.First<MinigameAcademia>(scene)!=null)return host.gameObject.AddComponent<GymMinigameDriver>();
            if(SceneSearch.First<QuizManager>(scene)!=null)return host.gameObject.AddComponent<QuizMinigameDriver>();
            if(SceneSearch.First<MinigameBase>(scene)!=null)return host.gameObject.AddComponent<StandardMinigameDriver>();
            return null;
        }
    }
}
