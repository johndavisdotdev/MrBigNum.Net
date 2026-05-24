using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Mpfr.Net.Native;

/// <summary>Source-generated native bindings for the MPFR P1 lifecycle and arithmetic surface.</summary>
public static partial class MpfrNative
{
    private const string LibraryName = "mpfr";

    static MpfrNative()
    {
        MpfrNativeLibrary.EnsureRegistered();
    }

    private static int s_freeCache2Availability;

    /// <summary>Sets MPFR's process-wide default precision for subsequent initializations.</summary>
    /// <param name="precisionBits">Precision in bits.</param>
    public static void SetDefaultPrecision(int precisionBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precisionBits);

        mpfr_set_default_prec(new CLong(precisionBits));
    }

    /// <summary>Gets MPFR's default precision for subsequent initializations.</summary>
    /// <returns>The current default precision in bits.</returns>
    public static int GetDefaultPrecision() => checked((int)GetDefaultPrecisionNative().Value.ToInt64());

    /// <summary>Clears MPFR's internal caches.</summary>
    /// <param name="cacheKind">The cache categories to clear.</param>
    public static void FreeCache(int cacheKind)
    {
        if (cacheKind == 0)
        {
            return;
        }

        if (Volatile.Read(ref s_freeCache2Availability) < 0)
        {
            mpfr_free_cache();
            return;
        }

        try
        {
            // mpfr_free_cache2 was added in MPFR 4.0. Older native assets only expose
            // mpfr_free_cache, which clears all caches and has no local/global selector.
            mpfr_free_cache2(cacheKind);
            Volatile.Write(ref s_freeCache2Availability, 1);
        }
        catch (EntryPointNotFoundException)
        {
            Volatile.Write(ref s_freeCache2Availability, -1);
            mpfr_free_cache();
        }
    }

    /// <summary>Copies one initialized MPFR value into another.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="source">The initialized source value.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    public static int Set(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_set(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Sets an initialized MPFR value from a double.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="value">The value to assign.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    public static int SetDouble(MpfrFloatHandle destination, double value, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);

        return mpfr_set_d(ref destination.DangerousGetReference(), value, roundingMode);
    }

    /// <summary>Sets an initialized MPFR value from a string.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="value">The string value to parse.</param>
    /// <param name="numericBase">The numeric base used by MPFR.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    /// <exception cref="FormatException"><paramref name="value" /> is not valid for MPFR.</exception>
    public static int SetString(MpfrFloatHandle destination, string value, int numericBase, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfLessThan(numericBase, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numericBase, 62);

        var ternary = SetStringFromUtf8(destination, value, numericBase, roundingMode);
        if (ternary.ParseFailed)
        {
            throw new FormatException("The value is not a valid MPFR floating-point string.");
        }

        return ternary.Value;
    }

    /// <summary>Adds two initialized MPFR values.</summary>
    public static int Add(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_add(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Subtracts two initialized MPFR values.</summary>
    public static int Subtract(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_sub(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Multiplies two initialized MPFR values.</summary>
    public static int Multiply(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_mul(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Divides two initialized MPFR values.</summary>
    public static int Divide(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_div(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Calculates the square root of an initialized MPFR value.</summary>
    public static int Sqrt(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_sqrt(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Negates an initialized MPFR value.</summary>
    public static int Negate(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_neg(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Calculates the absolute value of an initialized MPFR value.</summary>
    public static int Abs(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_abs(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Sets an initialized MPFR value to pi.</summary>
    public static int ConstPi(MpfrFloatHandle destination, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        return mpfr_const_pi(ref destination.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the exponential of an initialized MPFR value.</summary>
    public static int Exp(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_exp(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the arc cosine of an initialized MPFR value.</summary>
    public static int Acos(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_acos(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the inverse hyperbolic cosine of an initialized MPFR value.</summary>
    public static int Acosh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_acosh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the arc sine of an initialized MPFR value.</summary>
    public static int Asin(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_asin(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the inverse hyperbolic sine of an initialized MPFR value.</summary>
    public static int Asinh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_asinh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the arc tangent of an initialized MPFR value.</summary>
    public static int Atan(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_atan(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the two-argument arc tangent of initialized MPFR values.</summary>
    public static int Atan2(MpfrFloatHandle destination, MpfrFloatHandle y, MpfrFloatHandle x, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(y);
        ArgumentNullException.ThrowIfNull(x);

        return mpfr_atan2(ref destination.DangerousGetReference(), ref y.DangerousGetReference(), ref x.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the inverse hyperbolic tangent of an initialized MPFR value.</summary>
    public static int Atanh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_atanh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the cube root of an initialized MPFR value.</summary>
    public static int Cbrt(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_cbrt(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the cosine of an initialized MPFR value.</summary>
    public static int Cos(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_cos(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the hyperbolic cosine of an initialized MPFR value.</summary>
    public static int Cosh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_cosh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the base-2 exponential of an initialized MPFR value.</summary>
    public static int Exp2(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_exp2(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the base-10 exponential of an initialized MPFR value.</summary>
    public static int Exp10(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_exp10(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes exp(x)-1 for an initialized MPFR value.</summary>
    public static int Expm1(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_expm1(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the gamma function of an initialized MPFR value.</summary>
    public static int Gamma(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_gamma(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the hypotenuse of initialized MPFR values.</summary>
    public static int Hypot(MpfrFloatHandle destination, MpfrFloatHandle x, MpfrFloatHandle y, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        return mpfr_hypot(ref destination.DangerousGetReference(), ref x.DangerousGetReference(), ref y.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the natural logarithm of an initialized MPFR value.</summary>
    public static int Log(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_log(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the base-2 logarithm of an initialized MPFR value.</summary>
    public static int Log2(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_log2(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the base-10 logarithm of an initialized MPFR value.</summary>
    public static int Log10(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_log10(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes log(1+x) for an initialized MPFR value.</summary>
    public static int Log1p(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_log1p(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the logarithm of the absolute gamma function of an initialized MPFR value.</summary>
    public static int LogGamma(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode, out int sign)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_lgamma(ref destination.DangerousGetReference(), out sign, ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Raises one initialized MPFR value to another initialized MPFR value.</summary>
    public static int Pow(MpfrFloatHandle destination, MpfrFloatHandle value, MpfrFloatHandle exponent, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(exponent);

        return mpfr_pow(ref destination.DangerousGetReference(), ref value.DangerousGetReference(), ref exponent.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the unsigned integer n-th root of an initialized MPFR value.</summary>
    public static int RootNUnsigned(MpfrFloatHandle destination, MpfrFloatHandle source, uint root, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_rootn_ui(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), new CULong(root), roundingMode);
    }

    /// <summary>Computes the sine of an initialized MPFR value.</summary>
    public static int Sin(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_sin(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the hyperbolic sine of an initialized MPFR value.</summary>
    public static int Sinh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_sinh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the tangent of an initialized MPFR value.</summary>
    public static int Tan(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_tan(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the hyperbolic tangent of an initialized MPFR value.</summary>
    public static int Tanh(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_tanh(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the digamma function of an initialized MPFR value.</summary>
    public static int Digamma(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_digamma(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes a fused multiply-add operation.</summary>
    public static int FusedMultiplyAdd(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, MpfrFloatHandle addend, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ArgumentNullException.ThrowIfNull(addend);

        return mpfr_fma(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), ref addend.DangerousGetReference(), roundingMode);
    }

    /// <summary>Computes the IEEE 754-style remainder of two initialized MPFR values.</summary>
    public static int Remainder(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_remainder(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Multiplies an initialized MPFR value by 2 raised to <paramref name="exponent" />.</summary>
    public static int MultiplyByPowerOfTwo(MpfrFloatHandle destination, MpfrFloatHandle source, int exponent, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_mul_2si(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), new CLong(exponent), roundingMode);
    }

    /// <summary>Moves an initialized MPFR value to its next greater representable value.</summary>
    public static void NextAbove(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        mpfr_nextabove(ref value.DangerousGetReference());
    }

    /// <summary>Moves an initialized MPFR value to its next lesser representable value.</summary>
    public static void NextBelow(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        mpfr_nextbelow(ref value.DangerousGetReference());
    }

    /// <summary>Rounds an initialized MPFR value toward positive infinity.</summary>
    public static int Ceiling(MpfrFloatHandle destination, MpfrFloatHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_ceil(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Rounds an initialized MPFR value toward negative infinity.</summary>
    public static int Floor(MpfrFloatHandle destination, MpfrFloatHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_floor(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Rounds an initialized MPFR value toward zero.</summary>
    public static int Truncate(MpfrFloatHandle destination, MpfrFloatHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_trunc(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Rounds an initialized MPFR value to nearest, ties away from zero.</summary>
    public static int RoundToNearestAwayFromZero(MpfrFloatHandle destination, MpfrFloatHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_round(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Rounds an initialized MPFR value to nearest, ties to even.</summary>
    public static int RoundToNearestEven(MpfrFloatHandle destination, MpfrFloatHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        return mpfr_rint(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), 0);
    }

    /// <summary>Compares two initialized MPFR values.</summary>
    /// <returns>A negative value, zero, or a positive value when left is less than, equal to, or greater than right.</returns>
    public static int Compare(MpfrFloatHandle left, MpfrFloatHandle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return mpfr_cmp(ref left.DangerousGetReference(), ref right.DangerousGetReference());
    }

    /// <summary>Converts an initialized MPFR value to a double.</summary>
    public static double GetDouble(MpfrFloatHandle value, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(value);

        return mpfr_get_d(ref value.DangerousGetReference(), roundingMode);
    }

    /// <summary>Converts an initialized MPFR value to a base-10 string.</summary>
    public static string GetString(MpfrFloatHandle value, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(value);

        var textPointer = mpfr_get_str(IntPtr.Zero, out var exponent, 10, 0, ref value.DangerousGetReference(), roundingMode);
        if (textPointer == IntPtr.Zero)
        {
            throw new InvalidOperationException("MPFR did not return a string representation.");
        }

        try
        {
            var digits = Marshal.PtrToStringUTF8(textPointer);
            if (string.IsNullOrEmpty(digits))
            {
                throw new InvalidOperationException("MPFR returned an empty string representation.");
            }

            if (digits.Contains('@', StringComparison.Ordinal))
            {
                return GetDouble(value, roundingMode).ToString("R", CultureInfo.InvariantCulture);
            }

            return FormatBase10Digits(digits, exponent.Value.ToInt64());
        }
        finally
        {
            mpfr_free_str(textPointer);
        }
    }

    /// <summary>Gets raw MPFR digits in the requested base and returns MPFR's companion exponent.</summary>
    public static string GetDigits(MpfrFloatHandle value, int numericBase, int roundingMode, out long exponent)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfLessThan(numericBase, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numericBase, 62);

        var textPointer = mpfr_get_str(IntPtr.Zero, out var nativeExponent, numericBase, 0, ref value.DangerousGetReference(), roundingMode);
        if (textPointer == IntPtr.Zero)
        {
            throw new InvalidOperationException("MPFR did not return a digit representation.");
        }

        try
        {
            exponent = nativeExponent.Value.ToInt64();
            return Marshal.PtrToStringUTF8(textPointer) ?? string.Empty;
        }
        finally
        {
            mpfr_free_str(textPointer);
        }
    }

    /// <summary>Gets the exponent of an initialized, finite, nonzero MPFR value.</summary>
    public static long GetExponent(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_get_exp(ref value.DangerousGetReference()).Value.ToInt64();
    }

    /// <summary>Gets the sign field of an initialized MPFR value.</summary>
    public static int GetSign(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.DangerousGetSnapshot()._mpfr_sign;
    }

    /// <summary>Gets whether an initialized MPFR value is infinity.</summary>
    public static bool IsInfinity(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_inf_p(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Gets whether an initialized MPFR value is an integer.</summary>
    public static bool IsInteger(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_integer_p(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Gets whether an initialized MPFR value is NaN.</summary>
    public static bool IsNaN(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_nan_p(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Gets whether an initialized MPFR value is finite and nonzero.</summary>
    public static bool IsRegular(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_regular_p(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Gets whether an initialized MPFR value is zero.</summary>
    public static bool IsZero(MpfrFloatHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return mpfr_zero_p(ref value.DangerousGetReference()) != 0;
    }

    internal static CLong GetDefaultPrecisionNative() => mpfr_get_default_prec();

    internal static void Init2(ref __mpfr_struct value, CLong precisionBits) => mpfr_init2(ref value, precisionBits);

    internal static void Clear(ref __mpfr_struct value) => mpfr_clear(ref value);

    /// <summary>Clears all MPFR floating-point exception flags.</summary>
    public static void ClearFlags() => mpfr_clear_flags();

    /// <summary>Gets whether MPFR's inexact flag is set.</summary>
    public static bool GetInexactFlag() => mpfr_inexflag_p() != 0;

    /// <summary>Gets whether MPFR's overflow flag is set.</summary>
    public static bool GetOverflowFlag() => mpfr_overflow_p() != 0;

    /// <summary>Gets whether MPFR's underflow flag is set.</summary>
    public static bool GetUnderflowFlag() => mpfr_underflow_p() != 0;

    /// <summary>Gets whether MPFR's divide-by-zero flag is set.</summary>
    public static bool GetDivByZeroFlag() => mpfr_divby0_p() != 0;

    /// <summary>Gets whether MPFR's NaN flag is set.</summary>
    public static bool GetNaNFlag() => mpfr_nanflag_p() != 0;

    /// <summary>Gets whether MPFR's range-error flag is set.</summary>
    public static bool GetERangeFlag() => mpfr_erangeflag_p() != 0;

    [LibraryImport(LibraryName, EntryPoint = "mpfr_get_default_prec")]
    private static partial CLong mpfr_get_default_prec();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set")]
    private static partial int mpfr_set(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_d")]
    private static partial int mpfr_set_d(ref __mpfr_struct destination, double value, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_strtofr")]
    private static unsafe partial int mpfr_strtofr(ref __mpfr_struct destination, byte* value, byte** endPointer, int numericBase, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_add")]
    private static partial int mpfr_add(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_sub")]
    private static partial int mpfr_sub(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_mul")]
    private static partial int mpfr_mul(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_div")]
    private static partial int mpfr_div(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_sqrt")]
    private static partial int mpfr_sqrt(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_neg")]
    private static partial int mpfr_neg(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_abs")]
    private static partial int mpfr_abs(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_const_pi")]
    private static partial int mpfr_const_pi(ref __mpfr_struct destination, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_exp")]
    private static partial int mpfr_exp(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_acos")]
    private static partial int mpfr_acos(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_acosh")]
    private static partial int mpfr_acosh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_asin")]
    private static partial int mpfr_asin(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_asinh")]
    private static partial int mpfr_asinh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_atan")]
    private static partial int mpfr_atan(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_atan2")]
    private static partial int mpfr_atan2(ref __mpfr_struct destination, ref __mpfr_struct y, ref __mpfr_struct x, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_atanh")]
    private static partial int mpfr_atanh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_cbrt")]
    private static partial int mpfr_cbrt(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_cos")]
    private static partial int mpfr_cos(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_cosh")]
    private static partial int mpfr_cosh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_exp2")]
    private static partial int mpfr_exp2(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_exp10")]
    private static partial int mpfr_exp10(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_expm1")]
    private static partial int mpfr_expm1(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_gamma")]
    private static partial int mpfr_gamma(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_hypot")]
    private static partial int mpfr_hypot(ref __mpfr_struct destination, ref __mpfr_struct x, ref __mpfr_struct y, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_log")]
    private static partial int mpfr_log(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_log2")]
    private static partial int mpfr_log2(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_log10")]
    private static partial int mpfr_log10(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_log1p")]
    private static partial int mpfr_log1p(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_lgamma")]
    private static partial int mpfr_lgamma(ref __mpfr_struct destination, out int sign, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_pow")]
    private static partial int mpfr_pow(ref __mpfr_struct destination, ref __mpfr_struct value, ref __mpfr_struct exponent, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_rootn_ui")]
    private static partial int mpfr_rootn_ui(ref __mpfr_struct destination, ref __mpfr_struct source, CULong root, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_sin")]
    private static partial int mpfr_sin(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_sinh")]
    private static partial int mpfr_sinh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_tan")]
    private static partial int mpfr_tan(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_tanh")]
    private static partial int mpfr_tanh(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_digamma")]
    private static partial int mpfr_digamma(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_fma")]
    private static partial int mpfr_fma(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, ref __mpfr_struct addend, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_remainder")]
    private static partial int mpfr_remainder(ref __mpfr_struct destination, ref __mpfr_struct left, ref __mpfr_struct right, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_mul_2si")]
    private static partial int mpfr_mul_2si(ref __mpfr_struct destination, ref __mpfr_struct source, CLong exponent, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_nextabove")]
    private static partial void mpfr_nextabove(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_nextbelow")]
    private static partial void mpfr_nextbelow(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_ceil")]
    private static partial int mpfr_ceil(ref __mpfr_struct destination, ref __mpfr_struct source);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_floor")]
    private static partial int mpfr_floor(ref __mpfr_struct destination, ref __mpfr_struct source);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_trunc")]
    private static partial int mpfr_trunc(ref __mpfr_struct destination, ref __mpfr_struct source);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_round")]
    private static partial int mpfr_round(ref __mpfr_struct destination, ref __mpfr_struct source);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_rint")]
    private static partial int mpfr_rint(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_cmp")]
    private static partial int mpfr_cmp(ref __mpfr_struct left, ref __mpfr_struct right);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_get_d")]
    private static partial double mpfr_get_d(ref __mpfr_struct value, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_get_str")]
    private static partial IntPtr mpfr_get_str(
        IntPtr text,
        out CLong exponent,
        int numericBase,
        nuint numberOfDigits,
        ref __mpfr_struct value,
        int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_free_str")]
    private static partial void mpfr_free_str(IntPtr text);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_get_exp")]
    private static partial CLong mpfr_get_exp(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_init2")]
    private static partial void mpfr_init2(ref __mpfr_struct value, CLong precisionBits);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_clear")]
    private static partial void mpfr_clear(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_default_prec")]
    private static partial void mpfr_set_default_prec(CLong precisionBits);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_free_cache2")]
    private static partial void mpfr_free_cache2(int cacheKind);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_free_cache")]
    private static partial void mpfr_free_cache();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_clear_flags")]
    private static partial void mpfr_clear_flags();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_inexflag_p")]
    private static partial int mpfr_inexflag_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_overflow_p")]
    private static partial int mpfr_overflow_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_underflow_p")]
    private static partial int mpfr_underflow_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_divby0_p")]
    private static partial int mpfr_divby0_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_nanflag_p")]
    private static partial int mpfr_nanflag_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_erangeflag_p")]
    private static partial int mpfr_erangeflag_p();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_inf_p")]
    private static partial int mpfr_inf_p(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_integer_p")]
    private static partial int mpfr_integer_p(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_nan_p")]
    private static partial int mpfr_nan_p(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_regular_p")]
    private static partial int mpfr_regular_p(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_zero_p")]
    private static partial int mpfr_zero_p(ref __mpfr_struct value);

    private static string FormatBase10Digits(string digits, long exponent)
    {
        var isNegative = digits[0] == '-';
        var unsignedDigits = isNegative ? digits[1..] : digits;

        if (IsZero(unsignedDigits))
        {
            return "0";
        }

        string unsignedResult;
        if (exponent <= 0)
        {
            unsignedResult = "0." + new string('0', checked((int)-exponent)) + unsignedDigits;
        }
        else if (exponent >= unsignedDigits.Length)
        {
            unsignedResult = unsignedDigits + new string('0', checked((int)(exponent - unsignedDigits.Length)));
        }
        else
        {
            unsignedResult = unsignedDigits.Insert(checked((int)exponent), ".");
        }

        if (unsignedResult.Contains('.', StringComparison.Ordinal))
        {
            unsignedResult = unsignedResult.TrimEnd('0').TrimEnd('.');
        }

        return isNegative ? "-" + unsignedResult : unsignedResult;
    }

    private static unsafe (int Value, bool ParseFailed) SetStringFromUtf8(
        MpfrFloatHandle destination,
        string value,
        int numericBase,
        int roundingMode)
    {
        var byteCount = Encoding.UTF8.GetByteCount(value);
        Span<byte> utf8Value = byteCount <= 256 ? stackalloc byte[byteCount + 1] : new byte[byteCount + 1];
        var written = Encoding.UTF8.GetBytes(value, utf8Value);
        utf8Value[written] = 0;

        fixed (byte* valuePointer = utf8Value)
        {
            byte* endPointer;
            var ternary = mpfr_strtofr(ref destination.DangerousGetReference(), valuePointer, &endPointer, numericBase, roundingMode);
            return (ternary, endPointer == valuePointer || *endPointer != 0);
        }
    }

    private static bool IsZero(string digits)
    {
        foreach (var digit in digits)
        {
            if (digit != '0')
            {
                return false;
            }
        }

        return true;
    }
}