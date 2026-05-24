using System.Globalization;

namespace Gmp.Net.Tests;

public sealed class GmpIntegerConversionTests
{
    [Test]
    public async Task ParseSupportsRequiredBasesSignsAndPrefixes()
    {
        using var binary = GmpInteger.Parse("-0b101010", 2, CultureInfo.InvariantCulture);
        using var decimalValue = GmpInteger.Parse("+123456789012345678901234567890", 10, CultureInfo.InvariantCulture);
        using var hex = GmpInteger.Parse("0xDEADBEEF", 16, CultureInfo.InvariantCulture);

        await Assert.That(binary.ToString()).IsEqualTo("-42");
        await Assert.That(decimalValue.ToString()).IsEqualTo("123456789012345678901234567890");
        await Assert.That(hex.ToString()).IsEqualTo("3735928559");
    }

    [Test]
    public async Task ParseRoundTripsLargeValuesInAllRequiredBases()
    {
        var decimalDigits = new string('9', 1_000);
        var binaryDigits = "1" + new string('0', 1_000) + "1";
        var hexDigits = new string('F', 1_000);

        using var decimalValue = GmpInteger.Parse(decimalDigits, 10, CultureInfo.InvariantCulture);
        using var binaryValue = GmpInteger.Parse(binaryDigits, 2, CultureInfo.InvariantCulture);
        using var hexValue = GmpInteger.Parse(hexDigits, 16, CultureInfo.InvariantCulture);

        await Assert.That(decimalValue.ToString("D", CultureInfo.InvariantCulture)).IsEqualTo(decimalDigits);
        await Assert.That(binaryValue.ToString("B", CultureInfo.InvariantCulture)).IsEqualTo(binaryDigits);
        await Assert.That(hexValue.ToString("X", CultureInfo.InvariantCulture)).IsEqualTo(hexDigits);
    }

    [Test]
    public async Task TryParseReportsInvalidInputsWithoutProducingAValue()
    {
        var emptyParsed = GmpInteger.TryParse(string.Empty, out var empty, provider: CultureInfo.InvariantCulture);
        var whitespaceParsed = GmpInteger.TryParse(" 42", out var whitespace, provider: CultureInfo.InvariantCulture);
        var invalidDigitParsed = GmpInteger.TryParse("102", out var invalidDigit, 2, CultureInfo.InvariantCulture);
        var invalidPrefixParsed = GmpInteger.TryParse("0x10", out var invalidPrefix, 10, CultureInfo.InvariantCulture);

        await Assert.That(emptyParsed).IsFalse();
        await Assert.That(empty).IsNull();
        await Assert.That(whitespaceParsed).IsFalse();
        await Assert.That(whitespace).IsNull();
        await Assert.That(invalidDigitParsed).IsFalse();
        await Assert.That(invalidDigit).IsNull();
        await Assert.That(invalidPrefixParsed).IsFalse();
        await Assert.That(invalidPrefix).IsNull();
    }

    [Test]
    public async Task UnsupportedParseBasesThrowArgumentOutOfRangeException()
    {
        var parseThrew = false;
        var tryParseThrew = false;

        try
        {
            using var unused = GmpInteger.Parse("10", 8, CultureInfo.InvariantCulture);
        }
        catch (ArgumentOutOfRangeException)
        {
            parseThrew = true;
        }

        try
        {
            _ = GmpInteger.TryParse("10", out _, 8, CultureInfo.InvariantCulture);
        }
        catch (ArgumentOutOfRangeException)
        {
            tryParseThrew = true;
        }

        await Assert.That(parseThrew).IsTrue();
        await Assert.That(tryParseThrew).IsTrue();
    }

    [Test]
    public async Task ToStringAndTryFormatSupportDecimalHexAndBinary()
    {
        using var value = GmpInteger.Parse("-0x2A", 16, CultureInfo.InvariantCulture);
        var destination = new char[8];

        var formatted = value.TryFormat(destination, out var written, "X", CultureInfo.InvariantCulture);
        var formattedText = destination.AsSpan(0, written).ToString();

        await Assert.That(value.ToString()).IsEqualTo("-42");
        await Assert.That(value.ToString(null, CultureInfo.InvariantCulture)).IsEqualTo("-42");
        await Assert.That(value.ToString("D", CultureInfo.InvariantCulture)).IsEqualTo("-42");
        await Assert.That(value.ToString("X", CultureInfo.InvariantCulture)).IsEqualTo("-2A");
        await Assert.That(value.ToString("B", CultureInfo.InvariantCulture)).IsEqualTo("-101010");
        await Assert.That(formatted).IsTrue();
        await Assert.That(formattedText).IsEqualTo(value.ToString("X", CultureInfo.InvariantCulture));
    }

    [Test]
    public async Task TryFormatReturnsFalseWhenDestinationIsTooSmall()
    {
        using var value = new GmpInteger(12345);
        var destination = new char[4];

        var formatted = value.TryFormat(destination, out var written, "D", CultureInfo.InvariantCulture);

        await Assert.That(formatted).IsFalse();
        await Assert.That(written).IsEqualTo(0);
    }

    [Test]
    public async Task ByteArrayRoundTripsBothEndiannessesAndSigns()
    {
        using var positive = GmpInteger.Parse("0x80FF112233445566778899", 16, CultureInfo.InvariantCulture);
        using var negative = GmpInteger.Parse("-0x80FF112233445566778899", 16, CultureInfo.InvariantCulture);

        await AssertRoundTripAsync(positive, isBigEndian: false);
        await AssertRoundTripAsync(positive, isBigEndian: true);
        await AssertRoundTripAsync(negative, isBigEndian: false);
        await AssertRoundTripAsync(negative, isBigEndian: true);
    }

    private static async Task AssertRoundTripAsync(GmpInteger value, bool isBigEndian)
    {
        var bytes = value.ToByteArray(isBigEndian);
        using var roundTrip = new GmpInteger(bytes, isBigEndian);
        var exportedAgain = roundTrip.ToByteArray(isBigEndian);

        await Assert.That(roundTrip).IsEqualTo(value);
        await Assert.That(exportedAgain.SequenceEqual(bytes)).IsTrue();
    }
}