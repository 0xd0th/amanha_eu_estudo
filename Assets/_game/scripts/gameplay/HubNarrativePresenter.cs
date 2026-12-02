using System.Collections;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    public sealed class HubNarrativePresenter : MonoBehaviour
    {
        private GameFlowController flow;
        private Coroutine sequence;
        private bool ownsLock, done;
        public void Bind(GameFlowController value) { flow = value; }
        public void Schedule()
        {
            if (sequence == null && flow != null && flow.HasSession && flow.Manager.Match != null
                && flow.Manager.Match.phase == MatchPhase.Playing)
                sequence = StartCoroutine(Run());
        }
        private IEnumerator Run()
        {
            yield return null;
            while (flow.HasSession && flow.IsBlocked) yield return null;
            // Do not open/close an empty presentation: its end event resets the hub page.
            if (!flow.HasSession || !HasPendingContent() || !flow.TryBeginPresentation())
            { sequence = null; yield break; }
            ownsLock = true;
            var panel = flow.Narrative;
            var state = flow.Manager.Match;
            var tutorial = Resources.Load<TutorialDefinition>("opening_tutorial");
            if (tutorial != null)
            {
                foreach (var section in tutorial.sections ?? new TutorialSection[0])
                {
                    if (!TutorialPolicy.ShouldShow(state.day,state.stage,flow.Presentation,section)) continue;
                    var pages = section.pages ?? new ContextualTutorialPage[0];
                    for (int i = 0; i < pages.Length; i++)
                    {
                        var page = pages[i]; if (page == null) continue;
                        panel.Show(flow.FormatNarrative(page.title),flow.FormatNarrative(page.text),page.illustration);
                        done = false;
                        panel.AddButton(i == pages.Length-1 ? tutorial.finishLabel : tutorial.nextLabel, () => done = true);
                        yield return new WaitUntil(() => done);
                    }
                    flow.Presentation.CompleteTutorial(section.id);
                    flow.CapturePresentation();
                }
            }
            var current = flow.Manager.CurrentEvent;
            if (current != null && !string.IsNullOrWhiteSpace(current.context) && !flow.Presentation.HasContext(current.id))
            {
                SoundEffects.Play("event");
                panel.Show("antes de escolher", flow.FormatNarrative(current.context));
                done = false;
                panel.AddButton("ver opções", () => done = true);
                yield return new WaitUntil(() => done);
                flow.Presentation.CompleteContext(current.id);
                flow.CapturePresentation();
            }
            panel.Hide(); Release(); sequence = null;
        }
        private bool HasPendingContent()
        {
            var state = flow.Manager.Match;
            if (state == null || state.phase != MatchPhase.Playing) return false;
            var current = flow.Manager.CurrentEvent;
            if (current != null && !string.IsNullOrWhiteSpace(current.context)
                && !flow.Presentation.HasContext(current.id)) return true;
            var tutorial = Resources.Load<TutorialDefinition>("opening_tutorial");
            if (tutorial != null)
                foreach (var section in tutorial.sections ?? new TutorialSection[0])
                    if (section != null && TutorialPolicy.ShouldShow(state.day, state.stage, flow.Presentation, section))
                        return true;
            return false;
        }
        private void Release() { if (ownsLock && flow != null) { ownsLock = false; flow.EndPresentation(); } }
        private void OnDestroy() { if (ownsLock && flow != null) { flow.Narrative.Hide(); Release(); } }
    }
}
