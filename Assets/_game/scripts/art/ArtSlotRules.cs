using System.Collections.Generic;

namespace AmanhaEuEstudo.Art
{
    public enum ArtSource
    {
        Sprite = 0,
        Legacy = 1,
        Placeholder = 2,
    }

    // Pure decisions of the art slots.
    public static class ArtSlotRules
    {
        public static ArtSource Choose(bool hasSprite, bool hasLegacy, bool showLegacyWhenEmpty)
        {
            if (hasSprite) return ArtSource.Sprite;
            return showLegacyWhenEmpty && hasLegacy ? ArtSource.Legacy : ArtSource.Placeholder;
        }

        // Empty and repeated ids.
        public static List<string> IdProblems(IEnumerable<string> ids)
        {
            var problems = new List<string>();
            var seen = new HashSet<string>();
            int index = 0;
            foreach (string id in ids)
            {
                if (string.IsNullOrWhiteSpace(id)) problems.Add($"Slot #{index} has no id.");
                else if (!seen.Add(id)) problems.Add($"Duplicated slot id '{id}'.");
                index++;
            }
            return problems;
        }
    }
}
