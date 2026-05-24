using System.Globalization;
using Mpir.Net;

namespace Mpir.Net.E2ETests;

public sealed class MpirEndToEndTests
{
    [Test]
    public async Task RsaStyleWorkflowRoundTripsMessageWithPublicApiOnly()
    {
        using var pSeed = new MpirInteger(61);
        using var qSeed = new MpirInteger(53);
        using var p = MpirInteger.NextPrime(pSeed);
        using var q = MpirInteger.NextPrime(qSeed);
        using var n = p * q;
        using var one = new MpirInteger(1);
        using var pMinusOne = p - one;
        using var qMinusOne = q - one;
        using var gcd = MpirInteger.Gcd(pMinusOne, qMinusOne);
        using var lcm = MpirInteger.Lcm(pMinusOne, qMinusOne);
        using var totient = gcd * lcm;
        using var e = new MpirInteger(17);
        using var d = MpirInteger.ModularInverse(e, totient);
        using var message = new MpirInteger(42);

        using var cipherText = ModPow(message, e, n);
        using var plainText = ModPow(cipherText, d, n);

        await Assert.That(p.ProbablePrime()).IsNotEqualTo(MpirPrimality.Composite);
        await Assert.That(q.ProbablePrime()).IsNotEqualTo(MpirPrimality.Composite);
        await Assert.That(plainText).IsEqualTo(message);
    }

    [Test]
    public async Task FactorialOfThirtyMatchesKnownOverflowingValue()
    {
        using var factorial = MpirInteger.Factorial(30);

        await Assert.That(factorial.ToString()).IsEqualTo("265252859812191058636308480000000");
    }

    [Test]
    public async Task GcdFindsSharedFactorAcrossTwo1024BitValues()
    {
        using var one = new MpirInteger(1);
        using var commonFactor = new MpirInteger(65537);
        using var highBit = one << 1007;
        using var leftOffset = new MpirInteger(1);
        using var rightOffset = new MpirInteger(3);
        using var leftCofactor = highBit + leftOffset;
        using var rightCofactor = highBit + rightOffset;
        using var left = commonFactor * leftCofactor;
        using var right = commonFactor * rightCofactor;

        using var gcd = MpirInteger.Gcd(left, right);

        await Assert.That(Format(left, "B").Length).IsEqualTo(1024);
        await Assert.That(Format(right, "B").Length).IsEqualTo(1024);
        await Assert.That(gcd).IsEqualTo(commonFactor);
    }

    [Test]
    public async Task SternBrocotRationalChainConvergesOnTarget()
    {
        using var target = new MpirRational(5, 7);
        var lower = new MpirRational(0, 1);
        var upper = new MpirRational(1, 1);
        var path = new List<string>();

        try
        {
            for (var step = 0; step < 4; step++)
            {
                using var mediant = CreateMediant(lower, upper);
                path.Add(mediant.ToString());

                if (mediant < target)
                {
                    lower.Dispose();
                    lower = new MpirRational(mediant);
                }
                else if (mediant > target)
                {
                    upper.Dispose();
                    upper = new MpirRational(mediant);
                }
            }

            await Assert.That(path).IsEquivalentTo(["1/2", "2/3", "3/4", "5/7"]);
            await Assert.That(path[^1]).IsEqualTo(target.ToString());
        }
        finally
        {
            lower.Dispose();
            upper.Dispose();
        }
    }

    [Test]
    public async Task DeterministicRandomSeedReplaysIntegerStream()
    {
        using var first = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        using var second = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        using var differentSeed = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        first.Seed(20260524UL);
        second.Seed(20260524UL);
        differentSeed.Seed(20260525UL);

        var firstValues = DrawRandomValues(first);
        var secondValues = DrawRandomValues(second);
        var differentValues = DrawRandomValues(differentSeed);

        await Assert.That(firstValues).IsEquivalentTo(secondValues);
        await Assert.That(firstValues).IsNotEquivalentTo(differentValues);
    }

    [Test]
    public async Task MpirPerfectPredicatesRecognizeSquaresAndNonPowers()
    {
        using var squareRoot = MpirInteger.Parse("123456789012345678901234567890", 10);
        using var perfectSquare = squareRoot * squareRoot;
        using var one = new MpirInteger(1);
        using var notSquare = perfectSquare + one;
        using var primeSeed = new MpirInteger(1_000_000);
        using var prime = MpirInteger.NextPrime(primeSeed);

        await Assert.That(MpirInteger.IsPerfectSquare(perfectSquare)).IsTrue();
        await Assert.That(MpirInteger.IsPerfectPower(perfectSquare)).IsTrue();
        await Assert.That(MpirInteger.IsPerfectSquare(notSquare)).IsFalse();
        await Assert.That(MpirInteger.IsPerfectPower(prime)).IsFalse();
    }

    private static MpirRational CreateMediant(MpirRational lower, MpirRational upper)
    {
        using var lowerNumerator = lower.Numerator;
        using var upperNumerator = upper.Numerator;
        using var lowerDenominator = lower.Denominator;
        using var upperDenominator = upper.Denominator;
        using var numerator = lowerNumerator + upperNumerator;
        using var denominator = lowerDenominator + upperDenominator;

        return new MpirRational(numerator, denominator);
    }

    private static string[] DrawRandomValues(MpirRandom random)
    {
        var values = new string[4];
        using var one = new MpirInteger(1);
        using var bound = one << 192;

        for (var i = 0; i < values.Length; i++)
        {
            using var value = i % 2 == 0 ? random.NextBits(192) : random.NextBelow(bound);
            values[i] = Format(value, "X");
        }

        return values;
    }

    private static string Format(MpirInteger value, string format)
    {
        Span<char> destination = stackalloc char[4096];
        if (!value.TryFormat(destination, out var charsWritten, format, CultureInfo.InvariantCulture))
        {
            throw new InvalidOperationException("The MPIR value exceeded the fixed test formatting buffer.");
        }

        return destination[..charsWritten].ToString();
    }

    private static MpirInteger ModPow(MpirInteger value, MpirInteger exponent, MpirInteger modulus)
    {
        var remainingExponent = int.Parse(exponent.ToString(), CultureInfo.InvariantCulture);
        var result = new MpirInteger(1);
        var baseResidue = value % modulus;

        try
        {
            while (remainingExponent > 0)
            {
                if ((remainingExponent & 1) != 0)
                {
                    using var product = result * baseResidue;
                    var nextResult = product % modulus;
                    result.Dispose();
                    result = nextResult;
                }

                remainingExponent >>= 1;
                if (remainingExponent > 0)
                {
                    using var square = baseResidue * baseResidue;
                    var nextBase = square % modulus;
                    baseResidue.Dispose();
                    baseResidue = nextBase;
                }
            }

            baseResidue.Dispose();
            return result;
        }
        catch
        {
            result.Dispose();
            baseResidue.Dispose();
            throw;
        }
    }
}