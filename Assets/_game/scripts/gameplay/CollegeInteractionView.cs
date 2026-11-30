using System;
using System.Collections;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public sealed class CollegeInteractionView : MonoBehaviour
    {
        private CollegeInteractionDefinition definition;
        private GameFlowController flow;
        private Image portrait, speechBubble, explanationBackdrop;
        private Action<CollegePresentationPhase> phaseChanged;
        private TMP_Text speaker,body,hint;
        private RectTransform actions;
        private RectTransform frame;
        private Action advance;
        private float revealed;
        private bool done, responded, closed;
        private int lastAdvanceFrame=-1;
        public bool IsTyping => body.maxVisibleCharacters<body.textInfo.characterCount;
        public bool IsChoosingActivity {get;private set;}
        public static bool Show(GameFlowController flow, Transform sceneParent, Action<CollegePresentationPhase> phaseChanged)
        {
            var data=Resources.Load<CollegeInteractionDefinition>("college_interaction");
            if(data==null||data.bubble==null)
            {Debug.LogError("Interação da faculdade sem arte configurada.");return false;}
            if(!flow.TryBeginPresentation())return false;
            var host=new GameObject("CollegeInteraction",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            host.transform.SetParent(sceneParent,false);
            var view=host.AddComponent<CollegeInteractionView>();view.definition=data;view.flow=flow;view.phaseChanged=phaseChanged;view.Build();view.StartCoroutine(view.Run());return true;
        }
        private void Build()
        {
            var canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=4500;
            var scaler=GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            frame=Rect("Frame",transform,new Vector2(1920,1080),Vector2.zero);
            portrait=Picture("Character",frame,null,new Vector2(510,650),new Vector2(680,-220));portrait.preserveAspect=true;
            speaker=Label("Speaker",frame,36,new Vector2(590,80),new Vector2(670,120));speaker.alignment=TextAlignmentOptions.Center;
            speechBubble=Picture("SpeechBubble",frame,definition.bubble,new Vector2(1050,470),new Vector2(-80,40));
            explanationBackdrop=Picture("ExplanationBackdrop",frame,null,new Vector2(1050,410),new Vector2(-80,70));
            explanationBackdrop.color=new Color(0,0,0,.68f);
            body=Label("Dialogue",frame,27,new Vector2(880,255),new Vector2(-100,95));body.color=Color.black;body.textWrappingMode=TextWrappingModes.Normal;
            hint=Label("Hint",frame,16,new Vector2(840,50),new Vector2(-100,-20));hint.color=new Color(.18f,.18f,.18f);
            actions=Rect("Responses",frame,new Vector2(1030,260),new Vector2(-90,-355));
            actions.gameObject.AddComponent<Image>().color=Color.clear;actions.gameObject.AddComponent<RectMask2D>();
            var scroll=actions.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=actions;scroll.movementType=ScrollRect.MovementType.Clamped;
            var content=Rect("Content",actions,Vector2.zero,Vector2.zero);content.anchorMin=new Vector2(0,1);content.anchorMax=Vector2.one;content.pivot=new Vector2(.5f,1);
            var layout=content.gameObject.AddComponent<VerticalLayoutGroup>();layout.spacing=10;layout.childControlWidth=true;layout.childControlHeight=true;layout.childForceExpandHeight=false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;scroll.content=content;actions=content;
        }
        private IEnumerator Run()
        {
            phaseChanged?.Invoke(CollegePresentationPhase.Arrival);
            SetLine("FACULDADE","você chegou à faculdade.",false);
            yield return new WaitForSecondsRealtime(definition.arrivalDuration);
            var state=flow.Manager.Match;var conversation=flow.Manager.Catalog.ConversationOf(state.day);
            if(conversation!=null&&!flow.Presentation.HasConversation(state.day))
            {
                phaseChanged?.Invoke(CollegePresentationPhase.Dialogue);
                var playback=new ConversationPlayback(conversation);
                while(!playback.IsComplete)
                {
                    ClearButtons();done=false;
                    bool choosing=playback.IsChoosing;
                    if(choosing)
                    {
                        Reveal();advance=null;hint.text="escolha sua resposta abaixo";
                        for(int i=0;i<playback.ResponseCount;i++)
                        {int index=i;Button(flow.FormatNarrative(playback.ResponseAt(i)?.text),()=>{if(playback.Choose(index)){responded=true;done=true;}});}
                    }
                    else
                    {
                        var line=playback.Current;SetLine(flow.NarrativeSpeaker(line.speaker),flow.FormatNarrative(line.text),true);
                        advance=()=>done=true;Button("continuar >",Advance,true);
                    }
                    yield return new WaitUntil(()=>done);
                    if(!choosing)playback.Advance();
                }
                flow.Presentation.CompleteConversation(state.day);flow.CapturePresentation();
            }
            ClearButtons();advance=null;IsChoosingActivity=true;
            phaseChanged?.Invoke(CollegePresentationPhase.Activity);
            SetLine("NA FACULDADE",flow.FormatNarrative(flow.Manager.CurrentEvent?.context),false);Reveal();hint.text="escolha sua atividade abaixo";
            string eventId=flow.Manager.CurrentEvent.id;
            foreach(var option in flow.Manager.GetAvailableAlternatives())
            {string id=option.id;Button(flow.FormatNarrative(option.text),()=>Pick(eventId,id));}
        }
        private void SetLine(string name,string text,bool characterSpeech)
        {
            speechBubble.gameObject.SetActive(characterSpeech);
            explanationBackdrop.gameObject.SetActive(!characterSpeech);
            speaker.gameObject.SetActive(characterSpeech);
            body.color=characterSpeech?Color.black:Color.white;
            body.rectTransform.anchoredPosition=characterSpeech?new Vector2(-100,95):new Vector2(-80,95);
            hint.color=characterSpeech?new Color(.18f,.18f,.18f):Color.white;
            speaker.text=name??"";body.text=text??"";body.ForceMeshUpdate();revealed=0;body.maxVisibleCharacters=0;
            var sprite=definition.PortraitFor(name,responded);portrait.sprite=sprite;portrait.enabled=characterSpeech&&sprite!=null;
        }
        private void Update()
        {
            revealed+=Time.unscaledDeltaTime*definition.charactersPerSecond;
            body.maxVisibleCharacters=definition.charactersPerSecond<=0?int.MaxValue:Mathf.FloorToInt(revealed);
            if(advance!=null)hint.text=IsTyping?"clique para revelar":"clique para continuar";
            var key=Keyboard.current;if(advance!=null&&key!=null&&(key.enterKey.wasPressedThisFrame||key.spaceKey.wasPressedThisFrame))Advance();
        }
        public void Advance()
        {
            if(closed||lastAdvanceFrame==Time.frameCount||advance==null)return;lastAdvanceFrame=Time.frameCount;
            if(IsTyping){Reveal();return;}advance?.Invoke();
        }
        private void Reveal(){revealed=body.textInfo.characterCount;body.maxVisibleCharacters=int.MaxValue;}
        private void Pick(string eventId,string id)
        {
            if(closed)return;closed=true;gameObject.SetActive(false);flow.EndPresentation();
            flow.ChooseCollegeActivity(eventId,id);Destroy(gameObject);
        }
        private void OnDestroy(){if(!closed&&flow!=null)flow.EndPresentation();}
        private void ClearButtons(){foreach(Transform child in actions){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
        private void Button(string text,Action clicked,bool repeatable=false)
        {
            var rect=Rect("Response",actions,Vector2.zero,Vector2.zero);var image=rect.gameObject.AddComponent<Image>();image.color=new Color(.07f,.09f,.12f,.96f);
            var button=rect.gameObject.AddComponent<Button>();var size=rect.gameObject.AddComponent<LayoutElement>();size.minHeight=66;size.preferredHeight=76;
            var label=Label("Text",rect,22,new Vector2(970,65),Vector2.zero);label.alignment=TextAlignmentOptions.Center;label.text=text;label.textWrappingMode=TextWrappingModes.Normal;
            var rt=label.rectTransform;rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=new Vector2(16,4);rt.offsetMax=new Vector2(-16,-4);
            bool used=false;button.onClick.AddListener(()=>{if(used||closed)return;if(repeatable){clicked();return;}used=true;clicked();});
        }
        private TMP_Text Label(string name,Transform parent,int size,Vector2 dimensions,Vector2 position)
        {
            var text=Rect(name,parent,dimensions,position).gameObject.AddComponent<TextMeshProUGUI>();if(definition.font!=null)text.font=definition.font;
            text.fontSize=size;text.color=Color.white;text.alignment=TextAlignmentOptions.TopLeft;text.raycastTarget=false;text.richText=false;return text;
        }
        private static Image Picture(string name,Transform parent,Sprite sprite,Vector2 size,Vector2 position)
        {var image=Rect(name,parent,size,position).gameObject.AddComponent<Image>();image.sprite=sprite;image.raycastTarget=false;return image;}
        private static RectTransform Rect(string name,Transform parent,Vector2 size,Vector2 position)
        {var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);rect.sizeDelta=size;rect.anchoredPosition=position;return rect;}
    }
}
