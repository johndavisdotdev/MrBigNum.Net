using System.Globalization;
using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>
/// Managed owner for a GMP <c>mpz_t</c> integer.
/// </summary>
public sealed class GmpInteger : IDisposable, IEquatable<GmpInteger>, IComparable<GmpInteger>
{
    private readonly GmpIntegerHandle _handle;

    /// <summary>Initializes a new integer with value zero.</summary>
    public GmpInteger()
    {
        _handle = new GmpIntegerHandle();
    }

    /// <summary>Initializes a new integer from a signed 64-bit value.</summary>
    public GmpInteger(long value)
        : this(value.ToString(CultureInfo.InvariantCulture))
    {
    }

    /// <summary>Initializes a new integer from an unsigned 64-bit value.</summary>
    public GmpInteger(ulong value)
        : this(value.ToString(CultureInfo.InvariantCulture))
    {
    }

    /// <summary>Initializes a new integer from a finite double value.</summary>
    public GmpInteger(double value)
    {
        _handle = new GmpIntegerHandle();

        try
        {
            GmpNative.SetDouble(_handle, value);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    /// <summary>Initializes a new integer by parsing a base-10 string.</summary>
    public GmpInteger(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _handle = new GmpIntegerHandle();

        try
        {
            if (GmpNative.SetString(_handle, value, 10) != 0)
            {
                throw new FormatException("The value is not a valid base-10 GMP integer.");
            }
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    /// <summary>Initializes a new integer by copying another integer.</summary>
    public GmpInteger(GmpInteger other)
    {
        ArgumentNullException.ThrowIfNull(other);
        _handle = new GmpIntegerHandle();

        try
        {
            GmpNative.Set(_handle, other._handle);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    private GmpInteger(GmpIntegerHandle handle)
    {
        _handle = handle;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public int CompareTo(GmpInteger? other)
    {
        return other is null ? 1 : GmpNative.Compare(_handle, other._handle);
    }

    /// <inheritdoc />
    public bool Equals(GmpInteger? other)
    {
        return other is not null && (ReferenceEquals(this, other) || CompareTo(other) == 0);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as GmpInteger);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(ToString());

    /// <inheritdoc />
    public override string ToString() => GmpNative.ToDecimalString(_handle);

    /// <summary>Adds two integers.</summary>
    public static GmpInteger Add(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Add);
    }

    /// <summary>Subtracts two integers.</summary>
    public static GmpInteger Subtract(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Subtract);
    }

    /// <summary>Multiplies two integers.</summary>
    public static GmpInteger Multiply(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Multiply);
    }

    /// <summary>Divides two integers using truncation toward zero.</summary>
    public static GmpInteger Divide(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ThrowIfZero(right);

        return CreateFromBinary(left, right, GmpNative.Divide);
    }

    /// <summary>Computes the truncated remainder of two integers.</summary>
    public static GmpInteger Remainder(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ThrowIfZero(right);

        return CreateFromBinary(left, right, GmpNative.Remainder);
    }

    /// <summary>Returns a copy of an integer.</summary>
    public static GmpInteger Plus(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new GmpInteger(value);
    }

    /// <summary>Negates an integer.</summary>
    public static GmpInteger Negate(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return CreateFromUnary(value, GmpNative.Negate);
    }

    /// <summary>Computes a bitwise and over two integers.</summary>
    public static GmpInteger BitwiseAnd(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.BitwiseAnd);
    }

    /// <summary>Computes a bitwise inclusive-or over two integers.</summary>
    public static GmpInteger BitwiseOr(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.BitwiseOr);
    }

    /// <summary>Computes a bitwise exclusive-or over two integers.</summary>
    public static GmpInteger ExclusiveOr(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.ExclusiveOr);
    }

    /// <summary>Computes a bitwise complement of an integer.</summary>
    public static GmpInteger OnesComplement(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return CreateFromUnary(value, GmpNative.OnesComplement);
    }

    /// <summary>Shifts an integer left by the supplied bit count.</summary>
    public static GmpInteger LeftShift(GmpInteger value, int bitCount)
    {
        ArgumentNullException.ThrowIfNull(value);

        return CreateFromShift(value, bitCount, GmpNative.ShiftLeft);
    }

    /// <summary>Shifts an integer right by the supplied bit count.</summary>
    public static GmpInteger RightShift(GmpInteger value, int bitCount)
    {
        ArgumentNullException.ThrowIfNull(value);

        return CreateFromShift(value, bitCount, GmpNative.ShiftRight);
    }

    public static GmpInteger operator +(GmpInteger left, GmpInteger right) => Add(left, right);

    public static GmpInteger operator -(GmpInteger left, GmpInteger right) => Subtract(left, right);

    public static GmpInteger operator *(GmpInteger left, GmpInteger right) => Multiply(left, right);

    public static GmpInteger operator /(GmpInteger left, GmpInteger right) => Divide(left, right);

    public static GmpInteger operator %(GmpInteger left, GmpInteger right) => Remainder(left, right);

    public static GmpInteger operator +(GmpInteger value) => Plus(value);

    public static GmpInteger operator -(GmpInteger value) => Negate(value);

    public static bool operator ==(GmpInteger? left, GmpInteger? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && left.CompareTo(right) == 0);

    public static bool operator !=(GmpInteger? left, GmpInteger? right) => !(left == right);

    public static bool operator <(GmpInteger left, GmpInteger right) => Compare(left, right) < 0;

    public static bool operator >(GmpInteger left, GmpInteger right) => Compare(left, right) > 0;

    public static bool operator <=(GmpInteger left, GmpInteger right) => Compare(left, right) <= 0;

    public static bool operator >=(GmpInteger left, GmpInteger right) => Compare(left, right) >= 0;

    public static GmpInteger operator <<(GmpInteger value, int bitCount) => LeftShift(value, bitCount);

    public static GmpInteger operator >>(GmpInteger value, int bitCount) => RightShift(value, bitCount);

    public static GmpInteger operator &(GmpInteger left, GmpInteger right) => BitwiseAnd(left, right);

    public static GmpInteger operator |(GmpInteger left, GmpInteger right) => BitwiseOr(left, right);

    public static GmpInteger operator ^(GmpInteger left, GmpInteger right) => ExclusiveOr(left, right);

    public static GmpInteger operator ~(GmpInteger value) => OnesComplement(value);

    private static int Compare(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.CompareTo(right);
    }

    private static GmpInteger CreateFromBinary(
        GmpInteger left,
        GmpInteger right,
        Action<GmpIntegerHandle, GmpIntegerHandle, GmpIntegerHandle> operation)
    {
        var result = new GmpIntegerHandle();
        try
        {
            operation(result, left._handle, right._handle);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static GmpInteger CreateFromUnary(GmpInteger value, Action<GmpIntegerHandle, GmpIntegerHandle> operation)
    {
        var result = new GmpIntegerHandle();
        try
        {
            operation(result, value._handle);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static GmpInteger CreateFromShift(
        GmpInteger value,
        int bitCount,
        Action<GmpIntegerHandle, GmpIntegerHandle, int> operation)
    {
        var result = new GmpIntegerHandle();
        try
        {
            operation(result, value._handle, bitCount);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static void ThrowIfZero(GmpInteger value)
    {
        if (GmpNative.Sign(value._handle) == 0)
        {
            throw new DivideByZeroException();
        }
    }
}