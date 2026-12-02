using System.Collections.Generic;
using System.Linq;
using AmanhaEuEstudo.Core;
using NUnit.Framework;

namespace AmanhaEuEstudo.Tests
{
    public class RepetitionRuleTests
    {
        private static DecisionRecord Step(DayStage stage, string tag) => new DecisionRecord { stage=stage, tags=new[]{tag} };
        [Test]
        public void IntensityScalesEventBonusComboAndRepetitionBeforeRecording()
        {
            var balance=new BalanceRules { consequenceMultiplier=2.5f,
                repetitionRules=new[]{new RepetitionRule {id="repeat",tag="sair",stage=DayStage.Night,threshold=2,effect=new EffectVector(0,-2,-2,0)}} };
            var catalog=new CatalogData {combos=new[]{new ComboRule {id="combo",afternoonTag="estudo",nightTag="sair",effect=new EffectVector(0,-3,0,-3)}}};
            var history=new[]{new DecisionRecord {day=0,stage=DayStage.Night,tags=new[]{"sair"}},new DecisionRecord {day=1,stage=DayStage.Afternoon,tags=new[]{"estudo"}}};
            var choice=new AlternativeDefinition {id="activity",minigame=MinigameKind.Gym,tags=new[]{"sair"},effect=new EffectVector(-4,-4,0,3)};
            var parts=DecisionResolver.BuildParts(balance,catalog,history,1,DayStage.Night,choice,MinigameOutcome.Gym(true));
            Assert.AreEqual(4,parts.Length);
            Assert.AreEqual(new EffectVector(-10,-10,0,8),parts.Single(p=>p.source==EffectSource.Event).effect);
            Assert.AreEqual(new EffectVector(0,5,0,0),parts.Single(p=>p.source==EffectSource.Minigame).effect);
            Assert.AreEqual(new EffectVector(40,32,45,30),DecisionResolver.Resolve(balance,new EffectVector(50,50,50,30),parts).result);
            Assert.AreEqual(new EffectVector(-4,-4,0,3),choice.effect,"The authored base values must not be overwritten");
        }

        [Test]
        public void ThirdAfternoonTriggersPenaltyDespiteInterveningLessonsAndNights()
        {
            var rule = new RepetitionRule { id="repeat",tag="estudo",stage=DayStage.Afternoon,threshold=3,
                effect=new EffectVector(0,-4,-3,0) };
            var choice = new AlternativeDefinition { id="study", tags=new[]{"estudo"} };
            var history = new List<DecisionRecord> { Step(DayStage.Afternoon,"estudo"),Step(DayStage.Night,"sono") };
            Assert.IsFalse(rule.Applies(history,DayStage.Afternoon,choice));
            history.Add(Step(DayStage.Afternoon,"estudo"));history.Add(Step(DayStage.Morning,"aula"));
            var balance = new BalanceRules { repetitionRules=new[]{rule} };
            var parts = DecisionResolver.BuildParts(balance,new CatalogData(),history,3,DayStage.Afternoon,choice,MinigameOutcome.None);
            Assert.AreEqual(new EffectVector(0,-4,-3,0),parts.Single(p=>p.source==EffectSource.Repetition).effect);
            Assert.AreEqual(4,history.Count,"Preview must not change the history");
            Assert.IsFalse(rule.Applies(history,DayStage.Night,choice));
        }
        [Test]
        public void DifferentActivityInSamePeriodResetsTheStreak()
        {
            var rule = new RepetitionRule {tag="sono",stage=DayStage.Night,threshold=3};
            var history = new[]{Step(DayStage.Night,"sono"),Step(DayStage.Night,"sono"),Step(DayStage.Night,"social")};
            Assert.IsFalse(rule.Applies(history,DayStage.Night,new AlternativeDefinition {tags=new[]{"sono"}}));
        }
        [Test]
        public void ClonedHistoryKeepsTheStreakAndNoRuleMeansNoPenalty()
        {
            var balance = new BalanceRules();var state = new MatchState();state.Reset(balance);
            state.history.Add(Step(DayStage.Night,"sono"));state.history.Add(Step(DayStage.Night,"sono"));
            var choice = new AlternativeDefinition {tags=new[]{"sono"}};
            Assert.IsTrue(new RepetitionRule {tag="sono",stage=DayStage.Night}.Applies(state.Clone().history,DayStage.Night,choice));
            Assert.IsFalse(DecisionResolver.BuildParts(balance,new CatalogData(),state.history,3,DayStage.Night,choice,MinigameOutcome.None)
                .Any(p=>p.source==EffectSource.Repetition));
        }
    }
}
