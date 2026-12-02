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
        public const string ResourceName = "dialogue_panel";
        [SerializeField] private CollegeInteractionDefinition definition;
        private GameFlowController flow;
        [SerializeField] private Image portrait, speechBubble;
        private NarrativePanel explanation;
        private bool characterSpeech;
        private Action<CollegePresentationPhase> phaseChanged;
        [SerializeField] private TMP_Text speaker,body,hint;
        [SerializeField] private RectTransform actions;
        [SerializeField] private Button responseTemplate;
        [SerializeField] private DialoguePanelAnimation panelAnimation;
        private Action advance;
        private float revealed;
        private bool done, responded, closed;
        private int lastAdvanceFrame=-1;
        public bool IsTyping => body.maxVisibleCharacters<body.textInfo.characterCount;
        public bool IsChoosingActivity {get;private set;}
        public static bool Show(GameFlowController flow, Transform sceneParent, Action<CollegePresentationPhase> phaseChanged)
        {
            var prefab=Resources.Load<GameObject>(ResourceName);
            var model=prefab!=null?prefab.GetComponent<CollegeInteractionView>():null;
            if(model==null||model.definition==null||model.portrait==null||model.speechBubble==null
                ||model.speaker==null||model.body==null||model.hint==null||model.actions==null||model.responseTemplate==null)
            {Debug.LogError("Prefab dialogue_panel ausente ou com referências incompletas.");return false;}
            if(!flow.TryBeginPresentation())return false;
            var view=Instantiate(model,sceneParent,false);
            view.flow=flow;view.phaseChanged=phaseChanged;
            view.responseTemplate.gameObject.SetActive(false);
            view.explanation=NarrativePanel.Create(sceneParent);
            view.StartCoroutine(view.Run());return true;
        }
        private void Awake()
        {
            if(Application.isPlaying&&responseTemplate!=null)responseTemplate.gameObject.SetActive(false);
        }
        private IEnumerator Run()
        {
            phaseChanged?.Invoke(CollegePresentationPhase.Arrival);
            SetLine("CAMPUS","você chegou ao campus.",false);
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
                        {int index=i;Button(flow.FormatNarrative(playback.ResponseAt(i)?.text),()=>{if(playback.Choose(index)){SoundEffects.Play("choice");responded=true;done=true;}});}
                    }
                    else
                    {
                        var line=playback.Current;SetLine(flow.NarrativeSpeaker(line.speaker),flow.FormatNarrative(line.text),true);
                        advance=()=>done=true;Button("continuar",Advance,true);
                    }
                    yield return new WaitUntil(()=>done);
                    if(!choosing)playback.Advance();
                }
                flow.Presentation.CompleteConversation(state.day);flow.CapturePresentation();
            }
            ClearButtons();advance=null;IsChoosingActivity=true;
            phaseChanged?.Invoke(CollegePresentationPhase.Activity);
            SetLine("NO CAMPUS",flow.FormatNarrative(flow.Manager.CurrentEvent?.context),false);Reveal();hint.text="escolha sua atividade abaixo";
            string eventId=flow.Manager.CurrentEvent.id;
            foreach(var option in flow.Manager.GetAvailableAlternatives())
            {string id=option.id;explanation.AddButton(flow.FormatNarrative(option.text),()=>Pick(eventId,id),flow,id);}
        }
        private void SetLine(string name,string text,bool characterSpeech)
        {
            SoundEffects.SetTyping(this,false);
            bool enteringDialogue=characterSpeech&&!this.characterSpeech;
            this.characterSpeech=characterSpeech;
            if(enteringDialogue&&panelAnimation!=null)panelAnimation.Play();
            speechBubble.gameObject.SetActive(characterSpeech);
            speaker.gameObject.SetActive(characterSpeech);
            body.gameObject.SetActive(characterSpeech);
            hint.gameObject.SetActive(characterSpeech);
            actions.parent.gameObject.SetActive(characterSpeech);
            var sprite=definition.PortraitFor(name,responded);
            portrait.sprite=sprite;portrait.enabled=characterSpeech&&sprite!=null;
            if(!characterSpeech)
            {
                explanation.Show(name,text);
                return;
            }
            explanation.Hide();
            speaker.text=name??"";body.text=text??"";body.ForceMeshUpdate();revealed=0;body.maxVisibleCharacters=0;
        }
        private void Update()
        {
            if(!characterSpeech){SoundEffects.SetTyping(this,false);return;}
            revealed+=Time.unscaledDeltaTime*definition.charactersPerSecond;
            body.maxVisibleCharacters=definition.charactersPerSecond<=0?int.MaxValue:Mathf.FloorToInt(revealed);
            SoundEffects.SetTyping(this, IsTyping);
            if(advance!=null)hint.text=IsTyping?"clique para revelar":"clique para continuar";
            var key=Keyboard.current;if(advance!=null&&key!=null&&(key.enterKey.wasPressedThisFrame||key.spaceKey.wasPressedThisFrame))Advance();
        }
        public void Advance()
        {
            if(closed||lastAdvanceFrame==Time.frameCount||advance==null)return;lastAdvanceFrame=Time.frameCount;
            if(IsTyping){Reveal();return;}advance?.Invoke();
        }
        private void Reveal(){SoundEffects.SetTyping(this,false);revealed=body.textInfo.characterCount;body.maxVisibleCharacters=int.MaxValue;}
        private void Pick(string eventId,string id)
        {
            if(closed)return;closed=true;explanation.Hide();gameObject.SetActive(false);flow.EndPresentation();
            flow.ChooseCollegeActivity(eventId,id);Destroy(gameObject);
        }
        private void OnDisable(){SoundEffects.SetTyping(this,false);}
        private void OnDestroy()
        {
            if(explanation!=null)Destroy(explanation.gameObject);
            if(!closed&&flow!=null)flow.EndPresentation();
        }
        private void ClearButtons()
        {
            explanation.ClearButtons();
            foreach(Transform child in actions)
            {
                if(child==responseTemplate.transform)continue;
                child.gameObject.SetActive(false);Destroy(child.gameObject);
            }
        }
        private void Button(string text,Action clicked,bool repeatable=false)
        {
            if(!characterSpeech){explanation.AddButton(text,clicked);return;}
            var button=Instantiate(responseTemplate,actions,false);
            button.name="Response";
            var response=button.GetComponent<DialogueResponseView>();
            if(response!=null)response.SetText(text);
            else button.GetComponentInChildren<TMP_Text>(true).text=text??"";
            button.onClick.RemoveAllListeners();
            bool used=false;button.onClick.AddListener(()=>{if(used||closed)return;if(repeatable){clicked();return;}used=true;clicked();});
            button.gameObject.SetActive(true);
        }
    }
}
