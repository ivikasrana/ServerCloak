using System;
using ServerCloakData.IPTools;
using Xunit;

namespace ServerCloak.Tests
{
    public class BitsTests
    {
        [Fact]
        public void Not_InvertsEveryByte()
        {
            Assert.Equal(new byte[] { 0x00, 0xF0, 0xFF }, Bits.Not(new byte[] { 0xFF, 0x0F, 0x00 }));
        }

        [Fact]
        public void And_And_Or_AreBytewise()
        {
            var a = new byte[] { 0xF0, 0xAA };
            var b = new byte[] { 0x3C, 0x0F };

            Assert.Equal(new byte[] { 0x30, 0x0A }, Bits.And(a, b));
            Assert.Equal(new byte[] { 0xFC, 0xAF }, Bits.Or(a, b));
        }

        // Bits.GE(a, b) is true when b >= a; Bits.LE(a, b) is true when b <= a.
        [Theory]
        [InlineData(new byte[] { 10, 0 }, new byte[] { 10, 1 }, true, false)]
        [InlineData(new byte[] { 10, 1 }, new byte[] { 10, 0 }, false, true)]
        [InlineData(new byte[] { 10, 1 }, new byte[] { 10, 1 }, true, true)]
        [InlineData(new byte[] { 9, 255 }, new byte[] { 10, 0 }, true, false)]
        public void GE_LE_CompareAsBigEndianNumbers(byte[] a, byte[] b, bool ge, bool le)
        {
            Assert.Equal(ge, Bits.GE(a, b));
            Assert.Equal(le, Bits.LE(a, b));
        }

        [Theory]
        [InlineData(0, new byte[] { 0x00, 0x00, 0x00, 0x00 })]
        [InlineData(1, new byte[] { 0x80, 0x00, 0x00, 0x00 })]
        [InlineData(12, new byte[] { 0xFF, 0xF0, 0x00, 0x00 })]
        [InlineData(24, new byte[] { 0xFF, 0xFF, 0xFF, 0x00 })]
        [InlineData(31, new byte[] { 0xFF, 0xFF, 0xFF, 0xFE })]
        [InlineData(32, new byte[] { 0xFF, 0xFF, 0xFF, 0xFF })]
        public void GetBitMask(int bitLength, byte[] expected)
        {
            Assert.Equal(expected, Bits.GetBitMask(4, bitLength));
        }

        [Fact]
        public void GetBitMaskLength_RoundTripsWithGetBitMask()
        {
            for (var len = 0; len <= 128; len++)
                Assert.Equal(len, Bits.GetBitMaskLength(Bits.GetBitMask(16, len)));
        }

        [Fact]
        public void GetBitMaskLength_NonContiguousMask_ReturnsNull()
        {
            Assert.Null(Bits.GetBitMaskLength(new byte[] { 0xFF, 0x00, 0xFF, 0x00 }));
        }

        [Fact]
        public void Increment_CarriesIntoHigherBytes()
        {
            Assert.Equal(new byte[] { 1, 0, 0 }, Bits.Increment(new byte[] { 0, 255, 255 }));
            Assert.Equal(new byte[] { 0, 0, 1 }, Bits.Increment(new byte[] { 0, 0, 0 }));
        }

        [Fact]
        public void Increment_MaxValue_Throws()
        {
            Assert.Throws<OverflowException>(() => Bits.Increment(new byte[] { 255, 255 }));
        }
    }
}
