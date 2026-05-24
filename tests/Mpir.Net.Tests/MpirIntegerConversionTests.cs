using System.Text;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpir.Net.Tests;

public sealed class MpirIntegerConversionTests
{
    [Test]
    public async Task ParseAndToStringRoundTripRadicesTwoThroughSixtyTwo()
    {
        using var value = MpirInteger.Parse("-123456789012345678901234567890", 10);

        for (var numberBase = 2; numberBase <= 62; numberBase++)
        {
            var formatted = value.ToString(numberBase);
            using var roundTrip = MpirInteger.Parse(formatted, numberBase);

            await Assert.That(roundTrip).IsEqualTo(value);
        }
    }

    [Test]
    public async Task FormatSpecifiersUseExpectedRadices()
    {
        using var value = new MpirInteger(255);
        using var negative = new MpirInteger(-255);

        await Assert.That(value.ToString("D", null)).IsEqualTo("255");
        await Assert.That(value.ToString("X", null)).IsEqualTo("FF");
        await Assert.That(value.ToString("x", null)).IsEqualTo("ff");
        await Assert.That(value.ToString("B", null)).IsEqualTo("11111111");
        await Assert.That(value.ToString("O", null)).IsEqualTo("377");
        await Assert.That(negative.ToString("X", null)).IsEqualTo("-FF");
    }

    [Test]
    public async Task TryFormatWritesUtf16AndUtf8Destinations()
    {
        using var value = new MpirInteger(255);
        Span<char> chars = stackalloc char[4];
        Span<byte> bytes = stackalloc byte[8];

        var charSuccess = value.TryFormat(chars, out var charsWritten, "X", null);
        var byteSuccess = value.TryFormat(bytes, out var bytesWritten, "B", null);
        var smallSuccess = value.TryFormat(stackalloc char[1], out var smallWritten, "D", null);
        var charText = chars[..charsWritten].ToString();
        var byteText = Encoding.ASCII.GetString(bytes[..bytesWritten]);

        await Assert.That(charSuccess).IsTrue();
        await Assert.That(charText).IsEqualTo("FF");
        await Assert.That(byteSuccess).IsTrue();
        await Assert.That(byteText).IsEqualTo("11111111");
        await Assert.That(smallSuccess).IsFalse();
        await Assert.That(smallWritten).IsEqualTo(0);
    }

    [Test]
    public async Task Utf8ParseUsesSuppliedRadix()
    {
        var text = Encoding.ASCII.GetBytes("-101010");

        using var value = MpirInteger.Parse(text, 2);
        var parsedInvalid = MpirInteger.TryParse(Encoding.ASCII.GetBytes("not-a-number"), 10, out var invalid);
        invalid?.Dispose();

        await Assert.That(value.ToString()).IsEqualTo("-42");
        await Assert.That(parsedInvalid).IsFalse();
    }

    [Test]
    public async Task ImportAndExportRoundTripSignedMagnitudes()
    {
        byte[] bigEndian = [0x12, 0x34, 0x56, 0x78];
        using var imported = MpirInteger.Import(bigEndian);
        var exported = imported.Export(out var isNegative);
        using var negative = MpirInteger.Import([0x2A], isNegative: true);
        var negativeMagnitude = negative.Export(out var negativeSign);

        await Assert.That(imported.ToString("X", null)).IsEqualTo("12345678");
        await Assert.That(Convert.ToHexString(exported)).IsEqualTo("12345678");
        await Assert.That(isNegative).IsFalse();
        await Assert.That(negative.ToString()).IsEqualTo("-42");
        await Assert.That(Convert.ToHexString(negativeMagnitude)).IsEqualTo("2A");
        await Assert.That(negativeSign).IsTrue();
    }

    [Test]
    public async Task ImportAndExportHonorLeastSignificantFirstOrder()
    {
        byte[] littleEndian = [0x78, 0x56, 0x34, 0x12];
        using var imported = MpirInteger.Import(littleEndian, order: MpirIntegerByteOrder.LeastSignificantFirst);
        var exported = imported.Export(MpirIntegerByteOrder.LeastSignificantFirst);

        await Assert.That(imported.ToString("X", null)).IsEqualTo("12345678");
        await Assert.That(Convert.ToHexString(exported)).IsEqualTo("78563412");
    }

    [Test]
    public async Task PrimitiveConversionsCheckRanges()
    {
        using var signed = new MpirInteger(long.MinValue);
        using var unsigned = new MpirInteger(ulong.MaxValue);
        using var tooLarge = MpirInteger.Parse("18446744073709551616", 10);
        using var doubleValue = new MpirInteger(42);
        var overflowed = false;

        try
        {
            _ = tooLarge.ToUInt64();
        }
        catch (OverflowException)
        {
            overflowed = true;
        }

        await Assert.That(signed.ToInt64()).IsEqualTo(long.MinValue);
        await Assert.That(unsigned.ToUInt64()).IsEqualTo(ulong.MaxValue);
        await Assert.That(doubleValue.ToDouble()).IsEqualTo(42D);
        await Assert.That(overflowed).IsTrue();
    }
}