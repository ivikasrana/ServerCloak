using System;
using System.Linq;
using System.Net;
using ServerCloakData.IPTools;
using Xunit;

namespace ServerCloak.Tests
{
    public class IPAddressRangeTests
    {
        [Theory]
        [InlineData("192.168.0.0/24", "192.168.0.0", "192.168.0.255")]
        [InlineData("192.168.0.77/24", "192.168.0.0", "192.168.0.255")]
        [InlineData("10.0.0.0/8", "10.0.0.0", "10.255.255.255")]
        [InlineData("172.16.5.9/32", "172.16.5.9", "172.16.5.9")]
        [InlineData("0.0.0.0/0", "0.0.0.0", "255.255.255.255")]
        [InlineData("fe80::/10", "fe80::", "febf:ffff:ffff:ffff:ffff:ffff:ffff:ffff")]
        public void Parse_Cidr(string input, string begin, string end)
        {
            var range = IPAddressRange.Parse(input);

            Assert.Equal(IPAddress.Parse(begin), range.Begin);
            Assert.Equal(IPAddress.Parse(end), range.End);
        }

        [Theory]
        [InlineData("127.0.0.1")]
        [InlineData("::1")]
        public void Parse_SingleAddress(string input)
        {
            var range = IPAddressRange.Parse(input);

            Assert.Equal(IPAddress.Parse(input), range.Begin);
            Assert.Equal(range.Begin, range.End);
        }

        [Theory]
        [InlineData("192.168.1.10-192.168.1.20")]
        [InlineData("192.168.1.10 - 192.168.1.20")]
        [InlineData("192.168.1.10–192.168.1.20")] // en dash
        public void Parse_BeginEndRange(string input)
        {
            var range = IPAddressRange.Parse(input);

            Assert.Equal(IPAddress.Parse("192.168.1.10"), range.Begin);
            Assert.Equal(IPAddress.Parse("192.168.1.20"), range.End);
        }

        [Fact]
        public void Parse_SubnetMask()
        {
            var range = IPAddressRange.Parse("192.168.10.33/255.255.255.0");

            Assert.Equal(IPAddress.Parse("192.168.10.0"), range.Begin);
            Assert.Equal(IPAddress.Parse("192.168.10.255"), range.End);
        }

        [Theory]
        [InlineData("not an ip")]
        [InlineData("192.168.0.0/33")]
        [InlineData("")]
        public void Parse_InvalidInput_Throws(string input)
        {
            Assert.ThrowsAny<Exception>(() => IPAddressRange.Parse(input));
        }

        [Fact]
        public void Parse_Null_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => IPAddressRange.Parse(null));
        }

        [Fact]
        public void TryParse_ReturnsFalseForInvalidInput()
        {
            Assert.False(IPAddressRange.TryParse("999.1.1.1/8", out var range));
            Assert.Null(range);
        }

        [Fact]
        public void TryParse_ReturnsTrueForValidInput()
        {
            Assert.True(IPAddressRange.TryParse("10.1.0.0/16", out var range));
            Assert.Equal(IPAddress.Parse("10.1.255.255"), range.End);
        }

        [Fact]
        public void Constructor_BeginAfterEnd_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new IPAddressRange(IPAddress.Parse("10.0.0.20"), IPAddress.Parse("10.0.0.10")));
        }

        [Fact]
        public void Constructor_MixedAddressFamilies_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                new IPAddressRange(IPAddress.Parse("10.0.0.1"), IPAddress.Parse("::1")));
        }

        [Fact]
        public void Constructor_BaseAddressAndMaskLength()
        {
            var range = new IPAddressRange(IPAddress.Parse("172.16.33.5"), 20);

            Assert.Equal(IPAddress.Parse("172.16.32.0"), range.Begin);
            Assert.Equal(IPAddress.Parse("172.16.47.255"), range.End);
        }

        [Theory]
        [InlineData("192.168.0.0/24", "192.168.0.0", true)]
        [InlineData("192.168.0.0/24", "192.168.0.128", true)]
        [InlineData("192.168.0.0/24", "192.168.0.255", true)]
        [InlineData("192.168.0.0/24", "192.168.1.0", false)]
        [InlineData("192.168.0.0/24", "192.167.255.255", false)]
        [InlineData("192.168.0.0/24", "::1", false)]
        [InlineData("2001:db8::/32", "2001:db8:1234::1", true)]
        [InlineData("2001:db8::/32", "2001:db9::1", false)]
        public void Contains_Address(string rangeText, string address, bool expected)
        {
            var range = IPAddressRange.Parse(rangeText);

            Assert.Equal(expected, range.Contains(IPAddress.Parse(address)));
        }

        [Theory]
        [InlineData("10.0.0.0/8", "10.20.0.0/16", true)]
        [InlineData("10.0.0.0/8", "10.0.0.0/8", true)]
        [InlineData("10.20.0.0/16", "10.0.0.0/8", false)]
        [InlineData("10.0.0.0/8", "11.0.0.0/16", false)]
        public void Contains_Range(string outer, string inner, bool expected)
        {
            Assert.Equal(expected, IPAddressRange.Parse(outer).Contains(IPAddressRange.Parse(inner)));
        }

        [Fact]
        public void Enumerate_YieldsEveryAddressInOrder()
        {
            var addresses = IPAddressRange.Parse("10.0.0.254-10.0.1.1").Select(a => a.ToString()).ToArray();

            Assert.Equal(new[] { "10.0.0.254", "10.0.0.255", "10.0.1.0", "10.0.1.1" }, addresses);
        }

        [Fact]
        public void Enumerate_Cidr_CountMatchesSize()
        {
            Assert.Equal(256, IPAddressRange.Parse("192.168.5.0/24").Count());
        }

        [Theory]
        [InlineData("255.255.255.0", 24)]
        [InlineData("255.255.254.0", 23)]
        [InlineData("255.0.0.0", 8)]
        [InlineData("255.255.255.255", 32)]
        [InlineData("0.0.0.0", 0)]
        public void SubnetMaskLength_ValidMask(string mask, int expected)
        {
            Assert.Equal(expected, IPAddressRange.SubnetMaskLength(IPAddress.Parse(mask)));
        }

        [Theory]
        [InlineData("255.0.255.0")]
        [InlineData("255.255.253.0")]
        public void SubnetMaskLength_InvalidMask_Throws(string mask)
        {
            Assert.Throws<ArgumentException>(() => IPAddressRange.SubnetMaskLength(IPAddress.Parse(mask)));
        }

        [Fact]
        public void ToString_SingleAddress()
        {
            Assert.Equal("8.8.8.8", IPAddressRange.Parse("8.8.8.8").ToString());
        }

        [Fact]
        public void ToString_Range()
        {
            Assert.Equal("10.0.0.0-10.0.0.255", IPAddressRange.Parse("10.0.0.0/24").ToString());
        }

        [Theory]
        [InlineData("10.0.0.0/8", "10.0.0.0/8")]
        [InlineData("192.168.4.0-192.168.7.255", "192.168.4.0/22")]
        [InlineData("1.2.3.4", "1.2.3.4/32")]
        public void ToCidrString_ExactSubnet(string input, string expected)
        {
            Assert.Equal(expected, IPAddressRange.Parse(input).ToCidrString());
        }

        [Fact]
        public void ToCidrString_NonCidrRange_Throws()
        {
            Assert.Throws<FormatException>(() => IPAddressRange.Parse("10.0.0.1-10.0.0.6").ToCidrString());
        }
    }
}
