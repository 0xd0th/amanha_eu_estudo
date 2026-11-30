using System;
namespace AmanhaEuEstudo.Flow
{
    // Shared by the three current pressure exercises; each prefab supplies its own parameters/state.
    public sealed class GymPressureRules
    {
        private readonly float gain,decay;
        private readonly bool failsInRed;
        private readonly RedZoneRule red;
        public float Remaining {get;private set;}
        public float Level {get;private set;}
        public bool Failed=>red.Failed;
        public bool IsOver {get;private set;}
        public bool Completed => IsOver&&WorkoutRule.IsCompleted(failsInRed,red.Armed,red.Failed);
        public GymPressureRules(float duration,float pressGain,float decayPerSecond,bool failInRed,float threshold)
        {
            Remaining=Math.Max(0,duration);gain=Math.Max(0,pressGain);decay=Math.Max(0,decayPerSecond);
            failsInRed=failInRed;red=new RedZoneRule(threshold);IsOver=Remaining<=0;
        }
        public void Tick(float delta,bool pressed)
        {
            if(IsOver||delta<=0)return;
            Remaining=Math.Max(0,Remaining-delta);
            Level=Math.Min(1,Math.Max(0,Level+(pressed?gain:-decay*delta)));
            if(failsInRed&&red.Update(Level)){IsOver=true;return;}
            if(Remaining<=0)IsOver=true;
        }
        public void Finish(){IsOver=true;}
    }
}
