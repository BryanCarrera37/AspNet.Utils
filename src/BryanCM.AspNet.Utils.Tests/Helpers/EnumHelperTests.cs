using BryanCM.AspNet.Utils.Helpers;

namespace BryanCM.AspNet.Utils.Tests.Helpers
{
    public class EnumHelperTests
    {
        [Theory]
        [InlineData([SampleValues.Foo, "foo"])]
        [InlineData([SampleValues.Foo, "Foo"])]
        [InlineData([SampleValues.Foo, "FOO"])]
        [InlineData([SampleValues.Bar, "bar"])]
        [InlineData([SampleValues.Bar, "Bar"])]
        [InlineData([SampleValues.Bar, "BAR"])]
        public void GetFromString_ShouldReturnExactEnumValue_WhenProvidingTheString(SampleValues expected, string value)
        {
            Assert.Equal(expected, EnumHelper.GetFromString<SampleValues>(value));
        }

        [Fact]
        public void GetFromString_ShouldThrowArgumentException_WhenValueNotFound()
        {
            Assert.Throws<ArgumentException>(() => EnumHelper.GetFromString<SampleValues>("someValue"));
        }

        [Theory]
        [InlineData("foo")]
        [InlineData("Foo")]
        [InlineData("FOO")]
        [InlineData("bar")]
        [InlineData("BAR")]
        [InlineData("Bar")]
        public void IsInEnumNames_ShouldReturnTrue_WhenNameIsWithinTheEnum(string valueToVerify)
        {
            Assert.True(EnumHelper.IsInEnumNames<SampleValues>(valueToVerify));
        }

        [Fact]
        public void IsInEnumNames_ShouldReturnFalse_WhenNameIsNotWithinTheEnum()
        {
            Assert.False(EnumHelper.IsInEnumNames<SampleValues>("value"));
            Assert.False(EnumHelper.IsInEnumNames<SampleValues>("anotherValue"));
            Assert.False(EnumHelper.IsInEnumNames<SampleValues>("someValue"));
            Assert.False(EnumHelper.IsInEnumNames<SecondSampleValues>("foo"));
            Assert.False(EnumHelper.IsInEnumNames<SampleValues>("secondfoo"));
        }
    }

    public enum SampleValues
    {
        Foo,
        Bar
    }

    public enum SecondSampleValues
    {
        SecondFoo
    }
}
