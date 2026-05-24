using System.Globalization;

namespace Gmp.Net.Tests;

public sealed class GmpRationalTests
{
    [Test]
    public async Task ConstructorsCanonicalizeAndExposeIntegerCopies()
    {
        using var value = new GmpRational(6, -8);
        using var parsed = new GmpRational("2A/10", 16);
        using var numerator = value.Numerator;
        using var denominator = value.Denominator;
        using var parsedNumerator = parsed.Numerator;
        using var parsedDenominator = parsed.Denominator;

        await Assert.That(value.ToString()).IsEqualTo("-3/4");
        await Assert.That(numerator.ToString()).IsEqualTo("-3");
        await Assert.That(denominator.ToString()).IsEqualTo("4");
        await Assert.That(parsed.ToString()).IsEqualTo("21/8");
        await Assert.That(parsedNumerator.ToString()).IsEqualTo("21");
        await Assert.That(parsedDenominator.ToString()).IsEqualTo("8");
    }

    [Test]
    public async Task IntegerConstructorCopiesInputsAndCanonicalizes()
    {
        using var numerator = new GmpInteger(10);
        using var denominator = new GmpInteger(20);
        using var value = new GmpRational(numerator, denominator);
        using var copy = new GmpRational(value);

        await Assert.That(value.ToString()).IsEqualTo("1/2");
        await Assert.That(copy).IsEqualTo(value);
    }

    [Test]
    public async Task ArithmeticAndComparisonOperatorsUseRationalValue()
    {
        using var left = new GmpRational(1, 3);
        using var right = new GmpRational(1, 6);
        using var sameAsLeft = new GmpRational(2, 6);
        using var sum = left + right;
        using var difference = left - right;
        using var product = left * right;
        using var quotient = left / right;

        await Assert.That(sum.ToString()).IsEqualTo("1/2");
        await Assert.That(difference.ToString()).IsEqualTo("1/6");
        await Assert.That(product.ToString()).IsEqualTo("1/18");
        await Assert.That(quotient.ToString()).IsEqualTo("2");
        await Assert.That(left == sameAsLeft).IsTrue();
        await Assert.That(right < left).IsTrue();
        await Assert.That(left >= sameAsLeft).IsTrue();
    }

    [Test]
    public async Task ConversionToDoubleStringAndTryFormatUseRequestedFormat()
    {
        using var value = new GmpRational(42, 16);
        var destination = new char[8];

        var formatted = value.TryFormat(destination, out var written, "X", CultureInfo.InvariantCulture);
        var formattedText = destination.AsSpan(0, written).ToString();

        await Assert.That(value.ToString()).IsEqualTo("21/8");
        await Assert.That(value.ToString("B")).IsEqualTo("10101/1000");
        await Assert.That(value.ToString("X")).IsEqualTo("15/8");
        await Assert.That(value.ToDouble()).IsEqualTo(2.625D);
        await Assert.That(formatted).IsTrue();
        await Assert.That(formattedText).IsEqualTo("15/8");
    }

    [Test]
    public async Task InvalidDenominatorAndDivisionByZeroThrowManagedException()
    {
        var constructorThrew = false;
        var divisionThrew = false;

        try
        {
            using var unused = new GmpRational(1, 0);
        }
        catch (DivideByZeroException)
        {
            constructorThrew = true;
        }

        using var one = new GmpRational(1, 1);
        using var zero = new GmpRational();
        try
        {
            using var unused = one / zero;
        }
        catch (DivideByZeroException)
        {
            divisionThrew = true;
        }

        await Assert.That(constructorThrew).IsTrue();
        await Assert.That(divisionThrew).IsTrue();
    }
}