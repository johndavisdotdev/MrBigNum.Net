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

    private static void InvokeShift(MpirIntegerHandle result, MpirIntegerHandle value, nuint bitCount, ShiftNativeOperation operation)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(value);

        operation(ref result.DangerousGetReference(), ref value.DangerousGetReference(), bitCount);
    }

    private delegate void UnaryNativeOperation(ref __mpz_struct result, ref __mpz_struct value);

    private delegate void BinaryNativeOperation(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    private delegate void ShiftNativeOperation(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount);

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