using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace Mpir.Net;

/// <summary>Provides .NET generic math conformance for <see cref="MpirInteger" />.</summary>
public sealed partial class MpirInteger :
    INumber<MpirInteger>,
    IBinaryInteger<MpirInteger>,
    ISignedNumber<MpirInteger>,
    IAdditionOperators<MpirInteger, MpirInteger, MpirInteger>,
    IAdditiveIdentity<MpirInteger, MpirInteger>,
    ISubtractionOperators<MpirInteger, MpirInteger, MpirInteger>,
    IMultiplyOperators<MpirInteger, MpirInteger, MpirInteger>,
    IMultiplicativeIdentity<MpirInteger, MpirInteger>,
    IDivisionOperators<MpirInteger, MpirInteger, MpirInteger>,
    IModulusOperators<MpirInteger, MpirInteger, MpirInteger>,
    IUnaryPlusOperators<MpirInteger, MpirInteger>,
    IUnaryNegationOperators<MpirInteger, MpirInteger>,
    IIncrementOperators<MpirInteger>,
    IDecrementOperators<MpirInteger>,
    IBitwiseOperators<MpirInteger, MpirInteger, MpirInteger>,
    IShiftOperators<MpirInteger, int, MpirInteger>,
    IComparisonOperators<MpirInteger, MpirInteger, bool>,
    IEqualityOperators<MpirInteger, MpirInteger, bool>
{
    /// <inheritdoc />
    public static MpirInteger Zero => new();

    /// <inheritdoc />
    public static MpirInteger One => new(1);

    /// <inheritdoc />
    public static MpirInteger NegativeOne => new(-1);

    /// <inheritdoc />
    public static MpirInteger AdditiveIdentity => Zero;

    /// <inheritdoc />
    public static MpirInteger MultiplicativeIdentity => One;

    /// <inheritdoc />
    public static MpirInteger AllBitsSet => NegativeOne;

    /// <inheritdoc />
    public static int Radix => 2;

    /// <inheritdoc />
    public static MpirInteger Abs(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return IsNegative(value) ? -value : new MpirInteger(value);
    }

    /// <inheritdoc />
    public static MpirInteger Clamp(MpirInteger value, MpirInteger min, MpirInteger max)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(min);
        ArgumentNullException.ThrowIfNull(max);
        if (min > max)
        {
            throw new ArgumentException("The minimum value must be less than or equal to the maximum value.", nameof(min));
        }

        return value < min ? new MpirInteger(min) : value > max ? new MpirInteger(max) : new MpirInteger(value);
    }

    /// <inheritdoc />
    public static MpirInteger CopySign(MpirInteger value, MpirInteger sign)
    {
        ArgumentNullException.ThrowIfNull(sign);
        using var magnitude = Abs(value);
        return IsNegative(sign) ? -magnitude : new MpirInteger(magnitude);
    }

    /// <inheritdoc />
    public static (MpirInteger Quotient, MpirInteger Remainder) DivRem(MpirInteger left, MpirInteger right) =>
        (left / right, left % right);

    /// <inheritdoc />
    public static bool IsCanonical(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return true;
    }

    /// <inheritdoc />
    public static bool IsComplexNumber(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsEvenInteger(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var magnitude = value.Export();
        return magnitude.Length == 0 || (magnitude[^1] & 1) == 0;
    }

    /// <inheritdoc />
    public static bool IsFinite(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return true;
    }

    /// <inheritdoc />
    public static bool IsImaginaryNumber(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsInfinity(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsInteger(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return true;
    }

    /// <inheritdoc />
    public static bool IsNaN(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsNegative(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Mpir.Net.Native.MpirNative.Sign(value.Handle) < 0;
    }

    /// <inheritdoc />
    public static bool IsNegativeInfinity(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsNormal(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return !IsZero(value);
    }

    /// <inheritdoc />
    public static bool IsOddInteger(MpirInteger value) => !IsEvenInteger(value);

    /// <inheritdoc />
    public static bool IsPositive(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Mpir.Net.Native.MpirNative.Sign(value.Handle) >= 0;
    }

    /// <inheritdoc />
    public static bool IsPositiveInfinity(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsPow2(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!IsPositive(value) || IsZero(value))
        {
            return false;
        }

        return CountSetBits(value.Export()) == 1;
    }

    /// <inheritdoc />
    public static bool IsRealNumber(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return true;
    }

    /// <inheritdoc />
    public static bool IsSubnormal(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return false;
    }

    /// <inheritdoc />
    public static bool IsZero(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Mpir.Net.Native.MpirNative.IsZero(value.Handle);
    }

    /// <inheritdoc />
    public static MpirInteger LeadingZeroCount(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        _ = value.Handle;
        return Zero;
    }

    /// <inheritdoc />
    public static MpirInteger Log2(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (IsNegative(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Log2 is undefined for negative integers.");
        }

        return IsZero(value) ? Zero : new MpirInteger(value.ToString(2).Length - 1);
    }

    /// <inheritdoc />
    public static MpirInteger Max(MpirInteger x, MpirInteger y) => x >= y ? new MpirInteger(x) : new MpirInteger(y);

    /// <inheritdoc />
    public static MpirInteger MaxMagnitude(MpirInteger x, MpirInteger y) => CompareMagnitude(x, y) >= 0 ? new MpirInteger(x) : new MpirInteger(y);

    /// <inheritdoc />
    public static MpirInteger MaxMagnitudeNumber(MpirInteger x, MpirInteger y) => MaxMagnitude(x, y);

    /// <inheritdoc />
    public static MpirInteger MaxNumber(MpirInteger x, MpirInteger y) => Max(x, y);

    /// <inheritdoc />
    public static MpirInteger Min(MpirInteger x, MpirInteger y) => x <= y ? new MpirInteger(x) : new MpirInteger(y);

    /// <inheritdoc />
    public static MpirInteger MinMagnitude(MpirInteger x, MpirInteger y) => CompareMagnitude(x, y) <= 0 ? new MpirInteger(x) : new MpirInteger(y);

    /// <inheritdoc />
    public static MpirInteger MinMagnitudeNumber(MpirInteger x, MpirInteger y) => MinMagnitude(x, y);

    /// <inheritdoc />
    public static MpirInteger MinNumber(MpirInteger x, MpirInteger y) => Min(x, y);

    /// <inheritdoc />
    public static MpirInteger MultiplyAddEstimate(MpirInteger left, MpirInteger right, MpirInteger addend) =>
        MultiplyAdd(left, right, addend);

    /// <inheritdoc />
    public static MpirInteger PopCount(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromBigInteger(BigInteger.PopCount(ToBigInteger(value)));
    }

    /// <inheritdoc />
    public static MpirInteger RotateLeft(MpirInteger value, int rotateAmount)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromBigInteger(BigInteger.RotateLeft(ToBigInteger(value), rotateAmount));
    }

    /// <inheritdoc />
    public static MpirInteger RotateRight(MpirInteger value, int rotateAmount)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromBigInteger(BigInteger.RotateRight(ToBigInteger(value), rotateAmount));
    }

    /// <inheritdoc />
    public static int Sign(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Mpir.Net.Native.MpirNative.Sign(value.Handle);
    }

    /// <inheritdoc />
    public static MpirInteger TrailingZeroCount(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (IsZero(value))
        {
            return Zero;
        }

        var magnitude = value.Export(order: MpirIntegerByteOrder.LeastSignificantFirst);
        var count = 0;
        foreach (var b in magnitude)
        {
            if (b == 0)
            {
                count += 8;
                continue;
            }

            count += BitOperations.TrailingZeroCount(b);
            break;
        }

        return new MpirInteger(count);
    }

    /// <inheritdoc />
    public int GetByteCount() => ToBigInteger(this).GetByteCount();

    /// <inheritdoc />
    public int GetShortestBitLength() => GetShortestBitLength(ToBigInteger(this));

    /// <inheritdoc />
    public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten) => TryWriteBytes(this, destination, true, out bytesWritten);

    /// <inheritdoc />
    public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten) => TryWriteBytes(this, destination, false, out bytesWritten);

    /// <inheritdoc />
    public static MpirInteger Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return FromBigInteger(BigInteger.Parse(s, style, provider));
    }

    /// <inheritdoc />
    public static MpirInteger Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) =>
        FromBigInteger(BigInteger.Parse(s, style, provider));

    /// <inheritdoc />
    public static MpirInteger Parse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider) =>
        FromBigInteger(BigInteger.Parse(Encoding.UTF8.GetString(utf8Text), style, provider));

    /// <inheritdoc />
    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        if (BigInteger.TryParse(s, style, provider, out var parsed))
        {
            result = FromBigInteger(parsed);
            return true;
        }

        result = null;
        return false;
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        if (BigInteger.TryParse(s, style, provider, out var parsed))
        {
            result = FromBigInteger(parsed);
            return true;
        }

        result = null;
        return false;
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, NumberStyles style, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        if (BigInteger.TryParse(Encoding.UTF8.GetString(utf8Text), style, provider, out var parsed))
        {
            result = FromBigInteger(parsed);
            return true;
        }

        result = null;
        return false;
    }

    /// <inheritdoc />
    public static bool TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out MpirInteger value)
    {
        value = FromBigInteger(new BigInteger(source, isUnsigned, isBigEndian: true));
        return true;
    }

    /// <inheritdoc />
    public static bool TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out MpirInteger value)
    {
        value = FromBigInteger(new BigInteger(source, isUnsigned, isBigEndian: false));
        return true;
    }

    /// <inheritdoc />
    public static MpirInteger CreateChecked<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        TryConvertFromChecked(value, out var result) ? result : FromBigInteger(BigInteger.CreateChecked(value));

    /// <inheritdoc />
    public static MpirInteger CreateSaturating<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        TryConvertFromSaturating(value, out var result) ? result : FromBigInteger(BigInteger.CreateSaturating(value));

    /// <inheritdoc />
    public static MpirInteger CreateTruncating<TOther>(TOther value)
        where TOther : INumberBase<TOther> =>
        TryConvertFromTruncating(value, out var result) ? result : FromBigInteger(BigInteger.CreateTruncating(value));

    /// <inheritdoc />
    public static bool TryConvertFromChecked<TOther>(TOther value, [NotNullWhen(true)] out MpirInteger? result)
        where TOther : INumberBase<TOther> =>
        TryCreateFromBigInteger(() => BigInteger.CreateChecked(value), out result);

    /// <inheritdoc />
    public static bool TryConvertFromSaturating<TOther>(TOther value, [NotNullWhen(true)] out MpirInteger? result)
        where TOther : INumberBase<TOther> =>
        TryCreateFromBigInteger(() => BigInteger.CreateSaturating(value), out result);

    /// <inheritdoc />
    public static bool TryConvertFromTruncating<TOther>(TOther value, [NotNullWhen(true)] out MpirInteger? result)
        where TOther : INumberBase<TOther> =>
        TryCreateFromBigInteger(() => BigInteger.CreateTruncating(value), out result);

    /// <inheritdoc />
    public static bool TryConvertToChecked<TOther>(MpirInteger value, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther> =>
        TryConvertTo(value, static integer => TOther.CreateChecked(integer), out result);

    /// <inheritdoc />
    public static bool TryConvertToSaturating<TOther>(MpirInteger value, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther> =>
        TryConvertTo(value, static integer => TOther.CreateSaturating(integer), out result);

    /// <inheritdoc />
    public static bool TryConvertToTruncating<TOther>(MpirInteger value, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther> =>
        TryConvertTo(value, static integer => TOther.CreateTruncating(integer), out result);

    /// <summary>Shifts an MPIR integer right, filling vacated bits with zero.</summary>
    public static MpirInteger operator >>>(MpirInteger value, int shift)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromBigInteger(ToBigInteger(value) >>> shift);
    }

    /// <summary>Adds two MPIR integers in a checked context.</summary>
    public static MpirInteger operator checked +(MpirInteger left, MpirInteger right) => left + right;

    /// <summary>Subtracts two MPIR integers in a checked context.</summary>
    public static MpirInteger operator checked -(MpirInteger left, MpirInteger right) => left - right;

    /// <summary>Multiplies two MPIR integers in a checked context.</summary>
    public static MpirInteger operator checked *(MpirInteger left, MpirInteger right) => left * right;

    /// <summary>Negates an MPIR integer in a checked context.</summary>
    public static MpirInteger operator checked -(MpirInteger value) => -value;

    /// <summary>Increments an MPIR integer in a checked context.</summary>
    public static MpirInteger operator checked ++(MpirInteger value)
    {
        using var one = One;
        return value + one;
    }

    /// <summary>Decrements an MPIR integer in a checked context.</summary>
    public static MpirInteger operator checked --(MpirInteger value)
    {
        using var one = One;
        return value - one;
    }

    /// <inheritdoc />
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        if (obj is MpirInteger other)
        {
            return CompareTo(other);
        }

        throw new ArgumentException("Object must be an MpirInteger.", nameof(obj));
    }

    private static MpirInteger FromBigInteger(BigInteger value) => new(value.ToString(CultureInfo.InvariantCulture));

    private static BigInteger ToBigInteger(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return BigInteger.Parse(value.ToString(), CultureInfo.InvariantCulture);
    }

    private static bool TryCreateFromBigInteger(Func<BigInteger> factory, [NotNullWhen(true)] out MpirInteger? result)
    {
        try
        {
            result = FromBigInteger(factory());
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException or InvalidCastException)
        {
            result = null;
            return false;
        }
    }

    private static bool TryConvertTo<TOther>(MpirInteger value, Func<BigInteger, TOther> converter, [MaybeNullWhen(false)] out TOther result)
        where TOther : INumberBase<TOther>
    {
        try
        {
            result = converter(ToBigInteger(value));
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException or FormatException or InvalidCastException)
        {
            result = default;
            return false;
        }
    }

    private static bool TryWriteBytes(MpirInteger value, Span<byte> destination, bool isBigEndian, out int bytesWritten)
    {
        var bytes = ToBigInteger(value).ToByteArray(isUnsigned: false, isBigEndian);
        if (bytes.Length > destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytes.CopyTo(destination);
        bytesWritten = bytes.Length;
        return true;
    }

    private static MpirInteger MultiplyAdd(MpirInteger left, MpirInteger right, MpirInteger addend)
    {
        using var product = left * right;
        return product + addend;
    }

    private static int GetShortestBitLength(BigInteger value)
    {
        return value.Sign < 0 ? GetUnsignedBitLength(~value) + 1 : GetUnsignedBitLength(value);
    }

    private static int GetUnsignedBitLength(BigInteger value)
    {
        if (value.IsZero)
        {
            return 0;
        }

        var bytes = value.ToByteArray(isUnsigned: true, isBigEndian: false);
        return ((bytes.Length - 1) * 8) + (32 - BitOperations.LeadingZeroCount((uint)bytes[^1]));
    }

    private static int CompareMagnitude(MpirInteger x, MpirInteger y)
    {
        using var absX = Abs(x);
        using var absY = Abs(y);
        return absX.CompareTo(absY);
    }

    private static int CountSetBits(ReadOnlySpan<byte> bytes)
    {
        var count = 0;
        foreach (var b in bytes)
        {
            count += BitOperations.PopCount(b);
        }

        return count;
    }
}