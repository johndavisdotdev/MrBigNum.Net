using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

/// <summary>
/// Owns native storage for one GMP <c>mpz_t</c> value.
/// </summary>
public sealed unsafe class GmpIntegerHandle : SafeHandle
{
    private static readonly nuint MpzStructSize = (nuint)Marshal.SizeOf<__mpz_struct>();

    /// <summary>
    /// Initializes a new GMP integer with the default precision.
    /// </summary>
    public GmpIntegerHandle()
        : this(bitCount: 0)
    {
    }

    /// <summary>
    /// Initializes a new GMP integer with at least <paramref name="bitCount" /> bits allocated.
    /// </summary>
    /// <param name="bitCount">Minimum number of bits to preallocate, or zero for GMP's default.</param>
    public GmpIntegerHandle(ulong bitCount)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        var allocated = NativeMemory.AllocZeroed(MpzStructSize);
        SetHandle((IntPtr)allocated);

        try
        {
            if (bitCount == 0)
            {
                GmpNative.Initialize(this);
            }
            else
            {
                GmpNative.Initialize(this, bitCount);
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

        GmpNative.ClearUnchecked(handle);
        NativeMemory.Free((void*)handle);
        handle = IntPtr.Zero;
        return true;
    }
}