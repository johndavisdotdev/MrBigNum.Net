using System.Runtime.InteropServices;

namespace Mpfr.Net.Native;

/// <summary>Owns an MPFR floating-point value initialized by <c>mpfr_init2</c>.</summary>
public sealed class MpfrFloatHandle : SafeHandle
{
    private __mpfr_struct _value;

    /// <summary>Initializes a new MPFR value with the default 53-bit precision.</summary>
    public MpfrFloatHandle()
        : this(precisionBits: 53)
    {
    }

    /// <summary>Initializes a new MPFR value with the requested precision.</summary>
    /// <param name="precisionBits">Precision in bits.</param>
    public MpfrFloatHandle(int precisionBits)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        MpfrNative.Init2(ref _value, new CLong(precisionBits));
        SetHandle(new IntPtr(1));
    }

    /// <inheritdoc />
    public override bool IsInvalid => handle == IntPtr.Zero;

    internal __mpfr_struct DangerousGetSnapshot()
    {
        ThrowIfDisposed();

        return _value;
    }

    /// <inheritdoc />
    protected override bool ReleaseHandle()
    {
        if (!IsInvalid)
        {
            MpfrNative.Clear(ref _value);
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