using System.Globalization;
using System.Numerics;
using System.Text;
using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>Generic math conformance for <see cref="MpfrFloat" />.</summary>
public sealed partial class MpfrFloat : IFloatingPointIeee754<MpfrFloat>
{
    /// <inheritdoc />
    public static MpfrFloat E => CreateEulerNumber();

    /// <inheritdoc />
    public static MpfrFloat Pi => CreatePi();

    /// <inheritdoc />
    public static MpfrFloat Tau
    {
        get
        {
            using var pi = Pi;
            using var two = new MpfrFloat(2L);
            return Multiply(pi, two);
        }
    }

    /// <inheritdoc />
    public static MpfrFloat Epsilon
    {
        get
        {
            using var one = One;
            return ScaleB(one, 1 - MpfrEnvironment.DefaultPrecision);
        }
    }

    /// <inheritdoc />
    public static MpfrFloat NaN => new("nan");

    /// <inheritdoc />
    public static MpfrFloat NegativeInfinity => new("-inf");

    /// <inheritdoc />
    public static MpfrFloat NegativeZero => new("-0");

    /// <inheritdoc />
    public static MpfrFloat PositiveInfinity => new("inf");

    /// <inheritdoc />
    public static MpfrFloat Zero => new(0L);

    /// <inheritdoc />
    public static MpfrFloat One => new(1L);

    /// <inheritdoc />
    public static MpfrFloat NegativeOne => new(-1L);

    /// <inheritdoc />
    public static int Radix => 2;

    /// <inheritdoc />
    public static MpfrFloat AdditiveIdentity => Zero;

    /// <inheritdoc />
    public static MpfrFloat MultiplicativeIdentity => One;

    /// <summary>Returns the least integral value greater than or equal to <paramref name="value" />.</summary>
    public static MpfrFloat Ceiling(MpfrFloat value) => RoundInteger(value, (IntegralUnaryOperation)MpfrNative.Ceiling);

    /// <summary>Returns the greatest integral value less than or equal to <paramref name="value" />.</summary>
    public static MpfrFloat Floor(MpfrFloat value) => RoundInteger(value, (IntegralUnaryOperation)MpfrNative.Floor);

    /// <inheritdoc />
    public static MpfrFloat FusedMultiplyAdd(MpfrFloat left, MpfrFloat right, MpfrFloat addend)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ArgumentNullException.ThrowIfNull(addend);

