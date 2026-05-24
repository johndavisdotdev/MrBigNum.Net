using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

/// <summary>Owns an MPIR integer value initialized by <c>__gmpz_init</c>.</summary>
public sealed class MpirIntegerHandle : SafeHandle
{
    private __mpz_struct _value;

    /// <summary>Initializes a new MPIR integer value.</summary>
    public MpirIntegerHandle()
        : base(IntPtr.Zero, ownsHandle: true)
    {
        MpirNativeMethods.Init(ref _value);
        SetHandle(new IntPtr(1));
    }

    /// <inheritdoc />
    public override bool IsInvalid => handle == IntPtr.Zero;

    /// <summary>Copies the value from another MPIR integer.</summary>
    /// <param name="source">The initialized source integer.</param>
    public void Set(MpirIntegerHandle source)
    {
        ArgumentNullException.ThrowIfNull(source);
        ThrowIfDisposed();
        source.ThrowIfDisposed();

        MpirNativeMethods.Set(ref _value, ref source._value);
    }

    /// <summary>Sets this integer from an unsigned 64-bit MPIR UI value.</summary>
    /// <param name="value">The value to assign.</param>
    public void SetUnsigned(ulong value)
    {
        ThrowIfDisposed();

        MpirNativeMethods.SetUnsigned(ref _value, value);
    }

    internal __mpz_struct DangerousGetSnapshot()
    {
        ThrowIfDisposed();

        return _value;
    }

    internal ref __mpz_struct DangerousGetReference()
    {
        ThrowIfDisposed();

        return ref _value;
    }

    /// <inheritdoc />
    protected override bool ReleaseHandle()
    {
        if (!IsInvalid)
        {
            MpirNativeMethods.Clear(ref _value);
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