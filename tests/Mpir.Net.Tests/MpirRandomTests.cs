using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpir.Net.Tests;

public sealed class MpirRandomTests
{
    [Test]
    public async Task MersenneTwisterSeedProducesDeterministicStream()
    {
        using var first = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        using var second = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        first.Seed(123UL);
        second.Seed(123UL);

        using var firstValue = first.NextBits(64);
        using var secondValue = second.NextBits(64);
        using var firstNext = first.NextBits(64);
        using var secondNext = second.NextBits(64);

        await Assert.That(firstValue).IsEqualTo(secondValue);
        await Assert.That(firstNext).IsEqualTo(secondNext);
    }

    [Test]
    public async Task NextBitsReturnsNonNegativeValueBelowPowerOfTwo()
    {
        using var random = new MpirRandom();
        random.Seed(42UL);
        using var value = random.NextBits(16);
        using var zero = new MpirInteger();
        using var upperBound = new MpirInteger(1 << 16);

        await Assert.That(value >= zero).IsTrue();
        await Assert.That(value < upperBound).IsTrue();
    }

    [Test]
    public async Task NextBelowRespectsUpperBoundAndSeed()
    {
        using var first = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        using var second = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
        using var bound = new MpirInteger(97);
        using var zero = new MpirInteger();
        first.Seed(999UL);
        second.Seed(999UL);

        using var firstValue = first.NextBelow(bound);
        using var secondValue = second.NextBelow(bound);

        await Assert.That(firstValue).IsEqualTo(secondValue);
        await Assert.That(firstValue >= zero).IsTrue();
        await Assert.That(firstValue < bound).IsTrue();
    }

    [Test]
    public async Task InvalidArgumentsAndDisposedUseThrowManagedExceptions()
    {
        using var random = new MpirRandom();
        using var zero = new MpirInteger();
        var negativeBitsThrew = false;
        var zeroBoundThrew = false;
        var disposedThrew = false;

        try { using var _ = random.NextBits(-1); }
        catch (ArgumentOutOfRangeException) { negativeBitsThrew = true; }

        try { using var _ = random.NextBelow(zero); }
        catch (ArgumentOutOfRangeException) { zeroBoundThrew = true; }

        var disposed = new MpirRandom();
        disposed.Dispose();
        try { disposed.Seed(1UL); }
        catch (ObjectDisposedException) { disposedThrew = true; }

        await Assert.That(negativeBitsThrew).IsTrue();
        await Assert.That(zeroBoundThrew).IsTrue();
        await Assert.That(disposedThrew).IsTrue();
    }
}