using System;
using AmanhaEuEstudo.Core;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public class ContextualTutorialPage
    {
        public string title;
        [TextArea(3, 8)] public string text;
        public Sprite illustration;
    }
    [Serializable]
    public class TutorialSection
    {
        public string id;
        public int day = 1;
        public DayStage stage;
        public ContextualTutorialPage[] pages = new ContextualTutorialPage[0];
    }
    [CreateAssetMenu(fileName = "opening_tutorial", menuName = "Amanhã eu estudo/Tutorial contextual")]
    public class TutorialDefinition : ScriptableObject
    {
        public TutorialSection[] sections = new TutorialSection[0];
        public string nextLabel = "continuar";
        public string finishLabel = "entendi";
        public Font font;
    }
    public static class TutorialPolicy
    {
        public static bool ShouldShow(int day, DayStage stage, PresentationProgress progress, TutorialSection section)
            => section != null && !string.IsNullOrWhiteSpace(section.id) && section.day == day
                && section.stage == stage && progress != null && !progress.HasTutorial(section.id);
    }
}
