using System.Collections;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class TutorialSceneController : MonoBehaviour
    {
        [SerializeField] private HudView hud;
        [SerializeField] private TutorialConfig tutorial;
        [SerializeField] private TMP_FontAsset font;
        private IEnumerator Start()
        {
            var root=GameRoot.Instance;
            if(root==null){Debug.LogError("Tutorial scene needs GameRootEnsurer.",this);yield break;}
            var flow=root.Flow;
            flow.EnsureSession();
            if(!flow.ConsumeTutorial()){flow.GoHome();yield break;}
            yield return null;
            yield return new WaitUntil(()=>!flow.IsBlocked);
            flow.ShowPeriodCard();
            yield return new WaitUntil(()=>!flow.IsBlocked);
            if(!flow.BeginTutorial())yield break;
            var view=TutorialView.Show(tutorial!=null?tutorial:TutorialConfig.LoadOrDefault(),font,transform,hud);
            yield return new WaitUntil(()=>view==null);
            flow.EndTutorial();
            flow.GoHome();
        }
    }
}
