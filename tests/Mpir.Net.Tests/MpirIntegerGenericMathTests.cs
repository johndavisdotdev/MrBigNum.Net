using System.Globalization;
using System.Numerics;

namespace Mpir.Net.Tests;

public sealed class MpirIntegerGenericMathTests
{
    [Test]
    public async Task TypeImplementsGenericMathInterfaces()
    {
        var type = typeof(MpirInteger);

        await Assert.That(typeof(INumber<MpirInteger>).IsAssignableFrom(type)).IsTrue();
        await Assert.That(typeof(IBinaryInteger<MpirInteger>).IsAssignableFrom(type)).IsTrue();
        await Assert.That(typeof(ISignedNumber<MpirInteger>).IsAssignableFrom(type)).IsTrue();
        await Assert.That(typeof(IShiftOperators<MpirInteger, int, MpirInteger>).IsAssignableFrom(type)).IsTrue();
    }

    [Test]
    public async Task GenericNumberOperationsUseMpirIntegerOperators()
    {
        using var left = new MpirInteger(21);
        using var right = new MpirInteger(2);
        using var addend = MpirInteger.NegativeOne;
        using var result = MultiplyAdd(left, right, addend);
        using var negative = new MpirInteger(-42);
        using var tooLarge = new MpirInteger(99);
        using var min = new MpirInteger(0);
        using var max = new MpirInteger(10);
        using var absolute = MpirInteger.Abs(negative);
        using var clamped = MpirInteger.Clamp(tooLarge, min, max);

        await Assert.That(result.ToString()).IsEqualTo("41");
        await Assert.That(absolute.ToString()).IsEqualTo("42");
        await Assert.That(clamped.ToString()).IsEqualTo("10");
        await Assert.That(MpirInteger.Sign(addend)).IsEqualTo(-1);
    }

    [Test]
    public async Task BinaryIntegerMembersReadWriteTwosComplementBytes()
    {
        var positiveBytes = new byte[] { 0x01, 0x00 };
        var read = MpirInteger.TryReadBigEndian(positiveBytes, isUnsigned: true, out var positive);
        using var positiveValue = positive;
        using var negative = new MpirInteger(-129);
        var expectedNegative = new BigInteger(-129).ToByteArray(isUnsigned: false, isBigEndian: true);
        var buffer = new byte[expectedNegative.Length];

        var wrote = negative.TryWriteBigEndian(buffer, out var written);

        await Assert.That(read).IsTrue();
        await Assert.That(positiveValue.ToString()).IsEqualTo("256");
        await Assert.That(wrote).IsTrue();
        await Assert.That(written).IsEqualTo(expectedNegative.Length);
        await Assert.That(Convert.ToHexString(buffer)).IsEqualTo(Convert.ToHexString(expectedNegative));
        await Assert.That(negative.GetByteCount()).IsEqualTo(expectedNegative.Length);
        await Assert.That(negative.GetShortestBitLength()).IsEqualTo(9);
    }

    [Test]
    public async Task BinaryIntegerUtilityMembersReturnExpectedValues()
    {
        using var value = new MpirInteger(40);
        using var powerOfTwo = new MpirInteger(32);
        using var popCount = MpirInteger.PopCount(value);
        using var trailingZeroCount = MpirInteger.TrailingZeroCount(value);
        using var log2 = MpirInteger.Log2(value);
        using var negativeOne = new MpirInteger(-1);
        using var unsignedShift = negativeOne >>> 1;

        await Assert.That(MpirInteger.IsPow2(powerOfTwo)).IsTrue();
        await Assert.That(MpirInteger.IsPow2(value)).IsFalse();
        await Assert.That(popCount.ToString()).IsEqualTo("2");
        await Assert.That(trailingZeroCount.ToString()).IsEqualTo("3");
        await Assert.That(log2.ToString()).IsEqualTo("5");
        await Assert.That(unsignedShift.ToString()).IsEqualTo("2147483647");
    }

    [Test]
    public async Task GenericFactoriesAndConversionsRoundTripPrimitiveValues()
    {
        using var fromLong = MpirInteger.CreateChecked(long.MinValue);
        using var fromDouble = MpirInteger.CreateTruncating(42.75D);
        using var parsed = MpirInteger.Parse("2A", NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        var intValue = int.CreateChecked(parsed);
        var destination = new char[4];
        var formatted = parsed.TryFormat(destination, out var charsWritten, "X", CultureInfo.InvariantCulture);

        await Assert.That(fromLong.ToString()).IsEqualTo("-9223372036854775808");
        await Assert.That(fromDouble.ToString()).IsEqualTo("42");
        await Assert.That(intValue).IsEqualTo(42);
        await Assert.That(formatted).IsTrue();
        await Assert.That(charsWritten).IsEqualTo(2);
    }

    private static T MultiplyAdd<T>(T left, T right, T addend)
        where T : INumber<T> =>
        (left * right) + addend;
}