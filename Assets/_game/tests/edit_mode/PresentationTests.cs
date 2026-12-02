using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using NUnit.Framework;
using UnityEngine;

namespace AmanhaEuEstudo.Tests
{
    public class PresentationTests
    {
        private static DialogueLine Line(string text) => new DialogueLine { speaker = "A", text = text };
        [TestCase(0)] [TestCase(1)]
        public void ResponsesConvergeAndCannotBeChosenTwice(int selected)
        {
            var data = new ConversationDefinition {
                lines = new[] { Line("abertura") },
                responses = new[] {
                    new ResponseDefinition { text="sim", lines=new[] {Line("ramo 0")} },
                    new ResponseDefinition { text="não", lines=new[] {Line("ramo 1")} }
                }, closing = new[] {Line("fechamento comum")} };
            var runner = new ConversationPlayback(data);
            Assert.IsFalse(runner.Choose(selected));
            Assert.AreEqual("abertura",runner.Current.text);
            runner.Advance(); Assert.IsTrue(runner.IsChoosing);
            Assert.IsFalse(runner.Advance()); Assert.IsFalse(runner.Choose(-1));
            Assert.IsTrue(runner.Choose(selected)); Assert.IsFalse(runner.Choose(1-selected));
            Assert.AreEqual("ramo "+selected,runner.Current.text);
            runner.Advance(); Assert.AreEqual("fechamento comum",runner.Current.text);
            runner.Advance(); Assert.IsTrue(runner.IsComplete);
        }
        [Test]
        public void EmptyBranchesAndMissingLinesDoNotHang()
        {
            var runner = new ConversationPlayback(new ConversationDefinition {
                lines = new DialogueLine[] {null,Line("")}, responses = new[] {new ResponseDefinition {text="ok"}},
                closing = new[] {Line("fim")} });
            Assert.IsTrue(runner.IsChoosing); runner.Choose(0);
            Assert.AreEqual("fim",runner.Current.text); runner.Advance(); Assert.IsTrue(runner.IsComplete);
            Assert.IsTrue(new ConversationPlayback(new ConversationDefinition()).IsComplete);
        }
        [Test]
        public void NoResponseStillPlaysCommonClosing()
        {
            var runner = new ConversationPlayback(new ConversationDefinition {closing=new[] {Line("fim")}});
            Assert.AreEqual("fim",runner.Current.text);runner.Advance();Assert.IsTrue(runner.IsComplete);
        }
        [Test]
        public void TutorialOnlyRunsAtItsOwnStageAndOnce()
        {
            var progress = new PresentationProgress();
            var section = new TutorialSection {id="primeira_tarde",day=1,stage=DayStage.Afternoon};
            Assert.IsFalse(TutorialPolicy.ShouldShow(1,DayStage.Morning,progress,section));
            Assert.IsFalse(TutorialPolicy.ShouldShow(2,DayStage.Afternoon,progress,section));
            Assert.IsTrue(TutorialPolicy.ShouldShow(1,DayStage.Afternoon,progress,section));
            progress.CompleteTutorial(section.id);progress.CompleteTutorial(section.id);
            Assert.IsFalse(TutorialPolicy.ShouldShow(1,DayStage.Afternoon,progress,section));
            Assert.AreEqual(1,progress.completedTutorials.Count);
        }
        [Test]
        public void SaveSnapshotKeepsNarrativeProgressWithoutSharedLists()
        {
            var progress=new PresentationProgress();progress.CompleteTutorial("intro");progress.CompleteConversation(1);progress.CompleteContext("d01_manha");
            var state=new MatchState();state.Reset(new BalanceRules());
            var session=new MatchSession();session.Begin();session.Capture("A","catalog",state,progress);
            progress.CompleteConversation(2);progress.CompleteContext("d01_tarde");
            var snapshot=session.GetSnapshot();Assert.IsFalse(snapshot.presentation.HasConversation(2));
            Assert.IsFalse(snapshot.presentation.HasContext("d01_tarde"));
            snapshot.presentation.CompleteConversation(3);
            Assert.IsFalse(session.GetSnapshot().presentation.HasConversation(3));
            var json=MatchSaveSerializer.ToJson(snapshot);
            Assert.IsTrue(MatchSaveSerializer.TryParse(json,new BalanceRules(),out var loaded));
            Assert.IsTrue(loaded.presentation.HasContext("d01_manha"));
            Assert.IsTrue(loaded.presentation.HasTutorial("intro"));Assert.IsTrue(loaded.presentation.HasConversation(1));
            session.End(); Assert.IsNull(session.GetSnapshot());
        }
        [Test]
        public void OldFormatTwoSaveWithoutPresentationCanStillBeLoaded()
        {
            var state=new MatchState();state.Reset(new BalanceRules());
            var save=MatchSave.Capture("A","catalog",state);save.presentation=null;
            Assert.IsTrue(MatchSaveSerializer.TryParse(JsonUtility.ToJson(save),new BalanceRules(),out var loaded));
            Assert.IsFalse((loaded.presentation ?? new PresentationProgress()).HasTutorial("intro"));
        }
        [Test]
        public void ActiveCatalogCoversThePreparationCalendar()
        {
            var core = Resources.Load<CoreData>(CoreData.ResourceName);
            Assert.IsNotNull(core);
            Assert.IsTrue(core.IsComplete);
            CollectionAssert.IsEmpty(NarrativeReview.Review(core.catalog.data, core.balance.rules));
        }
        [TestCase(2)] [TestCase(5)]
        public void ReviewRejectsQuestionOptionCountsTheQuizCannotDisplay(int count)
        {
            var options = new string[count];
            for (int i = 0; i < count; i++) options[i] = "opção " + i;
            var catalog = new CatalogData {questions = new[] {
                new QuizQuestion {id="q", prompt="enunciado", options=options, correct=0} }};
            var errors = NarrativeReview.Review(catalog, new BalanceRules(), false);
            Assert.IsTrue(errors.Exists(error => error.Contains("alternativas incompletas")));
        }
        [Test]
        public void ReviewReportsMissingContentAndRejectsBadQuestion()
        {
            var catalog = new CatalogData {questions=new[] {new QuizQuestion {id="bad",prompt="x",options=new[]{"a","b"},correct=2}}};
            var review=NarrativeReview.Review(catalog,new BalanceRules());
            Assert.IsTrue(review.Exists(x=>x.Contains("Falta evento")));
            Assert.IsTrue(review.Exists(x=>x.Contains("índice")));
        }
    }
}
