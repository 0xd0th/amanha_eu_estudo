using System;
using System.Collections;
using System.Collections.Generic;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using AmanhaEuEstudo.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AmanhaEuEstudo.Gameplay
{
    // Score and the bars moving from the old to the new values; CONTINUAR appears when they stop.
    // No numbers on the meters: the movement of the bars is the feedback (mechanics v0.1).
    public class MinigameResultView : MonoBehaviour
    {
        [SerializeField] private HudConfig hudConfig;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private StatBarView[] bars;
        [Tooltip("Kept empty: the meter changes are not written as numbers.")]
        [SerializeField] private TMP_Text[] deltaTexts;
        [SerializeField] private Button continueButton;
        [SerializeField] private TMP_Text continueLabel;
        [SerializeField, Min(0)] private float animationDelay;
        [SerializeField, Min(0.1f)] private float animationDuration = 1.2f;

        [Header("Layout das barras afetadas")]
        [SerializeField] private Vector2 barsCenter = Vector2.zero;
        [SerializeField, Min(1)] private float barSpacing = 160;
        [SerializeField] private Sprite studyIcon;
        private readonly List<StatBarView> visibleBars = new List<StatBarView>();
        private RectTransform studyRow;
        private SegmentedBarFill studyFill;
        private BarFillAnimation studyAnimation;
        private bool studyChanged;
        private int studyMin, studyMax;

        private Action onContinue;
        private Coroutine resultAnimation;
        private bool wired;

        public void Show(MinigameCatalog catalog, MinigameReport report, BalanceRules balance, Action continued, bool showScore = true)
        {
            if (!wired)
            {
                wired = true;
                continueButton.onClick.AddListener(HandleContinue);
            }
            SoundEffects.SetStatusChanging(this,false);
            if (resultAnimation != null) StopCoroutine(resultAnimation);
            onContinue = continued;
            scoreText.gameObject.SetActive(showScore);
            if (showScore) scoreText.text = string.Format(catalog.scoreFormat, ScoreMath.Percent(report.Score));
            continueLabel.text = catalog.continueLabel;
            continueButton.gameObject.SetActive(false);
            gameObject.SetActive(true);

            visibleBars.Clear();
            for (int i = 0; i < bars.Length; i++)
            {
                var meter = HudMeters.MeterOf(bars[i].Stat);
                bool changed = balance.Display(meter, report.Before[meter]) != balance.Display(meter, report.After[meter]);
                bars[i].gameObject.SetActive(changed);
                if (!changed) continue;
                visibleBars.Add(bars[i]);
                bars[i].Configure(hudConfig, bars[i].Stat, balance.lowLimit, balance.highLimit);
                bars[i].SetDisplayName(HudMeters.NameOf(balance, meter));
                bars[i].SetInstant(balance.Display(meter, report.Before[meter]));
            }
            studyMin = balance.studyMin; studyMax = balance.studyMax;
            studyChanged = balance.Display(Meter.Study,report.Before.study) != balance.Display(Meter.Study,report.After.study);
            if (studyChanged)
            {
                EnsureStudyBar();
                studyAnimation.Snap(balance.Display(Meter.Study,report.Before.study));
                RenderStudy();
            }
            if(studyRow!=null)studyRow.gameObject.SetActive(studyChanged);
            int count = visibleBars.Count + (studyChanged ? 1 : 0);
            int index = 0;
            foreach(var bar in visibleBars) Position((RectTransform)bar.transform,index++,count);
            if(studyChanged)Position(studyRow,index,count);
            if(count==0)
            {
                scoreText.gameObject.SetActive(true);
                scoreText.text="Nenhum status foi alterado.";
            }
            foreach (var delta in deltaTexts)
                if (delta != null) delta.text = string.Empty;
            resultAnimation = StartCoroutine(Animate(report, balance));
        }

        private IEnumerator Animate(MinigameReport report, BalanceRules balance)
        {
            yield return new WaitForSecondsRealtime(animationDelay);
            foreach (var bar in visibleBars)
            {
                var meter = HudMeters.MeterOf(bar.Stat);
                bar.AnimateTo(balance.Display(meter, report.After[meter]), Mathf.Max(0.1f, animationDuration));
            }
            if(studyChanged)
            {
                studyAnimation.Duration=Mathf.Max(.1f,animationDuration);
                studyAnimation.SetTarget(balance.Display(Meter.Study,report.After.study));
            }
            SoundEffects.SetStatusChanging(this,visibleBars.Count>0 || studyChanged);
            // Only visible, affected meters participate in the animation.
            yield return new WaitUntil(() =>
            {
                if(studyChanged && studyAnimation.IsAnimating)return false;
                foreach (var bar in visibleBars)
                    if (bar.IsAnimating) return false;
                return true;
            });
            SoundEffects.SetStatusChanging(this,false);
            resultAnimation = null;
            continueButton.gameObject.SetActive(true);
        }

        private void Position(RectTransform rect,int index,int count)
        {
            rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
            rect.pivot=new Vector2(.5f,.5f);
            rect.anchoredPosition=barsCenter+Vector2.up*((count-1)*.5f-index)*barSpacing;
        }
        private void EnsureStudyBar()
        {
            if(studyRow!=null)return;
            studyRow=new GameObject("ResultBarStudy",typeof(RectTransform)).GetComponent<RectTransform>();
            studyRow.SetParent(transform,false);studyRow.sizeDelta=new Vector2(520,140);
            var track=StudyImage("Track",new Vector2(.29f,.35f),new Vector2(.94f,.65f));
            track.color=new Color(.22f,.20f,.12f,1);
            studyFill=new GameObject("Segments",typeof(RectTransform),typeof(SegmentedBarFill)).GetComponent<SegmentedBarFill>();
            var fillRect=(RectTransform)studyFill.transform;fillRect.SetParent(track.transform,false);
            fillRect.anchorMin=Vector2.zero;fillRect.anchorMax=Vector2.one;fillRect.offsetMin=fillRect.offsetMax=Vector2.zero;
            studyFill.BuildCells();studyFill.Configure(new Rect(0,0,1,1),new Color(1,.85f,.2f));
            var icon=StudyImage("Icon",new Vector2(.03f,.12f),new Vector2(.26f,.9f));
            icon.sprite=studyIcon;icon.preserveAspect=true;icon.enabled=studyIcon!=null;
            var label=Instantiate(scoreText,studyRow,false);label.name="StudyLabel";label.gameObject.SetActive(true);
            label.text="ESTUDO";label.fontSize=24;label.enableAutoSizing=false;label.raycastTarget=false;
            var rt=label.rectTransform;rt.anchorMin=new Vector2(.29f,.70f);rt.anchorMax=new Vector2(.94f,1);
            rt.offsetMin=rt.offsetMax=Vector2.zero;
            studyAnimation=new BarFillAnimation(animationDuration,true);
        }
        private Image StudyImage(string name,Vector2 min,Vector2 max)
        {
            var image=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(studyRow,false);image.raycastTarget=false;
            image.rectTransform.anchorMin=min;image.rectTransform.anchorMax=max;
            image.rectTransform.offsetMin=image.rectTransform.offsetMax=Vector2.zero;
            return image;
        }
        private void Update()
        {
            if(!studyChanged||studyAnimation==null)return;
            if(studyAnimation.Tick(Time.unscaledDeltaTime))RenderStudy();
            else if(studyAnimation.IsAnimating)RenderStudy();
        }
        private void RenderStudy()
        {
            studyFill.SetAmount(Mathf.InverseLerp(studyMin,studyMax,studyAnimation.Current));
        }

        private void OnDisable()
        {
            SoundEffects.SetStatusChanging(this,false);
            if (resultAnimation != null) StopCoroutine(resultAnimation);
            resultAnimation = null;
        }

        private void HandleContinue()
        {
            var next = onContinue;
            onContinue = null;
            next?.Invoke();
        }
    }
}
