using Mpir.Net.Native;

namespace Mpir.Net;

/// <summary>Represents an arbitrary-precision MPIR integer.</summary>
public sealed partial class MpirInteger : IDisposable, IEquatable<MpirInteger>, IComparable<MpirInteger>, IFormattable, ISpanFormattable, IUtf8SpanFormattable, IParsable<MpirInteger>, ISpanParsable<MpirInteger>, IUtf8SpanParsable<MpirInteger>
{
    private MpirIntegerHandle? _handle;

    /// <summary>Initializes a new MPIR integer with value zero.</summary>
    public MpirInteger()
    {
        _handle = new MpirIntegerHandle();
    }

    /// <summary>Initializes a new MPIR integer from a signed 32-bit value.</summary>
    public MpirInteger(int value)
        : this((long)value)
    {
    }

    /// <summary>Initializes a new MPIR integer from an unsigned 32-bit value.</summary>
    public MpirInteger(uint value)
        : this((ulong)value)
    {
    }

    /// <summary>Initializes a new MPIR integer from a signed 64-bit value.</summary>
    public MpirInteger(long value)
        : this()
    {
        SetSigned(value);
    }

    /// <summary>Initializes a new MPIR integer from an unsigned 64-bit value.</summary>
    public MpirInteger(ulong value)
        : this()
    {
        Handle.SetUnsigned(value);
    }

    /// <summary>Initializes a new MPIR integer by copying another value.</summary>
    public MpirInteger(MpirInteger value)
        : this()
    {
        ArgumentNullException.ThrowIfNull(value);

        MpirNative.Set(Handle, value.Handle);
    }

    internal MpirIntegerHandle Handle => _handle ?? throw new ObjectDisposedException(nameof(MpirInteger));

    /// <inheritdoc />
    public void Dispose()
    {
        _handle?.Dispose();
        _handle = null;
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public int CompareTo(MpirInteger? other)
    {
        return other is null ? 1 : MpirNative.Compare(Handle, other.Handle);
    }

    /// <inheritdoc />
    public bool Equals(MpirInteger? other)
    {
        return ReferenceEquals(this, other) || (other is not null && MpirNative.Compare(Handle, other.Handle) == 0);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is MpirInteger other && Equals(other);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return StringComparer.Ordinal.GetHashCode(ToString());
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return MpirNative.ToString(Handle);
    }

    /// <summary>Returns a copy of <paramref name="value" />.</summary>
    public static MpirInteger operator +(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new MpirInteger(value);
    }

    /// <summary>Adds two MPIR integers.</summary>
    public static MpirInteger operator +(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.Add);

    /// <summary>Subtracts one MPIR integer from another.</summary>
    public static MpirInteger operator -(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.Subtract);

    /// <summary>Negates an MPIR integer.</summary>
    public static MpirInteger operator -(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Create(result => MpirNative.Negate(result, value.Handle));
    }

    /// <summary>Multiplies two MPIR integers.</summary>
    public static MpirInteger operator *(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.Multiply);

    /// <summary>Divides two MPIR integers using truncation toward zero.</summary>
    public static MpirInteger operator /(MpirInteger left, MpirInteger right)
    {
        ThrowIfZero(right);

        return CreateBinary(left, right, MpirNative.DivideTruncate);
    }

    /// <summary>Computes the remainder after division using truncation toward zero.</summary>
    public static MpirInteger operator %(MpirInteger left, MpirInteger right)
    {
        ThrowIfZero(right);

        return CreateBinary(left, right, MpirNative.RemainderTruncate);
    }

    /// <summary>Increments an MPIR integer by one.</summary>
    public static MpirInteger operator ++(MpirInteger value)
    {
        using var one = new MpirInteger(1);
        return value + one;
    }

    /// <summary>Decrements an MPIR integer by one.</summary>
    public static MpirInteger operator --(MpirInteger value)
    {
        using var one = new MpirInteger(1);
        return value - one;
    }

    /// <summary>Computes the bitwise AND of two MPIR integers.</summary>
    public static MpirInteger operator &(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.BitwiseAnd);

    /// <summary>Computes the bitwise OR of two MPIR integers.</summary>
    public static MpirInteger operator |(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.BitwiseOr);

    /// <summary>Computes the bitwise XOR of two MPIR integers.</summary>
    public static MpirInteger operator ^(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.BitwiseXor);

    /// <summary>Computes the ones' complement of an MPIR integer.</summary>
    public static MpirInteger operator ~(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Create(result => MpirNative.OnesComplement(result, value.Handle));
    }

    /// <summary>Shifts an MPIR integer left by the specified number of bits.</summary>
    public static MpirInteger operator <<(MpirInteger value, int shift)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegative(shift);

        return Create(result => MpirNative.LeftShift(result, value.Handle, checked((nuint)shift)));
    }

    /// <summary>Shifts an MPIR integer right by the specified number of bits.</summary>
    public static MpirInteger operator >>(MpirInteger value, int shift)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegative(shift);

        return Create(result => MpirNative.RightShift(result, value.Handle, checked((nuint)shift)));
    }

    /// <summary>Returns whether two MPIR integers are equal.</summary>
    public static bool operator ==(MpirInteger? left, MpirInteger? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && MpirNative.Compare(left.Handle, right.Handle) == 0);

    /// <summary>Returns whether two MPIR integers are not equal.</summary>
    public static bool operator !=(MpirInteger? left, MpirInteger? right) => !(left == right);

    /// <summary>Returns whether the left MPIR integer is less than the right.</summary>
    public static bool operator <(MpirInteger left, MpirInteger right) => Compare(left, right) < 0;

    /// <summary>Returns whether the left MPIR integer is less than or equal to the right.</summary>
    public static bool operator <=(MpirInteger left, MpirInteger right) => Compare(left, right) <= 0;

    /// <summary>Returns whether the left MPIR integer is greater than the right.</summary>
    public static bool operator >(MpirInteger left, MpirInteger right) => Compare(left, right) > 0;

    /// <summary>Returns whether the left MPIR integer is greater than or equal to the right.</summary>
    public static bool operator >=(MpirInteger left, MpirInteger right) => Compare(left, right) >= 0;

    private static MpirInteger Create(Action<MpirIntegerHandle> operation)
    {
        var result = new MpirInteger();
        try
        {
            operation(result.Handle);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static MpirInteger CreateBinary(MpirInteger left, MpirInteger right, BinaryOperation operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return Create(result => operation(result, left.Handle, right.Handle));
    }

    private static int Compare(MpirInteger left, MpirInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return MpirNative.Compare(left.Handle, right.Handle);
    }

    private static void ThrowIfZero(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (MpirNative.IsZero(value.Handle))
        {
            throw new DivideByZeroException();
        }
    }

    private void SetSigned(long value)
    {
        if (value >= 0)
        {
            Handle.SetUnsigned((ulong)value);
            return;
        }

        var magnitude = (ulong)(-(value + 1)) + 1UL;
        Handle.SetUnsigned(magnitude);
        MpirNative.Negate(Handle, Handle);
    }

    private delegate void BinaryOperation(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right);
}