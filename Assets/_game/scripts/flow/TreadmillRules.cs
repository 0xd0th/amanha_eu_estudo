using System;

namespace AmanhaEuEstudo.Flow
{
    // Each step of the other foot adds speed, the same foot twice stumbles, and the speed always drops.
    // The time spent inside the moving zone is the progress.
    public sealed class TreadmillRules : GymExerciseRules
    {
        private readonly TreadmillSettings settings;
        private float timeInZone;
        private float elapsed;
        private float center;
        private int lastFoot;

        public TreadmillRules(TreadmillSettings settings, float duration) : base(duration)
        {
            this.settings = settings;
            Level = settings.startSpeed;
            center = CenterAt(0);
            PlaceZone();
        }

        // The small tolerance keeps the sum of many frames from missing the last second.
        public override int Progress => (int)(timeInZone + 0.001f);
        public override int Target => (int)Math.Ceiling(settings.secondsInZone);

        protected override void Step(float deltaTime, GymInput input)
        {
            elapsed += deltaTime;
            float wanted = CenterAt((int)(elapsed / settings.secondsPerZone));
            float move = settings.zoneSpeed * deltaTime;
            center += Math.Max(-move, Math.Min(move, wanted - center));
            PlaceZone();

            Level = Clamp01(Level - settings.decay * deltaTime);
            if (input.leftPressed) Foot(1);
            if (input.rightPressed) Foot(2);

            if (Level >= ZoneMin && Level <= ZoneMax) timeInZone += deltaTime;
        }

        private void Foot(int foot)
        {
            if (foot == lastFoot)
            {
                Mistakes++;
                Level = Clamp01(Level - settings.stumbleLoss);
            }
            else Level = Clamp01(Level + settings.stepGain);
            lastFoot = foot;
        }

        private float CenterAt(int index)
        {
            var centers = settings.zoneCenters;
            return centers != null && centers.Length > 0 ? centers[index % centers.Length] : 0.5f;
        }

        private void PlaceZone()
        {
            ZoneMin = Clamp01(center - settings.zoneSize * 0.5f);
            ZoneMax = Clamp01(center + settings.zoneSize * 0.5f);
        }
    }
}
