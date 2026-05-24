using System.Globalization;
using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>
/// Managed owner for a GMP <c>mpz_t</c> integer.
/// </summary>
public sealed partial class GmpInteger : IDisposable, IEquatable<GmpInteger>, IComparable<GmpInteger>
{
    private readonly GmpIntegerHandle _handle;

    internal GmpIntegerHandle Handle => _handle;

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
        _handle = CreateFromString(value, 10);
    }

    /// <summary>Initializes a new integer from a signed two's-complement byte array.</summary>
    public GmpInteger(ReadOnlySpan<byte> bytes, bool isBigEndian = false)
    {
        _handle = new GmpIntegerHandle();

        try
        {
            ImportSignedBytes(_handle, bytes, isBigEndian);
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

    internal GmpInteger(GmpIntegerHandle handle)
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
    public override string ToString() => FormatCore(null);

    /// <summary>Formats the integer using <c>D</c>, <c>X</c>, <c>B</c>, or the default decimal format.</summary>
    public string ToString(string? format) => FormatCore(format);

    private string FormatCore(string? format)
    {
        var numberBase = GetFormatBase(format.AsSpan());
        var result = GmpNative.ToString(_handle, numberBase);
        return numberBase == 16 ? result.ToUpperInvariant() : result;
    }

    /// <summary>Formats the integer into <paramref name="destination" />.</summary>
    public bool TryFormat(
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider = null)
    {
        _ = provider;
        var text = FormatCore(format.IsEmpty ? null : format.ToString());
        if (text.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        text.AsSpan().CopyTo(destination);
        charsWritten = text.Length;
        return true;
    }

    /// <summary>Exports the integer as a signed two's-complement byte array.</summary>
    public byte[] ToByteArray(bool isBigEndian = false)
    {
        var sign = GmpNative.Sign(_handle);
        if (sign == 0)
        {
            return [0];
        }

        return sign > 0 ? ExportPositive(isBigEndian) : ExportNegative(isBigEndian);
    }

    /// <summary>Parses an integer in base 2, 10, or 16.</summary>
    public static GmpInteger Parse(string value, int numberBase = 10, IFormatProvider? provider = null)
    {
        _ = provider;
        return new GmpInteger(CreateFromString(value, numberBase));
    }

    /// <summary>Tries to parse an integer in base 2, 10, or 16.</summary>
    public static bool TryParse(
        string? value,
        out GmpInteger? result,
        int numberBase = 10,
        IFormatProvider? provider = null)
    {
        ValidateParseBase(numberBase);

        if (value is null)
        {
            result = null;
            return false;
        }

        try
        {
            result = Parse(value, numberBase, provider);
            return true;
        }
        catch (FormatException)
        {
            result = null;
            return false;
        }
    }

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

    private static GmpIntegerHandle CreateFromString(string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(value);
        ValidateParseBase(numberBase);

        var normalized = NormalizeParseText(value, numberBase);
        var handle = new GmpIntegerHandle();
        try
        {
            if (GmpNative.SetString(handle, normalized, numberBase) != 0)
            {
                throw new FormatException($"The value is not a valid base-{numberBase} GMP integer.");
            }

            return handle;
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    private static string NormalizeParseText(string value, int numberBase)
    {
        if (value.Length == 0)
        {
            throw new FormatException("The value is empty.");
        }

        for (var i = 0; i < value.Length; i++)
        {
            if (char.IsWhiteSpace(value[i]))
            {
                throw new FormatException("The value must not contain whitespace.");
            }
        }

        var index = 0;
        var negative = false;
        if (value[0] == '+' || value[0] == '-')
        {
            negative = value[0] == '-';
            index = 1;
            if (index == value.Length)
            {
                throw new FormatException("The value does not contain digits.");
            }
        }

        if (HasPrefix(value, index, 'x') || HasPrefix(value, index, 'X'))
        {
            if (numberBase != 16)
            {
                throw new FormatException("The 0x prefix is only valid for base 16.");
            }

            index += 2;
        }
        else if (HasPrefix(value, index, 'b') || HasPrefix(value, index, 'B'))
        {
            if (numberBase != 2)
            {
                throw new FormatException("The 0b prefix is only valid for base 2.");
            }

            index += 2;
        }

        if (index == value.Length)
        {
            throw new FormatException("The value does not contain digits.");
        }

        for (var i = index; i < value.Length; i++)
        {
            var digit = GetDigitValue(value[i]);
            if (digit < 0 || digit >= numberBase)
            {
                throw new FormatException($"The value contains a digit that is invalid for base {numberBase}.");
            }
        }

        return negative ? string.Concat("-", value.AsSpan(index)) : value[index..];
    }

    private static bool HasPrefix(string value, int index, char marker) =>
        index + 1 < value.Length && value[index] == '0' && value[index + 1] == marker;

    private static int GetDigitValue(char value)
    {
        if (value is >= '0' and <= '9')
        {
            return value - '0';
        }

        if (value is >= 'a' and <= 'z')
        {
            return value - 'a' + 10;
        }

        if (value is >= 'A' and <= 'Z')
        {
            return value - 'A' + 10;
        }

        return -1;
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

    private static void ImportSignedBytes(GmpIntegerHandle destination, ReadOnlySpan<byte> bytes, bool isBigEndian)
    {
        if (bytes.IsEmpty || !HasSignBit(bytes, isBigEndian))
        {
            GmpNative.ImportBytes(destination, bytes, isBigEndian);
            return;
        }

        var twosComplementMagnitude = bytes.ToArray();
        OnesComplement(twosComplementMagnitude);
        GmpNative.ImportBytes(destination, twosComplementMagnitude, isBigEndian);

        using var one = new GmpInteger(1);
        GmpNative.Add(destination, destination, one._handle);
        GmpNative.Negate(destination, destination);
    }

    private byte[] ExportPositive(bool isBigEndian)
    {
        var bytes = GmpNative.ExportBytes(_handle, isBigEndian);
        if (bytes.Length == 0)
        {
            bytes = [0];
        }

        return HasSignBit(bytes, isBigEndian) ? AddSignExtension(bytes, isBigEndian, 0) : bytes;
    }

    private byte[] ExportNegative(bool isBigEndian)
    {
        using var absolute = Negate(this);
        using var one = new GmpInteger(1);
        using var minusOne = absolute - one;

        var bytes = GmpNative.ExportBytes(minusOne._handle, isBigEndian);
        if (bytes.Length == 0)
        {
            bytes = [0];
        }

        OnesComplement(bytes);
        return HasSignBit(bytes, isBigEndian) ? bytes : AddSignExtension(bytes, isBigEndian, 0xFF);
    }

    private static bool HasSignBit(ReadOnlySpan<byte> bytes, bool isBigEndian) =>
        !bytes.IsEmpty && ((isBigEndian ? bytes[0] : bytes[^1]) & 0x80) != 0;

    private static void OnesComplement(Span<byte> bytes)
    {
        for (var i = 0; i < bytes.Length; i++)
        {
            bytes[i] = (byte)~bytes[i];
        }
    }

    private static byte[] AddSignExtension(byte[] bytes, bool isBigEndian, byte extension)
    {
        var result = new byte[bytes.Length + 1];
        if (isBigEndian)
        {
            result[0] = extension;
            bytes.CopyTo(result.AsSpan(1));
        }
        else
        {
            bytes.CopyTo(result.AsSpan());
            result[^1] = extension;
        }

        return result;
    }

    private static void ThrowIfZero(GmpInteger value)
    {
        if (GmpNative.Sign(value._handle) == 0)
        {
            throw new DivideByZeroException();
        }
    }
}