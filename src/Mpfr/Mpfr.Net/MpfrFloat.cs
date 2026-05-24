using System.Globalization;
using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>
/// Represents one managed MPFR floating-point value.
/// </summary>
/// <remarks>
/// New values are initialized with <c>mpfr_get_default_prec</c>. Overloads without an explicit
/// <see cref="MpfrRounding" /> use MPFR round-to-nearest-even (<see cref="MpfrRounding.RNDN" />);
/// use the explicit overloads to choose another mode and inspect MPFR's ternary return value.
/// TODO(JOH-336): replace the default-precision policy with the lifecycle/precision policy.
/// </remarks>
public sealed class MpfrFloat : IDisposable, IComparable<MpfrFloat>, IEquatable<MpfrFloat>
{
    private const MpfrRounding DefaultRounding = MpfrRounding.RNDN;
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
    /// <remarks>Uses <see cref="MpfrRounding.RNDN" />.</remarks>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(double value)
    {
        return Assign(value, DefaultRounding, out _);
    }

    /// <summary>Assigns this value from a double using an explicit rounding mode.</summary>
    /// <param name="value">The value to assign.</param>
    /// <param name="rounding">The MPFR rounding mode.</param>
    /// <param name="ternary">Receives MPFR's ternary return value: negative, zero, or positive when the stored result is less than, equal to, or greater than the exact value.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(double value, MpfrRounding rounding, out int ternary)
    {
        ternary = MpfrNative.SetDouble(_handle, value, ToNativeRounding(rounding));
        return this;
    }

    /// <summary>Assigns this value from a 64-bit signed integer.</summary>
    /// <param name="value">The value to assign.</param>
    /// <remarks>Uses <see cref="MpfrRounding.RNDN" />.</remarks>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(long value)
    {
        return Assign(value, DefaultRounding, out _);
    }

    /// <summary>Assigns this value from a 64-bit signed integer using an explicit rounding mode.</summary>
    /// <param name="value">The value to assign.</param>
    /// <param name="rounding">The MPFR rounding mode.</param>
    /// <param name="ternary">Receives MPFR's ternary return value when available from the native operation.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(long value, MpfrRounding rounding, out int ternary)
    {
        return Assign(value.ToString(CultureInfo.InvariantCulture), rounding, out ternary);
    }

    /// <summary>Assigns this value from a base-10 string.</summary>
    /// <param name="value">The value to parse.</param>
    /// <remarks>Uses <see cref="MpfrRounding.RNDN" />.</remarks>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(string value)
    {
        return Assign(value, DefaultRounding, out _);
    }

    /// <summary>Assigns this value from a base-10 string using an explicit rounding mode.</summary>
    /// <param name="value">The value to parse.</param>
    /// <param name="rounding">The MPFR rounding mode.</param>
    /// <param name="ternary">Receives the native parse result. <c>mpfr_set_str</c> reports success as zero.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(string value, MpfrRounding rounding, out int ternary)
    {
        ternary = MpfrNative.SetString(_handle, value, DefaultStringBase, ToNativeRounding(rounding));
        return this;
    }

    /// <summary>Assigns this value by copying another MPFR value.</summary>
    /// <param name="value">The value to copy.</param>
    /// <remarks>Uses <see cref="MpfrRounding.RNDN" />.</remarks>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(MpfrFloat value)
    {
        return Assign(value, DefaultRounding, out _);
    }

    /// <summary>Assigns this value by copying another MPFR value using an explicit rounding mode.</summary>
    /// <param name="value">The value to copy.</param>
    /// <param name="rounding">The MPFR rounding mode.</param>
    /// <param name="ternary">Receives MPFR's ternary return value.</param>
    /// <returns>This instance.</returns>
    public MpfrFloat Assign(MpfrFloat value, MpfrRounding rounding, out int ternary)
    {
        ArgumentNullException.ThrowIfNull(value);

        ternary = MpfrNative.Set(_handle, value._handle, ToNativeRounding(rounding));
        return this;
    }

    /// <summary>Adds two values.</summary>
    public static MpfrFloat Add(MpfrFloat left, MpfrFloat right)
    {
        return Add(left, right, DefaultRounding, out _);
    }

    /// <summary>Adds two values using an explicit rounding mode.</summary>
    public static MpfrFloat Add(MpfrFloat left, MpfrFloat right, MpfrRounding rounding, out int ternary)
    {
        return CreateBinaryResult(left, right, rounding, MpfrNative.Add, out ternary);
    }

    /// <summary>Subtracts two values.</summary>
    public static MpfrFloat Subtract(MpfrFloat left, MpfrFloat right)
    {
        return Subtract(left, right, DefaultRounding, out _);
    }

