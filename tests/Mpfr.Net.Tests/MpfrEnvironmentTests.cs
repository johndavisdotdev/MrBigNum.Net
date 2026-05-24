using System.Runtime.ExceptionServices;
using Mpfr.Net;

namespace Mpfr.Net.Tests;

public sealed class MpfrEnvironmentTests
{
    [Test]
    public async Task DefaultPrecisionRoundTripsOnDedicatedThread()
    {
        var result = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            var requested = original == 113 ? 127 : 113;

            try
            {
                MpfrEnvironment.DefaultPrecision = requested;
                return (Requested: requested, Observed: MpfrEnvironment.DefaultPrecision);
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await Assert.That(result.Observed).IsEqualTo(result.Requested);
    }

    [Test]
    public async Task PrecisionScopeRestoresAfterDisposeAndException()
    {
        var result = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            var requested = original == 151 ? 163 : 151;
            var sawException = false;

            try
            {
                try
                {
                    using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(requested));
                    if (MpfrEnvironment.DefaultPrecision != requested)
                    {
                        throw new InvalidOperationException("The precision scope was not applied.");
                    }

                    throw new ArithmeticException("force scope disposal");
                }
                catch (ArithmeticException)
                {
                    sawException = true;
                }

                return (Original: original, sawException, Restored: MpfrEnvironment.DefaultPrecision);
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await Assert.That(result.sawException).IsTrue();
        await Assert.That(result.Restored).IsEqualTo(result.Original);
    }

    [Test]
    public async Task MpfrFloatConstructorUsesDefaultPrecisionPolicy()
    {
        var lowPrecision = CreateWithTemporaryDefaultPrecision(4, "1.1");
        var highPrecision = CreateWithTemporaryDefaultPrecision(64, "1.1");

        await Assert.That(lowPrecision).IsNotEqualTo(highPrecision);
    }

    [Test]
    public async Task FreeCacheCanBeCalledRepeatedly()
    {
        MpfrEnvironment.FreeCache(MpfrFreeCacheKind.None);
        MpfrEnvironment.FreeCache();
        MpfrEnvironment.FreeCache(MpfrFreeCacheKind.Local | MpfrFreeCacheKind.Global);

        await Assert.That(MpfrEnvironment.DefaultPrecision).IsGreaterThanOrEqualTo(MpfrEnvironment.MinPrecision);
    }

    [Test]
    public async Task DefaultPrecisionIsThreadAffine()
    {
        var result = RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            var mainPrecision = original == 191 ? 193 : 191;
            var workerPrecision = 257;
            var workerInitial = 0;
            var workerObserved = 0;

            try
            {
                MpfrEnvironment.DefaultPrecision = mainPrecision;
                var worker = new Thread(() =>
                {
                    var workerOriginal = MpfrEnvironment.DefaultPrecision;
                    try
                    {
                        workerInitial = workerOriginal;
                        MpfrEnvironment.DefaultPrecision = workerPrecision;
                        workerObserved = MpfrEnvironment.DefaultPrecision;
                    }
                    finally
                    {
                        MpfrEnvironment.DefaultPrecision = workerOriginal;
                    }
                });

                worker.Start();
                worker.Join();

                return (mainPrecision, MainAfterWorker: MpfrEnvironment.DefaultPrecision, workerInitial, workerObserved);
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });

        await Assert.That(result.MainAfterWorker).IsEqualTo(result.mainPrecision);
        await Assert.That(result.workerObserved).IsEqualTo(257);
        await Assert.That(result.workerInitial).IsNotEqualTo(result.mainPrecision);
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

    private static double CreateWithTemporaryDefaultPrecision(int precisionBits, string value)
    {
        return RunOnDedicatedThread(() =>
        {
            var original = MpfrEnvironment.DefaultPrecision;
            try
            {
                MpfrEnvironment.DefaultPrecision = precisionBits;
                using var number = new MpfrFloat(value);
                return number.ToDouble();
            }
            finally
            {
                MpfrEnvironment.DefaultPrecision = original;
            }
        });
    }
}