using System.Globalization;
using System.Numerics;
using System.Text;
using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>Generic math conformance for <see cref="GmpInteger" />.</summary>
public sealed partial class GmpInteger : IBinaryInteger<GmpInteger>, ISignedNumber<GmpInteger>
{
    /// <inheritdoc />
    public static GmpInteger Zero => new(0);

    /// <inheritdoc />
    public static GmpInteger One => new(1);

    /// <inheritdoc />
    public static GmpInteger AdditiveIdentity => Zero;

    /// <inheritdoc />
    public static GmpInteger MultiplicativeIdentity => One;

    /// <inheritdoc />
    public static GmpInteger NegativeOne => new(-1);

    /// <inheritdoc />
    public static GmpInteger AllBitsSet => new(-1);

    /// <inheritdoc />
    public static int Radix => 2;

    /// <inheritdoc />
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        GmpInteger other => CompareTo(other),
        _ => throw new ArgumentException("Object must be a GmpInteger.", nameof(obj)),
    };

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        _ = formatProvider;
        return FormatCore(format);
    }

    /// <inheritdoc />
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        _ = provider;
        var text = FormatCore(format.IsEmpty ? null : format.ToString());
        if (Encoding.UTF8.GetByteCount(text) > utf8Destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = Encoding.UTF8.GetBytes(text.AsSpan(), utf8Destination);
        return true;
    }

    /// <inheritdoc />
    public static GmpInteger Abs(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return GmpNative.Sign(value._handle) < 0 ? Negate(value) : new GmpInteger(value);
    }

    /// <inheritdoc />
    public static GmpInteger Clamp(GmpInteger value, GmpInteger min, GmpInteger max)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(min);
        ArgumentNullException.ThrowIfNull(max);

        if (min > max)
        {
            throw new ArgumentException("Minimum must be less than or equal to maximum.", nameof(min));
        }

        return value < min ? new GmpInteger(min) : value > max ? new GmpInteger(max) : new GmpInteger(value);
    }

    /// <inheritdoc />
    public static GmpInteger CopySign(GmpInteger value, GmpInteger sign)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(sign);

        using var magnitude = Abs(value);
        return IsNegative(sign) ? Negate(magnitude) : new GmpInteger(magnitude);
    }

    /// <inheritdoc />
    public static GmpInteger Max(GmpInteger x, GmpInteger y) => x >= y ? new GmpInteger(x) : new GmpInteger(y);

    /// <inheritdoc />
    public static GmpInteger MaxNative(GmpInteger x, GmpInteger y) => Max(x, y);

    /// <inheritdoc />
    public static GmpInteger MaxNumber(GmpInteger x, GmpInteger y) => Max(x, y);

    /// <inheritdoc />
    public static GmpInteger Min(GmpInteger x, GmpInteger y) => x <= y ? new GmpInteger(x) : new GmpInteger(y);

    /// <inheritdoc />
    public static GmpInteger MinNative(GmpInteger x, GmpInteger y) => Min(x, y);

    /// <inheritdoc />
    public static GmpInteger MinNumber(GmpInteger x, GmpInteger y) => Min(x, y);

    /// <inheritdoc />
    public static GmpInteger MaxMagnitude(GmpInteger x, GmpInteger y) => CompareMagnitude(x, y) >= 0 ? new GmpInteger(x) : new GmpInteger(y);

    /// <inheritdoc />
    public static GmpInteger MaxMagnitudeNumber(GmpInteger x, GmpInteger y) => MaxMagnitude(x, y);

    /// <inheritdoc />
    public static GmpInteger MinMagnitude(GmpInteger x, GmpInteger y) => CompareMagnitude(x, y) <= 0 ? new GmpInteger(x) : new GmpInteger(y);

    /// <inheritdoc />
    public static GmpInteger MinMagnitudeNumber(GmpInteger x, GmpInteger y) => MinMagnitude(x, y);

    /// <inheritdoc />
    public static GmpInteger MultiplyAddEstimate(GmpInteger left, GmpInteger right, GmpInteger addend)
    {
        using var product = left * right;
        return product + addend;
    }

    /// <inheritdoc />
    public static int Sign(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return GmpNative.Sign(value._handle);
    }

    /// <inheritdoc />
    public static bool IsCanonical(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return true;
    }

    /// <inheritdoc />
    public static bool IsComplexNumber(GmpInteger value) => !IsRealNumber(value);

    /// <inheritdoc />
    public static bool IsEvenInteger(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return (value.ToByteArray()[0] & 1) == 0;
    }

    /// <inheritdoc />
    public static bool IsFinite(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return true;
    }

    /// <inheritdoc />
    public static bool IsImaginaryNumber(GmpInteger value) => !IsRealNumber(value);

    /// <inheritdoc />
    public static bool IsInfinity(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return false;
    }

    /// <inheritdoc />
    public static bool IsInteger(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return true;
    }

    /// <inheritdoc />
    public static bool IsNaN(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return false;
    }

    /// <inheritdoc />
    public static bool IsNegative(GmpInteger value) => Sign(value) < 0;

    /// <inheritdoc />
    public static bool IsNegativeInfinity(GmpInteger value) => IsInfinity(value) && IsNegative(value);

    /// <inheritdoc />
    public static bool IsNormal(GmpInteger value) => !IsZero(value);

    /// <inheritdoc />
    public static bool IsOddInteger(GmpInteger value) => !IsEvenInteger(value);

    /// <inheritdoc />
    public static bool IsPositive(GmpInteger value) => Sign(value) > 0;

    /// <inheritdoc />
    public static bool IsPositiveInfinity(GmpInteger value) => IsInfinity(value) && IsPositive(value);

    /// <inheritdoc />
    public static bool IsRealNumber(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return true;
    }

    /// <inheritdoc />
    public static bool IsSubnormal(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return false;
    }

    /// <inheritdoc />
    public static bool IsZero(GmpInteger value) => Sign(value) == 0;

    /// <inheritdoc />
    public static bool IsPow2(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Sign(value) > 0 && GmpNative.PopCount(value._handle) == 1;
    }

    /// <inheritdoc />
    public static GmpInteger Log2(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (Sign(value) < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be non-negative.");
        }

        var bitLength = GetMagnitudeBitLength(value);
        return new GmpInteger(bitLength == 0 ? 0 : bitLength - 1);
    }

    /// <inheritdoc />
    public static GmpInteger Log10(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (Sign(value) < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be non-negative.");
        }

        return new GmpInteger(IsZero(value) ? 0 : value.ToString().Length - 1);
    }

    /// <inheritdoc />
    public static GmpInteger PopCount(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (Sign(value) >= 0)
        {
            return new GmpInteger(GmpNative.PopCount(value._handle));
        }

        var count = 0;
        foreach (var b in value.ToByteArray())
        {
            count += BitOperations.PopCount(b);
        }

        return new GmpInteger(count);
    }

    /// <inheritdoc />
    public static GmpInteger LeadingZeroCount(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (Sign(value) < 0)
        {
            return new GmpInteger(0);
        }

        var leading = checked((ulong)(value.GetByteCount() * 8 - value.GetShortestBitLength()));
        return new GmpInteger(leading);
    }

    /// <inheritdoc />
    public static GmpInteger TrailingZeroCount(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (IsZero(value))
        {
            return new GmpInteger(value.GetByteCount() * 8L);
        }

        return new GmpInteger(GmpNative.Scan1(value._handle, 0));
    }

    /// <inheritdoc />
    public static GmpInteger RotateLeft(GmpInteger value, int rotateAmount)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (rotateAmount < 0)
        {
            return RotateRight(value, -rotateAmount);
        }

        return value << rotateAmount;
    }

    /// <inheritdoc />
    public static GmpInteger RotateRight(GmpInteger value, int rotateAmount)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (rotateAmount < 0)
        {
            return RotateLeft(value, -rotateAmount);
        }

        return value >>> rotateAmount;
    }

    /// <inheritdoc />
    public static (GmpInteger Quotient, GmpInteger Remainder) DivRem(GmpInteger left, GmpInteger right)
    {
        var quotient = Divide(left, right);
        var remainder = Remainder(left, right);
        return (quotient, remainder);
    }

    /// <inheritdoc />
    public int GetByteCount() => ToByteArray().Length;

    /// <inheritdoc />
    public int GetShortestBitLength()
    {
        var sign = Sign(this);
        if (sign == 0)
        {
            return 0;
        }

        if (sign > 0)
        {
            return checked((int)GetMagnitudeBitLength(this));
        }

        using var complement = OnesComplement(this);
        var complementBits = GetMagnitudeBitLength(complement);
        return checked((int)complementBits + 1);
    }

    /// <inheritdoc />
    public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten) => TryWriteEndian(destination, out bytesWritten, isBigEndian: false);

    /// <inheritdoc />
    public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten) => TryWriteEndian(destination, out bytesWritten, isBigEndian: true);

    /// <inheritdoc />
    public int WriteLittleEndian(byte[] destination) => WriteLittleEndian(destination.AsSpan());

    /// <inheritdoc />
    public int WriteLittleEndian(byte[] destination, int startIndex) => WriteLittleEndian(destination.AsSpan(startIndex));

    /// <inheritdoc />
    public int WriteLittleEndian(Span<byte> destination) => WriteEndian(destination, isBigEndian: false);

    /// <inheritdoc />
    public int WriteBigEndian(byte[] destination) => WriteBigEndian(destination.AsSpan());

    /// <inheritdoc />
    public int WriteBigEndian(byte[] destination, int startIndex) => WriteBigEndian(destination.AsSpan(startIndex));

    /// <inheritdoc />
    public int WriteBigEndian(Span<byte> destination) => WriteEndian(destination, isBigEndian: true);

    /// <inheritdoc />
    public static GmpInteger ReadLittleEndian(byte[] source, bool isUnsigned) => ReadLittleEndian(source.AsSpan(), isUnsigned);

    /// <inheritdoc />
    public static GmpInteger ReadLittleEndian(byte[] source, int startIndex, bool isUnsigned) => ReadLittleEndian(source.AsSpan(startIndex), isUnsigned);

    /// <inheritdoc />
    public static GmpInteger ReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned) => ReadEndian(source, isUnsigned, isBigEndian: false);

    /// <inheritdoc />
    public static GmpInteger ReadBigEndian(byte[] source, bool isUnsigned) => ReadBigEndian(source.AsSpan(), isUnsigned);

    /// <inheritdoc />
    public static GmpInteger ReadBigEndian(byte[] source, int startIndex, bool isUnsigned) => ReadBigEndian(source.AsSpan(startIndex), isUnsigned);

    /// <inheritdoc />
    public static GmpInteger ReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned) => ReadEndian(source, isUnsigned, isBigEndian: true);

    /// <inheritdoc />
    public static bool TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out GmpInteger value)
    {
        value = ReadLittleEndian(source, isUnsigned);
        return true;
    }

    /// <inheritdoc />
    public static bool TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out GmpInteger value)
    {
        value = ReadBigEndian(source, isUnsigned);
        return true;
    }

    /// <inheritdoc />
    public static GmpInteger Parse(string s, IFormatProvider? provider) => Parse(s, 10, provider);

    /// <inheritdoc />
    public static GmpInteger Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s.ToString(), 10, provider);

    /// <inheritdoc />
    public static GmpInteger Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(Encoding.UTF8.GetString(utf8Text), provider);

    /// <inheritdoc />
    public static GmpInteger Parse(string s, NumberStyles style, IFormatProvider? provider) => Parse(NormalizeStyledText(s, style, provider), 10, provider);

    /// <inheritdoc />
    public static GmpInteger Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => Parse(s.ToString(), style, provider);

    /// <inheritdoc />
    public static GmpInteger Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider) => Parse(Encoding.UTF8.GetString(utf8Text), style, provider);

    /// <inheritdoc />
    public static bool TryParse(string? s, IFormatProvider? provider, out GmpInteger result)
    {
        var parsed = TryParse(s, out var value, 10, provider);
        result = value!;
        return parsed;
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out GmpInteger result) => TryParse(s.ToString(), provider, out result);

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out GmpInteger result) => TryParse(Encoding.UTF8.GetString(utf8Text), provider, out result);

    /// <inheritdoc />
    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out GmpInteger result)
    {
        try
        {
            result = Parse(s ?? string.Empty, style, provider);
            return true;
        }
        catch (ArgumentException)
        {
            result = null!;
            return false;
        }
        catch (FormatException)
        {
            result = null!;
            return false;
        }
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out GmpInteger result) => TryParse(s.ToString(), style, provider, out result);

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, out GmpInteger result) => TryParse(Encoding.UTF8.GetString(utf8Text), style, provider, out result);

    /// <inheritdoc />
    public static GmpInteger CreateChecked<TOther>(TOther value)
        where TOther : INumberBase<TOther> => ConvertFrom<TOther>(value, ConversionKind.Checked);

    /// <inheritdoc />
    public static GmpInteger CreateSaturating<TOther>(TOther value)
        where TOther : INumberBase<TOther> => ConvertFrom<TOther>(value, ConversionKind.Saturating);

    /// <inheritdoc />
    public static GmpInteger CreateTruncating<TOther>(TOther value)
        where TOther : INumberBase<TOther> => ConvertFrom<TOther>(value, ConversionKind.Truncating);

    static bool INumberBase<GmpInteger>.TryConvertFromChecked<TOther>(TOther value, out GmpInteger result)
    {
        try
        {
            result = CreateChecked(value);
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = null!;
            return false;
        }
    }

    static bool INumberBase<GmpInteger>.TryConvertFromSaturating<TOther>(TOther value, out GmpInteger result)
    {
        try
        {
            result = CreateSaturating(value);
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = null!;
            return false;
        }
    }

    static bool INumberBase<GmpInteger>.TryConvertFromTruncating<TOther>(TOther value, out GmpInteger result)
    {
        try
        {
            result = CreateTruncating(value);
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = null!;
            return false;
        }
    }

    static bool INumberBase<GmpInteger>.TryConvertToChecked<TOther>(GmpInteger value, out TOther result)
    {
        try
        {
            result = TOther.CreateChecked(ToBigInteger(value));
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = default!;
            return false;
        }
    }

    static bool INumberBase<GmpInteger>.TryConvertToSaturating<TOther>(GmpInteger value, out TOther result)
    {
        try
        {
            result = TOther.CreateSaturating(ToBigInteger(value));
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = default!;
            return false;
        }
    }

    static bool INumberBase<GmpInteger>.TryConvertToTruncating<TOther>(GmpInteger value, out TOther result)
    {
        try
        {
            result = TOther.CreateTruncating(ToBigInteger(value));
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException)
        {
            result = default!;
            return false;
        }
    }

    /// <summary>Unsigned right shift over the minimal two's-complement representation.</summary>
    public static GmpInteger operator >>>(GmpInteger value, int bitCount)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegative(bitCount);

        if (Sign(value) >= 0)
        {
            return value >> bitCount;
        }

        var unsigned = CreateUnsignedRightShift(value, bitCount);
        return unsigned;
    }

    /// <inheritdoc />
    public static GmpInteger operator ++(GmpInteger value) => value + One;

    /// <inheritdoc />
    public static GmpInteger operator --(GmpInteger value) => value - One;

    private bool TryWriteEndian(Span<byte> destination, out int bytesWritten, bool isBigEndian)
    {
        var bytes = ToByteArray(isBigEndian);
        if (bytes.Length > destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytes.CopyTo(destination);
        bytesWritten = bytes.Length;
        return true;
    }

    private int WriteEndian(Span<byte> destination, bool isBigEndian)
    {
        if (!TryWriteEndian(destination, out var bytesWritten, isBigEndian))
        {
            throw new ArgumentException("Destination is too small.", nameof(destination));
        }

        return bytesWritten;
    }

    private static GmpInteger ReadEndian(ReadOnlySpan<byte> source, bool isUnsigned, bool isBigEndian) =>
        isUnsigned ? CreateFromUnsignedBytes(source, isBigEndian) : new GmpInteger(source, isBigEndian);

    private static GmpInteger CreateFromUnsignedBytes(ReadOnlySpan<byte> source, bool isBigEndian)
    {
        var handle = new GmpIntegerHandle();
        try
        {
            GmpNative.ImportBytes(handle, source, isBigEndian);
            return new GmpInteger(handle);
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    private static GmpInteger ConvertFrom<TOther>(TOther value, ConversionKind conversionKind)
        where TOther : INumberBase<TOther>
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value is GmpInteger integer)
        {
            return new GmpInteger(integer);
        }

        var bigInteger = conversionKind switch
        {
            ConversionKind.Checked => BigInteger.CreateChecked(value),
            ConversionKind.Saturating => BigInteger.CreateSaturating(value),
            ConversionKind.Truncating => BigInteger.CreateTruncating(value),
            _ => throw new ArgumentOutOfRangeException(nameof(conversionKind), conversionKind, "Unknown conversion kind."),
        };

        return new GmpInteger(bigInteger.ToByteArray(isUnsigned: false, isBigEndian: false));
    }

    private static BigInteger ToBigInteger(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new BigInteger(value.ToByteArray(isBigEndian: false), isUnsigned: false, isBigEndian: false);
    }

    private static int CompareMagnitude(GmpInteger x, GmpInteger y)
    {
        using var absX = Abs(x);
        using var absY = Abs(y);
        return absX.CompareTo(absY);
    }

    private static ulong GetMagnitudeBitLength(GmpInteger value)
    {
        if (Sign(value) == 0)
        {
            return 0;
        }

        return GmpNative.SizeInBase(value._handle, 2);
    }

    private static GmpInteger CreateUnsignedRightShift(GmpInteger value, int bitCount)
    {
        var bytes = value.ToByteArray(isBigEndian: false);
        using var unsigned = ReadLittleEndian(bytes, isUnsigned: true);
        return unsigned >> bitCount;
    }

    private static string NormalizeStyledText(string value, NumberStyles style, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(value);
        if ((style & NumberStyles.AllowHexSpecifier) != 0)
        {
            return value.Trim();
        }

        var text = value;
        if ((style & NumberStyles.AllowLeadingWhite) != 0)
        {
            text = text.TrimStart();
        }

        if ((style & NumberStyles.AllowTrailingWhite) != 0)
        {
            text = text.TrimEnd();
        }

        if ((style & NumberStyles.AllowThousands) != 0)
        {
            var separator = NumberFormatInfo.GetInstance(provider).NumberGroupSeparator;
            if (!string.IsNullOrEmpty(separator))
            {
                text = text.Replace(separator, string.Empty, StringComparison.Ordinal);
            }
        }

        if ((style & NumberStyles.AllowLeadingSign) == 0 && (text.StartsWith('+') || text.StartsWith('-')))
        {
            throw new FormatException("Leading sign is not allowed by the supplied number style.");
        }

        return text;
    }

    private enum ConversionKind
    {
        Checked,
        Saturating,
        Truncating,
    }
}