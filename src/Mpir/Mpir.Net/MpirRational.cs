using System.Text;
using Mpir.Net.Native;

namespace Mpir.Net;

/// <summary>Represents an arbitrary-precision MPIR rational number.</summary>
public sealed class MpirRational : IDisposable, IEquatable<MpirRational>, IComparable<MpirRational>, IFormattable, ISpanFormattable
{
    private MpirRationalHandle? _handle;

    /// <summary>Initializes a new rational value equal to zero.</summary>
    public MpirRational()
    {
        _handle = new MpirRationalHandle();
    }

    /// <summary>Initializes a new rational value from a signed numerator and denominator.</summary>
    public MpirRational(long numerator, long denominator)
        : this()
    {
        if (denominator == 0)
        {
            Dispose();
            throw new DivideByZeroException();
        }

        using var numeratorValue = new MpirInteger(numerator);
        using var denominatorValue = new MpirInteger(denominator);
        SetFraction(numeratorValue, denominatorValue);
    }

    /// <summary>Initializes a new rational value by parsing text in the supplied radix.</summary>
    public MpirRational(string value, int numberBase = 10)
        : this()
    {
        ArgumentNullException.ThrowIfNull(value);
        if (MpirNative.RationalSetString(Handle, value, numberBase) != 0)
        {
            Dispose();
            throw new FormatException("The value is not a valid MPIR rational for the supplied base.");
        }

        Canonicalize();
    }

    /// <summary>Initializes a new rational value from MPIR integer numerator and denominator values.</summary>
    public MpirRational(MpirInteger numerator, MpirInteger denominator)
        : this()
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        if (MpirNative.Sign(denominator.Handle) == 0)
        {
            Dispose();
            throw new DivideByZeroException();
        }

