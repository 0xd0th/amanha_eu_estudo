using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class EndCreditsController : MonoBehaviour
    {
        [SerializeField] private TMP_Text creditsText,gameTitle;
        [SerializeField] private TextAsset acknowledgements;
        [SerializeField] private Button skip,menu;
        [SerializeField,Min(1)] private float scrollSpeed=85;
        [SerializeField,Min(.01f)] private float titleFadeSeconds=1;
        private GameFlowController flow;
        private float halfScreen,height,titleElapsed;
        private bool showingTitle;
        private void Start()
        {
            flow=GameRoot.Instance!=null?GameRoot.Instance.Flow:null;
            foreach(var ambience in FindObjectsByType<EnvironmentAmbience>())ambience.StopPlayback();
            var outcome=flow!=null?flow.ExamResult:BattleOutcome.None;
            string heading=outcome==BattleOutcome.Victory?"APROVADO!\nNAKARA ASSINOU. PODE CONFERIR."
                :outcome==BattleOutcome.Defeat?"REPROVADO\nO SEMESTRE GANHOU UMA CONTINUAÇÃO.":"OBRIGADO POR JOGAR";
            creditsText.text=heading+"\n\n\n"+(acknowledgements!=null?acknowledgements.text:"OBRIGADO POR JOGAR!");
            creditsText.alignment=TextAlignmentOptions.Top;
            creditsText.color=new Color(1,.9f,0,1);
            Canvas.ForceUpdateCanvases();creditsText.ForceMeshUpdate();
            var rt=creditsText.rectTransform;
            height=creditsText.preferredHeight+40;rt.sizeDelta=new Vector2(rt.sizeDelta.x,height);
            rt.pivot=new Vector2(.5f,1);
            halfScreen=((RectTransform)rt.parent).rect.height*.5f;
            rt.anchoredPosition=new Vector2(0,-halfScreen-40);
            gameTitle.text=flow!=null?flow.Texts.gameTitle:"amanhã eu estudo";
            gameTitle.gameObject.SetActive(false);menu.gameObject.SetActive(false);
            skip.onClick.AddListener(ShowTitle);
            menu.onClick.AddListener(()=>{if(flow!=null)flow.RequestReturnToMenu();});
            if(outcome==BattleOutcome.Defeat)SoundEffects.Play("gameover");
        }
        private void Update()
        {
            if(showingTitle)
            {
                titleElapsed+=Time.unscaledDeltaTime;
                float alpha=Mathf.Clamp01(titleElapsed/titleFadeSeconds);
                gameTitle.color=new Color(1,.9f,0,alpha);menu.interactable=alpha>=1;
                return;
            }
            if(creditsText==null)return;
            creditsText.rectTransform.anchoredPosition+=Vector2.up*(scrollSpeed*Time.unscaledDeltaTime);
            if(creditsText.rectTransform.anchoredPosition.y-height>halfScreen+40)ShowTitle();
        }
        private void ShowTitle()
        {
            if(showingTitle)return;showingTitle=true;titleElapsed=0;
            creditsText.gameObject.SetActive(false);skip.gameObject.SetActive(false);
            gameTitle.gameObject.SetActive(true);gameTitle.color=new Color(1,.9f,0,0);
            menu.gameObject.SetActive(true);menu.interactable=false;
        }
    }
}
