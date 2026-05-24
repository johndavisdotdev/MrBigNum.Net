using System.Diagnostics.CodeAnalysis;
using Gmp.Net.Native;

namespace Gmp.Net;

/// <summary>Result values returned by GMP's probabilistic primality test.</summary>
public enum GmpPrimality
{
    /// <summary>The value is definitely composite.</summary>
    Composite = 0,

    /// <summary>The value is probably prime.</summary>
    ProbablyPrime = 1,

    /// <summary>The value is definitely prime.</summary>
    DefinitelyPrime = 2,
}

public sealed partial class GmpInteger
{
    /// <summary>Computes the greatest common divisor of this integer and <paramref name="other" />.</summary>
    public GmpInteger GreatestCommonDivisor(GmpInteger other) => GreatestCommonDivisor(this, other);

    /// <summary>Computes the greatest common divisor of two integers.</summary>
    public static GmpInteger GreatestCommonDivisor(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Gcd);
    }

    /// <summary>Computes the greatest common divisor of two integers.</summary>
    public static GmpInteger Gcd(GmpInteger left, GmpInteger right) => GreatestCommonDivisor(left, right);

    /// <summary>Computes the least common multiple of this integer and <paramref name="other" />.</summary>
    public GmpInteger LeastCommonMultiple(GmpInteger other) => LeastCommonMultiple(this, other);

    /// <summary>Computes the least common multiple of two integers.</summary>
    public static GmpInteger LeastCommonMultiple(GmpInteger left, GmpInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CreateFromBinary(left, right, GmpNative.Lcm);
    }

    /// <summary>Computes the least common multiple of two integers.</summary>
    public static GmpInteger Lcm(GmpInteger left, GmpInteger right) => LeastCommonMultiple(left, right);

    /// <summary>Computes the Jacobi symbol for this numerator and <paramref name="denominator" />.</summary>
    public int Jacobi(GmpInteger denominator) => Jacobi(this, denominator);

    /// <summary>Computes the Jacobi symbol for a numerator and denominator.</summary>
    public static int Jacobi(GmpInteger numerator, GmpInteger denominator)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);

        return GmpNative.Jacobi(numerator._handle, denominator._handle);
    }

    /// <summary>Computes the Legendre symbol for this numerator and <paramref name="primeModulus" />.</summary>
    public int Legendre(GmpInteger primeModulus) => Legendre(this, primeModulus);

    /// <summary>Computes the Legendre symbol for a numerator and odd prime modulus.</summary>
    public static int Legendre(GmpInteger numerator, GmpInteger primeModulus)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(primeModulus);

        return GmpNative.Legendre(numerator._handle, primeModulus._handle);
    }

    /// <summary>Tests whether this integer is composite, probably prime, or definitely prime.</summary>
    public GmpPrimality TestPrimality(int repetitions = 25)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(repetitions);
        return (GmpPrimality)GmpNative.ProbablePrime(_handle, repetitions);
    }

    /// <summary>Computes the next prime strictly greater than this integer.</summary>
    public GmpInteger NextPrime() => NextPrime(this);

    /// <summary>Computes the next prime strictly greater than <paramref name="value" />.</summary>
    public static GmpInteger NextPrime(GmpInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return CreateFromUnary(value, GmpNative.NextPrime);
    }

    /// <summary>Computes the integer square root of this non-negative integer.</summary>
    public GmpInteger Sqrt()
    {
        ThrowIfNegative(this, nameof(GmpInteger));
        return CreateFromUnary(this, GmpNative.Sqrt);
    }

    /// <summary>Computes the integer square root and remainder of this non-negative integer.</summary>
    public (GmpInteger Root, GmpInteger Remainder) SqrtRem()
    {
        ThrowIfNegative(this, nameof(GmpInteger));
        return CreateTwoResults(this, GmpNative.SqrtRem);
    }

    /// <summary>Computes the truncated integer <paramref name="nthRoot" /> root of this non-negative integer.</summary>
    public GmpInteger Root(uint nthRoot) => Root(nthRoot, out _);

    /// <summary>Computes the truncated integer <paramref name="nthRoot" /> root and reports whether it was exact.</summary>
    public GmpInteger Root(uint nthRoot, out bool isExact)
    {
        ValidateRootDegree(nthRoot);
        ThrowIfNegative(this, nameof(GmpInteger));

        var result = new GmpIntegerHandle();
        try
        {
            isExact = GmpNative.Root(result, _handle, nthRoot);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Computes the truncated integer <paramref name="nthRoot" /> root and remainder of this non-negative integer.</summary>
    public (GmpInteger Root, GmpInteger Remainder) RootRem(uint nthRoot)
    {
        ValidateRootDegree(nthRoot);
        ThrowIfNegative(this, nameof(GmpInteger));
        return CreateTwoResults(this, (root, remainder, value) => GmpNative.RootRem(root, remainder, value, nthRoot));
    }

    /// <summary>Computes the multiplicative inverse of this integer modulo <paramref name="modulus" />.</summary>
    public GmpInteger ModularInverse(GmpInteger modulus) => ModularInverse(this, modulus);

    /// <summary>Computes the multiplicative inverse of <paramref name="value" /> modulo <paramref name="modulus" />.</summary>
    public static GmpInteger ModularInverse(GmpInteger value, GmpInteger modulus)
    {
        if (!TryModularInverse(value, modulus, out var inverse))
        {
            throw new InvalidOperationException("The value has no multiplicative inverse for the supplied modulus.");
        }

        return inverse;
    }

    /// <summary>Attempts to compute the multiplicative inverse of <paramref name="value" /> modulo <paramref name="modulus" />.</summary>
    public static bool TryModularInverse(GmpInteger value, GmpInteger modulus, [NotNullWhen(true)] out GmpInteger? inverse)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(modulus);
        ThrowIfZero(modulus);

        var result = new GmpIntegerHandle();
        try
        {
            if (!GmpNative.Invert(result, value._handle, modulus._handle))
            {
                result.Dispose();
                inverse = null;
                return false;
            }

            inverse = new GmpInteger(result);
            return true;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Computes <paramref name="value" /> factorial.</summary>
    public static GmpInteger Factorial(uint value)
    {
        var result = new GmpIntegerHandle();
        try
        {
            GmpNative.Factorial(result, value);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Computes the binomial coefficient <paramref name="n" /> choose <paramref name="k" />.</summary>
    public static GmpInteger Binomial(GmpInteger n, uint k)
    {
        ArgumentNullException.ThrowIfNull(n);

        var result = new GmpIntegerHandle();
        try
        {
            GmpNative.Binomial(result, n._handle, k);
            return new GmpInteger(result);
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static (GmpInteger Root, GmpInteger Remainder) CreateTwoResults(
        GmpInteger value,
        Action<GmpIntegerHandle, GmpIntegerHandle, GmpIntegerHandle> operation)
    {
        var root = new GmpIntegerHandle();
        var remainder = new GmpIntegerHandle();
        try
        {
            operation(root, remainder, value._handle);
            return (new GmpInteger(root), new GmpInteger(remainder));
        }
        catch
        {
            root.Dispose();
            remainder.Dispose();
            throw;
        }
    }

    private static void ValidateRootDegree(uint nthRoot)
    {
        if (nthRoot == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(nthRoot), nthRoot, "Root degree must be positive.");
        }
    }

    private static void ThrowIfNegative(GmpInteger value, string parameterName)
    {
        if (GmpNative.Sign(value._handle) < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Value must be non-negative.");
        }
    }
}