        SetFraction(numerator, denominator);
    }

    /// <summary>Initializes a new rational value by copying another value.</summary>
    public MpirRational(MpirRational value)
        : this()
    {
        ArgumentNullException.ThrowIfNull(value);
        MpirNative.RationalSet(Handle, value.Handle);
    }

    private MpirRationalHandle Handle => _handle ?? throw new ObjectDisposedException(nameof(MpirRational));

    /// <summary>Gets a copy of this rational's canonical numerator.</summary>
    public MpirInteger Numerator => GetIntegerPart(MpirNative.RationalGetNumerator);

    /// <summary>Gets a copy of this rational's canonical denominator.</summary>
    public MpirInteger Denominator => GetIntegerPart(MpirNative.RationalGetDenominator);

    /// <inheritdoc />
    public void Dispose()
    {
        _handle?.Dispose();
        _handle = null;
        GC.SuppressFinalize(this);
    }

    /// <summary>Canonicalizes this rational in place.</summary>
    public void Canonicalize() => MpirNative.RationalCanonicalize(Handle);

    /// <summary>Converts this rational to a double-precision floating-point value.</summary>
    public double ToDouble() => MpirNative.RationalGetDouble(Handle);

    /// <inheritdoc />
    public int CompareTo(MpirRational? other) => other is null ? 1 : MpirNative.RationalCompare(Handle, other.Handle);

    /// <inheritdoc />
    public bool Equals(MpirRational? other) => ReferenceEquals(this, other) || (other is not null && MpirNative.RationalEqual(Handle, other.Handle));

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is MpirRational other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(ToString());

    /// <inheritdoc />
    public override string ToString() => ToString(10);

    /// <summary>Formats this rational in the requested radix.</summary>
    public string ToString(int numberBase) => MpirNative.RationalToString(Handle, numberBase);

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        _ = formatProvider;
        var (numberBase, uppercase) = ParseFormat(format.AsSpan());
        var formatted = ToString(numberBase);
        return uppercase ? formatted.ToUpperInvariant() : formatted;
    }

    /// <inheritdoc />
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var formatted = ToString(format.Length == 0 ? null : new string(format), provider);
        if (formatted.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        formatted.AsSpan().CopyTo(destination);
        charsWritten = formatted.Length;
        return true;
    }

    /// <summary>Formats this rational as UTF-8 text.</summary>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var formatted = ToString(format.Length == 0 ? null : new string(format), provider);
        if (formatted.Length > utf8Destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = Encoding.ASCII.GetBytes(formatted.AsSpan(), utf8Destination);
        return true;
    }

    /// <summary>Returns a copy of <paramref name="value" />.</summary>
    public static MpirRational operator +(MpirRational value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new MpirRational(value);
    }

    /// <summary>Adds two rational values.</summary>
    public static MpirRational operator +(MpirRational left, MpirRational right) => CreateBinary(left, right, MpirNative.RationalAdd);

    /// <summary>Subtracts one rational value from another.</summary>
    public static MpirRational operator -(MpirRational left, MpirRational right) => CreateBinary(left, right, MpirNative.RationalSubtract);

    /// <summary>Negates a rational value.</summary>
    public static MpirRational operator -(MpirRational value)
    {
        ArgumentNullException.ThrowIfNull(value);
        using var minusOne = new MpirRational(-1, 1);
        return CreateBinary(value, minusOne, MpirNative.RationalMultiply);
    }

    /// <summary>Multiplies two rational values.</summary>
    public static MpirRational operator *(MpirRational left, MpirRational right) => CreateBinary(left, right, MpirNative.RationalMultiply);

    /// <summary>Divides one rational value by another.</summary>
    public static MpirRational operator /(MpirRational left, MpirRational right)
    {
        ThrowIfZero(right);
        return CreateBinary(left, right, MpirNative.RationalDivide);
    }

    /// <summary>Returns whether two rational values are equal.</summary>
    public static bool operator ==(MpirRational? left, MpirRational? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && MpirNative.RationalEqual(left.Handle, right.Handle));

    /// <summary>Returns whether two rational values are not equal.</summary>
    public static bool operator !=(MpirRational? left, MpirRational? right) => !(left == right);

    /// <summary>Returns whether the left rational value is less than the right.</summary>
    public static bool operator <(MpirRational left, MpirRational right) => Compare(left, right) < 0;

    /// <summary>Returns whether the left rational value is less than or equal to the right.</summary>
    public static bool operator <=(MpirRational left, MpirRational right) => Compare(left, right) <= 0;

    /// <summary>Returns whether the left rational value is greater than the right.</summary>
    public static bool operator >(MpirRational left, MpirRational right) => Compare(left, right) > 0;

    /// <summary>Returns whether the left rational value is greater than or equal to the right.</summary>
    public static bool operator >=(MpirRational left, MpirRational right) => Compare(left, right) >= 0;

    private void SetFraction(MpirInteger numerator, MpirInteger denominator)
    {
        MpirNative.RationalSetNumerator(Handle, numerator.Handle);
        MpirNative.RationalSetDenominator(Handle, denominator.Handle);
        Canonicalize();
    }

    private MpirInteger GetIntegerPart(Action<MpirIntegerHandle, MpirRationalHandle> getter)
    {
        var result = new MpirInteger();
        try
        {
            getter(result.Handle, Handle);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static MpirRational CreateBinary(MpirRational left, MpirRational right, BinaryOperation operation)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var result = new MpirRational();
        try
        {
            operation(result.Handle, left.Handle, right.Handle);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static int Compare(MpirRational left, MpirRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return MpirNative.RationalCompare(left.Handle, right.Handle);
    }

    private static void ThrowIfZero(MpirRational value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (MpirNative.RationalIsZero(value.Handle))
        {
            throw new DivideByZeroException();
        }
    }

    private static (int NumberBase, bool Uppercase) ParseFormat(ReadOnlySpan<char> format)
    {
        if (format.Length == 0)
        {
            return (10, false);
        }

        if (format.Length != 1)
        {
            throw new FormatException("MPIR rational format must be one of D, X, B, or O.");
        }

        return format[0] switch
        {
            'D' or 'd' => (10, false),
            'X' => (16, true),
            'x' => (16, false),
            'B' or 'b' => (2, false),
            'O' or 'o' => (8, false),
            _ => throw new FormatException("MPIR rational format must be one of D, X, B, or O."),
        };
    }

    private delegate void BinaryOperation(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right);
}