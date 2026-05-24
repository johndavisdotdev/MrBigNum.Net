using System.Globalization;
using System.Runtime.InteropServices;

namespace Mpfr.Net.Native;

/// <summary>Source-generated native bindings for the MPFR P1 lifecycle and arithmetic surface.</summary>
public static partial class MpfrNative
{
    private const string LibraryName = "mpfr";

    static MpfrNative()
    {
        MpfrNativeLibrary.EnsureRegistered();
    }

    /// <summary>Sets MPFR's process-wide default precision for subsequent initializations.</summary>
    /// <param name="precisionBits">Precision in bits.</param>
    public static void SetDefaultPrecision(int precisionBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(precisionBits);

        mpfr_set_default_prec(new CLong(precisionBits));
    }

    /// <summary>Copies one initialized MPFR value into another.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="source">The initialized source value.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    public static void Set(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        _ = mpfr_set(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Sets an initialized MPFR value from a double.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="value">The value to assign.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    public static void SetDouble(MpfrFloatHandle destination, double value, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);

        _ = mpfr_set_d(ref destination.DangerousGetReference(), value, roundingMode);
    }

    /// <summary>Sets an initialized MPFR value from a string.</summary>
    /// <param name="destination">The initialized destination value.</param>
    /// <param name="value">The string value to parse.</param>
    /// <param name="numericBase">The numeric base used by MPFR.</param>
    /// <param name="roundingMode">The MPFR rounding mode integer.</param>
    /// <exception cref="FormatException"><paramref name="value" /> is not valid for MPFR.</exception>
    public static void SetString(MpfrFloatHandle destination, string value, int numericBase, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfLessThan(numericBase, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numericBase, 62);

        if (mpfr_set_str(ref destination.DangerousGetReference(), value, numericBase, roundingMode) != 0)
        {
            throw new FormatException("The value is not a valid MPFR floating-point string.");
        }
    }

    /// <summary>Adds two initialized MPFR values.</summary>
    public static void Add(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        _ = mpfr_add(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Subtracts two initialized MPFR values.</summary>
    public static void Subtract(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        _ = mpfr_sub(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Multiplies two initialized MPFR values.</summary>
    public static void Multiply(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        _ = mpfr_mul(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Divides two initialized MPFR values.</summary>
    public static void Divide(MpfrFloatHandle destination, MpfrFloatHandle left, MpfrFloatHandle right, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        _ = mpfr_div(ref destination.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference(), roundingMode);
    }

    /// <summary>Calculates the square root of an initialized MPFR value.</summary>
    public static void Sqrt(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        _ = mpfr_sqrt(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Negates an initialized MPFR value.</summary>
    public static void Negate(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        _ = mpfr_neg(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
    }

    /// <summary>Calculates the absolute value of an initialized MPFR value.</summary>
    public static void Abs(MpfrFloatHandle destination, MpfrFloatHandle source, int roundingMode)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        _ = mpfr_abs(ref destination.DangerousGetReference(), ref source.DangerousGetReference(), roundingMode);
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

    internal static CLong GetDefaultPrecision() => mpfr_get_default_prec();

    internal static void Init2(ref __mpfr_struct value, CLong precisionBits) => mpfr_init2(ref value, precisionBits);

    internal static void Clear(ref __mpfr_struct value) => mpfr_clear(ref value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_get_default_prec")]
    private static partial CLong mpfr_get_default_prec();

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set")]
    private static partial int mpfr_set(ref __mpfr_struct destination, ref __mpfr_struct source, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_d")]
    private static partial int mpfr_set_d(ref __mpfr_struct destination, double value, int roundingMode);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_str", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int mpfr_set_str(ref __mpfr_struct destination, string value, int numericBase, int roundingMode);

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

    [LibraryImport(LibraryName, EntryPoint = "mpfr_init2")]
    private static partial void mpfr_init2(ref __mpfr_struct value, CLong precisionBits);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_clear")]
    private static partial void mpfr_clear(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_default_prec")]
    private static partial void mpfr_set_default_prec(CLong precisionBits);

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