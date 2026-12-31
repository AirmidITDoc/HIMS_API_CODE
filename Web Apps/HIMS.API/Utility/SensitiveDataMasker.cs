using System.Text.RegularExpressions;

namespace HIMS.API.Utility
{
    public static class SensitiveDataMasker
    {
        private static readonly Regex Aadhaar = new(
            @"(?<!\d)\d{4}[\s-]?\d{4}[\s-]?\d{4}(?!\d)",
            RegexOptions.Compiled);
        private static readonly Regex Mobile = new(
            @"(?<!\d)(?:\+?91[\s-]?)?[6-9]\d{9}(?!\d)",
            RegexOptions.Compiled);
        private static readonly Regex Pan = new(
            @"\b[A-Z]{5}\d{4}[A-Z]\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string Mask(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            var masked = Aadhaar.Replace(value, match =>
                MaskIdentifier(match.Value, 4));
            masked = Pan.Replace(masked, match => MaskIdentifier(match.Value, 3));
            return Mobile.Replace(masked, match => MaskIdentifier(match.Value, 2));
        }

        public static string MaskUhid(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;
            var characters = value.Where(char.IsLetterOrDigit).ToArray();
            if (characters.Length <= 4)
                return new string('*', characters.Length);
            return new string('*', characters.Length - 4) +
                   new string(characters[^4..]);
        }

        public static string MaskName(string? value)
        {
            var words = (value ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return string.Empty;
            return string.Join(' ', words.Select(word =>
            {
                var letters = word.Where(char.IsLetter).ToArray();
                if (letters.Length == 0) return word;
                return letters[0] + new string('*', Math.Max(1, letters.Length - 1));
            }));
        }

        private static string MaskIdentifier(string value, int trailing)
        {
            var visible = value.Where(char.IsLetterOrDigit).TakeLast(trailing).ToArray();
            return new string('X', value.Count(char.IsLetterOrDigit) - visible.Length) +
                   new string(visible);
        }
    }
}
