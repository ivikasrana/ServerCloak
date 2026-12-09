using ServerCloakData;
using Xunit;

namespace ServerCloak.Tests
{
    public class ExtensionTests
    {
        [Theory]
        [InlineData("42", 42)]
        [InlineData("  7 ", 7)]
        [InlineData("abc", -1)]
        [InlineData(null, -1)]
        public void ToType_Int(object input, int expected)
        {
            Assert.Equal(expected, input.ToType(-1));
        }

        [Theory]
        [InlineData("true", true)]
        [InlineData("False", false)]
        public void ToType_Bool(string input, bool expected)
        {
            Assert.Equal(expected, input.ToType<bool>());
        }

        [Fact]
        public void ToTypeOrNull_InvalidValue_ReturnsNull()
        {
            Assert.Null("not a number".ToTypeOrNull<long>());
        }

        [Fact]
        public void ToTypeOrNull_ValidValue_ReturnsValue()
        {
            Assert.Equal(3389L, "3389".ToTypeOrNull<long>());
        }

        [Theory]
        [InlineData("RDP", "rdp", true)]
        [InlineData(" Smtp ", "smtp", true)]
        [InlineData(null, "", true)]
        [InlineData("ftp", "sftp", false)]
        public void Is_IgnoresCaseAndWhitespace(string a, string b, bool expected)
        {
            Assert.Equal(expected, a.Is(b));
        }

        [Fact]
        public void Is_CaseSensitive()
        {
            Assert.False("RDP".Is("rdp", ignoreCase: false));
        }

        [Fact]
        public void NullIfEmpty_EmptyIfNull()
        {
            Assert.Null("".NullIfEmpty());
            Assert.Equal("x", "x".NullIfEmpty());
            Assert.Equal("", ((string)null).EmptyIfNull());
        }

        [Fact]
        public void SplitTrim_RemovesEmptyEntries()
        {
            Assert.Equal(new[] { "10.0.0.1", "10.0.0.2" }, "10.0.0.1,,10.0.0.2,".SplitTrim(','));
            Assert.Equal(new[] { "a", "b" }, "a||b||".SplitTrim("||"));
        }

        [Theory]
        [InlineData(null, "alt")]
        [InlineData("   ", "alt")]
        [InlineData("value", "value")]
        public void AltifEmpty(string input, string expected)
        {
            Assert.Equal(expected, input.AltifEmpty("alt"));
        }
    }
}
