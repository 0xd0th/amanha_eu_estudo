using System.Collections;
using AmanhaEuEstudo.Core;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    // Scene entry point. GameRoot keeps the match; this scene owns and disposes its presentation.
    public sealed class CollegeSceneController : MonoBehaviour
    {
        [SerializeField] private CollegeBackgroundDirector backgrounds;
        private IEnumerator Start()
        {
            var root=GameRoot.Instance;
            if(root==null){Debug.LogError("College scene needs GameRootEnsurer.",this);yield break;}
            var flow=root.Flow;
            flow.EnsureSession();
            yield return null;
            while(flow.IsBlocked)yield return null;
            if(!flow.HasSession||flow.Manager.Match.phase!=MatchPhase.Playing||flow.Manager.Match.stage!=DayStage.Morning)
            {flow.GoHome();yield break;}
            if(backgrounds==null){Debug.LogError("College scene has no background director.",this);flow.GoHome();yield break;}
            string eventId=flow.Manager.CurrentEvent?.id;
            if(!CollegeInteractionView.Show(flow,transform,phase=>backgrounds.Apply(eventId,phase)))flow.GoHome();
        }
    }
}
