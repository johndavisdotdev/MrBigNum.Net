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

    /// <summary>Formats an MPIR integer in the requested base.</summary>
    public static string ToString(MpirIntegerHandle value, int numberBase = 10)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfLessThan(numberBase, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numberBase, 62);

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
}