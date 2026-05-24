using System.Buffers;
using System.Text;

namespace Mpir.Net.Native;

/// <summary>Source-generated MPIR integer native operations.</summary>
public static unsafe class MpirNative
{
    /// <summary>Copies the value from <paramref name="source" /> into <paramref name="destination" />.</summary>
    public static void Set(MpirIntegerHandle destination, MpirIntegerHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        MpirNativeMethods.Set(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Adds two MPIR integers.</summary>
    public static void Add(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.Add);

    /// <summary>Subtracts two MPIR integers.</summary>
    public static void Subtract(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.Subtract);

    /// <summary>Multiplies two MPIR integers.</summary>
    public static void Multiply(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.Multiply);

    /// <summary>Divides two MPIR integers using C#-style truncation toward zero.</summary>
    public static void DivideTruncate(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.DivideTruncate);

    /// <summary>Computes the remainder using C#-style truncation toward zero.</summary>
    public static void RemainderTruncate(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.RemainderTruncate);

    /// <summary>Negates an MPIR integer.</summary>
    public static void Negate(MpirIntegerHandle result, MpirIntegerHandle value) =>
        InvokeUnary(result, value, MpirNativeMethods.Negate);

    /// <summary>Computes the bitwise AND of two MPIR integers.</summary>
    public static void BitwiseAnd(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.BitwiseAnd);

    /// <summary>Computes the bitwise OR of two MPIR integers.</summary>
    public static void BitwiseOr(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.BitwiseOr);

    /// <summary>Computes the bitwise XOR of two MPIR integers.</summary>
    public static void BitwiseXor(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.BitwiseXor);

    /// <summary>Computes the ones' complement of an MPIR integer.</summary>
    public static void OnesComplement(MpirIntegerHandle result, MpirIntegerHandle value) =>
        InvokeUnary(result, value, MpirNativeMethods.OnesComplement);

    /// <summary>Shifts an MPIR integer left by <paramref name="bitCount" /> bits.</summary>
    public static void LeftShift(MpirIntegerHandle result, MpirIntegerHandle value, nuint bitCount) =>
        InvokeShift(result, value, bitCount, MpirNativeMethods.LeftShift);

    /// <summary>Shifts an MPIR integer right by <paramref name="bitCount" /> bits.</summary>
    public static void RightShift(MpirIntegerHandle result, MpirIntegerHandle value, nuint bitCount) =>
        InvokeShift(result, value, bitCount, MpirNativeMethods.RightShift);

    /// <summary>Compares two MPIR integers.</summary>
    public static int Compare(MpirIntegerHandle left, MpirIntegerHandle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return MpirNativeMethods.Compare(ref left.DangerousGetReference(), ref right.DangerousGetReference());
    }

    /// <summary>Returns whether an MPIR integer is zero.</summary>
    public static bool IsZero(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return MpirNativeMethods.CompareUnsigned(ref value.DangerousGetReference(), 0UL) == 0;
    }

    /// <summary>Returns -1, 0, or 1 for the sign of an MPIR integer.</summary>
    public static int Sign(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Math.Sign(value.DangerousGetReference()._mp_size);
    }

    /// <summary>Converts an MPIR integer to an unsigned machine integer.</summary>
    public static ulong GetUnsigned(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return MpirNativeMethods.GetUnsigned(ref value.DangerousGetReference());
    }

    /// <summary>Converts an MPIR integer to a signed machine integer.</summary>
    public static long GetSigned(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return MpirNativeMethods.GetSigned(ref value.DangerousGetReference());
    }

    /// <summary>Converts an MPIR integer to a double-precision floating-point value.</summary>
    public static double GetDouble(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return MpirNativeMethods.GetDouble(ref value.DangerousGetReference());
    }

    /// <summary>Parses an MPIR integer in the requested base from UTF-16 text.</summary>
    public static int SetString(MpirIntegerHandle destination, string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidParseBase(numberBase);

        return MpirNativeMethods.SetString(ref destination.DangerousGetReference(), value, numberBase);
    }

    /// <summary>Parses an MPIR integer in the requested base from UTF-8 text.</summary>
    public static int SetStringUtf8(MpirIntegerHandle destination, ReadOnlySpan<byte> value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ThrowIfInvalidParseBase(numberBase);

        byte[]? rented = null;
        Span<byte> buffer = value.Length < 256 ? stackalloc byte[value.Length + 1] : rented = ArrayPool<byte>.Shared.Rent(value.Length + 1);

        try
        {
            value.CopyTo(buffer);
            buffer[value.Length] = 0;

            fixed (byte* source = buffer)
            {
                return MpirNativeMethods.SetString(ref destination.DangerousGetReference(), source, numberBase);
            }
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    /// <summary>Formats an MPIR integer in the requested base.</summary>
    public static string ToString(MpirIntegerHandle value, int numberBase = 10)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidFormatBase(numberBase);

        ref var valueRef = ref value.DangerousGetReference();
        var charCount = checked((int)MpirNativeMethods.SizeInBase(ref valueRef, numberBase) + 2);
        byte[]? rented = null;
        Span<byte> buffer = charCount <= 256 ? stackalloc byte[charCount] : rented = ArrayPool<byte>.Shared.Rent(charCount);

        try
        {
            fixed (byte* destination = buffer)
            {
                _ = MpirNativeMethods.GetString(destination, numberBase, ref valueRef);
            }

            var terminatorIndex = buffer.IndexOf((byte)0);
            return Encoding.ASCII.GetString(buffer[..terminatorIndex]);
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    /// <summary>Imports an MPIR integer magnitude from bytes.</summary>
    public static void Import(MpirIntegerHandle destination, ReadOnlySpan<byte> source, int order, int endian)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ThrowIfInvalidOrder(order);
        ThrowIfInvalidEndian(endian);

        if (source.IsEmpty)
        {
            destination.SetUnsigned(0UL);
            return;
        }

        fixed (byte* sourcePointer = source)
        {
            MpirNativeMethods.Import(ref destination.DangerousGetReference(), checked((nuint)source.Length), order, 1U, endian, 0U, sourcePointer);
        }
    }

    /// <summary>Exports the absolute magnitude of an MPIR integer as bytes.</summary>
    public static byte[] Export(MpirIntegerHandle value, int order, int endian)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidOrder(order);
        ThrowIfInvalidEndian(endian);

        if (Sign(value) == 0)
        {
            return Array.Empty<byte>();
        }

        ref var valueRef = ref value.DangerousGetReference();
        var bitCount = checked((int)MpirNativeMethods.SizeInBase(ref valueRef, 2));
        var byteCount = checked((bitCount + 7) / 8);
        var result = new byte[byteCount];

        fixed (byte* destination = result)
        {
            _ = MpirNativeMethods.Export(destination, out var written, order, 1U, endian, 0U, ref valueRef);
            if (written == (nuint)result.Length)
            {
                return result;
            }

            return result[..checked((int)written)];
        }
    }

    /// <summary>Computes the greatest common divisor of two MPIR integers.</summary>
    public static void Gcd(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.Gcd);

    /// <summary>Computes the least common multiple of two MPIR integers.</summary>
    public static void Lcm(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right) =>
        InvokeBinary(result, left, right, MpirNativeMethods.Lcm);

    /// <summary>Computes the Jacobi symbol.</summary>
    public static int Jacobi(MpirIntegerHandle numerator, MpirIntegerHandle denominator) => InvokeSymbol(numerator, denominator, MpirNativeMethods.Jacobi);

    /// <summary>Computes the Legendre symbol.</summary>
    public static int Legendre(MpirIntegerHandle numerator, MpirIntegerHandle prime) => InvokeSymbol(numerator, prime, MpirNativeMethods.Legendre);

    /// <summary>Runs MPIR's probabilistic primality test.</summary>
    public static int ProbablePrime(MpirIntegerHandle value, int repetitions)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegative(repetitions);
        return MpirNativeMethods.ProbablePrime(ref value.DangerousGetReference(), repetitions);
    }

    /// <summary>Returns the next prime greater than the supplied MPIR integer.</summary>
    public static void NextPrime(MpirIntegerHandle result, MpirIntegerHandle value) => InvokeUnary(result, value, MpirNativeMethods.NextPrime);

    /// <summary>Computes the truncated integer square root.</summary>
    public static void Sqrt(MpirIntegerHandle result, MpirIntegerHandle value) => InvokeUnary(result, value, MpirNativeMethods.Sqrt);

    /// <summary>Computes the truncated integer square root and remainder.</summary>
    public static void SqrtRemainder(MpirIntegerHandle root, MpirIntegerHandle remainder, MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(remainder);
        ArgumentNullException.ThrowIfNull(value);
        MpirNativeMethods.SqrtRemainder(ref root.DangerousGetReference(), ref remainder.DangerousGetReference(), ref value.DangerousGetReference());
    }

    /// <summary>Computes the truncated integer root and returns whether it was exact.</summary>
    public static bool Root(MpirIntegerHandle result, MpirIntegerHandle value, ulong degree)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfZero(degree);
        return MpirNativeMethods.Root(ref result.DangerousGetReference(), ref value.DangerousGetReference(), degree) != 0;
    }

    /// <summary>Computes the truncated integer root and remainder.</summary>
    public static void RootRemainder(MpirIntegerHandle root, MpirIntegerHandle remainder, MpirIntegerHandle value, ulong degree)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(remainder);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfZero(degree);
        MpirNativeMethods.RootRemainder(ref root.DangerousGetReference(), ref remainder.DangerousGetReference(), ref value.DangerousGetReference(), degree);
    }