    /// <summary>Subtracts two values using an explicit rounding mode.</summary>
    public static MpfrFloat Subtract(MpfrFloat left, MpfrFloat right, MpfrRounding rounding, out int ternary)
    {
        return CreateBinaryResult(left, right, rounding, MpfrNative.Subtract, out ternary);
    }

    /// <summary>Multiplies two values.</summary>
    public static MpfrFloat Multiply(MpfrFloat left, MpfrFloat right)
    {
        return Multiply(left, right, DefaultRounding, out _);
    }

    /// <summary>Multiplies two values using an explicit rounding mode.</summary>
    public static MpfrFloat Multiply(MpfrFloat left, MpfrFloat right, MpfrRounding rounding, out int ternary)
    {
        return CreateBinaryResult(left, right, rounding, MpfrNative.Multiply, out ternary);
    }

    /// <summary>Divides two values.</summary>
    public static MpfrFloat Divide(MpfrFloat left, MpfrFloat right)
    {
        return Divide(left, right, DefaultRounding, out _);
    }

    /// <summary>Divides two values using an explicit rounding mode.</summary>
    public static MpfrFloat Divide(MpfrFloat left, MpfrFloat right, MpfrRounding rounding, out int ternary)
    {
        return CreateBinaryResult(left, right, rounding, MpfrNative.Divide, out ternary);
    }

    /// <summary>Calculates a square root.</summary>
    public static MpfrFloat Sqrt(MpfrFloat value)
    {
        return Sqrt(value, DefaultRounding, out _);
    }

    /// <summary>Calculates a square root using an explicit rounding mode.</summary>
    public static MpfrFloat Sqrt(MpfrFloat value, MpfrRounding rounding, out int ternary)
    {
        return CreateUnaryResult(value, rounding, MpfrNative.Sqrt, out ternary);
    }

    /// <summary>Negates a value.</summary>
    public static MpfrFloat Negate(MpfrFloat value)
    {
        return Negate(value, DefaultRounding, out _);
    }

    /// <summary>Negates a value using an explicit rounding mode.</summary>
    public static MpfrFloat Negate(MpfrFloat value, MpfrRounding rounding, out int ternary)
    {
        return CreateUnaryResult(value, rounding, MpfrNative.Negate, out ternary);
    }

    /// <summary>Calculates an absolute value.</summary>
    public static MpfrFloat Abs(MpfrFloat value)
    {
        return Abs(value, DefaultRounding, out _);
    }

    /// <summary>Calculates an absolute value using an explicit rounding mode.</summary>
    public static MpfrFloat Abs(MpfrFloat value, MpfrRounding rounding, out int ternary)
    {
        return CreateUnaryResult(value, rounding, MpfrNative.Abs, out ternary);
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
        return ToDouble(DefaultRounding);
    }

    /// <summary>Converts this value to a double using an explicit rounding mode.</summary>
    public double ToDouble(MpfrRounding rounding)
    {
        return MpfrNative.GetDouble(_handle, ToNativeRounding(rounding));
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return ToString(DefaultRounding);
    }

    /// <summary>Converts this value to a base-10 string using an explicit rounding mode.</summary>
    public string ToString(MpfrRounding rounding)
    {
        return MpfrNative.GetString(_handle, ToNativeRounding(rounding));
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
        MpfrRounding rounding,
        BinaryOperation operation,
        out int ternary)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var result = new MpfrFloat();
        ternary = operation(result._handle, left._handle, right._handle, ToNativeRounding(rounding));
        return result;
    }

    private static MpfrFloat CreateUnaryResult(
        MpfrFloat value,
        MpfrRounding rounding,
        UnaryOperation operation,
        out int ternary)
    {
        ArgumentNullException.ThrowIfNull(value);

        var result = new MpfrFloat();
        ternary = operation(result._handle, value._handle, ToNativeRounding(rounding));
        return result;
    }

    private static int ToNativeRounding(MpfrRounding rounding)
    {
        return rounding switch
        {
            MpfrRounding.RNDN or MpfrRounding.RNDZ or MpfrRounding.RNDU or MpfrRounding.RNDD or MpfrRounding.RNDA or MpfrRounding.RNDF => (int)rounding,
            _ => throw new ArgumentOutOfRangeException(nameof(rounding), rounding, "The rounding mode is not a supported MPFR rounding value."),
        };
    }

    private static int Compare(MpfrFloat left, MpfrFloat right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.CompareTo(right);
    }

    private delegate int BinaryOperation(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode);

    private delegate int UnaryOperation(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode);
}