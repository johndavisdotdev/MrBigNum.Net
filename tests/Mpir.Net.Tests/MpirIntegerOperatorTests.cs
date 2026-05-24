using Mpir.Net;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpir.Net.Tests;

public sealed class MpirIntegerOperatorTests
{
    [Test]
    public async Task ConstructorsCopyAndToStringPreserveValues()
    {
        using var zero = new MpirInteger();
        using var intValue = new MpirInteger(-42);
        using var uintValue = new MpirInteger(42U);
        using var longValue = new MpirInteger(long.MinValue);
        using var ulongValue = new MpirInteger(ulong.MaxValue);
        using var copy = new MpirInteger(intValue);

        await Assert.That(zero.ToString()).IsEqualTo("0");
        await Assert.That(intValue.ToString()).IsEqualTo("-42");
        await Assert.That(uintValue.ToString()).IsEqualTo("42");
        await Assert.That(longValue.ToString()).IsEqualTo("-9223372036854775808");
        await Assert.That(ulongValue.ToString()).IsEqualTo("18446744073709551615");
        await Assert.That(copy.ToString()).IsEqualTo("-42");
    }

    [Test]
    public async Task ArithmeticOperatorsReturnExpectedValues()
    {
        using var left = new MpirInteger(17);
        using var right = new MpirInteger(5);
        using var negative = new MpirInteger(-17);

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
    public async Task IncrementAndDecrementOperatorsReturnAdjustedValues()
    {
        var incrementSource = new MpirInteger(10);
        var originalIncrementSource = incrementSource;
        var incremented = ++incrementSource;
        var decrementSource = new MpirInteger(10);
        var originalDecrementSource = decrementSource;
        var decremented = --decrementSource;

        await Assert.That(incremented.ToString()).IsEqualTo("11");
        await Assert.That(decremented.ToString()).IsEqualTo("9");

        originalIncrementSource.Dispose();
        incremented.Dispose();
        originalDecrementSource.Dispose();
        decremented.Dispose();
    }

    [Test]
    public async Task DivisionByZeroThrowsManagedException()
    {
        using var left = new MpirInteger(17);
        using var zero = new MpirInteger();

        var divideThrew = false;
        var remainderThrew = false;
        try
        {
            using var _ = left / zero;
        }
        catch (DivideByZeroException)
        {
            divideThrew = true;
        }

        try
        {
            using var _ = left % zero;
        }
        catch (DivideByZeroException)
        {
            remainderThrew = true;
        }

        await Assert.That(divideThrew).IsTrue();
        await Assert.That(remainderThrew).IsTrue();
    }

    [Test]
    public async Task BitwiseAndShiftOperatorsReturnExpectedValues()
    {
        using var left = new MpirInteger(6);
        using var right = new MpirInteger(3);
        using var zero = new MpirInteger();
        using var negative = new MpirInteger(-15);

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
    public async Task ComparisonOperatorsReturnExpectedValues()
    {
        using var small = new MpirInteger(3);
        using var same = new MpirInteger(3);
        using var large = new MpirInteger(9);

        await Assert.That(small == same).IsTrue();
        await Assert.That(small != large).IsTrue();
        await Assert.That(small < large).IsTrue();
        await Assert.That(small <= same).IsTrue();
        await Assert.That(large > small).IsTrue();
        await Assert.That(same >= small).IsTrue();
    }

    [Test]
    public async Task EqualsCompareToAndHashCodeUseNumericValue()
    {
        using var left = new MpirInteger(123);
        using var right = new MpirInteger(123);
        using var larger = new MpirInteger(124);

        await Assert.That(left.Equals(right)).IsTrue();
        await Assert.That(left.Equals((object)right)).IsTrue();
        await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
        await Assert.That(left.CompareTo(larger)).IsLessThan(0);
        await Assert.That(larger.CompareTo(left)).IsGreaterThan(0);
    }

    [Test]
    public async Task DisposeIsIdempotentAndDisposedUseThrows()
    {
        var value = new MpirInteger(5);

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