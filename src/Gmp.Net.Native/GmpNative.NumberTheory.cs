using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

public static partial class GmpNative
{
    /// <summary>Computes the greatest common divisor of two initialized integers.</summary>
    public static void Gcd(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_gcd);

    /// <summary>Computes the least common multiple of two initialized integers.</summary>
    public static void Lcm(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_lcm);

    /// <summary>Computes the Jacobi symbol for two initialized integers.</summary>
    public static int Jacobi(GmpIntegerHandle numerator, GmpIntegerHandle denominator) =>
        WithTwoHandles(numerator, denominator, __gmpz_jacobi);

    /// <summary>Computes the Legendre symbol for two initialized integers.</summary>
    public static int Legendre(GmpIntegerHandle numerator, GmpIntegerHandle primeModulus) =>
        WithTwoHandles(numerator, primeModulus, __gmpz_legendre);

    /// <summary>Tests whether an initialized integer is probably prime.</summary>
    public static int ProbablePrime(GmpIntegerHandle value, int repetitions)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(repetitions);
        return WithHandle(value, ptr => __gmpz_probab_prime_p(ptr, repetitions));
    }

    /// <summary>Computes the next prime strictly greater than an initialized integer.</summary>
    public static void NextPrime(GmpIntegerHandle destination, GmpIntegerHandle value) =>
        WithTwoHandles(destination, value, __gmpz_nextprime);

    /// <summary>Computes the integer square root of a non-negative initialized integer.</summary>
    public static void Sqrt(GmpIntegerHandle destination, GmpIntegerHandle value) =>
        WithTwoHandles(destination, value, __gmpz_sqrt);

    /// <summary>Computes the integer square root and remainder of a non-negative initialized integer.</summary>
    public static void SqrtRem(GmpIntegerHandle root, GmpIntegerHandle remainder, GmpIntegerHandle value) =>
        WithThreeHandles(root, remainder, value, __gmpz_sqrtrem);

    /// <summary>Computes the truncated integer root of an initialized integer.</summary>
    public static bool Root(GmpIntegerHandle destination, GmpIntegerHandle value, uint nthRoot)
    {
        ValidateRootDegree(nthRoot);
        return WithTwoHandles(destination, value, (destinationPointer, valuePointer) => OperatingSystem.IsWindows()
            ? __gmpz_root_win(destinationPointer, valuePointer, nthRoot)
            : __gmpz_root_unix(destinationPointer, valuePointer, nthRoot)) != 0;
    }

    /// <summary>Computes the truncated integer root and remainder of an initialized integer.</summary>
    public static void RootRem(GmpIntegerHandle root, GmpIntegerHandle remainder, GmpIntegerHandle value, uint nthRoot)
    {
        ValidateRootDegree(nthRoot);
        WithThreeHandles(root, remainder, value, (rootPointer, remainderPointer, valuePointer) =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_rootrem_win(rootPointer, remainderPointer, valuePointer, nthRoot);
            }
            else
            {
                __gmpz_rootrem_unix(rootPointer, remainderPointer, valuePointer, nthRoot);
            }
        });
    }

    /// <summary>Computes a modular inverse when one exists.</summary>
    public static bool Invert(GmpIntegerHandle destination, GmpIntegerHandle value, GmpIntegerHandle modulus)
    {
        var hasInverse = false;
        WithThreeHandles(destination, value, modulus, (destinationPointer, valuePointer, modulusPointer) =>
        {
            hasInverse = __gmpz_invert(destinationPointer, valuePointer, modulusPointer) != 0;
        });

        return hasInverse;
    }

    /// <summary>Computes the factorial of an unsigned integer.</summary>
    public static void Factorial(GmpIntegerHandle destination, uint value) =>
        WithHandle(destination, destinationPointer =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_fac_ui_win(destinationPointer, value);
            }
            else
            {
                __gmpz_fac_ui_unix(destinationPointer, value);
            }
        });

    /// <summary>Computes a binomial coefficient with an initialized integer upper argument.</summary>
    public static void Binomial(GmpIntegerHandle destination, GmpIntegerHandle n, uint k) =>
        WithTwoHandles(destination, n, (destinationPointer, nPointer) =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_bin_ui_win(destinationPointer, nPointer, k);
            }
            else
            {
                __gmpz_bin_ui_unix(destinationPointer, nPointer, k);
            }
        });

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_gcd")]
    internal static partial void __gmpz_gcd(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_lcm")]
    internal static partial void __gmpz_lcm(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_jacobi")]
    internal static partial int __gmpz_jacobi(IntPtr numerator, IntPtr denominator);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_legendre")]
    internal static partial int __gmpz_legendre(IntPtr numerator, IntPtr primeModulus);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_probab_prime_p")]
    internal static partial int __gmpz_probab_prime_p(IntPtr value, int repetitions);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_nextprime")]
    internal static partial void __gmpz_nextprime(IntPtr destination, IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_sqrt")]
    internal static partial void __gmpz_sqrt(IntPtr destination, IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_sqrtrem")]
    internal static partial void __gmpz_sqrtrem(IntPtr root, IntPtr remainder, IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_root")]
    internal static partial int __gmpz_root_unix(IntPtr destination, IntPtr value, nuint nthRoot);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_root")]
    internal static partial int __gmpz_root_win(IntPtr destination, IntPtr value, uint nthRoot);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_rootrem")]
    internal static partial void __gmpz_rootrem_unix(IntPtr root, IntPtr remainder, IntPtr value, nuint nthRoot);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_rootrem")]
    internal static partial void __gmpz_rootrem_win(IntPtr root, IntPtr remainder, IntPtr value, uint nthRoot);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_invert")]
    internal static partial int __gmpz_invert(IntPtr destination, IntPtr value, IntPtr modulus);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_fac_ui")]
    internal static partial void __gmpz_fac_ui_unix(IntPtr destination, nuint value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_fac_ui")]
    internal static partial void __gmpz_fac_ui_win(IntPtr destination, uint value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_bin_ui")]
    internal static partial void __gmpz_bin_ui_unix(IntPtr destination, IntPtr n, nuint k);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_bin_ui")]
    internal static partial void __gmpz_bin_ui_win(IntPtr destination, IntPtr n, uint k);

    private static void ValidateRootDegree(uint nthRoot)
    {
        if (nthRoot == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(nthRoot), nthRoot, "Root degree must be positive.");
        }
    }
}