    /// <summary>Computes a multiplicative inverse modulo another MPIR integer.</summary>
    public static bool Invert(MpirIntegerHandle result, MpirIntegerHandle value, MpirIntegerHandle modulus)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(modulus);
        return MpirNativeMethods.Invert(ref result.DangerousGetReference(), ref value.DangerousGetReference(), ref modulus.DangerousGetReference()) != 0;
    }

    /// <summary>Computes a factorial.</summary>
    public static void Factorial(MpirIntegerHandle result, ulong value)
    {
        ArgumentNullException.ThrowIfNull(result);
        MpirNativeMethods.Factorial(ref result.DangerousGetReference(), value);
    }

    /// <summary>Computes a binomial coefficient.</summary>
    public static void Binomial(MpirIntegerHandle result, MpirIntegerHandle n, ulong k)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(n);
        MpirNativeMethods.Binomial(ref result.DangerousGetReference(), ref n.DangerousGetReference(), k);
    }

    /// <summary>Returns whether an MPIR integer is a perfect power.</summary>
    public static bool PerfectPower(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpirNativeMethods.PerfectPower(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Returns whether an MPIR integer is a perfect square.</summary>
    public static bool PerfectSquare(MpirIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpirNativeMethods.PerfectSquare(ref value.DangerousGetReference()) != 0;
    }

    /// <summary>Copies one MPIR rational value into another.</summary>
    public static void RationalSet(MpirRationalHandle destination, MpirRationalHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);
        MpirNativeMethods.RationalSet(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Parses an MPIR rational in the requested base from UTF-16 text.</summary>
    public static int RationalSetString(MpirRationalHandle destination, string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidParseBase(numberBase);
        return MpirNativeMethods.RationalSetString(ref destination.DangerousGetReference(), value, numberBase);
    }

    /// <summary>Sets the numerator of an MPIR rational.</summary>
    public static void RationalSetNumerator(MpirRationalHandle destination, MpirIntegerHandle numerator)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(numerator);
        MpirNativeMethods.RationalSetNumerator(ref destination.DangerousGetReference(), ref numerator.DangerousGetReference());
    }

    /// <summary>Sets the denominator of an MPIR rational.</summary>
    public static void RationalSetDenominator(MpirRationalHandle destination, MpirIntegerHandle denominator)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(denominator);
        MpirNativeMethods.RationalSetDenominator(ref destination.DangerousGetReference(), ref denominator.DangerousGetReference());
    }

    /// <summary>Copies the numerator of an MPIR rational into an integer.</summary>
    public static void RationalGetNumerator(MpirIntegerHandle destination, MpirRationalHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);
        MpirNativeMethods.RationalGetNumerator(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Copies the denominator of an MPIR rational into an integer.</summary>
    public static void RationalGetDenominator(MpirIntegerHandle destination, MpirRationalHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);
        MpirNativeMethods.RationalGetDenominator(ref destination.DangerousGetReference(), ref source.DangerousGetReference());
    }

    /// <summary>Canonicalizes an MPIR rational.</summary>
    public static void RationalCanonicalize(MpirRationalHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        MpirNativeMethods.RationalCanonicalize(ref value.DangerousGetReference());
    }

    /// <summary>Adds two MPIR rational values.</summary>
    public static void RationalAdd(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right) =>
        InvokeRationalBinary(result, left, right, MpirNativeMethods.RationalAdd);

    /// <summary>Subtracts two MPIR rational values.</summary>
    public static void RationalSubtract(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right) =>
        InvokeRationalBinary(result, left, right, MpirNativeMethods.RationalSubtract);

    /// <summary>Multiplies two MPIR rational values.</summary>
    public static void RationalMultiply(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right) =>
        InvokeRationalBinary(result, left, right, MpirNativeMethods.RationalMultiply);

    /// <summary>Divides two MPIR rational values.</summary>
    public static void RationalDivide(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right) =>
        InvokeRationalBinary(result, left, right, MpirNativeMethods.RationalDivide);

    /// <summary>Compares two MPIR rational values.</summary>
    public static int RationalCompare(MpirRationalHandle left, MpirRationalHandle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return MpirNativeMethods.RationalCompare(ref left.DangerousGetReference(), ref right.DangerousGetReference());
    }

    /// <summary>Returns whether two MPIR rational values are equal.</summary>
    public static bool RationalEqual(MpirRationalHandle left, MpirRationalHandle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return MpirNativeMethods.RationalEqual(ref left.DangerousGetReference(), ref right.DangerousGetReference()) != 0;
    }

    /// <summary>Returns whether an MPIR rational value is zero.</summary>
    public static bool RationalIsZero(MpirRationalHandle value)
    {
        using var numerator = new MpirIntegerHandle();
        RationalGetNumerator(numerator, value);
        return Sign(numerator) == 0;
    }

    /// <summary>Converts an MPIR rational to a double-precision floating-point value.</summary>
    public static double RationalGetDouble(MpirRationalHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpirNativeMethods.RationalGetDouble(ref value.DangerousGetReference());
    }

    /// <summary>Assigns a double-precision floating-point value to an MPIR rational.</summary>
    public static void RationalSetDouble(MpirRationalHandle destination, double value)
    {
        ArgumentNullException.ThrowIfNull(destination);
        MpirNativeMethods.RationalSetDouble(ref destination.DangerousGetReference(), value);
    }

    /// <summary>Formats an MPIR rational in the requested base.</summary>
    public static string RationalToString(MpirRationalHandle value, int numberBase = 10)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidFormatBase(numberBase);
        using var numerator = new MpirIntegerHandle();
        using var denominator = new MpirIntegerHandle();
        RationalGetNumerator(numerator, value);
        RationalGetDenominator(denominator, value);
        var numeratorText = ToString(numerator, numberBase);
        var denominatorText = ToString(denominator, numberBase);
        var charCount = checked(numeratorText.Length + denominatorText.Length + 2);
        byte[]? rented = null;
        Span<byte> buffer = charCount <= 256 ? stackalloc byte[charCount] : rented = ArrayPool<byte>.Shared.Rent(charCount);

        try
        {
            ref var valueRef = ref value.DangerousGetReference();
            fixed (byte* destination = buffer)
            {
                _ = MpirNativeMethods.RationalGetString(destination, numberBase, ref valueRef);
            }

            var terminatorIndex = buffer.IndexOf((byte)0);
            return Encoding.ASCII.GetString(buffer[..terminatorIndex]);
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }
    }

    /// <summary>Seeds an MPIR random state.</summary>
    public static void RandomSeed(MpirRandomStateHandle state, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(state);
        MpirNativeMethods.RandomSeed(ref state.DangerousGetReference(), seed);
    }

    /// <summary>Generates a uniformly distributed non-negative integer with up to <paramref name="bitCount" /> bits.</summary>
    public static void RandomBits(MpirIntegerHandle result, MpirRandomStateHandle state, int bitCount)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentOutOfRangeException.ThrowIfNegative(bitCount);
        MpirNativeMethods.RandomBits(ref result.DangerousGetReference(), ref state.DangerousGetReference(), bitCount);
    }

    /// <summary>Generates a uniformly distributed non-negative integer less than <paramref name="bound" />.</summary>
    public static void RandomBelow(MpirIntegerHandle result, MpirRandomStateHandle state, MpirIntegerHandle bound)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(bound);
        MpirNativeMethods.RandomBelow(ref result.DangerousGetReference(), ref state.DangerousGetReference(), ref bound.DangerousGetReference());
    }

    private static void InvokeUnary(MpirIntegerHandle result, MpirIntegerHandle value, UnaryNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(value);

        operation(ref result.DangerousGetReference(), ref value.DangerousGetReference());
    }

    private static void InvokeBinary(MpirIntegerHandle result, MpirIntegerHandle left, MpirIntegerHandle right, BinaryNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        operation(ref result.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference());
    }

    private static int InvokeSymbol(MpirIntegerHandle numerator, MpirIntegerHandle denominator, SymbolNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        return operation(ref numerator.DangerousGetReference(), ref denominator.DangerousGetReference());
    }

    private static void InvokeShift(MpirIntegerHandle result, MpirIntegerHandle value, nuint bitCount, ShiftNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(value);

        operation(ref result.DangerousGetReference(), ref value.DangerousGetReference(), bitCount);
    }

    private static void InvokeRationalBinary(MpirRationalHandle result, MpirRationalHandle left, MpirRationalHandle right, RationalBinaryNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        operation(ref result.DangerousGetReference(), ref left.DangerousGetReference(), ref right.DangerousGetReference());
    }

    private delegate void UnaryNativeOperation(ref __mpz_struct result, ref __mpz_struct value);

    private delegate void BinaryNativeOperation(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    private delegate int SymbolNativeOperation(ref __mpz_struct numerator, ref __mpz_struct denominator);

    private delegate void ShiftNativeOperation(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount);

    private delegate void RationalBinaryNativeOperation(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right);

    private static void ThrowIfInvalidParseBase(int numberBase)
    {
        if (numberBase != 0 && numberBase is < 2 or > 62)
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Base must be 0 or in the range 2 through 62.");
        }
    }

    private static void ThrowIfInvalidFormatBase(int numberBase)
    {
        if (numberBase is < 2 or > 62)
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Base must be in the range 2 through 62.");
        }
    }

    private static void ThrowIfInvalidOrder(int order)
    {
        if (order is not (1 or -1))
        {
            throw new ArgumentOutOfRangeException(nameof(order), order, "Order must be 1 or -1.");
        }
    }

    private static void ThrowIfInvalidEndian(int endian)
    {
        if (endian is not (1 or 0 or -1))
        {
            throw new ArgumentOutOfRangeException(nameof(endian), endian, "Endian must be 1, 0, or -1.");
        }
    }
}