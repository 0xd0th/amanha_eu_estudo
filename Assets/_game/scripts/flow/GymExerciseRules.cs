using System;

namespace AmanhaEuEstudo.Flow
{
    // The keys of one frame.
    public struct GymInput
    {
        public bool holdHeld;
        public bool holdPressed;
        public bool leftPressed;
        public bool rightPressed;
    }

    // One exercise, without any screen: a bar from 0 to 1, a zone on it, a target and a time limit.
    // Reaching the target completes the workout; the time running out does not.
    public abstract class GymExerciseRules
    {
        protected GymExerciseRules(float duration)
        {
            TimeLeft = duration;
        }

        public float TimeLeft { get; private set; }
        public float Level { get; protected set; }
        public float ZoneMin { get; protected set; }
        public float ZoneMax { get; protected set; }
        public int Mistakes { get; protected set; }
        public bool Finished { get; private set; }
        public bool Completed { get; private set; }

        public abstract int Progress { get; }
        public abstract int Target { get; }
        // Second number of the instruction (allowed mistakes, when the exercise has a limit).
        public virtual int MistakeLimit => 0;

        public float Score => Target > 0 ? Math.Min(1f, Progress / (float)Target) : 0f;

        // A frame without time (paused game) ignores the keys too.
        public void Tick(float deltaTime, GymInput input)
        {
            if (Finished || deltaTime <= 0f) return;
            Step(Math.Min(deltaTime, TimeLeft), input);
            TimeLeft = Math.Max(0f, TimeLeft - deltaTime);

            if (Progress >= Target) Completed = true;
            Finished = Completed || TimeLeft <= 0f || (MistakeLimit > 0 && Mistakes >= MistakeLimit);
        }

        protected abstract void Step(float deltaTime, GymInput input);

        protected static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
