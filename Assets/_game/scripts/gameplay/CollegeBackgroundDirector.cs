using System;
using UnityEngine;
using UnityEngine.UI;
namespace AmanhaEuEstudo.Gameplay
{
    public enum CollegePresentationPhase { Arrival, Dialogue, Activity }
    public enum CollegeBackground { Entrance, Campus }
    [Serializable] public sealed class CollegeEventBackgrounds
    {
        public string eventId;
        public CollegeBackground arrival=CollegeBackground.Entrance;
        public CollegeBackground dialogue=CollegeBackground.Campus;
        public CollegeBackground activity=CollegeBackground.Campus;
    }
    [ExecuteAlways]
    public sealed class CollegeBackgroundDirector : MonoBehaviour
    {
        [SerializeField] private Image entrance;
        [SerializeField] private Image campus;
        [SerializeField] private CollegeInteractionDefinition definition;
        [SerializeField] private CollegeBackground preview;
        public void Apply(string eventId, CollegePresentationPhase phase)
        {
            var selected=phase==CollegePresentationPhase.Arrival?CollegeBackground.Entrance:CollegeBackground.Campus;
            foreach(var route in definition!=null?definition.backgroundsByEvent??Array.Empty<CollegeEventBackgrounds>():Array.Empty<CollegeEventBackgrounds>())
                if(route!=null&&route.eventId==eventId)
                {selected=phase==CollegePresentationPhase.Arrival?route.arrival:phase==CollegePresentationPhase.Dialogue?route.dialogue:route.activity;break;}
            Show(selected);
        }
        private void OnEnable(){Show(preview);}
        private void OnValidate(){if(!Application.isPlaying)Show(preview);}
        private void Show(CollegeBackground selected)
        {
            if(entrance!=null)entrance.gameObject.SetActive(selected==CollegeBackground.Entrance);
            if(campus!=null)campus.gameObject.SetActive(selected==CollegeBackground.Campus);
        }
    }
}
