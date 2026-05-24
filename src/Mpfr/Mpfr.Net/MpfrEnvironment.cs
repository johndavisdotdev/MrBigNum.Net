using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>Provides MPFR process and precision policy helpers.</summary>
public static class MpfrEnvironment
{
    /// <summary>The smallest precision accepted by MPFR, in bits.</summary>
    public const int MinPrecision = 1;

    /// <summary>The largest precision representable by MPFR's managed <c>mpfr_prec_t</c> binding, in bits.</summary>
    public const int MaxPrecision = int.MaxValue - 256;

    /// <summary>Gets or sets MPFR's default precision for values initialized on the current native thread.</summary>
    /// <remarks>
    /// MPFR stores the default precision in thread-local state when the native library is built with
    /// thread support. New <see cref="MpfrFloat" /> instances without an explicit precision use this value.
    /// </remarks>
    public static int DefaultPrecision
    {
        get => MpfrNative.GetDefaultPrecision();
        set
        {
            ValidatePrecision(value);
            MpfrNative.SetDefaultPrecision(value);
        }
    }

    /// <summary>Clears MPFR's local and global caches.</summary>
    /// <param name="cacheKind">The cache categories to clear.</param>
    public static void FreeCache(MpfrFreeCacheKind cacheKind = MpfrFreeCacheKind.All)
    {
        ValidateCacheKind(cacheKind);
        MpfrNative.FreeCache((int)cacheKind);
    }

    /// <summary>Temporarily overrides <see cref="DefaultPrecision" /> and restores it when disposed.</summary>
    /// <param name="scope">The precision override to apply on the current native thread.</param>
    /// <returns>An <see cref="IDisposable" /> scope that restores the previous default precision.</returns>
    public static IDisposable UsingScope(MpfrPrecisionScope scope)
    {
        return new DefaultPrecisionScope(scope.PrecisionBits);
    }

    internal static void ValidatePrecision(int precisionBits)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(precisionBits, MinPrecision);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(precisionBits, MaxPrecision);
    }

    private static void ValidateCacheKind(MpfrFreeCacheKind cacheKind)
    {
        const MpfrFreeCacheKind validKinds = MpfrFreeCacheKind.Local | MpfrFreeCacheKind.Global;
        if ((cacheKind & ~validKinds) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cacheKind), cacheKind, "The cache kind contains unsupported MPFR cache flags.");
        }
    }

    private sealed class DefaultPrecisionScope : IDisposable
    {
        private readonly int _previousPrecision;
        private bool _disposed;

        internal DefaultPrecisionScope(int precisionBits)
        {
            _previousPrecision = DefaultPrecision;
            DefaultPrecision = precisionBits;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            DefaultPrecision = _previousPrecision;
            _disposed = true;
        }
    }
}

/// <summary>Identifies which MPFR cache categories should be cleared.</summary>
[Flags]
public enum MpfrFreeCacheKind
{
    /// <summary>No caches are cleared.</summary>
    None = 0,

    /// <summary>Clears MPFR's local cache.</summary>
    Local = 1,

    /// <summary>Clears MPFR's global cache.</summary>
    Global = 2,

    /// <summary>Clears MPFR's local and global caches.</summary>
    All = Local | Global,
}

/// <summary>Describes a temporary MPFR default precision override.</summary>
public readonly record struct MpfrPrecisionScope
{
    /// <summary>Initializes a new precision scope descriptor.</summary>
    /// <param name="precisionBits">The temporary default precision, in bits.</param>
    public MpfrPrecisionScope(int precisionBits)
    {
        MpfrEnvironment.ValidatePrecision(precisionBits);
        PrecisionBits = precisionBits;
    }

    /// <summary>Gets the temporary default precision, in bits.</summary>
    public int PrecisionBits { get; }
}