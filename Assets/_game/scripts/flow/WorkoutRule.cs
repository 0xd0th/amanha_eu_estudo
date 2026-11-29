namespace AmanhaEuEstudo.Flow
{
    // Decisão G03 (pending confirmation with the author of the mechanics):
    // the workout is completed when it ends without falling into the red zone.
    public static class WorkoutRule
    {
        // The bar starts empty, inside the red zone: whoever never left it did not complete the workout.
        public static bool IsCompleted(bool hasRedZone, bool leftTheRed, bool failedInRed)
        {
            if (failedInRed) return false;
            return !hasRedZone || leftTheRed;
        }
    }
}
