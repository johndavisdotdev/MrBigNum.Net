using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

/// <summary>
/// Owns native storage for one GMP <c>mpq_t</c> rational value.
/// </summary>
public sealed unsafe class GmpRationalHandle : SafeHandle
{
    private static readonly nuint MpqStructSize = (nuint)Marshal.SizeOf<__mpq_struct>();

    /// <summary>Initializes a new GMP rational value to zero.</summary>
    public GmpRationalHandle()
        : base(IntPtr.Zero, ownsHandle: true)
    {
        var allocated = NativeMemory.AllocZeroed(MpqStructSize);
        SetHandle((IntPtr)allocated);

        try
        {
            GmpNative.Initialize(this);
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

        GmpNative.ClearRationalUnchecked(handle);
        NativeMemory.Free((void*)handle);
        handle = IntPtr.Zero;
        return true;
    }
}