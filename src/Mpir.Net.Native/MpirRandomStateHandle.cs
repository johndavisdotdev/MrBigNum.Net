using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

/// <summary>Owns an MPIR random state initialized by <c>gmp_randinit_*</c>.</summary>
public sealed class MpirRandomStateHandle : SafeHandle
{
    private __gmp_randstate_struct _value;

    /// <summary>Initializes a new MPIR random state with the default algorithm.</summary>
    public MpirRandomStateHandle()
        : this(useMersenneTwister: false)
    {
    }

    private MpirRandomStateHandle(bool useMersenneTwister)
        : base(IntPtr.Zero, ownsHandle: true)
    {
        if (useMersenneTwister)
        {
            MpirNativeMethods.RandomInitMersenneTwister(ref _value);
        }
        else
        {
            MpirNativeMethods.RandomInitDefault(ref _value);
        }

        SetHandle(new IntPtr(1));
    }

    /// <inheritdoc />
    public override bool IsInvalid => handle == IntPtr.Zero;

    /// <summary>Creates a new MPIR random state with the Mersenne Twister algorithm.</summary>
    public static MpirRandomStateHandle CreateMersenneTwister() => new(useMersenneTwister: true);

    internal ref __gmp_randstate_struct DangerousGetReference()
    {
        ThrowIfDisposed();
        return ref _value;
    }

    /// <inheritdoc />
    protected override bool ReleaseHandle()
    {
        if (!IsInvalid)
        {
            MpirNativeMethods.RandomClear(ref _value);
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