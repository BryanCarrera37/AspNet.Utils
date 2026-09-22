using RE = System.Text.RegularExpressions;

namespace BryanCM.AspNet.Utils.Definitions
{
    /// <summary>
    /// Provides static readonly fields with predefined patterns and 200ms as the MatchTimeout.
    /// </summary>
    public static class RegexPatterns
    {
        /// <summary>
        /// Pattern for E-mail address evaluation.
        /// </summary>
        public static readonly RE.Regex EmailAddress = new(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RE.RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));

        /// <summary>
        /// Pattern for Pascal Case evaluation.
        /// </summary>
        public static readonly RE.Regex PascalCaseValue = new(
            @"^[A-Z][a-z0-9]*(?:[A-Z][a-z0-9]*)*$",
            RE.RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));

        /// <summary>
        /// Pattern for URL Addresses
        /// </summary>
        public static readonly RE.Regex Url = new(
            @"^https?:\/\/(?:www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$",
            RE.RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));
    }
}
