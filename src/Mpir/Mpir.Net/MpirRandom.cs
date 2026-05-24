using Mpir.Net.Native;

namespace Mpir.Net;

/// <summary>Identifies the MPIR random algorithm used to initialize a random state.</summary>
public enum MpirRandomAlgorithm
{
    /// <summary>MPIR's default random algorithm.</summary>
    Default,

    /// <summary>MPIR's Mersenne Twister random algorithm.</summary>
    MersenneTwister,
}

/// <summary>Represents an MPIR pseudo-random source.</summary>
public sealed class MpirRandom : IDisposable
{
    private MpirRandomStateHandle? _handle;

    /// <summary>Initializes a new random source with MPIR's default algorithm.</summary>
    public MpirRandom()
        : this(MpirRandomAlgorithm.Default)
    {
    }

    /// <summary>Initializes a new random source with the requested algorithm.</summary>
    public MpirRandom(MpirRandomAlgorithm algorithm)
    {
        _handle = algorithm switch
        {
            MpirRandomAlgorithm.Default => new MpirRandomStateHandle(),
            MpirRandomAlgorithm.MersenneTwister => MpirRandomStateHandle.CreateMersenneTwister(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Unknown MPIR random algorithm."),
        };
    }

    private MpirRandomStateHandle Handle => _handle ?? throw new ObjectDisposedException(nameof(MpirRandom));

    /// <inheritdoc />
    public void Dispose()
    {
        _handle?.Dispose();
        _handle = null;
        GC.SuppressFinalize(this);
    }

    /// <summary>Seeds this random source from an unsigned machine integer.</summary>
    public void Seed(ulong seed) => MpirNative.RandomSeed(Handle, seed);

    /// <summary>Returns a uniformly distributed non-negative integer with up to <paramref name="bits" /> bits.</summary>
    public MpirInteger NextBits(int bits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bits);
        var result = new MpirInteger();
        try
        {
            MpirNative.RandomBits(result.Handle, Handle, bits);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Returns a uniformly distributed non-negative integer less than <paramref name="bound" />.</summary>
    public MpirInteger NextBelow(MpirInteger bound)
    {
        ArgumentNullException.ThrowIfNull(bound);
        if (MpirNative.Sign(bound.Handle) <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bound), bound, "Bound must be positive.");
        }

        var result = new MpirInteger();
        try
        {
            MpirNative.RandomBelow(result.Handle, Handle, bound.Handle);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }
}