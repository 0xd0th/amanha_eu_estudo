using System;
using System.Collections;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Development-only bench. Runtime UI uses the production prefabs and an isolated debug save.
    public sealed class DebugSceneController : MonoBehaviour
    {
        public const string SceneName="debug_activities";
        [SerializeField] private TMP_FontAsset font;
        private static DebugSceneController instance;
        private Canvas page,toolbar;
        private RectTransform content;
        private TMP_Text dayLabel;
        private GameFlowController flow;
        private SceneFlow scenes;
        private int day=1;
        private bool animationPage;
        private readonly List<GameObject> previews=new List<GameObject>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics(){instance=null;}
        private void Awake()
        {
            if(!Application.isEditor&&!Debug.isDebugBuild){enabled=false;return;}
            if(instance!=null&&instance!=this){Destroy(gameObject);return;}
            instance=this;DontDestroyOnLoad(gameObject);
            if(GameRoot.Instance==null)
            {
                var prefab=Resources.Load<GameRoot>("game_root");
                if(prefab!=null)Instantiate(prefab);
            }
            SceneManager.sceneLoaded+=SceneLoaded;
        }
        private void Start()
        {
            if(instance!=this||GameRoot.Instance==null)return;
            flow=GameRoot.Instance.Flow;scenes=GameRoot.Instance.GetComponentInChildren<SceneFlow>(true);
            EnsureInput();Build();flow.BeginDebugSession(1,DayStage.Morning);ShowPage(false);
        }
        private void SceneLoaded(Scene scene,LoadSceneMode mode)
        {
            if(page==null)return;
            bool bench=scene.name==SceneName;
            page.gameObject.SetActive(bench);toolbar.gameObject.SetActive(!bench);
            if(bench){EnsureInput();ShowPage(animationPage);}
        }
        private void EnsureInput()
        {
            if(Camera.main==null)
            {
                var camera=new GameObject("DebugCamera",typeof(Camera),typeof(AudioListener));
                camera.tag="MainCamera";camera.GetComponent<Camera>().clearFlags=CameraClearFlags.SolidColor;
                camera.GetComponent<Camera>().backgroundColor=Color.black;
            }
            if(FindFirstObjectByType<EventSystem>()!=null)return;
            var input=new GameObject("DebugEventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
            input.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        private Canvas Canvas(string name,int order)
        {
            var c=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
            c.transform.SetParent(transform,false);c.renderMode=RenderMode.ScreenSpaceOverlay;c.sortingOrder=order;
            var scale=c.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1920,1080);scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            return c;
        }
        private RectTransform Rect(string name,Transform parent,Vector2 size,Vector2 position)
        {
            var rt=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);rt.sizeDelta=size;rt.anchoredPosition=position;return rt;
        }
        private TMP_Text Label(string text,Transform parent,Vector2 size,Vector2 position,float textSize)
        {
            var label=Rect("Label",parent,size,position).gameObject.AddComponent<TextMeshProUGUI>();
            label.font=font;label.text=text;label.fontSize=textSize;label.color=Color.white;
            label.alignment=TextAlignmentOptions.Center;label.raycastTarget=false;return label;
        }
        private void Button(string text,Transform parent,Vector2 position,Action clicked,Vector2? size=null)
        {
            var rect=Rect(text,parent,size??new Vector2(490,72),position);
            var image=rect.gameObject.AddComponent<Image>();image.color=new Color(.16f,.20f,.29f,1);
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=image;
            Label(text,rect,rect.sizeDelta-new Vector2(20,8),Vector2.zero,15);
            button.onClick.AddListener(()=>clicked?.Invoke());
        }
        private void Build()
        {
            page=Canvas("DebugPages",1000);
            var bg=Rect("Background",page.transform,new Vector2(4000,3000),Vector2.zero).gameObject.AddComponent<Image>();bg.color=new Color(.035f,.045f,.075f,1);
            Label("BANCADA DE DEBUG",page.transform,new Vector2(1500,70),new Vector2(0,455),30);
            Label("Sessão de teste • save separado • retorno disponível em todas as cenas",page.transform,new Vector2(1700,50),new Vector2(0,400),14);
            Button("ATIVIDADES",page.transform,new Vector2(-275,325),()=>ShowPage(false));
            Button("ANIMAÇÕES E FEEDBACK",page.transform,new Vector2(275,325),()=>ShowPage(true));
            dayLabel=Label("",page.transform,new Vector2(850,50),new Vector2(0,250),17);
            Button("DIA -",page.transform,new Vector2(-560,250),()=>{day=Mathf.Max(1,day-1);UpdateDay();},new Vector2(180,55));
            Button("DIA +",page.transform,new Vector2(560,250),()=>{day=Mathf.Min(flow.Manager.Balance.totalDays,day+1);UpdateDay();},new Vector2(180,55));
            content=Rect("Content",page.transform,new Vector2(1800,650),new Vector2(0,-80));
            toolbar=Canvas("DebugReturn",30000);
            Button("VOLTAR AO DEBUG",toolbar.transform,new Vector2(680,475),ReturnToDebug,new Vector2(470,65));
            toolbar.gameObject.SetActive(false);
        }
        private void UpdateDay(){dayLabel.text=$"DIA {day} • intensidade {flow.Manager.Balance.consequenceMultiplier:0.##}x";}
        private void ShowPage(bool animations)
        {
            Cleanup();animationPage=animations;UpdateDay();
            foreach(Transform child in content){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            int slot=0;
            Action<string,Action> add=(text,action)=>{int n=slot++;Button(text,content,new Vector2((n%3-1)*560,240-(n/3)*92),action);};
            if(!animations)
            {
                add("CAMPUS / DIÁLOGOS",()=>OpenScene("03_college_interaction",DayStage.Morning));
                add("AULA / QUIZ",()=>Choice(DayStage.Morning,"aula"));
                add("ACADEMIA",()=>Choice(DayStage.Afternoon,"academia"));
                add("ESTUDAR",()=>Choice(DayStage.Afternoon,"estudar"));
                add("ENCONTRO COM A TURMA",()=>Choice(DayStage.Afternoon,"encontro"));
                add("DORMIR",()=>Choice(DayStage.Night,"dormir"));
                add("SOCIAL / VÍDEO NOTURNO",()=>Choice(DayStage.Night,"social"));
                add("QUIZ: CENA ALTERNATIVA",()=>OpenScene("minigame_quiz",DayStage.Morning));
                add("DOOMSCROLL: MINIGAME",()=>OpenScene("minigame_doomscroll",DayStage.Night));
                add("PROCRASTINAÇÃO (PROTÓTIPO)",()=>OpenScene("minigame_procrastinacao",DayStage.Night));
                add("PROVA NO COMPUTADOR",()=>{Cleanup();page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);flow.BeginDebugSession(14,DayStage.Night,true);});
                add("TUTORIAL",()=>OpenScene("01_tutorial",DayStage.Morning));
                add("ESCOLHAS DA MANHÃ",()=>OpenScene("02_home",DayStage.Morning));
                add("ESCOLHAS DA TARDE",()=>OpenScene("02_home",DayStage.Afternoon));
                add("ESCOLHAS DA NOITE",()=>OpenScene("02_home",DayStage.Night));
                add("PROVA: PLACEHOLDERS",()=>OpenScene("nakara_exam_prototype",DayStage.Morning));
                add("EVENTO ESPECIAL",()=>
                {
                    var days=flow.Manager.Balance.extraEventDays;
                    if(days==null||days.Length==0)return;
                    int target=days[days.Length-1];foreach(int candidate in days)if(candidate>=day){target=candidate;break;}
                    day=target;OpenScene("02_home",DayStage.ExtraEvent);
                });
            }
            else
            {
                add("BARRAS SUBINDO",()=>Result(new EffectVector(30,30,30,20),new EffectVector(85,85,85,75)));
                add("BARRAS DESCENDO",()=>Result(new EffectVector(80,80,80,90),new EffectVector(15,15,15,30)));
                add("ALERTAS EM 20% / 80%",()=>Result(new EffectVector(25,75,50,30),new EffectVector(20,80,50,30)));
                add("VOLTAR À FAIXA SEGURA",()=>Result(new EffectVector(15,85,20,30),new EffectVector(50,50,50,30)));
                add("APENAS ESTUDO",()=>Result(new EffectVector(50,50,50,20),new EffectVector(50,50,50,75)));
                add("SEM MUDANÇA",()=>Result(new EffectVector(50,50,50,30),new EffectVector(50,50,50,30)));
                add("DIÁLOGO / TEXTO / HOVER",Dialogue);
                add("VÍDEO / FADES / HUD",Video);
                add("FADE ENTRE TURNOS",()=>scenes.Transition(()=>{}));
                add("CRÉDITOS FINAIS",()=>OpenScene("05_credits",DayStage.Night));
                foreach(var meter in new[]{Meter.Psychological,Meter.Social,Meter.Physical})
                    foreach(var side in new[]{MeterSide.Low,MeterSide.High})
                    {var m=meter;var s=side;add($"FINAL: {Short(m)} {(s==MeterSide.Low?"BAIXO":"ALTO")}",()=>Ending(m,s));}
            }
        }
        private static string Short(Meter meter)=>meter==Meter.Psychological?"MENTAL":meter==Meter.Social?"SOCIAL":"FÍSICO";
        private void OpenScene(string name,DayStage stage)
        {
            if(scenes.IsLoading)return;Cleanup();
            bool tutorial=name=="01_tutorial";
            if(!flow.BeginDebugSession(tutorial?1:day,stage,includeTutorial:tutorial))return;
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            if(!scenes.Load(name)){page.gameObject.SetActive(true);toolbar.gameObject.SetActive(false);}
        }
        private void Choice(DayStage stage,string id)
        {
            if(scenes.IsLoading)return;Cleanup();
            if(!flow.BeginDebugSession(day,stage))return;
            if(stage==DayStage.Morning)
            {page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);flow.ChooseCollegeActivity(flow.Manager.CurrentEvent.id,id);return;}
            StartCoroutine(ChooseAtHome(stage,id));
        }
        private IEnumerator ChooseAtHome(DayStage stage,string id)
        {
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            if(!scenes.Load("02_home"))yield break;
            yield return null;
            while(scenes.IsLoading||flow.IsBlocked)yield return null;
            var ev=flow.Manager.CurrentEvent;
            if(ev!=null&&flow.Manager.Match.stage==stage)flow.Choose(ev.id,id);
        }
        private void Result(EffectVector before,EffectVector after)
        {
            var host=Instantiate(flow.Minigames.overlayPrefab,transform);previews.Add(host);
            var overlays=host.GetComponent<MinigameOverlays>();overlays.Initialize();
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            overlays.Result.Show(flow.Minigames,new MinigameReport{Before=before,After=after,Score=.75f},flow.Manager.Balance,()=>ShowBench(),false);
        }
        private void Ending(Meter meter,MeterSide side)
        {
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            var ending=GameRoot.Instance.GetComponentInChildren<MatchEndView>(true);
            ending.Show("GAME OVER",flow.Texts.ImbalanceMessage(meter,side),"VOLTAR AO DEBUG",()=>ShowBench(),true);
        }
        private void Video()
        {
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            if(flow.Minigames.hudPrefab!=null)previews.Add(Instantiate(flow.Minigames.hudPrefab,transform));
            NightVideoTransition.Play(transform,()=>ShowBench());
        }
        private void Dialogue()
        {
            var host=Instantiate(Resources.Load<GameObject>("dialogue_panel"),transform);previews.Add(host);
            host.transform.localScale=Vector3.one;
            var controller=host.GetComponent<CollegeInteractionView>();controller.enabled=false;
            TMP_Text body=null;
            foreach(var text in host.GetComponentsInChildren<TMP_Text>(true))
            {if(text.name=="Dialogue")body=text;if(text.name=="Speaker")text.text="TESTE DE DIÁLOGO";}
            foreach(var anim in host.GetComponentsInChildren<DialoguePanelAnimation>(true))anim.Play();
            var template=host.GetComponentInChildren<DialogueResponseView>(true);
            if(template!=null)
            {
                for(int i=0;i<3;i++)
                {
                    var response=Instantiate(template,template.transform.parent,false);response.SetText("RESPOSTA DE TESTE "+(i+1));
                    response.GetComponent<Button>().onClick.RemoveAllListeners();response.GetComponent<Button>().onClick.AddListener(ShowBench);
                    response.gameObject.SetActive(true);
                }
                template.gameObject.SetActive(false);
            }
            page.gameObject.SetActive(false);toolbar.gameObject.SetActive(true);
            if(body!=null)StartCoroutine(Type(body,"Este texto testa a digitação, o som de fala e a entrada suave do painel. Passe o cursor sobre uma resposta para testar a seta."));
        }
        private IEnumerator Type(TMP_Text text,string line)
        {
            text.text=line;text.maxVisibleCharacters=0;text.ForceMeshUpdate();float count=0;
            SoundEffects.SetTyping(this,true);
            while(text!=null&&count<text.textInfo.characterCount)
            {count+=35*Time.unscaledDeltaTime;text.maxVisibleCharacters=(int)count;yield return null;}
            SoundEffects.SetTyping(this,false);
        }
        private void Cleanup()
        {
            StopAllCoroutines();SoundEffects.SetTyping(this,false);
            foreach(var go in previews)if(go!=null)Destroy(go);previews.Clear();
            foreach(var video in GetComponentsInChildren<NightVideoTransition>(true))Destroy(video.gameObject);
            if(GameRoot.Instance!=null)
            {
                var ending=GameRoot.Instance.GetComponentInChildren<MatchEndView>(true);if(ending!=null)ending.Hide();
            }
        }
        private void ShowBench(){Cleanup();page.gameObject.SetActive(true);toolbar.gameObject.SetActive(false);}
        private void ReturnToDebug()
        {
            if(scenes.IsLoading)return;Cleanup();Time.timeScale=1;
            flow.BeginDebugSession(day,DayStage.Morning);
            if(SceneManager.GetActiveScene().name==SceneName)ShowBench();else scenes.Load(SceneName);
        }
        private void OnDestroy()
        {
            if(instance!=this)return;Cleanup();SceneManager.sceneLoaded-=SceneLoaded;instance=null;
        }
    }
}
