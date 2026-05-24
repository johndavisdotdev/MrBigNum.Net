namespace Gmp.Net.Tests;

public sealed class GmpIntegerOperatorTests
{
    [Test]
    public async Task ConstructorsAndCopyProduceExpectedDecimalStrings()
    {
        using var zero = new GmpInteger();
        using var signed = new GmpInteger(long.MinValue);
        using var unsigned = new GmpInteger(ulong.MaxValue);
        using var floating = new GmpInteger(42.75D);
        using var parsed = new GmpInteger("123456789012345678901234567890");
        using var copied = new GmpInteger(parsed);

        await Assert.That(zero.ToString()).IsEqualTo("0");
        await Assert.That(signed.ToString()).IsEqualTo("-9223372036854775808");
        await Assert.That(unsigned.ToString()).IsEqualTo("18446744073709551615");
        await Assert.That(floating.ToString()).IsEqualTo("42");
        await Assert.That(copied.ToString()).IsEqualTo("123456789012345678901234567890");
    }

    [Test]
    public async Task ArithmeticOperatorsProduceExpectedResults()
    {
        using var left = new GmpInteger(17);
        using var right = new GmpInteger(5);
        using var negative = new GmpInteger(-17);
        using var unaryPlus = +left;
        using var unaryMinus = -right;
        using var sum = left + right;
        using var difference = left - right;
        using var product = left * right;
        using var quotient = negative / right;
        using var remainder = negative % right;

        await Assert.That(unaryPlus.ToString()).IsEqualTo("17");
        await Assert.That(unaryMinus.ToString()).IsEqualTo("-5");
        await Assert.That(sum.ToString()).IsEqualTo("22");
        await Assert.That(difference.ToString()).IsEqualTo("12");
        await Assert.That(product.ToString()).IsEqualTo("85");
        await Assert.That(quotient.ToString()).IsEqualTo("-3");
        await Assert.That(remainder.ToString()).IsEqualTo("-2");
    }

    [Test]
    public async Task DivisionAndRemainderByZeroThrowManagedException()
    {
        using var left = new GmpInteger(17);
        using var zero = new GmpInteger(0);
        var divideThrew = false;
        var remainderThrew = false;

        try
        {
            using var unused = left / zero;
        }
        catch (DivideByZeroException)
        {
            divideThrew = true;
        }

        try
        {
            using var unused = left % zero;
        }
        catch (DivideByZeroException)
        {
            remainderThrew = true;
        }

        await Assert.That(divideThrew).IsTrue();
        await Assert.That(remainderThrew).IsTrue();
    }

    [Test]
    public async Task ComparisonOperatorsUseNumericValue()
    {
        using var small = new GmpInteger(7);
        using var same = new GmpInteger("7");
        using var large = new GmpInteger(9);

        await Assert.That(small == same).IsTrue();
        await Assert.That(small != large).IsTrue();
        await Assert.That(small < large).IsTrue();
        await Assert.That(small <= same).IsTrue();
        await Assert.That(large > small).IsTrue();
        await Assert.That(same >= small).IsTrue();
    }

    [Test]
    public async Task BitwiseAndShiftOperatorsProduceExpectedResults()
    {
        using var left = new GmpInteger(6);
        using var right = new GmpInteger(3);
        using var zero = new GmpInteger(0);
        using var negative = new GmpInteger(-15);
        using var and = left & right;
        using var or = left | right;
        using var xor = left ^ right;
        using var complement = ~zero;
        using var leftShift = right << 4;
        using var rightShift = negative >> 1;

        await Assert.That(and.ToString()).IsEqualTo("2");
        await Assert.That(or.ToString()).IsEqualTo("7");
        await Assert.That(xor.ToString()).IsEqualTo("5");
        await Assert.That(complement.ToString()).IsEqualTo("-1");
        await Assert.That(leftShift.ToString()).IsEqualTo("48");
        await Assert.That(rightShift.ToString()).IsEqualTo("-8");
    }

    [Test]
    public async Task EqualsCompareToAndHashCodeUseNumericValue()
    {
        using var left = new GmpInteger("123");
        using var right = new GmpInteger(123);
        using var larger = new GmpInteger(124);

        await Assert.That(left.Equals(right)).IsTrue();
        await Assert.That(left.Equals((object)right)).IsTrue();
        await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
        await Assert.That(left.CompareTo(larger)).IsLessThan(0);
        await Assert.That(larger.CompareTo(left)).IsGreaterThan(0);
    }

    [Test]
    public async Task DisposeIsIdempotentAndDisposedUseThrows()
    {
        var value = new GmpInteger(5);
        value.Dispose();
        value.Dispose();

        var threw = false;
        try
        {
            _ = value.ToString();
        }
        catch (ObjectDisposedException)
        {
            threw = true;
        }

        await Assert.That(threw).IsTrue();
    }
}