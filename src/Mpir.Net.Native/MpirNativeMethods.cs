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

    internal static void Gcd(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_gcd(ref result, ref left, ref right);

    internal static void Lcm(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right) => __gmpz_lcm(ref result, ref left, ref right);

    internal static int Jacobi(ref __mpz_struct numerator, ref __mpz_struct denominator) => __gmpz_jacobi(ref numerator, ref denominator);

    internal static int Legendre(ref __mpz_struct numerator, ref __mpz_struct prime) => __gmpz_legendre(ref numerator, ref prime);

    internal static int ProbablePrime(ref __mpz_struct value, int repetitions) => __gmpz_probab_prime_p(ref value, repetitions);

    internal static void NextPrime(ref __mpz_struct result, ref __mpz_struct value) => __gmpz_nextprime(ref result, ref value);

    internal static void Sqrt(ref __mpz_struct result, ref __mpz_struct value) => __gmpz_sqrt(ref result, ref value);

    internal static void SqrtRemainder(ref __mpz_struct root, ref __mpz_struct remainder, ref __mpz_struct value) => __gmpz_sqrtrem(ref root, ref remainder, ref value);

    internal static int Root(ref __mpz_struct result, ref __mpz_struct value, ulong degree) => OperatingSystem.IsWindows()
        ? __gmpz_root_win(ref result, ref value, checked((uint)degree))
        : __gmpz_root_unix(ref result, ref value, checked((nuint)degree));

    internal static void RootRemainder(ref __mpz_struct root, ref __mpz_struct remainder, ref __mpz_struct value, ulong degree)
    {
        if (OperatingSystem.IsWindows())
        {
            __gmpz_rootrem_win(ref root, ref remainder, ref value, checked((uint)degree));
            return;
        }

        __gmpz_rootrem_unix(ref root, ref remainder, ref value, checked((nuint)degree));
    }

    internal static int Invert(ref __mpz_struct result, ref __mpz_struct value, ref __mpz_struct modulus) => __gmpz_invert(ref result, ref value, ref modulus);

    internal static void Factorial(ref __mpz_struct result, ulong value)
    {
        if (OperatingSystem.IsWindows())
        {
            __gmpz_fac_ui_win(ref result, checked((uint)value));
            return;
        }

        __gmpz_fac_ui_unix(ref result, checked((nuint)value));
    }

    internal static void Binomial(ref __mpz_struct result, ref __mpz_struct n, ulong k)
    {
        if (OperatingSystem.IsWindows())
        {
            __gmpz_bin_ui_win(ref result, ref n, checked((uint)k));
            return;
        }

        __gmpz_bin_ui_unix(ref result, ref n, checked((nuint)k));
    }

    internal static int PerfectPower(ref __mpz_struct value) => __gmpz_perfect_power_p(ref value);

    internal static int PerfectSquare(ref __mpz_struct value) => __gmpz_perfect_square_p(ref value);

    internal static void RationalInit(ref __mpq_struct value) => __gmpq_init(ref value);

    internal static void RationalClear(ref __mpq_struct value) => __gmpq_clear(ref value);

    internal static void RationalSet(ref __mpq_struct destination, ref __mpq_struct source) => __gmpq_set(ref destination, ref source);

    internal static int RationalSetString(ref __mpq_struct destination, string value, int numberBase) => __gmpq_set_str(ref destination, value, numberBase);

    internal static byte* RationalGetString(byte* destination, int numberBase, ref __mpq_struct value) => __gmpq_get_str(destination, numberBase, ref value);

    internal static void RationalSetNumerator(ref __mpq_struct destination, ref __mpz_struct numerator) => __gmpq_set_num(ref destination, ref numerator);

    internal static void RationalSetDenominator(ref __mpq_struct destination, ref __mpz_struct denominator) => __gmpq_set_den(ref destination, ref denominator);

    internal static void RationalGetNumerator(ref __mpz_struct destination, ref __mpq_struct source) => __gmpq_get_num(ref destination, ref source);

    internal static void RationalGetDenominator(ref __mpz_struct destination, ref __mpq_struct source) => __gmpq_get_den(ref destination, ref source);

    internal static void RationalCanonicalize(ref __mpq_struct value) => __gmpq_canonicalize(ref value);

    internal static void RationalAdd(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right) => __gmpq_add(ref result, ref left, ref right);

    internal static void RationalSubtract(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right) => __gmpq_sub(ref result, ref left, ref right);

    internal static void RationalMultiply(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right) => __gmpq_mul(ref result, ref left, ref right);

    internal static void RationalDivide(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right) => __gmpq_div(ref result, ref left, ref right);

    internal static int RationalCompare(ref __mpq_struct left, ref __mpq_struct right) => __gmpq_cmp(ref left, ref right);

    internal static int RationalEqual(ref __mpq_struct left, ref __mpq_struct right) => __gmpq_equal(ref left, ref right);

    internal static double RationalGetDouble(ref __mpq_struct value) => __gmpq_get_d(ref value);

    internal static void RationalSetDouble(ref __mpq_struct destination, double value) => __gmpq_set_d(ref destination, value);

    internal static void RandomInitDefault(ref __gmp_randstate_struct state) => __gmp_randinit_default(ref state);

    internal static void RandomInitMersenneTwister(ref __gmp_randstate_struct state) => __gmp_randinit_mt(ref state);

    internal static void RandomClear(ref __gmp_randstate_struct state) => __gmp_randclear(ref state);

    internal static void RandomSeed(ref __gmp_randstate_struct state, ulong seed)
    {
        if (OperatingSystem.IsWindows())
        {
            __gmp_randseed_ui_win(ref state, checked((uint)seed));
        }
        else
        {
            __gmp_randseed_ui_unix(ref state, checked((nuint)seed));
        }
    }

    internal static void RandomBits(ref __mpz_struct result, ref __gmp_randstate_struct state, int bitCount)
    {
        if (OperatingSystem.IsWindows())
        {
            __gmpz_urandomb_win(ref result, ref state, checked((uint)bitCount));
        }
        else
        {
            __gmpz_urandomb_unix(ref result, ref state, checked((nuint)bitCount));
        }
    }

    internal static void RandomBelow(ref __mpz_struct result, ref __gmp_randstate_struct state, ref __mpz_struct bound) =>
        __gmpz_urandomm(ref result, ref state, ref bound);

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

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_gcd")]
    private static partial void __gmpz_gcd(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_lcm")]
    private static partial void __gmpz_lcm(ref __mpz_struct result, ref __mpz_struct left, ref __mpz_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_jacobi")]
    private static partial int __gmpz_jacobi(ref __mpz_struct numerator, ref __mpz_struct denominator);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_legendre")]
    private static partial int __gmpz_legendre(ref __mpz_struct numerator, ref __mpz_struct prime);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_probab_prime_p")]
    private static partial int __gmpz_probab_prime_p(ref __mpz_struct value, int repetitions);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_nextprime")]
    private static partial void __gmpz_nextprime(ref __mpz_struct result, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_sqrt")]
    private static partial void __gmpz_sqrt(ref __mpz_struct result, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_sqrtrem")]
    private static partial void __gmpz_sqrtrem(ref __mpz_struct root, ref __mpz_struct remainder, ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_root")]
    private static partial int __gmpz_root_unix(ref __mpz_struct result, ref __mpz_struct value, nuint degree);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_root")]
    private static partial int __gmpz_root_win(ref __mpz_struct result, ref __mpz_struct value, uint degree);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_rootrem")]
    private static partial void __gmpz_rootrem_unix(ref __mpz_struct root, ref __mpz_struct remainder, ref __mpz_struct value, nuint degree);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_rootrem")]
    private static partial void __gmpz_rootrem_win(ref __mpz_struct root, ref __mpz_struct remainder, ref __mpz_struct value, uint degree);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_invert")]
    private static partial int __gmpz_invert(ref __mpz_struct result, ref __mpz_struct value, ref __mpz_struct modulus);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_fac_ui")]
    private static partial void __gmpz_fac_ui_unix(ref __mpz_struct result, nuint value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_fac_ui")]
    private static partial void __gmpz_fac_ui_win(ref __mpz_struct result, uint value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_bin_ui")]
    private static partial void __gmpz_bin_ui_unix(ref __mpz_struct result, ref __mpz_struct n, nuint k);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_bin_ui")]
    private static partial void __gmpz_bin_ui_win(ref __mpz_struct result, ref __mpz_struct n, uint k);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_perfect_power_p")]
    private static partial int __gmpz_perfect_power_p(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_perfect_square_p")]
    private static partial int __gmpz_perfect_square_p(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_init")]
    private static partial void __gmpq_init(ref __mpq_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_clear")]
    private static partial void __gmpq_clear(ref __mpq_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_set")]
    private static partial void __gmpq_set(ref __mpq_struct destination, ref __mpq_struct source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_set_str", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int __gmpq_set_str(ref __mpq_struct destination, string value, int numberBase);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_get_str")]
    private static partial byte* __gmpq_get_str(byte* destination, int numberBase, ref __mpq_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_set_num")]
    private static partial void __gmpq_set_num(ref __mpq_struct destination, ref __mpz_struct numerator);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_set_den")]
    private static partial void __gmpq_set_den(ref __mpq_struct destination, ref __mpz_struct denominator);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_get_num")]
    private static partial void __gmpq_get_num(ref __mpz_struct destination, ref __mpq_struct source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_get_den")]
    private static partial void __gmpq_get_den(ref __mpz_struct destination, ref __mpq_struct source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_canonicalize")]
    private static partial void __gmpq_canonicalize(ref __mpq_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_add")]
    private static partial void __gmpq_add(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_sub")]
    private static partial void __gmpq_sub(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_mul")]
    private static partial void __gmpq_mul(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_div")]
    private static partial void __gmpq_div(ref __mpq_struct result, ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_cmp")]
    private static partial int __gmpq_cmp(ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_equal")]
    private static partial int __gmpq_equal(ref __mpq_struct left, ref __mpq_struct right);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_get_d")]
    private static partial double __gmpq_get_d(ref __mpq_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpq_set_d")]
    private static partial void __gmpq_set_d(ref __mpq_struct destination, double value);

    [LibraryImport(LibraryName, EntryPoint = "__gmp_randinit_default")]
    private static partial void __gmp_randinit_default(ref __gmp_randstate_struct state);

    [LibraryImport(LibraryName, EntryPoint = "__gmp_randinit_mt")]
    private static partial void __gmp_randinit_mt(ref __gmp_randstate_struct state);

    [LibraryImport(LibraryName, EntryPoint = "__gmp_randclear")]
    private static partial void __gmp_randclear(ref __gmp_randstate_struct state);

    [LibraryImport(LibraryName, EntryPoint = "__gmp_randseed_ui")]
    private static partial void __gmp_randseed_ui_unix(ref __gmp_randstate_struct state, nuint seed);

    [LibraryImport(LibraryName, EntryPoint = "__gmp_randseed_ui")]
    private static partial void __gmp_randseed_ui_win(ref __gmp_randstate_struct state, uint seed);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_urandomb")]
    private static partial void __gmpz_urandomb_unix(ref __mpz_struct result, ref __gmp_randstate_struct state, nuint bitCount);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_urandomb")]
    private static partial void __gmpz_urandomb_win(ref __mpz_struct result, ref __gmp_randstate_struct state, uint bitCount);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_urandomm")]
    private static partial void __gmpz_urandomm(ref __mpz_struct result, ref __gmp_randstate_struct state, ref __mpz_struct bound);
}