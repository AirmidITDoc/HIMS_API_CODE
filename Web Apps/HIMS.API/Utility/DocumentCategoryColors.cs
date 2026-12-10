namespace HIMS.API.Utility
{
    public static class DocumentCategoryColors
    {
        public const string Default = "#0f5f63";
        private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        {
            "#0f5f63", "#2563eb", "#7c3aed", "#d97706",
            "#dc2626", "#059669", "#64748b", "#0891b2"
        };

        public static string Normalize(string? color) =>
            !string.IsNullOrWhiteSpace(color) && Allowed.Contains(color.Trim())
                ? color.Trim().ToLowerInvariant()
                : Default;
    }
}
