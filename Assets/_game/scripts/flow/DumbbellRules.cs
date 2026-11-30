namespace AmanhaEuEstudo.Flow
{
    // The marker goes up and down, faster after each hit. One hit for each pass through the zone.
    public sealed class DumbbellRules : GymExerciseRules
    {
        private readonly DumbbellSettings settings;
        private int hits;
        private float speed;
        private float direction = 1f;
        private bool alreadyHit;

        public DumbbellRules(DumbbellSettings settings, float duration) : base(duration)
        {
            this.settings = settings;
            speed = settings.startSpeed;
            ZoneMin = Clamp01(settings.zoneCenter - settings.zoneSize * 0.5f);
            ZoneMax = Clamp01(settings.zoneCenter + settings.zoneSize * 0.5f);
        }

        public float Speed => speed;
        public override int Progress => hits;
        public override int Target => settings.hits;
        public override int MistakeLimit => settings.allowedMisses;

        protected override void Step(float deltaTime, GymInput input)
        {
            // The key answers to what is on screen: the position before this frame moves it.
            bool inside = Level >= ZoneMin && Level <= ZoneMax;
            if (!inside) alreadyHit = false;
            if (input.holdPressed)
            {
                if (!inside) Mistakes++;
                else if (!alreadyHit)
                {
                    alreadyHit = true;
                    hits++;
                    speed += settings.speedPerHit;
                }
            }

            float next = Level + direction * speed * deltaTime;
            if (next >= 1f)
            {
                next = 2f - next;
                direction = -1f;
            }
            else if (next <= 0f)
            {
                next = -next;
                direction = 1f;
            }
            Level = Clamp01(next);
        }
    }
}
