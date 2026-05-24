using System.Globalization;
using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>
/// Represents one managed MPFR floating-point value.
/// </summary>
/// <remarks>
/// P1 initializes new values with <c>mpfr_get_default_prec</c> and uses MPFR round-to-nearest-even
/// (<c>MPFR_RNDN</c>, integer value <c>0</c>) for assignment, arithmetic, and conversion.
/// TODO(JOH-333): replace the hard-coded rounding integer with the real rounding-mode surface.
/// TODO(JOH-336): replace the default-precision policy with the lifecycle/precision policy.
/// </remarks>
public sealed class MpfrFloat : IDisposable, IComparable<MpfrFloat>, IEquatable<MpfrFloat>
{
    private const int DefaultRoundingMode = 0;
    private const int DefaultStringBase = 10;

    private readonly MpfrFloatHandle _handle;

    /// <summary>Initializes a new value to zero using MPFR's default precision.</summary>
    public MpfrFloat()
    {
        _handle = new MpfrFloatHandle();
        Assign(0L);
    }

    /// <summary>Initializes a new value from a double using MPFR's default precision.</summary>
    /// <param name="value">The value to assign.</param>
    public MpfrFloat(double value)
        : this()
    {
        Assign(value);
    }

    /// <summary>Initializes a new value from a 64-bit signed integer using MPFR's default precision.</summary>
    /// <param name="value">The value to assign.</param>
    public MpfrFloat(long value)
        : this()
    {
        Assign(value);
    }

    /// <summary>Initializes a new value from a base-10 string using MPFR's default precision.</summary>
    /// <param name="value">The value to parse.</param>
    public MpfrFloat(string value)
        : this()
    {
        Assign(value);
    }

    /// <summary>Initializes a new value by copying another MPFR value.</summary>
    /// <param name="value">The value to copy.</param>
    public MpfrFloat(MpfrFloat value)
        : this()
    {
        Assign(value);
    }

    /// <summary>Gets whether the native handle has been disposed.</summary>
    public bool IsDisposed => _handle.IsClosed || _handle.IsInvalid;

    /// <summary>Assigns this value from a double.</summary>
    /// <param name="value">The value to assign.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(double value)
    {
        MpfrNative.SetDouble(_handle, value, DefaultRoundingMode);
        return this;
    }

    /// <summary>Assigns this value from a 64-bit signed integer.</summary>
    /// <param name="value">The value to assign.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(long value)
    {
        return Assign(value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Assigns this value from a base-10 string.</summary>
    /// <param name="value">The value to parse.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(string value)
    {
        MpfrNative.SetString(_handle, value, DefaultStringBase, DefaultRoundingMode);
        return this;
    }

    /// <summary>Assigns this value by copying another MPFR value.</summary>
    /// <param name="value">The value to copy.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);

        MpfrNative.Set(_handle, value._handle, DefaultRoundingMode);
        return this;
    }

    /// <summary>Adds two values.</summary>
    public static MpfrFloat Add(MpfrFloat left, MpfrFloat right)
    {
        return CreateBinaryResult(left, right, MpfrNative.Add);
    }

    /// <summary>Subtracts two values.</summary>
    public static MpfrFloat Subtract(MpfrFloat left, MpfrFloat right)
    {
        return CreateBinaryResult(left, right, MpfrNative.Subtract);
    }

    /// <summary>Multiplies two values.</summary>
    public static MpfrFloat Multiply(MpfrFloat left, MpfrFloat right)
    {
        return CreateBinaryResult(left, right, MpfrNative.Multiply);
    }

    /// <summary>Divides two values.</summary>
    public static MpfrFloat Divide(MpfrFloat left, MpfrFloat right)
    {
        return CreateBinaryResult(left, right, MpfrNative.Divide);
    }

    /// <summary>Calculates a square root.</summary>
    public static MpfrFloat Sqrt(MpfrFloat value)
    {
        return CreateUnaryResult(value, MpfrNative.Sqrt);
    }

    /// <summary>Negates a value.</summary>
    public static MpfrFloat Negate(MpfrFloat value)
    {
        return CreateUnaryResult(value, MpfrNative.Negate);
    }

    /// <summary>Calculates an absolute value.</summary>
    public static MpfrFloat Abs(MpfrFloat value)
    {
        return CreateUnaryResult(value, MpfrNative.Abs);
    }

    /// <inheritdoc />
    public int CompareTo(MpfrFloat? other)
    {
        return other is null ? 1 : MpfrNative.Compare(_handle, other._handle);
    }

    /// <inheritdoc />
    public bool Equals(MpfrFloat? other)
    {
        return other is not null && CompareTo(other) == 0;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is MpfrFloat value && Equals(value);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return ToDouble().GetHashCode();
    }

    /// <summary>Converts this value to a double.</summary>
    public double ToDouble()
    {
        return MpfrNative.GetDouble(_handle, DefaultRoundingMode);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return MpfrNative.GetString(_handle, DefaultRoundingMode);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Adds two values.</summary>
    public static MpfrFloat operator +(MpfrFloat left, MpfrFloat right) => Add(left, right);

    /// <summary>Subtracts two values.</summary>
    public static MpfrFloat operator -(MpfrFloat left, MpfrFloat right) => Subtract(left, right);

    /// <summary>Negates a value.</summary>
    public static MpfrFloat operator -(MpfrFloat value) => Negate(value);

    /// <summary>Multiplies two values.</summary>
    public static MpfrFloat operator *(MpfrFloat left, MpfrFloat right) => Multiply(left, right);

    /// <summary>Divides two values.</summary>
    public static MpfrFloat operator /(MpfrFloat left, MpfrFloat right) => Divide(left, right);

    /// <summary>Compares two values for equality.</summary>
    public static bool operator ==(MpfrFloat? left, MpfrFloat? right)
    {
        return ReferenceEquals(left, right) || (left is not null && right is not null && left.Equals(right));
    }

    /// <summary>Compares two values for inequality.</summary>
    public static bool operator !=(MpfrFloat? left, MpfrFloat? right) => !(left == right);

    /// <summary>Determines whether the left value is less than the right value.</summary>
    public static bool operator <(MpfrFloat left, MpfrFloat right) => Compare(left, right) < 0;

    /// <summary>Determines whether the left value is greater than the right value.</summary>
    public static bool operator >(MpfrFloat left, MpfrFloat right) => Compare(left, right) > 0;

    /// <summary>Determines whether the left value is less than or equal to the right value.</summary>
    public static bool operator <=(MpfrFloat left, MpfrFloat right) => Compare(left, right) <= 0;

    /// <summary>Determines whether the left value is greater than or equal to the right value.</summary>
    public static bool operator >=(MpfrFloat left, MpfrFloat right) => Compare(left, right) >= 0;

    private static MpfrFloat CreateBinaryResult(
        MpfrFloat left,
        MpfrFloat right,
        Action<MpfrFloatHandle, MpfrFloatHandle, MpfrFloatHandle, int> operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var result = new MpfrFloat();
        operation(result._handle, left._handle, right._handle, DefaultRoundingMode);
        return result;
    }

    private static MpfrFloat CreateUnaryResult(
        MpfrFloat value,
        Action<MpfrFloatHandle, MpfrFloatHandle, int> operation)
    {
        ArgumentNullException.ThrowIfNull(value);

        var result = new MpfrFloat();
        operation(result._handle, value._handle, DefaultRoundingMode);
        return result;
    }

    private static int Compare(MpfrFloat left, MpfrFloat right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.CompareTo(right);
    }
}