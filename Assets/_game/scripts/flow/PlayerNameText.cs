using System.Text;

namespace AmanhaEuEstudo.Flow
{
    // Player name cleanup and the [JOGADOR] token used by game texts.
    public static class PlayerNameText
    {
        public const string Token = "[JOGADOR]";

        // True when something is left after the cleanup: spaces alone are not a name.
        public static bool IsFilled(string raw)
        {
            return Sanitize(raw, string.Empty, 0).Length > 0;
        }

        // Trims, drops control characters and rich text brackets, limits the length (<= 0: no limit).
        // An empty result becomes the fallback.
        public static string Sanitize(string raw, string fallback, int maxLength)
        {
            var clean = new StringBuilder();
            if (raw != null)
            {
                foreach (char c in raw)
                {
                    if (char.IsControl(c) || c == '<' || c == '>' || c == '​') continue;
                    clean.Append(c);
                }
            }

            string result = clean.ToString().Trim();
            if (maxLength > 0 && result.Length > maxLength) result = result.Substring(0, maxLength).TrimEnd();
            return result.Length > 0 ? result : fallback ?? string.Empty;
        }

        public static string Apply(string text, string playerName)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace(Token, playerName ?? string.Empty);
        }
    }
}
