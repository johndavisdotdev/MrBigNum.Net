using System.Numerics;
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
    public async Task ExplicitRoundingModesRoundInexactDivisionAndReturnTernary()
    {
        using var one = new MpfrFloat(1L);
        using var three = new MpfrFloat(3L);

        foreach (var rounding in AllRoundingModes())
        {
            using var rounded = MpfrFloat.Divide(one, three, rounding, out _);

            await Assert.That(double.IsFinite(rounded.ToDouble())).IsTrue();
        }

        using var towardZero = MpfrFloat.Divide(one, three, MpfrRounding.RNDZ, out _);
        using var towardNegative = MpfrFloat.Divide(one, three, MpfrRounding.RNDD, out _);
        using var towardPositive = MpfrFloat.Divide(one, three, MpfrRounding.RNDU, out _);
        using var awayFromZero = MpfrFloat.Divide(one, three, MpfrRounding.RNDA, out _);

        await Assert.That(towardZero.ToDouble()).IsEqualTo(towardNegative.ToDouble());
        await Assert.That(towardPositive.ToDouble()).IsEqualTo(awayFromZero.ToDouble());
        await Assert.That(towardNegative.ToDouble()).IsLessThan(towardPositive.ToDouble());
    }

    [Test]
    public async Task TernarySignMatchesDirectedInexactRounding()
    {
        using var one = new MpfrFloat(1L);
        using var three = new MpfrFloat(3L);
        using var roundedUp = MpfrFloat.Divide(one, three, MpfrRounding.RNDU, out var upTernary);
        using var roundedDown = MpfrFloat.Divide(one, three, MpfrRounding.RNDD, out var downTernary);

        await Assert.That(upTernary).IsGreaterThan(0);
        await Assert.That(downTernary).IsLessThan(0);
        await Assert.That(roundedDown.ToDouble()).IsLessThan(roundedUp.ToDouble());
    }

    [Test]
    public async Task FlagsCanBeClearedAndObserveInexactAndOverflow()
    {
        try
        {
            using var one = new MpfrFloat(1L);
            using var three = new MpfrFloat(3L);

            MpfrFlags.ClearAll();
            using var inexact = MpfrFloat.Divide(one, three, MpfrRounding.RNDN, out var ternary);

            await Assert.That(ternary == 0).IsFalse();
            await Assert.That(MpfrFlags.Inexact).IsTrue();

            MpfrFlags.ClearAll();
            await AssertNoFlags(MpfrFlags.Snapshot());

            using var overflow = new MpfrFloat();
            overflow.Assign("1e999999999999999999999999999999999999999999", MpfrRounding.RNDN, out _);
            var snapshot = MpfrFlags.Snapshot();

            await Assert.That(snapshot.Overflow).IsTrue();
            await Assert.That(snapshot.Inexact).IsTrue();

            MpfrFlags.ClearAll();
            await AssertNoFlags(MpfrFlags.Snapshot());
        }
        finally
        {
            MpfrFlags.ClearAll();
        }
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

    [Test]
    [Arguments(53)]
    [Arguments(100)]
    [Arguments(256)]
    public async Task ConstantsHonorDefaultPrecisionForPi(int precisionBits)
    {
        var result = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            try
            {
                MpfrEnvironment.DefaultPrecision = precisionBits;
                using var pi = MpfrFloat.Pi;
                using var tau = MpfrFloat.Tau;
                using var e = MpfrFloat.E;

                return (Pi: pi.ToDouble(), Tau: tau.ToDouble(), E: e.ToDouble(), SignificandBits: pi.GetSignificandBitLength());
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await Assert.That(result.Pi).IsEqualTo(Math.PI);
        await Assert.That(result.Tau).IsEqualTo(2D * Math.PI);
        await Assert.That(result.E).IsEqualTo(Math.E);
        await Assert.That(result.SignificandBits).IsEqualTo(precisionBits);
    }

    [Test]
    [Arguments(53)]
    [Arguments(256)]
    public async Task TranscendentalsSatisfyCoreIdentitiesAtPrecision(int precisionBits)
    {
        var result = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            try
            {
                MpfrEnvironment.DefaultPrecision = precisionBits;
                using var zero = new MpfrFloat(0L);
                using var one = new MpfrFloat(1L);
                using var four = new MpfrFloat(4L);
                using var pi = MpfrFloat.Pi;
                using var quarterPi = MpfrFloat.Divide(pi, four);
                using var sine = MpfrFloat.Sin(quarterPi);
                using var cosine = MpfrFloat.Cos(quarterPi);
                using var sineSquared = sine * sine;
                using var cosineSquared = cosine * cosine;
                using var identity = sineSquared + cosineSquared;
                using var expZero = MpfrFloat.Exp(zero);
                using var logOne = MpfrFloat.Log(one);
                using var tangent = MpfrFloat.Tan(quarterPi);

                return (Identity: identity.ToDouble(), ExpZero: expZero.ToDouble(), LogOne: logOne.ToDouble(), TanQuarterPi: tangent.ToDouble());
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await AssertClose(result.Identity, 1D, 1E-12);
        await Assert.That(result.ExpZero).IsEqualTo(1D);
        await Assert.That(result.LogOne).IsEqualTo(0D);
        await AssertClose(result.TanQuarterPi, 1D, 1E-12);
    }

    [Test]
    public async Task TranscendentalFamiliesExposeExpectedSentinelValues()
    {
        using var zero = new MpfrFloat(0L);
        using var one = new MpfrFloat(1L);
        using var two = new MpfrFloat(2L);
        using var three = new MpfrFloat(3L);
        using var four = new MpfrFloat(4L);
        using var eight = new MpfrFloat(8L);
        using var hundred = MpfrFloat.Exp10(two);
        using var expm1Zero = MpfrFloat.Expm1(zero);
        using var log1pZero = MpfrFloat.Log1p(zero);
        using var sinhZero = zero.Sinh(MpfrRounding.RNDN, out var sinhTernary);
        using var coshZero = zero.Cosh();
        using var tanhZero = zero.Tanh();
        using var asinhZero = zero.Asinh();
        using var acosOne = one.Acos();
        using var atan2Zero = zero.Atan2(one);
        using var hypot = three.Hypot(four);
        using var cbrt = eight.Cbrt();
        using var exp2 = MpfrFloat.Exp2(three);

        await Assert.That(sinhTernary).IsEqualTo(0);
        await Assert.That(sinhZero.ToDouble()).IsEqualTo(0D);
        await Assert.That(coshZero.ToDouble()).IsEqualTo(1D);
        await Assert.That(tanhZero.ToDouble()).IsEqualTo(0D);
        await Assert.That(asinhZero.ToDouble()).IsEqualTo(0D);
        await Assert.That(acosOne.ToDouble()).IsEqualTo(0D);
        await Assert.That(atan2Zero.ToDouble()).IsEqualTo(0D);
        await Assert.That(hypot.ToDouble()).IsEqualTo(5D);
        await Assert.That(cbrt.ToDouble()).IsEqualTo(2D);
        await Assert.That(exp2.ToDouble()).IsEqualTo(8D);
        await Assert.That(hundred.ToDouble()).IsEqualTo(100D);
        await Assert.That(expm1Zero.ToDouble()).IsEqualTo(0D);
        await Assert.That(log1pZero.ToDouble()).IsEqualTo(0D);
    }

    [Test]
    public async Task GenericRoundMatchesMidpointRoundingModes()
    {
        using var positiveTie = new MpfrFloat("2.5");
        using var negativeTie = new MpfrFloat("-2.5");
        using var toEven = RoundGeneric(positiveTie, MidpointRounding.ToEven);
        using var away = RoundGeneric(positiveTie, MidpointRounding.AwayFromZero);
        using var toZero = RoundGeneric(negativeTie, MidpointRounding.ToZero);
        using var toNegative = RoundGeneric(negativeTie, MidpointRounding.ToNegativeInfinity);
        using var toPositive = RoundGeneric(negativeTie, MidpointRounding.ToPositiveInfinity);
        using var ceiling = MpfrFloat.Ceiling(negativeTie);
        using var floor = MpfrFloat.Floor(negativeTie);
        using var truncate = MpfrFloat.Truncate(negativeTie);

        await Assert.That(toEven.ToDouble()).IsEqualTo(2D);
        await Assert.That(away.ToDouble()).IsEqualTo(3D);
        await Assert.That(toZero.ToDouble()).IsEqualTo(-2D);
        await Assert.That(toNegative.ToDouble()).IsEqualTo(-3D);
        await Assert.That(toPositive.ToDouble()).IsEqualTo(-2D);
        await Assert.That(ceiling.ToDouble()).IsEqualTo(-2D);
        await Assert.That(floor.ToDouble()).IsEqualTo(-3D);
        await Assert.That(truncate.ToDouble()).IsEqualTo(-2D);
    }

    [Test]
    public async Task ExponentAndSignificandByteWritersRoundTripEndianness()
    {
        using var value = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            try
            {
                MpfrEnvironment.DefaultPrecision = 100;
                return MpfrFloat.Pi;
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        var exponentLittle = new byte[value.GetExponentByteCount()];
        var exponentBig = new byte[value.GetExponentByteCount()];
        var significandLittle = new byte[value.GetSignificandByteCount()];
        var significandBig = new byte[value.GetSignificandByteCount()];

        await Assert.That(value.TryWriteExponentLittleEndian(exponentLittle, out var exponentLittleWritten)).IsTrue();
        await Assert.That(value.TryWriteExponentBigEndian(exponentBig, out var exponentBigWritten)).IsTrue();
        await Assert.That(value.TryWriteSignificandLittleEndian(significandLittle, out var significandLittleWritten)).IsTrue();
        await Assert.That(value.TryWriteSignificandBigEndian(significandBig, out var significandBigWritten)).IsTrue();

        var exponentFromLittle = new BigInteger(exponentLittle, isUnsigned: false, isBigEndian: false);
        var exponentFromBig = new BigInteger(exponentBig, isUnsigned: false, isBigEndian: true);
        var significandFromLittle = new BigInteger(significandLittle, isUnsigned: true, isBigEndian: false);
        var significandFromBig = new BigInteger(significandBig, isUnsigned: true, isBigEndian: true);

        await Assert.That(exponentLittleWritten).IsEqualTo(exponentLittle.Length);
        await Assert.That(exponentBigWritten).IsEqualTo(exponentBig.Length);
        await Assert.That(significandLittleWritten).IsEqualTo(significandLittle.Length);
        await Assert.That(significandBigWritten).IsEqualTo(significandBig.Length);
        await Assert.That(exponentFromLittle).IsEqualTo(exponentFromBig);
        await Assert.That(significandFromLittle).IsEqualTo(significandFromBig);
        await Assert.That((int)significandFromLittle.GetBitLength()).IsEqualTo(value.GetSignificandBitLength());
    }

    private static IEnumerable<MpfrRounding> AllRoundingModes()
    {
        yield return MpfrRounding.RNDN;
        yield return MpfrRounding.RNDZ;
        yield return MpfrRounding.RNDU;
        yield return MpfrRounding.RNDD;
        yield return MpfrRounding.RNDA;
        yield return MpfrRounding.RNDF;
    }

    private static TSelf RoundGeneric<TSelf>(TSelf value, MidpointRounding mode)
        where TSelf : IFloatingPoint<TSelf>
    {
        return TSelf.Round(value, 0, mode);
    }

    private static T RunOnDedicatedThread<T>(Func<T> action)
    {
        T? result = default;
        Exception? exception = null;
        var thread = new Thread(() =>
        {
            try
            {
                result = action();
            }
            catch (Exception ex)
            {
                exception = ex;
            }
        });

        thread.Start();
        thread.Join();

        if (exception is not null)
        {
            throw exception;
        }

        return result!;
    }

    private static async Task AssertClose(double actual, double expected, double tolerance)
    {
        await Assert.That(Math.Abs(actual - expected)).IsLessThan(tolerance);
    }

    private static async Task AssertNoFlags(MpfrFlagsSnapshot snapshot)
    {
        await Assert.That(snapshot.Inexact).IsFalse();
        await Assert.That(snapshot.Overflow).IsFalse();
        await Assert.That(snapshot.Underflow).IsFalse();
        await Assert.That(snapshot.DivByZero).IsFalse();
        await Assert.That(snapshot.NaN).IsFalse();
        await Assert.That(snapshot.ERange).IsFalse();
    }
}