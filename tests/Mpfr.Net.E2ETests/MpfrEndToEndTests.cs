using System.Runtime.ExceptionServices;
using Mpfr.Net;

namespace Mpfr.Net.E2ETests;

public sealed class MpfrEndToEndTests
{
    private const string KnownPiPrefix = "3.14159265358979323846264338327950288419716939937510";
    private static readonly string[] IdentityInputs = ["0.125", "1.75", "3.5"];
    private static readonly MpfrRounding[] DirectedRoundingModes = [MpfrRounding.RNDN, MpfrRounding.RNDZ, MpfrRounding.RNDU, MpfrRounding.RNDD];

    [Test]
    public async Task PiAtThousandBitPrecisionStartsWithKnownPrefix()
    {
        var piText = RunOnDedicatedThread(() =>
        {
            using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(1000));
            using var pi = MpfrFloat.Pi;

            return pi.ToString();
        });

        await Assert.That(KnownPiPrefix.Length).IsGreaterThanOrEqualTo(50);
        await Assert.That(piText.StartsWith(KnownPiPrefix, StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [Arguments(53)]
    [Arguments(256)]
    [Arguments(1024)]
    public async Task TranscendentalIdentitiesHoldAcrossPrecisionBattery(int precisionBits)
    {
        var errors = RunOnDedicatedThread(() =>
        {
            using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(precisionBits));
            using var seven = new MpfrFloat(7L);
            using var pi = MpfrFloat.Pi;
            using var angle = MpfrFloat.Divide(pi, seven);
            using var sine = angle.Sin();
            using var cosine = angle.Cos();
            using var sineSquared = sine * sine;
            using var cosineSquared = cosine * cosine;
            using var pythagorean = sineSquared + cosineSquared;

            var sinCosError = AbsoluteDifference(pythagorean, 1D);
            var maxLogExpError = 0D;
            var maxExpLogError = 0D;

            foreach (var text in IdentityInputs)
            {
                using var x = new MpfrFloat(text);
                using var exp = x.Exp();
                using var logExp = exp.Log();
                using var logExpDiff = logExp - x;
                maxLogExpError = Math.Max(maxLogExpError, Math.Abs(logExpDiff.ToDouble()));

                using var log = x.Log();
                using var expLog = log.Exp();
                using var expLogDiff = expLog - x;
                maxExpLogError = Math.Max(maxExpLogError, Math.Abs(expLogDiff.ToDouble()));
            }

            return (sinCosError, maxLogExpError, maxExpLogError);
        });

        await Assert.That(errors.sinCosError).IsLessThan(1E-12);
        await Assert.That(errors.maxLogExpError).IsLessThan(1E-12);
        await Assert.That(errors.maxExpLogError).IsLessThan(1E-12);
    }

    [Test]
    public async Task RoundingModesReturnExpectedTernarySignsForInexactPositiveDivision()
    {
        var observations = RunOnDedicatedThread(() =>
        {
            using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(8));
            using var one = new MpfrFloat(1L);
            using var three = new MpfrFloat(3L);
            var result = new List<(MpfrRounding Mode, int Ternary, double Value)>(DirectedRoundingModes.Length);

            foreach (var mode in DirectedRoundingModes)
            {
                using var quotient = MpfrFloat.Divide(one, three, mode, out var ternary);
                result.Add((mode, ternary, quotient.ToDouble()));
            }

            return result;
        });

        var nearest = observations.Single(item => item.Mode == MpfrRounding.RNDN);
        var towardZero = observations.Single(item => item.Mode == MpfrRounding.RNDZ);
        var towardPositive = observations.Single(item => item.Mode == MpfrRounding.RNDU);
        var towardNegative = observations.Single(item => item.Mode == MpfrRounding.RNDD);

        await Assert.That(observations.Count).IsEqualTo(4);
        await Assert.That(nearest.Ternary).IsGreaterThan(0);
        await Assert.That(towardZero.Ternary).IsLessThan(0);
        await Assert.That(towardPositive.Ternary).IsGreaterThan(0);
        await Assert.That(towardNegative.Ternary).IsLessThan(0);
        await Assert.That(towardNegative.Value).IsEqualTo(towardZero.Value);
        await Assert.That(towardZero.Value).IsLessThan(towardPositive.Value);
        await Assert.That(nearest.Value).IsEqualTo(towardPositive.Value);
    }

