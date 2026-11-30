namespace AmanhaEuEstudo.Flow
{
    // A repetition goes up to the top zone and back to the bottom zone. Hitting the very top spoils it.
    public sealed class PullerRules : GymExerciseRules
    {
        private readonly PullerSettings settings;
        private int repetitions;
        private bool spoiled;

        public PullerRules(PullerSettings settings, float duration) : base(duration)
        {
            this.settings = settings;
            AimUp();
        }

        // True while the next goal is the top zone.
        public bool Rising { get; private set; }
        public override int Progress => repetitions;
        public override int Target => settings.repetitions;

        protected override void Step(float deltaTime, GymInput input)
        {
            Level = Clamp01(Level + (input.holdHeld ? settings.riseSpeed : -settings.fallSpeed) * deltaTime);

            if (Level >= 1f && !spoiled)
            {
                spoiled = true;
                Mistakes++;
            }
            if (Rising)
            {
                if (Level >= settings.topZone) AimDown();
            }
            else if (Level <= settings.bottomZone)
            {
                if (!spoiled) repetitions++;
                spoiled = false;
                AimUp();
            }
        }

        private void AimUp()
        {
            Rising = true;
            ZoneMin = settings.topZone;
            ZoneMax = 1f;
        }

        private void AimDown()
        {
            Rising = false;
            ZoneMin = 0f;
            ZoneMax = settings.bottomZone;
        }
    }
}
