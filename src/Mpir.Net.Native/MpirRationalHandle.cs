using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

/// <summary>Owns an MPIR rational value initialized by <c>__gmpq_init</c>.</summary>
public sealed class MpirRationalHandle : SafeHandle
{
    private __mpq_struct _value;

    /// <summary>Initializes a new MPIR rational value.</summary>
    public MpirRationalHandle()
        : base(IntPtr.Zero, ownsHandle: true)
    {
        MpirNativeMethods.RationalInit(ref _value);
        SetHandle(new IntPtr(1));
    }

    /// <inheritdoc />
    public override bool IsInvalid => handle == IntPtr.Zero;

    internal ref __mpq_struct DangerousGetReference()
    {
        ThrowIfDisposed();
        return ref _value;
    }

    /// <inheritdoc />
    protected override bool ReleaseHandle()
    {
        if (!IsInvalid)
        {
            MpirNativeMethods.RationalClear(ref _value);
            _value = default;
            SetHandle(IntPtr.Zero);
        }

        return true;
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(IsClosed || IsInvalid, this);
    }
}