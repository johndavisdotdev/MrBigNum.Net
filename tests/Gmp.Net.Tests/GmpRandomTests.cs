namespace Gmp.Net.Tests;

public sealed class GmpRandomTests
{
    [Test]
    public async Task MersenneTwisterSeedProducesDeterministicStream()
    {
        using var first = new GmpRandom(GmpRandomAlgorithm.MersenneTwister);
        using var second = new GmpRandom(GmpRandomAlgorithm.MersenneTwister);
        first.Seed(123456UL);
        second.Seed(123456UL);

        using var firstA = first.NextBits(128);
        using var firstB = first.NextBits(128);
        using var secondA = second.NextBits(128);
        using var secondB = second.NextBits(128);

        await Assert.That(firstA).IsEqualTo(secondA);
        await Assert.That(firstB).IsEqualTo(secondB);
    }

    [Test]
    public async Task NextBitsProducesNonNegativeValuesBelowRequestedPowerOfTwo()
    {
        using var random = new GmpRandom();
        random.Seed(7UL);
        using var upperBound = new GmpInteger(1) << 32;
        using var value = random.NextBits(32);
        using var zero = new GmpInteger(0);

        await Assert.That(value >= zero).IsTrue();
        await Assert.That(value < upperBound).IsTrue();
    }

    [Test]
    public async Task NextBelowRespectsUpperBound()
    {
        using var random = new GmpRandom(GmpRandomAlgorithm.MersenneTwister);
        using var bound = new GmpInteger(97);
        using var zero = new GmpInteger(0);
        random.Seed(42UL);

        for (var i = 0; i < 32; i++)
        {
            using var value = random.NextBelow(bound);
            await Assert.That(value >= zero).IsTrue();
            await Assert.That(value < bound).IsTrue();
        }
    }

    [Test]
    public async Task InvalidRandomArgumentsThrowManagedExceptions()
    {
        using var random = new GmpRandom();
        using var zero = new GmpInteger(0);
        var bitsThrew = false;
        var belowThrew = false;

        try
        {
            using var unused = random.NextBits(-1);
        }
        catch (ArgumentOutOfRangeException)
        {
            bitsThrew = true;
        }

        try
        {
            using var unused = random.NextBelow(zero);
        }
        catch (ArgumentOutOfRangeException)
        {
            belowThrew = true;
        }

        await Assert.That(bitsThrew).IsTrue();
        await Assert.That(belowThrew).IsTrue();
    }
}