    [Test]
    public async Task DefaultPrecisionScopesNestAndRestoreAfterException()
    {
        var observed = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            var outer = 0;
            var afterInner = 0;
            var afterException = 0;
            var afterOuter = 0;
            var caught = false;

            try
            {
                using (MpfrEnvironment.UsingScope(new MpfrPrecisionScope(128)))
                {
                    outer = MpfrEnvironment.DefaultPrecision;
                    using (MpfrEnvironment.UsingScope(new MpfrPrecisionScope(256)))
                    {
                        var inner = MpfrEnvironment.DefaultPrecision;
                        if (inner != 256)
                        {
                            throw new InvalidOperationException("Inner precision scope was not applied.");
                        }
                    }

                    afterInner = MpfrEnvironment.DefaultPrecision;
                    try
                    {
                        using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(384));
                        throw new ArithmeticException("force scope disposal");
                    }
                    catch (ArithmeticException)
                    {
                        caught = true;
                    }

                    afterException = MpfrEnvironment.DefaultPrecision;
                }

                afterOuter = MpfrEnvironment.DefaultPrecision;
                return (original, outer, afterInner, afterException, afterOuter, caught);
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await Assert.That(observed.outer).IsEqualTo(128);
        await Assert.That(observed.afterInner).IsEqualTo(128);
        await Assert.That(observed.afterException).IsEqualTo(128);
        await Assert.That(observed.afterOuter).IsEqualTo(observed.original);
        await Assert.That(observed.caught).IsTrue();

        var restored = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            using (MpfrEnvironment.UsingScope(new MpfrPrecisionScope(192)))
            {
                _ = MpfrEnvironment.DefaultPrecision;
            }

            return (original, afterScope: MpfrEnvironment.DefaultPrecision);
        });

        await Assert.That(restored.afterScope).IsEqualTo(restored.original);
    }

    [Test]
    public async Task Ieee754SpecialValuesPropagateThroughPublicApi()
    {
        using var nan = MpfrFloat.NaN;
        using var one = MpfrFloat.One;
        using var positiveInfinity = MpfrFloat.PositiveInfinity;
        using var negativeInfinity = MpfrFloat.NegativeInfinity;
        using var nanSum = nan + one;
        using var positiveOverflowStyle = positiveInfinity + one;
        using var negativeOverflowStyle = negativeInfinity - one;
        using var indeterminateInfinity = positiveInfinity + negativeInfinity;
        using var subnormalDoubleInput = new MpfrFloat(double.Epsilon);

        await Assert.That(MpfrFloat.IsNaN(nanSum)).IsTrue();
        await Assert.That(MpfrFloat.IsPositiveInfinity(positiveOverflowStyle)).IsTrue();
        await Assert.That(MpfrFloat.IsNegativeInfinity(negativeOverflowStyle)).IsTrue();
        await Assert.That(MpfrFloat.IsNaN(indeterminateInfinity)).IsTrue();
        await Assert.That(MpfrFloat.IsFinite(subnormalDoubleInput)).IsTrue();
        await Assert.That(MpfrFloat.IsPositive(subnormalDoubleInput)).IsTrue();
        await Assert.That(MpfrFloat.IsSubnormal(subnormalDoubleInput)).IsFalse();
        await Assert.That(subnormalDoubleInput.ToDouble()).IsEqualTo(double.Epsilon);
    }

    [Test]
    public async Task FreeCacheBetweenScenariosDoesNotChangeSubsequentResults()
    {
        var prefixes = RunOnDedicatedThread(() =>
        {
            using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(1000));
            var first = PiPrefix();

            MpfrEnvironment.FreeCache(MpfrFreeCacheKind.Local);
            var afterLocal = PiPrefix();

            MpfrEnvironment.FreeCache(MpfrFreeCacheKind.Local | MpfrFreeCacheKind.Global);
            var afterAll = PiPrefix();

            return (first, afterLocal, afterAll);
        });

        await Assert.That(prefixes.first).IsEqualTo(KnownPiPrefix);
        await Assert.That(prefixes.afterLocal).IsEqualTo(KnownPiPrefix);
        await Assert.That(prefixes.afterAll).IsEqualTo(KnownPiPrefix);
    }

    private static string PiPrefix()
    {
        using var pi = MpfrFloat.Pi;
        return pi.ToString()[..KnownPiPrefix.Length];
    }

    private static double AbsoluteDifference(MpfrFloat value, double expected)
    {
        using var expectedValue = new MpfrFloat(expected);
        using var difference = value - expectedValue;
        return Math.Abs(difference.ToDouble());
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
            ExceptionDispatchInfo.Capture(exception).Throw();
        }

        return result!;
    }
}