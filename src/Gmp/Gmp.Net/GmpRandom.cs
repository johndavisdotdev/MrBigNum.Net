using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>GMP random state algorithm.</summary>
public enum GmpRandomAlgorithm
{
    /// <summary>Use GMP's default random algorithm.</summary>
    Default,

    /// <summary>Use GMP's Mersenne Twister random algorithm.</summary>
    MersenneTwister,
}

/// <summary>
/// Managed owner for a GMP <c>gmp_randstate_t</c> pseudo-random source.
/// </summary>
public sealed class GmpRandom : IDisposable
{
    private readonly GmpRandomStateHandle _handle;

    /// <summary>Initializes a new random source using GMP's default algorithm.</summary>
    public GmpRandom()
        : this(GmpRandomAlgorithm.Default)
    {
    }

    /// <summary>Initializes a new random source using the supplied algorithm.</summary>
    public GmpRandom(GmpRandomAlgorithm algorithm)
    {
        _handle = new GmpRandomStateHandle(algorithm switch
        {
            GmpRandomAlgorithm.Default => GmpRandomStateAlgorithm.Default,
            GmpRandomAlgorithm.MersenneTwister => GmpRandomStateAlgorithm.MersenneTwister,
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unknown random algorithm."),
        });
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Seeds the random source.</summary>
    public void Seed(ulong seed) => GmpNative.Seed(_handle, seed);

    /// <summary>Returns a uniformly distributed non-negative integer below 2^<paramref name="bits" />.</summary>
    public GmpInteger NextBits(int bits)
    {
        if (bits < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bits), bits, "Bit count must be non-negative.");
        }

        var handle = new GmpIntegerHandle(bits == 0 ? 0UL : (ulong)bits);
        try
        {
            GmpNative.RandomBits(handle, _handle, bits);
            return new GmpInteger(handle);
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    /// <summary>Returns a uniformly distributed non-negative integer less than <paramref name="bound" />.</summary>
    public GmpInteger NextBelow(GmpInteger bound)
    {
        ArgumentNullException.ThrowIfNull(bound);
        if (GmpNative.Sign(bound.Handle) <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bound), bound, "Bound must be positive.");
        }

        var handle = new GmpIntegerHandle();
        try
        {
            GmpNative.RandomBelow(handle, _handle, bound.Handle);
            return new GmpInteger(handle);
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }
}