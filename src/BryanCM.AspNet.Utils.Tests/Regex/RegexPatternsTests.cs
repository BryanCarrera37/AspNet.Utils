using BryanCM.AspNet.Utils.Regex;

namespace BryanCM.AspNet.Utils.Tests.Regex
{
    public class RegexPatternsTests
    {
        [Fact]
        public void EmailAddress_ShouldMatch_WhenValidEmailIsEvaluated()
        {
            Assert.Matches(RegexPatterns.EmailAddress, "john.doe@example.com");
            Assert.Matches(RegexPatterns.EmailAddress, "another-one@example.com");
            Assert.Matches(RegexPatterns.EmailAddress, "valid.email_07@domain.com");
            Assert.Matches(RegexPatterns.EmailAddress, "another-valid@domain.com.do");
        }

        [Fact]
        public void EmailAddress_ShouldNotMatch_WhenInvalidEmailIsEvaluated()
        {
            Assert.DoesNotMatch(RegexPatterns.EmailAddress, "invalid-one");
            Assert.DoesNotMatch(RegexPatterns.EmailAddress, "anotherone@.com");
            Assert.DoesNotMatch(RegexPatterns.EmailAddress, "some-email@");
        }
        
        [Fact]
        public void PascalCaseValue_ShouldEvaluateTheValueAndDeterminesIfMatches()
        {
            Assert.Matches(RegexPatterns.PascalCaseValue, "PascalCase");
            Assert.Matches(RegexPatterns.PascalCaseValue, "ModeA");
            Assert.Matches(RegexPatterns.PascalCaseValue, "CreateAMode");
            Assert.Matches(RegexPatterns.PascalCaseValue, "IOLib");
            Assert.Matches(RegexPatterns.PascalCaseValue, "Something");
            Assert.DoesNotMatch(RegexPatterns.PascalCaseValue, "camelCase");
            Assert.DoesNotMatch(RegexPatterns.PascalCaseValue, "kebab-case");
            Assert.DoesNotMatch(RegexPatterns.PascalCaseValue, "snake_case");
        }
    }
}
