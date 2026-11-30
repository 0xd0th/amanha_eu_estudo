using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // A separate instance of the current phone prefab; never edits the shared prefab or game state.
    public sealed class PhoneTutorialView : MonoBehaviour
    {
        private PhoneTutorialDefinition definition;
        private TMP_Text explanation, hint;
        private Action<bool> finished;
        private int page;
        private float revealed;
        private bool closed;
        private int lastAdvanceFrame = -1;
        public int PageIndex => page;
        public bool IsTyping => explanation != null && explanation.maxVisibleCharacters < explanation.textInfo.characterCount;

        public static bool Show(Transform parent, Action<bool> finished)
        {
            var data = Resources.Load<PhoneTutorialDefinition>("phone_tutorial");
            if (data == null || data.phonePrefab == null || data.pages == null || data.pages.Length == 0)
            {
                Debug.LogError("Tutorial do telefone incompleto: confira Resources/phone_tutorial.");
                return false;
            }
            var host = new GameObject("PhoneTutorial",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            host.transform.SetParent(parent,false);
            var view = host.AddComponent<PhoneTutorialView>();
            view.definition=data; view.finished=finished; view.Build(); view.ShowPage();
            return true;
        }
        private void Build()
        {
            var canvas=GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=4000;
            var scaler=GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var frame=Rect("Frame",transform,new Vector2(1920,1080),Vector2.zero);
            var background=Rect("Background",frame,new Vector2(1920,1080),Vector2.zero).gameObject.AddComponent<Image>();
            background.sprite=definition.background; background.color=definition.background!=null?Color.white:Color.black;
            var fit=background.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
            if(definition.background!=null)fit.aspectRatio=definition.background.rect.width/definition.background.rect.height;
            var shade=Rect("Shade",frame,new Vector2(1920,1080),Vector2.zero).gameObject.AddComponent<Image>();shade.color=new Color(0,0,0,.73f);
            var phone=Instantiate(definition.phonePrefab,frame,false);phone.name="TutorialPhone";
            // Reparent only the visual composition. The standalone canvas remains inactive.
            var composition=phone.transform.Find("Composition") as RectTransform;
            if(composition!=null)
            {
                composition.SetParent(frame,false);
                composition.anchoredPosition=new Vector2(-90,-80);
                composition.localScale=Vector3.one*.78f;
                var group=composition.gameObject.AddComponent<CanvasGroup>();
                group.interactable=false;group.blocksRaycasts=false;
            }
            var controller=phone.GetComponentInChildren<PhoneHomeController>(true);
            if(controller!=null){controller.SetAvailableApps(new[]{"college","gym","transport","instagram","tiktok","spark","settings","accessibility","exit"});controller.SetStatusPercentages(50,50,50);}
            phone.SetActive(false);
            Label("Title",frame,"TUTORIAL",58,new Vector2(800,100),new Vector2(0,460),TextAlignmentOptions.Center).color=Color.yellow;
            for(int i=0;i<(definition.indicatorLabels?.Length??0);i++)
            {
                float y=i<3?440-i*82:170-(i-3)*220;
                var sprite=definition.indicatorSprites!=null&&i<definition.indicatorSprites.Length?definition.indicatorSprites[i]:null;
                var image=Rect("Indicator"+i,frame,new Vector2(i<3?205:130,i<3?65:150),new Vector2(-800,y)).gameObject.AddComponent<Image>();
                image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;image.enabled=sprite!=null;
                Label("IndicatorLabel"+i,frame,definition.indicatorLabels[i],21,new Vector2(340,110),new Vector2(-515,y),TextAlignmentOptions.MidlineLeft);
            }
            Label("DaysRemaining",frame,"14",32,new Vector2(100,60),new Vector2(-800,155),TextAlignmentOptions.Center).color=Color.black;
            explanation=Label("Explanation",frame,"",27,new Vector2(460,600),new Vector2(650,80),TextAlignmentOptions.TopLeft);
            explanation.textWrappingMode=TextWrappingModes.Normal;
            hint=Label("NavigationHint",frame,"",17,new Vector2(510,130),new Vector2(645,-365),TextAlignmentOptions.TopLeft);
            var advance=Rect("Advance",frame,new Vector2(460,70),new Vector2(650,-450)).gameObject.AddComponent<Image>();advance.color=new Color(.12f,.14f,.18f,.95f);
            var button=advance.gameObject.AddComponent<Button>();button.onClick.AddListener(Advance);
            Label("AdvanceLabel",advance.transform,"CONTINUAR >",23,new Vector2(440,65),Vector2.zero,TextAlignmentOptions.Center);
        }
        private void ShowPage()
        {
            explanation.text=definition.pages[page]??"";explanation.ForceMeshUpdate();revealed=0;
            explanation.maxVisibleCharacters=0;UpdateText();
        }
        private void Update()
        {
            var key=Keyboard.current;
            if(key!=null&&key.escapeKey.wasPressedThisFrame){Finish(false);return;}
            if(key!=null&&(key.enterKey.wasPressedThisFrame||key.spaceKey.wasPressedThisFrame)){Advance();return;}
            revealed+=Time.unscaledDeltaTime*definition.charactersPerSecond;UpdateText();
        }
        private void UpdateText()
        {
            explanation.maxVisibleCharacters=definition.charactersPerSecond<=0?int.MaxValue:Mathf.FloorToInt(revealed);
            hint.text=$"{page+1}/{definition.pages.Length}\n"+(IsTyping?"CLIQUE PARA REVELAR":"CLIQUE PARA AVANÇAR")+"\nESC: MENU PRINCIPAL";
        }
        public void Advance()
        {
            if(closed || lastAdvanceFrame == Time.frameCount)return;
            lastAdvanceFrame = Time.frameCount;
            if(IsTyping){revealed=explanation.textInfo.characterCount;UpdateText();return;}
            if(++page>=definition.pages.Length){Finish(true);return;}
            ShowPage();
        }
        public void Cancel(){Finish(false);}
        private void Finish(bool completed)
        {
            if(closed)return;closed=true;gameObject.SetActive(false);Destroy(gameObject);
            var next=finished;finished=null;next?.Invoke(completed);
        }
        private TMP_Text Label(string name,Transform parent,string value,int size,Vector2 dimensions,Vector2 position,TextAlignmentOptions align)
        {
            var text=Rect(name,parent,dimensions,position).gameObject.AddComponent<TextMeshProUGUI>();
            if(definition.font!=null)text.font=definition.font;
            text.fontSize=size;text.text=value;text.color=Color.white;text.alignment=align;text.raycastTarget=false;text.richText=false;return text;
        }
        private static RectTransform Rect(string name,Transform parent,Vector2 size,Vector2 position)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
            rect.sizeDelta=size;rect.anchoredPosition=position;return rect;
        }
    }
}
