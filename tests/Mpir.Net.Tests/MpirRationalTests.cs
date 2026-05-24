using System.Text;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpir.Net.Tests;

public sealed class MpirRationalTests
{
    [Test]
    public async Task ConstructorsCanonicalizeAndExposeIntegerParts()
    {
        using var value = new MpirRational(6, -8);
        using var parsed = new MpirRational("10/100", 10);
        using var numerator = value.Numerator;
        using var denominator = value.Denominator;

        await Assert.That(value.ToString()).IsEqualTo("-3/4");
        await Assert.That(parsed.ToString()).IsEqualTo("1/10");
        await Assert.That(numerator.ToString()).IsEqualTo("-3");
        await Assert.That(denominator.ToString()).IsEqualTo("4");
    }

    [Test]
    public async Task IntegerConstructorCopyAndFormattingPreserveValues()
    {
        using var numerator = new MpirInteger(255);
        using var denominator = new MpirInteger(16);
        using var value = new MpirRational(numerator, denominator);
        using var copy = new MpirRational(value);
        Span<char> chars = stackalloc char[8];
        Span<byte> bytes = stackalloc byte[16];

        var charSuccess = value.TryFormat(chars, out var charsWritten, "X", null);
        var byteSuccess = value.TryFormat(bytes, out var bytesWritten, "B", null);
        var charText = chars[..charsWritten].ToString();
        var byteText = Encoding.ASCII.GetString(bytes[..bytesWritten]);

        await Assert.That(copy).IsEqualTo(value);
        await Assert.That(value.ToString("X", null)).IsEqualTo("FF/10");
        await Assert.That(charSuccess).IsTrue();
        await Assert.That(charText).IsEqualTo("FF/10");
        await Assert.That(byteSuccess).IsTrue();
        await Assert.That(byteText).IsEqualTo("11111111/10000");
    }

    [Test]
    public async Task ArithmeticAndComparisonOperatorsReturnExpectedValues()
    {
        using var left = new MpirRational(1, 2);
        using var right = new MpirRational(1, 3);
        using var sum = left + right;
        using var difference = left - right;
        using var product = left * right;
        using var quotient = left / right;
        using var negated = -left;
        using var sameAsLeft = new MpirRational(left);

        await Assert.That(sum.ToString()).IsEqualTo("5/6");
        await Assert.That(difference.ToString()).IsEqualTo("1/6");
        await Assert.That(product.ToString()).IsEqualTo("1/6");
        await Assert.That(quotient.ToString()).IsEqualTo("3/2");
        await Assert.That(negated.ToString()).IsEqualTo("-1/2");
        await Assert.That(left > right).IsTrue();
        await Assert.That(left >= sameAsLeft).IsTrue();
    }

    [Test]
    public async Task ToDoubleEqualsAndHashCodeUseNumericValue()
    {
        using var left = new MpirRational(2, 4);
        using var right = new MpirRational(1, 2);

        await Assert.That(left.ToDouble()).IsEqualTo(0.5D);
        await Assert.That(left == right).IsTrue();
        await Assert.That(left.Equals((object)right)).IsTrue();
        await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
        await Assert.That(left.CompareTo(right)).IsEqualTo(0);
    }

    [Test]
    public async Task InvalidDenominatorDivisionAndDisposedUseThrowManagedExceptions()
    {
        var denominatorThrew = false;
        var divisionThrew = false;
        var disposedThrew = false;

        try { using var _ = new MpirRational(1, 0); }
        catch (DivideByZeroException) { denominatorThrew = true; }

        using var one = new MpirRational(1, 1);
        using var zero = new MpirRational();
        try { using var _ = one / zero; }
        catch (DivideByZeroException) { divisionThrew = true; }

        var disposed = new MpirRational(1, 2);
        disposed.Dispose();
        try { _ = disposed.ToString(); }
        catch (ObjectDisposedException) { disposedThrew = true; }

        await Assert.That(denominatorThrew).IsTrue();
        await Assert.That(divisionThrew).IsTrue();
        await Assert.That(disposedThrew).IsTrue();
    }
}