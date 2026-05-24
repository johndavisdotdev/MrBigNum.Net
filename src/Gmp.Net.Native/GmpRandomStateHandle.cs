using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

/// <summary>GMP random state initialization algorithm.</summary>
public enum GmpRandomStateAlgorithm
{
    /// <summary>Use GMP's default random algorithm.</summary>
    Default,

    /// <summary>Use GMP's Mersenne Twister random algorithm.</summary>
    MersenneTwister,
}

/// <summary>
/// Owns native storage for one GMP <c>gmp_randstate_t</c> value.
/// </summary>
public sealed unsafe class GmpRandomStateHandle : SafeHandle
{
    private static readonly nuint RandStateStructSize = (nuint)Marshal.SizeOf<__gmp_randstate_struct>();

    /// <summary>Initializes a new GMP random state.</summary>
    public GmpRandomStateHandle(GmpRandomStateAlgorithm algorithm = GmpRandomStateAlgorithm.Default)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        var allocated = NativeMemory.AllocZeroed(RandStateStructSize);
        SetHandle((IntPtr)allocated);

        try
        {
            if (algorithm == GmpRandomStateAlgorithm.MersenneTwister)
            {
                GmpNative.InitializeMersenneTwister(this);
            }
            else
            {
                GmpNative.InitializeDefault(this);
            }
        }
        catch
        {
            NativeMemory.Free(allocated);
            SetHandle(IntPtr.Zero);
            throw;
        }
    }

    /// <inheritdoc />
    public override bool IsInvalid => handle == IntPtr.Zero;

    /// <inheritdoc />
    protected override bool ReleaseHandle()
    {
        if (handle == IntPtr.Zero)
        {
            return true;
        }

        GmpNative.ClearRandomStateUnchecked(handle);
        NativeMemory.Free((void*)handle);
        handle = IntPtr.Zero;
        return true;
    }
}