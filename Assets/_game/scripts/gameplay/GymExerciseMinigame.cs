using AmanhaEuEstudo.Flow;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    // An independently instantiated exercise. Timing, input, score and failure never live on an overlay.
    public sealed class GymExerciseMinigame : MinigameBase
    {
        [SerializeField,Min(0)] private float pressGain=.1f;
        [SerializeField,Min(0)] private float decayPerSecond=.05f;
        [SerializeField] private bool failsInRed=true;
        [SerializeField,Range(0,1)] private float redThreshold=.25f;
        [SerializeField,Range(0,1)] private float targetThreshold=.65f;
        private GymPressureRules rules;
        private Slider slider;
        private TMP_Text timeText,scoreText;
        private bool playing,published;
        public bool CompletedWorkout => rules!=null&&rules.Completed;
        public float RedThreshold=>redThreshold;
        public float TargetThreshold=>targetThreshold;
        public void Bind(Slider slider,TMP_Text timeText,TMP_Text scoreText)
        {this.slider=slider;this.timeText=timeText;this.scoreText=scoreText;}
        public override void IniciarMinigame()
        {
            rules=new GymPressureRules(TempoDuracao,pressGain,decayPerSecond,failsInRed,redThreshold);
            published=false;playing=true;if(timeText!=null)timeText.gameObject.SetActive(true);
            if(scoreText!=null)scoreText.gameObject.SetActive(false);Render();
        }
        private void Update()
        {
            if(!playing||Time.timeScale<=0)return;
            Step(Time.deltaTime,Keyboard.current!=null&&Keyboard.current.spaceKey.wasPressedThisFrame);
        }
        public void Step(float deltaTime,bool pressed)
        {
            if(!playing)return;
            if (pressed) SoundEffects.Play("exercise");
            rules.Tick(deltaTime,pressed);
            Render();if(rules.IsOver)FinalizarMinigame();
        }
        private void Render()
        {
            if(slider!=null)slider.value=rules.Level;
            if(timeText!=null)timeText.text=$"Tempo: {Mathf.CeilToInt(rules.Remaining)}s";
        }
        public override void FinalizarMinigame()
        {
            if(!playing||published)return;playing=false;published=true;rules.Finish();
            float score=rules.Failed?0:rules.Level;
            SoundEffects.Play(CompletedWorkout ? "success" : "failure");
            if(scoreText!=null){scoreText.gameObject.SetActive(true);scoreText.text=$"Fim! Nota: {score*100:F0}%";}
            OnMinigameCompleted?.Invoke(new MinigameResult{NormalizedScore=score,Recompensa=Mathf.RoundToInt(score*10)});
        }
    }
}
