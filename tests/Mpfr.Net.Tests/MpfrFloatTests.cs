using Mpfr.Net;

namespace Mpfr.Net.Tests;

public sealed class MpfrFloatTests
{
    [Test]
    public async Task ConstructorsAndConversionsRoundTripBasicValues()
    {
        using var fromDouble = new MpfrFloat(1.25D);
        using var fromLong = new MpfrFloat(42L);
        using var fromString = new MpfrFloat("3.5");
        using var copy = new MpfrFloat(fromString);

        await Assert.That(fromDouble.ToDouble()).IsEqualTo(1.25D);
        await Assert.That(fromLong.ToDouble()).IsEqualTo(42D);
        await Assert.That(copy.ToDouble()).IsEqualTo(3.5D);
        await Assert.That(fromString.ToString()).IsEqualTo("3.5");
    }

    [Test]
    public async Task AssignUpdatesExistingValue()
    {
        using var value = new MpfrFloat();
        using var source = new MpfrFloat("8.75");

        value.Assign(7L).Assign(2.5D).Assign("6.25").Assign(source);

        await Assert.That(value.ToDouble()).IsEqualTo(8.75D);
    }

    [Test]
    public async Task ArithmeticOperatorsReturnExpectedValues()
    {
        using var nine = new MpfrFloat(9L);
        using var two = new MpfrFloat(2L);
        using var negativeNine = new MpfrFloat(-9L);
        using var sum = nine + two;
        using var difference = nine - two;
        using var product = nine * two;
        using var quotient = nine / two;
        using var squareRoot = MpfrFloat.Sqrt(nine);
        using var negated = -nine;
        using var absolute = MpfrFloat.Abs(negativeNine);

        await Assert.That(sum.ToDouble()).IsEqualTo(11D);
        await Assert.That(difference.ToDouble()).IsEqualTo(7D);
        await Assert.That(product.ToDouble()).IsEqualTo(18D);
        await Assert.That(quotient.ToDouble()).IsEqualTo(4.5D);
        await Assert.That(squareRoot.ToDouble()).IsEqualTo(3D);
        await Assert.That(negated.ToDouble()).IsEqualTo(-9D);
        await Assert.That(absolute.ToDouble()).IsEqualTo(9D);
    }

    [Test]
    public async Task ComparisonOperatorsUseMpfrComparison()
    {
        using var two = new MpfrFloat(2L);
        using var alsoTwo = new MpfrFloat("2");
        using var three = new MpfrFloat(3L);

        await Assert.That(two.CompareTo(three)).IsLessThan(0);
        await Assert.That(three.CompareTo(two)).IsGreaterThan(0);
        await Assert.That(two.CompareTo(alsoTwo)).IsEqualTo(0);
        await Assert.That(two == alsoTwo).IsTrue();
        await Assert.That(two != three).IsTrue();
        await Assert.That(two < three).IsTrue();
        await Assert.That(three > two).IsTrue();
        await Assert.That(two <= alsoTwo).IsTrue();
        await Assert.That(two >= alsoTwo).IsTrue();
    }

    [Test]
    public async Task DisposeIsIdempotentAndOperationsThrowAfterDispose()
    {
        var value = new MpfrFloat(5L);

        value.Dispose();
        value.Dispose();

        var threw = false;
        try
        {
            _ = value.ToDouble();
        }
        catch (ObjectDisposedException)
        {
            threw = true;
        }

        await Assert.That(value.IsDisposed).IsTrue();
        await Assert.That(threw).IsTrue();
    }
}