        var result = new MpfrFloat();
        _ = MpfrNative.FusedMultiplyAdd(result._handle, left._handle, right._handle, addend._handle, ToNativeRounding(DefaultRounding));
        return result;
    }

    /// <inheritdoc />
    public static MpfrFloat Ieee754Remainder(MpfrFloat left, MpfrFloat right)
    {
        return CreateBinaryResult(left, right, DefaultRounding, MpfrNative.Remainder, out _);
    }

    /// <inheritdoc />
    public static int ILogB(MpfrFloat x)
    {
        ArgumentNullException.ThrowIfNull(x);
        if (IsZero(x))
        {
            return int.MinValue;
        }

        if (!IsFinite(x))
        {
            return int.MaxValue;
        }

        return checked((int)MpfrNative.GetExponent(x._handle) - 1);
    }

    /// <inheritdoc />
    public static bool IsCanonical(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return true;
    }

    /// <inheritdoc />
    public static bool IsComplexNumber(MpfrFloat value) => false;

    /// <inheritdoc />
    public static bool IsEvenInteger(MpfrFloat value) => IsIntegerMultipleOfTwo(value, expectOdd: false);

    /// <inheritdoc />
    public static bool IsFinite(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return !MpfrNative.IsNaN(value._handle) && !MpfrNative.IsInfinity(value._handle);
    }

    /// <inheritdoc />
    public static bool IsImaginaryNumber(MpfrFloat value) => false;

    /// <inheritdoc />
    public static bool IsInfinity(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpfrNative.IsInfinity(value._handle);
    }

    /// <inheritdoc />
    public static bool IsInteger(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpfrNative.IsInteger(value._handle);
    }

    /// <inheritdoc />
    public static bool IsNaN(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpfrNative.IsNaN(value._handle);
    }

    /// <inheritdoc />
    public static bool IsNegative(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return !IsNaN(value) && MpfrNative.GetSign(value._handle) < 0;
    }

    /// <inheritdoc />
    public static bool IsNegativeInfinity(MpfrFloat value) => IsInfinity(value) && IsNegative(value);

    /// <inheritdoc />
    public static bool IsNormal(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpfrNative.IsRegular(value._handle);
    }

    /// <inheritdoc />
    public static bool IsOddInteger(MpfrFloat value) => IsIntegerMultipleOfTwo(value, expectOdd: true);

    /// <inheritdoc />
    public static bool IsPositive(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return !IsNaN(value) && MpfrNative.GetSign(value._handle) > 0;
    }

    /// <inheritdoc />
    public static bool IsPositiveInfinity(MpfrFloat value) => IsInfinity(value) && IsPositive(value);

    /// <inheritdoc />
    public static bool IsRealNumber(MpfrFloat value) => !IsNaN(value);

    /// <inheritdoc />
    public static bool IsSubnormal(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        // MPFR uses arbitrary-precision regular numbers rather than IEEE fixed-width subnormal encodings.
        return false;
    }

    /// <inheritdoc />
    public static bool IsZero(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpfrNative.IsZero(value._handle);
    }

    /// <inheritdoc />
    public static MpfrFloat MaxMagnitude(MpfrFloat x, MpfrFloat y) => CompareMagnitude(x, y) >= 0 ? new MpfrFloat(x) : new MpfrFloat(y);

    /// <inheritdoc />
    public static MpfrFloat MaxMagnitudeNumber(MpfrFloat x, MpfrFloat y)
    {
        if (IsNaN(x))
        {
            return new MpfrFloat(y);
        }

        return IsNaN(y) ? new MpfrFloat(x) : MaxMagnitude(x, y);
    }

    /// <inheritdoc />
    public static MpfrFloat MinMagnitude(MpfrFloat x, MpfrFloat y) => CompareMagnitude(x, y) <= 0 ? new MpfrFloat(x) : new MpfrFloat(y);

    /// <inheritdoc />
    public static MpfrFloat MinMagnitudeNumber(MpfrFloat x, MpfrFloat y)
    {
        if (IsNaN(x))
        {
            return new MpfrFloat(y);
        }

        return IsNaN(y) ? new MpfrFloat(x) : MinMagnitude(x, y);
    }

    /// <inheritdoc />
    public static MpfrFloat Parse(string s, IFormatProvider? provider)
    {
        _ = provider;
        return new MpfrFloat(s);
    }

    /// <inheritdoc />
    public static MpfrFloat Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        _ = provider;
        return new MpfrFloat(s.ToString());
    }

    /// <inheritdoc />
    public static MpfrFloat Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        _ = style;
        _ = provider;
        return new MpfrFloat(s);
    }

    /// <inheritdoc />
    public static MpfrFloat Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        _ = style;
        _ = provider;
        return new MpfrFloat(s.ToString());
    }

    /// <inheritdoc />
    public static MpfrFloat Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
    {
        _ = provider;
        return new MpfrFloat(Encoding.UTF8.GetString(utf8Text));
    }

    /// <inheritdoc />
    public static bool TryParse(string? s, IFormatProvider? provider, out MpfrFloat result)
    {
        _ = provider;
        return TryParseCore(s, out result);
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out MpfrFloat result)
    {
        _ = provider;
        return TryParseCore(s.ToString(), out result);
    }

    /// <inheritdoc />
    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out MpfrFloat result)
    {
        _ = style;
        _ = provider;
        return TryParseCore(s, out result);
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out MpfrFloat result)
    {
        _ = style;
        _ = provider;
        return TryParseCore(s.ToString(), out result);
    }

    /// <inheritdoc />
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out MpfrFloat result)
    {
        _ = provider;
        return TryParseCore(Encoding.UTF8.GetString(utf8Text), out result);
    }

    /// <inheritdoc />
    public static MpfrFloat Round(MpfrFloat x, int digits, MidpointRounding mode)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentOutOfRangeException.ThrowIfNegative(digits);

        if (digits == 0)
        {
            return RoundInteger(x, mode);
        }

        using var scale = CreatePowerOfTen(digits);
        using var scaled = Multiply(x, scale);
        using var rounded = RoundInteger(scaled, mode);
        return Divide(rounded, scale);
    }

    /// <summary>Rounds a value to the nearest integral value using midpoint-to-even tie breaking.</summary>
    public static MpfrFloat Round(MpfrFloat x) => Round(x, 0, MidpointRounding.ToEven);

    /// <summary>Rounds a value to a specified number of fractional digits using midpoint-to-even tie breaking.</summary>
    public static MpfrFloat Round(MpfrFloat x, int digits) => Round(x, digits, MidpointRounding.ToEven);

    /// <summary>Rounds a value to the nearest integral value using the requested midpoint behavior.</summary>
    public static MpfrFloat Round(MpfrFloat x, MidpointRounding mode) => Round(x, 0, mode);

    /// <inheritdoc />
    public static MpfrFloat ScaleB(MpfrFloat x, int n)
    {
        ArgumentNullException.ThrowIfNull(x);
        var result = new MpfrFloat();
        _ = MpfrNative.MultiplyByPowerOfTwo(result._handle, x._handle, n, ToNativeRounding(DefaultRounding));
        return result;
    }

    /// <summary>Returns the integral part of <paramref name="value" />.</summary>
    public static MpfrFloat Truncate(MpfrFloat value) => RoundInteger(value, (IntegralUnaryOperation)MpfrNative.Truncate);

    /// <inheritdoc />
    public static bool TryConvertFromChecked<TOther>(TOther value, out MpfrFloat result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertFrom(value, out result, static source => double.CreateChecked(source));
    }

    /// <inheritdoc />
    public static bool TryConvertFromSaturating<TOther>(TOther value, out MpfrFloat result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertFrom(value, out result, static source => double.CreateSaturating(source));
    }

    /// <inheritdoc />
    public static bool TryConvertFromTruncating<TOther>(TOther value, out MpfrFloat result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertFrom(value, out result, static source => double.CreateTruncating(source));
    }

    /// <inheritdoc />
    public static bool TryConvertToChecked<TOther>(MpfrFloat value, out TOther result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertTo(value, out result, static source => TOther.CreateChecked(source));
    }

    /// <inheritdoc />
    public static bool TryConvertToSaturating<TOther>(MpfrFloat value, out TOther result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertTo(value, out result, static source => TOther.CreateSaturating(source));
    }

    /// <inheritdoc />
    public static bool TryConvertToTruncating<TOther>(MpfrFloat value, out TOther result)
        where TOther : INumberBase<TOther>
    {
        return TryConvertTo(value, out result, static source => TOther.CreateTruncating(source));
    }

    /// <inheritdoc />
    public int CompareTo(object? obj)
    {
        if (obj is null)
        {
            return 1;
        }

        return obj is MpfrFloat value ? CompareTo(value) : throw new ArgumentException("Object must be an MpfrFloat.", nameof(obj));
    }

    /// <inheritdoc />
    public int GetExponentByteCount() => GetExponentInteger().GetByteCount();

    /// <inheritdoc />
    public int GetExponentShortestBitLength() => checked((int)GetExponentInteger().GetBitLength());

    /// <inheritdoc />
    public int GetSignificandBitLength() => checked((int)GetSignificandInteger(this).GetBitLength());

    /// <inheritdoc />
    public int GetSignificandByteCount() => GetSignificandInteger(this).GetByteCount(isUnsigned: true);

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        _ = format;
        _ = formatProvider;
        return ToString();
    }

    /// <inheritdoc />
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        _ = format;
        _ = provider;
        var text = ToString();
        if (text.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        text.AsSpan().CopyTo(destination);
        charsWritten = text.Length;
        return true;
    }

    /// <inheritdoc />
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        _ = format;
        _ = provider;
        var text = ToString();
        var byteCount = Encoding.UTF8.GetByteCount(text);
        if (byteCount > utf8Destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = Encoding.UTF8.GetBytes(text, utf8Destination);
        return true;
    }

    /// <inheritdoc />
    public bool TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) =>
        GetExponentInteger().TryWriteBytes(destination, out bytesWritten, isUnsigned: false, isBigEndian: true);

    /// <inheritdoc />
    public bool TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) =>
        GetExponentInteger().TryWriteBytes(destination, out bytesWritten, isUnsigned: false, isBigEndian: false);

    /// <inheritdoc />
    public bool TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) =>
        GetSignificandInteger(this).TryWriteBytes(destination, out bytesWritten, isUnsigned: true, isBigEndian: true);

    /// <inheritdoc />
    public bool TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) =>
        GetSignificandInteger(this).TryWriteBytes(destination, out bytesWritten, isUnsigned: true, isBigEndian: false);

    /// <inheritdoc />
    public static MpfrFloat operator %(MpfrFloat left, MpfrFloat right)
    {
        using var quotient = Divide(left, right);
        using var truncated = Truncate(quotient);
        using var product = Multiply(truncated, right);
        return Subtract(left, product);
    }

    /// <inheritdoc />
    public static MpfrFloat operator +(MpfrFloat value) => new(value);

    /// <inheritdoc />
    public static MpfrFloat operator ++(MpfrFloat value)
    {
        using var one = One;
        return Add(value, one);
    }

    /// <inheritdoc />
    public static MpfrFloat operator --(MpfrFloat value)
    {
        using var one = One;
        return Subtract(value, one);
    }

    /// <inheritdoc />
    public static MpfrFloat BitDecrement(MpfrFloat x)
    {
        ArgumentNullException.ThrowIfNull(x);
        var result = new MpfrFloat(x);
        MpfrNative.NextBelow(result._handle);
        return result;
    }

    /// <inheritdoc />
    public static MpfrFloat BitIncrement(MpfrFloat x)
    {
        ArgumentNullException.ThrowIfNull(x);
        var result = new MpfrFloat(x);
        MpfrNative.NextAbove(result._handle);
        return result;
    }

    /// <inheritdoc />
    public static MpfrFloat Acos(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Acos, out _);

    /// <inheritdoc />
    public static MpfrFloat AcosPi(MpfrFloat x)
    {
        using var radians = Acos(x);
        using var pi = Pi;
        return Divide(radians, pi);
    }

    /// <inheritdoc />
    public static MpfrFloat Acosh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Acosh, out _);

    /// <inheritdoc />
    public static MpfrFloat Asin(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Asin, out _);

    /// <inheritdoc />
    public static MpfrFloat AsinPi(MpfrFloat x)
    {
        using var radians = Asin(x);
        using var pi = Pi;
        return Divide(radians, pi);
    }

    /// <inheritdoc />
    public static MpfrFloat Asinh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Asinh, out _);

    /// <inheritdoc />
    public static MpfrFloat Atan(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Atan, out _);

    /// <inheritdoc />
    public static MpfrFloat Atan2(MpfrFloat y, MpfrFloat x) => CreateBinaryResult(y, x, DefaultRounding, MpfrNative.Atan2, out _);

    /// <inheritdoc />
    public static MpfrFloat Atan2Pi(MpfrFloat y, MpfrFloat x)
    {
        using var radians = Atan2(y, x);
        using var pi = Pi;
        return Divide(radians, pi);
    }

    /// <inheritdoc />
    public static MpfrFloat AtanPi(MpfrFloat x)
    {
        using var radians = Atan(x);
        using var pi = Pi;
        return Divide(radians, pi);
    }

    /// <inheritdoc />
    public static MpfrFloat Atanh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Atanh, out _);

    /// <inheritdoc />
    public static MpfrFloat Cbrt(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Cbrt, out _);

    /// <inheritdoc />
    public static MpfrFloat Cos(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Cos, out _);

    /// <inheritdoc />
    public static MpfrFloat Cosh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Cosh, out _);

    /// <inheritdoc />
    public static MpfrFloat CosPi(MpfrFloat x)
    {
        using var pi = Pi;
        using var scaled = Multiply(x, pi);
        return Cos(scaled);
    }

    /// <inheritdoc />
    public static MpfrFloat Exp(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Exp, out _);

    /// <summary>Computes <c>exp(x)-1</c> for <paramref name="x" />.</summary>
    public static MpfrFloat Expm1(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Expm1, out _);

    /// <inheritdoc />
    public static MpfrFloat Exp10(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Exp10, out _);

    /// <inheritdoc />
    public static MpfrFloat Exp2(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Exp2, out _);

    /// <inheritdoc />
    public static MpfrFloat Hypot(MpfrFloat x, MpfrFloat y) => CreateBinaryResult(x, y, DefaultRounding, MpfrNative.Hypot, out _);

    /// <inheritdoc />
    public static MpfrFloat Log(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Log, out _);

    /// <summary>Computes <c>log(1+x)</c> for <paramref name="x" />.</summary>
    public static MpfrFloat Log1p(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Log1p, out _);

    /// <inheritdoc />
    public static MpfrFloat Log(MpfrFloat x, MpfrFloat newBase)
    {
        using var numerator = Log(x);
        using var denominator = Log(newBase);
        return Divide(numerator, denominator);
    }

    /// <inheritdoc />
    public static MpfrFloat Log10(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Log10, out _);

    /// <inheritdoc />
    public static MpfrFloat Log2(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Log2, out _);

    /// <inheritdoc />
    public static MpfrFloat Pow(MpfrFloat x, MpfrFloat y) => CreateBinaryResult(x, y, DefaultRounding, MpfrNative.Pow, out _);

    /// <inheritdoc />
    public static MpfrFloat RootN(MpfrFloat x, int n)
    {
        if (n == 0)
        {
            return NaN;
        }

        if (n < 0)
        {
            using var positiveRoot = CreateRootNResult(x, (uint)-(long)n);
            using var one = One;
            return Divide(one, positiveRoot);
        }

        return CreateRootNResult(x, (uint)n);
    }

    /// <inheritdoc />
    public static MpfrFloat Sin(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Sin, out _);

    /// <inheritdoc />
    public static (MpfrFloat Sin, MpfrFloat Cos) SinCos(MpfrFloat x) => (Sin(x), Cos(x));

    /// <inheritdoc />
    public static (MpfrFloat SinPi, MpfrFloat CosPi) SinCosPi(MpfrFloat x) => (SinPi(x), CosPi(x));

    /// <inheritdoc />
    public static MpfrFloat Sinh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Sinh, out _);

    /// <inheritdoc />
    public static MpfrFloat SinPi(MpfrFloat x)
    {
        using var pi = Pi;
        using var scaled = Multiply(x, pi);
        return Sin(scaled);
    }

    /// <inheritdoc />
    public static MpfrFloat Tan(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Tan, out _);

    /// <inheritdoc />
    public static MpfrFloat Tanh(MpfrFloat x) => CreateUnaryResult(x, DefaultRounding, MpfrNative.Tanh, out _);

    /// <inheritdoc />
    public static MpfrFloat TanPi(MpfrFloat x)
    {
        using var pi = Pi;
        using var scaled = Multiply(x, pi);
        return Tan(scaled);
    }

    private static MpfrFloat CreateEulerNumber()
    {
        using var one = new MpfrFloat(1L);
        var result = new MpfrFloat();
        // MPFR's mpfr_const_euler is Euler-Mascheroni gamma, not Euler's number e; compute e as exp(1).
        _ = MpfrNative.Exp(result._handle, one._handle, ToNativeRounding(DefaultRounding));
        return result;
    }

    private static MpfrFloat CreatePi()
    {
        var result = new MpfrFloat();
        _ = MpfrNative.ConstPi(result._handle, ToNativeRounding(DefaultRounding));
        return result;
    }

    private static int CompareMagnitude(MpfrFloat x, MpfrFloat y)
    {
        using var absX = Abs(x);
        using var absY = Abs(y);
        return Compare(absX, absY);
    }

    private static MpfrFloat CreatePowerOfTen(int digits) => new("1" + new string('0', digits));

    private static MpfrFloat CreateRootNResult(MpfrFloat value, uint root)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new MpfrFloat();
        _ = MpfrNative.RootNUnsigned(result._handle, value._handle, root, ToNativeRounding(DefaultRounding));
        return result;
    }

    private BigInteger GetExponentInteger()
    {
        return !IsFinite(this) || IsZero(this) ? BigInteger.Zero : new BigInteger(MpfrNative.GetExponent(_handle) - 1);
    }

    private static BigInteger GetSignificandInteger(MpfrFloat value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!IsFinite(value) || IsZero(value))
        {
            return BigInteger.Zero;
        }

        var digits = MpfrNative.GetDigits(value._handle, 2, ToNativeRounding(DefaultRounding), out _);
        if (digits.Length > 0 && digits[0] == '-')
        {
            digits = digits[1..];
        }

        var result = BigInteger.Zero;
        foreach (var digit in digits)
        {
            result <<= 1;
            if (digit == '1')
            {
                result += BigInteger.One;
            }
        }

        return result;
    }

    private static bool IsIntegerMultipleOfTwo(MpfrFloat value, bool expectOdd)
    {
        if (!IsInteger(value))
        {
            return false;
        }

        using var two = new MpfrFloat(2L);
        using var remainder = value % two;
        var isOdd = !IsZero(remainder);
        return isOdd == expectOdd;
    }

    private static MpfrFloat RoundInteger(MpfrFloat value, MidpointRounding mode)
    {
        return mode switch
        {
            MidpointRounding.ToEven => RoundInteger(value, (IntegralUnaryOperation)MpfrNative.RoundToNearestEven),
            MidpointRounding.AwayFromZero => RoundInteger(value, (IntegralUnaryOperation)MpfrNative.RoundToNearestAwayFromZero),
            MidpointRounding.ToZero => Truncate(value),
            MidpointRounding.ToNegativeInfinity => Floor(value),
            MidpointRounding.ToPositiveInfinity => Ceiling(value),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unsupported midpoint rounding mode."),
        };
    }

    private static MpfrFloat RoundInteger(MpfrFloat value, IntegralUnaryOperation operation)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new MpfrFloat();
        _ = operation(result._handle, value._handle);
        return result;
    }

    private static bool TryParseCore(string? text, out MpfrFloat result)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            result = Zero;
            return false;
        }

        try
        {
            result = new MpfrFloat(text);
            return true;
        }
        catch (FormatException)
        {
            result = Zero;
            return false;
        }
    }

    private static bool TryConvertFrom<TOther>(TOther value, out MpfrFloat result, ConvertFrom<TOther> convert)
        where TOther : INumberBase<TOther>
    {
        if (value is MpfrFloat mpfr)
        {
            result = new MpfrFloat(mpfr);
            return true;
        }

        try
        {
            var converted = convert(value);
            result = new MpfrFloat(converted);
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException)
        {
        }

        result = Zero;
        return false;
    }

    private static bool TryConvertTo<TOther>(MpfrFloat value, out TOther result, ConvertTo<TOther> convert)
        where TOther : INumberBase<TOther>
    {
        ArgumentNullException.ThrowIfNull(value);
        if (typeof(TOther) == typeof(MpfrFloat))
        {
            result = (TOther)(object)new MpfrFloat(value);
            return true;
        }

        try
        {
            result = convert(value.ToDouble());
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or NotSupportedException)
        {
        }

        result = TOther.Zero;
        return false;
    }

    private delegate double ConvertFrom<TOther>(TOther value)
        where TOther : INumberBase<TOther>;

    private delegate TOther ConvertTo<TOther>(double value)
        where TOther : INumberBase<TOther>;

    private delegate int IntegralUnaryOperation(MpfrFloatHandle destination, MpfrFloatHandle source);
}