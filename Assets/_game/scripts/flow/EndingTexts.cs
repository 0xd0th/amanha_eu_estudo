using System;
using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.Flow
{
    [Serializable]
    public class Ending
    {
        public string title;
        [TextArea] public string body;
        public ArtRef background;
    }

    // Labels of the match summary. {0}, {1} are the numbers.
    [Serializable]
    public class SummaryTexts
    {
        public string header;
        public string lessons;
        public string quiz;
        public string study;
        public string workouts;
        public string social;
        public string sleep;
        public string combos;
        public string meters;
        public string extras;
        public string route;
        [Tooltip("{0} = day, {1} = choices.")]
        public string routeDay;
    }

    // The two endings of the exam (mechanics v0.1, section 1).
    [CreateAssetMenu(fileName = "ending_texts", menuName = "Amanhã eu estudo/Ending Texts")]
    public class EndingTexts : ScriptableObject
    {
        public Ending victory = new Ending();
        public Ending defeat = new Ending();
        public SummaryTexts summary = new SummaryTexts();
        public string playAgain;
        public string backToMenu;

        public Ending For(BattleOutcome outcome) => EndingSelector.Select(outcome, victory, defeat);
    }

    public static class EndingSelector
    {
        // Only a victory leads to the approval ending.
        public static Ending Select(BattleOutcome outcome, Ending victory, Ending defeat)
        {
            return outcome == BattleOutcome.Victory ? victory : defeat;
        }
    }
}
