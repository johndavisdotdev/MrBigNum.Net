using System.Globalization;
using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>
/// Managed owner for a GMP <c>mpq_t</c> rational value.
/// </summary>
public sealed class GmpRational : IDisposable, IEquatable<GmpRational>, IComparable<GmpRational>
{
    private readonly GmpRationalHandle _handle;

    /// <summary>Initializes a new rational value with value zero.</summary>
    public GmpRational()
    {
        _handle = new GmpRationalHandle();
    }

    /// <summary>Initializes a new rational value from a numerator and denominator.</summary>
    public GmpRational(long numerator, long denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException();
        }

        _handle = new GmpRationalHandle();
        try
        {
            using var numeratorInteger = new GmpInteger(numerator);
            using var denominatorInteger = new GmpInteger(denominator);
            SetNumeratorAndDenominator(numeratorInteger, denominatorInteger);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    /// <summary>Initializes a new rational value from a finite double.</summary>
    public GmpRational(double value)
    {
        _handle = new GmpRationalHandle();
        try
        {
            GmpNative.SetDouble(_handle, value);
            GmpNative.Canonicalize(_handle);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    /// <summary>Initializes a new rational value by parsing a string.</summary>
    public GmpRational(string value, int numberBase = 10)
    {
        _handle = CreateFromString(value, numberBase);
    }

    /// <summary>Initializes a new rational value from integer numerator and denominator copies.</summary>
    public GmpRational(GmpInteger numerator, GmpInteger denominator)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        ThrowIfZero(denominator);

        _handle = new GmpRationalHandle();
        try
        {
            SetNumeratorAndDenominator(numerator, denominator);
        }
        catch
        {
            _handle.Dispose();
            throw;
        }
    }

    /// <summary>Initializes a new rational value by copying another rational.</summary>
    public GmpRational(GmpRational other)
    {
        ArgumentNullException.ThrowIfNull(other);
        _handle = new GmpRationalHandle();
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

    private GmpRational(GmpRationalHandle handle)
    {
        _handle = handle;
    }

    /// <summary>Gets a copy of the rational numerator.</summary>
    public GmpInteger Numerator
    {
        get
        {
            var handle = new GmpIntegerHandle();
            try
            {
                GmpNative.GetNumerator(handle, _handle);
                return new GmpInteger(handle);
            }
            catch
            {
                handle.Dispose();
                throw;
            }
        }
    }

    /// <summary>Gets a copy of the rational denominator.</summary>
    public GmpInteger Denominator
    {
        get
        {
            var handle = new GmpIntegerHandle();
            try
            {
                GmpNative.GetDenominator(handle, _handle);
                return new GmpInteger(handle);
            }
            catch
            {
                handle.Dispose();
                throw;
            }
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _handle.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public int CompareTo(GmpRational? other) => other is null ? 1 : GmpNative.Compare(_handle, other._handle);

    /// <inheritdoc />
    public bool Equals(GmpRational? other) =>
        other is not null && (ReferenceEquals(this, other) || GmpNative.Equal(_handle, other._handle));

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as GmpRational);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(ToString());

    /// <inheritdoc />
    public override string ToString() => ToString(null);

    /// <summary>Formats the rational using <c>D</c>, <c>X</c>, <c>B</c>, or the default decimal format.</summary>
    public string ToString(string? format)
    {
        var numberBase = GetFormatBase(format.AsSpan());
        var result = GmpNative.ToString(_handle, numberBase);
        return numberBase == 16 ? result.ToUpperInvariant() : result;
    }

    /// <summary>Formats the rational using a numeric base.</summary>
    public string ToString(int numberBase)
    {
        ValidateParseBase(numberBase);
        var result = GmpNative.ToString(_handle, numberBase);
        return numberBase == 16 ? result.ToUpperInvariant() : result;
    }

    /// <summary>Formats the rational into <paramref name="destination" />.</summary>
    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider = null)
    {
        _ = provider;
        var text = ToString(format.IsEmpty ? null : format.ToString());
        if (text.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        text.AsSpan().CopyTo(destination);
        charsWritten = text.Length;
        return true;
    }

    /// <summary>Converts the rational to a double.</summary>
    public double ToDouble() => GmpNative.GetDouble(_handle);

    /// <summary>Canonicalizes numerator and denominator in place.</summary>
    public void Canonicalize() => GmpNative.Canonicalize(_handle);

    /// <summary>Adds two rational values.</summary>
    public static GmpRational Add(GmpRational left, GmpRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Add);
    }

    /// <summary>Subtracts two rational values.</summary>
    public static GmpRational Subtract(GmpRational left, GmpRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Subtract);
    }

    /// <summary>Multiplies two rational values.</summary>
    public static GmpRational Multiply(GmpRational left, GmpRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Multiply);
    }

    /// <summary>Divides two rational values.</summary>
    public static GmpRational Divide(GmpRational left, GmpRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ThrowIfZero(right);

        return CreateFromBinary(left, right, GmpNative.Divide);
    }

    public static GmpRational operator +(GmpRational left, GmpRational right) => Add(left, right);

    public static GmpRational operator -(GmpRational left, GmpRational right) => Subtract(left, right);

    public static GmpRational operator *(GmpRational left, GmpRational right) => Multiply(left, right);

    public static GmpRational operator /(GmpRational left, GmpRational right) => Divide(left, right);

    public static bool operator ==(GmpRational? left, GmpRational? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && left.Equals(right));

    public static bool operator !=(GmpRational? left, GmpRational? right) => !(left == right);

    public static bool operator <(GmpRational left, GmpRational right) => Compare(left, right) < 0;

    public static bool operator >(GmpRational left, GmpRational right) => Compare(left, right) > 0;

    public static bool operator <=(GmpRational left, GmpRational right) => Compare(left, right) <= 0;

    public static bool operator >=(GmpRational left, GmpRational right) => Compare(left, right) >= 0;

    private void SetNumeratorAndDenominator(GmpInteger numerator, GmpInteger denominator)
    {
        GmpNative.SetNumerator(_handle, numerator.Handle);
        GmpNative.SetDenominator(_handle, denominator.Handle);
        GmpNative.Canonicalize(_handle);
    }

    private static int Compare(GmpRational left, GmpRational right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.CompareTo(right);
    }

    private static GmpRational CreateFromBinary(
        GmpRational left,
        GmpRational right,
        Action<GmpRationalHandle, GmpRationalHandle, GmpRationalHandle> operation)
    {
        var result = new GmpRationalHandle();
        try
        {
            operation(result, left._handle, right._handle);
            return new GmpRational(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static GmpRationalHandle CreateFromString(string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(value);
        ValidateParseBase(numberBase);

        var handle = new GmpRationalHandle();
        try
        {
            if (GmpNative.SetString(handle, value, numberBase) != 0)
            {
                throw new FormatException($"The value is not a valid base-{numberBase} GMP rational.");
            }

            GmpNative.Canonicalize(handle);
            return handle;
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    private static void ValidateParseBase(int numberBase)
    {
        if (numberBase is not (2 or 10 or 16))
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Only bases 2, 10, and 16 are supported.");
        }
    }

    private static int GetFormatBase(ReadOnlySpan<char> format)
    {
        if (format.IsEmpty)
        {
            return 10;
        }

        if (format.Length != 1)
        {
            throw new FormatException("Only D, X, and B formats are supported.");
        }

        return format[0] switch
        {
            'D' or 'd' => 10,
            'X' or 'x' => 16,
            'B' or 'b' => 2,
            _ => throw new FormatException("Only D, X, and B formats are supported."),
        };
    }

    private static void ThrowIfZero(GmpInteger value)
    {
        if (GmpNative.Sign(value.Handle) == 0)
        {
            throw new DivideByZeroException();
        }
    }

    private static void ThrowIfZero(GmpRational value)
    {
        using var numerator = value.Numerator;
        ThrowIfZero(numerator);
    }
}