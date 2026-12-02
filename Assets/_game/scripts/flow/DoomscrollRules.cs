using System;

namespace AmanhaEuEstudo.Flow
{
    public enum DoomscrollEvent
    {
        None,
        SymbolShown,
        Hit,
        Miss,
        Lost,
        Finished,
    }

    // Storyboard frames 53-54: press the key while the symbol is on screen; too many misses in a row lose.
    // A press without a symbol counts as a miss. Score = hits / symbols shown, 0 when lost.
    public sealed class DoomscrollRules
    {
        private readonly float duration;
        private readonly float minGap;
        private readonly float maxGap;
        private readonly float window;
        private readonly int maxConsecutiveMisses;
        private readonly Func<float> random01;

        private float elapsed;
        private float gapLeft;
        private float windowLeft;

        public bool SymbolVisible { get; private set; }
        public bool IsOver { get; private set; }
        public bool Lost { get; private set; }
        public int Hits { get; private set; }
        // Symbols already resolved (hit or expired).
        public int Symbols { get; private set; }
        public int ConsecutiveMisses { get; private set; }
        public float TimeLeft => Math.Max(0f, duration - elapsed);
        public float Score => Lost ? 0f : ScoreMath.Ratio(Hits, Symbols);

        public DoomscrollRules(float duration, float minGap, float maxGap, float window, int maxConsecutiveMisses,
            Func<float> random01)
        {
            this.duration = duration;
            this.minGap = minGap;
            this.maxGap = Math.Max(minGap, maxGap);
            this.window = window;
            this.maxConsecutiveMisses = Math.Max(1, maxConsecutiveMisses);
            this.random01 = random01 ?? throw new ArgumentNullException(nameof(random01));
            gapLeft = NextGap();
        }

        public DoomscrollEvent Tick(float delta)
        {
            if (IsOver) return DoomscrollEvent.None;
            elapsed += delta;
            var result = DoomscrollEvent.None;

            if (SymbolVisible)
            {
                windowLeft -= delta;
                if (windowLeft <= 0f)
                {
                    HideSymbol();
                    result = RegisterMiss();
                }
            }
            else
            {
                gapLeft -= delta;
                // Only symbols that fit entirely before the end are shown.
                if (gapLeft <= 0f && elapsed + window <= duration)
                {
                    SymbolVisible = true;
                    windowLeft = window;
                    result = DoomscrollEvent.SymbolShown;
                }
            }

            if (!IsOver && elapsed >= duration && !SymbolVisible)
            {
                IsOver = true;
                return DoomscrollEvent.Finished;
            }
            return result;
        }

        public DoomscrollEvent Press()
        {
            if (IsOver) return DoomscrollEvent.None;
            if (!SymbolVisible) return RegisterMiss();
            HideSymbol();
            Hits++;
            ConsecutiveMisses = 0;
            return DoomscrollEvent.Hit;
        }

        private void HideSymbol()
        {
            SymbolVisible = false;
            Symbols++;
            gapLeft = NextGap();
        }

        private DoomscrollEvent RegisterMiss()
        {
            ConsecutiveMisses++;
            if (ConsecutiveMisses < maxConsecutiveMisses) return DoomscrollEvent.Miss;
            Lost = true;
            IsOver = true;
            SymbolVisible = false;
            return DoomscrollEvent.Lost;
        }

        private float NextGap()
        {
            return minGap + (maxGap - minGap) * ScoreMath.Clamp(random01());
        }
    }
}
