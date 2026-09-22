using System.Text.RegularExpressions;

namespace BryanCM.AspNet.Utils.Definitions
{
    public static class RegexPatterns
    {
        public static readonly Regex EmailAddress = new(
            @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));

        public static readonly Regex PascalCaseValue = new(
            @"^[A-Z][a-z0-9]*(?:[A-Z]+[a-z0-9]*)*$",
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));

        public static readonly Regex Url = new(
            @"^https?:\/\/(?:www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)$",
            RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(200));
    }
}
