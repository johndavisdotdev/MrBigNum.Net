using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

internal static unsafe partial class MpirNativeMethods
{
    private const string LibraryName = "mpir";

    static MpirNativeMethods()
    {
        MpirNativeLibrary.EnsureRegistered();
    }

    internal static void Init(ref __mpz_struct value) => __gmpz_init(ref value);

    internal static void Clear(ref __mpz_struct value) => __gmpz_clear(ref value);

    internal static void Set(ref __mpz_struct destination, ref __mpz_struct source) => __gmpz_set(ref destination, ref source);

    internal static void SetUnsigned(ref __mpz_struct destination, ulong value) => __gmpz_set_ui(ref destination, value);

    internal static void Add(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_add(ref result, ref left, ref right);

    internal static void Subtract(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_sub(ref result, ref left, ref right);

    internal static void Multiply(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_mul(ref result, ref left, ref right);

    internal static void DivideTruncate(ref __mpz_struct quotient, ref __mpz_struct dividend, ref __mpz_struct divisor) => __gmpz_tdiv_q(ref quotient, ref dividend, ref divisor);

    internal static void RemainderTruncate(ref __mpz_struct remainder, ref __mpz_struct dividend, ref __mpz_struct divisor) => __gmpz_tdiv_r(ref remainder, ref dividend, ref divisor);

    internal static void Negate(ref __mpz_struct result, ref __mpz_struct value) => __gmpz_neg(ref result, ref value);

    internal static void BitwiseAnd(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_and(ref result, ref left, ref right);

    internal static void BitwiseOr(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_ior(ref result, ref left, ref right);

    internal static void BitwiseXor(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_xor(ref result, ref left, ref right);

    internal static void OnesComplement(ref __mpz_struct result, ref __mpz_struct value) => __gmpz_com(ref result, ref value);

    internal static void LeftShift(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount) => __gmpz_mul_2exp(ref result, ref value, bitCount);

    internal static void RightShift(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount) => __gmpz_fdiv_q_2exp(ref result, ref value, bitCount);

    internal static int Compare(ref __mpz_struct left, ref __mpz_struct right) => __gmpz_cmp(ref left, ref right);

    internal static int CompareUnsigned(ref __mpz_struct left, ulong right) => __gmpz_cmp_ui(ref left, right);

    internal static ulong GetUnsigned(ref __mpz_struct value) => __gmpz_get_ui(ref value);

    internal static long GetSigned(ref __mpz_struct value) => __gmpz_get_si(ref value);

    internal static double GetDouble(ref __mpz_struct value) => __gmpz_get_d(ref value);

    internal static int SetString(ref __mpz_struct destination, string value, int numberBase) => __gmpz_set_str(ref destination, value, numberBase);

    internal static int SetString(ref __mpz_struct destination, byte* value, int numberBase) => __gmpz_set_str(ref destination, value, numberBase);

    internal static nuint SizeInBase(ref __mpz_struct value, int numberBase) => __gmpz_sizeinbase(ref value, numberBase);

    internal static byte* GetString(byte* destination, int numberBase, ref __mpz_struct value) => __gmpz_get_str(destination, numberBase, ref value);

    internal static void Import(ref __mpz_struct destination, nuint count, int order, nuint size, int endian, nuint nails, byte* source) =>
        __gmpz_import(ref destination, count, order, size, endian, nails, source);

    internal static byte* Export(byte* destination, out nuint count, int order, nuint size, int endian, nuint nails, ref __mpz_struct source) =>
        __gmpz_export(destination, out count, order, size, endian, nails, ref source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_init")]
    private static partial void __gmpz_init(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_clear")]
    private static partial void __gmpz_clear(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set")]
    private static partial void __gmpz_set(ref __mpz_struct destination, ref __mpz_struct source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set_ui")]
    private static partial void __gmpz_set_ui(ref __mpz_struct destination, ulong value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_add")]
    private static partial void __gmpz_add(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_sub")]
    private static partial void __gmpz_sub(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_mul")]
    private static partial void __gmpz_mul(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_tdiv_q")]
    private static partial void __gmpz_tdiv_q(ref __mpz_struct quotient, ref __mpz_struct dividend, ref __mpz_struct divisor);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_tdiv_r")]
    private static partial void __gmpz_tdiv_r(ref __mpz_struct remainder, ref __mpz_struct dividend, ref __mpz_struct divisor);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_neg")]
    private static partial void __gmpz_neg(ref __mpz_struct result, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_and")]
    private static partial void __gmpz_and(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_ior")]
    private static partial void __gmpz_ior(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_xor")]
    private static partial void __gmpz_xor(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_com")]
    private static partial void __gmpz_com(ref __mpz_struct result, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_mul_2exp")]
    private static partial void __gmpz_mul_2exp(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_fdiv_q_2exp")]
    private static partial void __gmpz_fdiv_q_2exp(ref __mpz_struct result, ref __mpz_struct value, nuint bitCount);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_cmp")]
    private static partial int __gmpz_cmp(ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_cmp_ui")]
    private static partial int __gmpz_cmp_ui(ref __mpz_struct left, ulong right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_get_ui")]
    private static partial ulong __gmpz_get_ui(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_get_si")]
    private static partial long __gmpz_get_si(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_get_d")]
    private static partial double __gmpz_get_d(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set_str", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int __gmpz_set_str(ref __mpz_struct destination, string value, int numberBase);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set_str")]
    private static partial int __gmpz_set_str(ref __mpz_struct destination, byte* value, int numberBase);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_sizeinbase")]
    private static partial nuint __gmpz_sizeinbase(ref __mpz_struct value, int numberBase);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_get_str")]
    private static partial byte* __gmpz_get_str(byte* destination, int numberBase, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_import")]
    private static partial void __gmpz_import(ref __mpz_struct destination, nuint count, int order, nuint size, int endian, nuint nails, byte* source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_export")]
    private static partial byte* __gmpz_export(byte* destination, out nuint count, int order, nuint size, int endian, nuint nails, ref __mpz_struct source);
}