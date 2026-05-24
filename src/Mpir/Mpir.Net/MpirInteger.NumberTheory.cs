using System.Diagnostics.CodeAnalysis;
using Mpir.Net.Native;

namespace Mpir.Net;

/// <summary>Represents MPIR's documented primality-test outcomes.</summary>
public enum MpirPrimality
{
    /// <summary>The value is definitely composite.</summary>
    Composite = 0,

    /// <summary>The value is probably prime.</summary>
    ProbablyPrime = 1,

    /// <summary>The value is definitely prime.</summary>
    DefinitelyPrime = 2,
}

public sealed partial class MpirInteger
{
    /// <summary>Computes the greatest common divisor of two MPIR integers.</summary>
    public static MpirInteger GreatestCommonDivisor(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.Gcd);

    /// <summary>Computes the greatest common divisor of two MPIR integers.</summary>
    public static MpirInteger Gcd(MpirInteger left, MpirInteger right) => GreatestCommonDivisor(left, right);

    /// <summary>Computes the least common multiple of two MPIR integers.</summary>
    public static MpirInteger LeastCommonMultiple(MpirInteger left, MpirInteger right) =>
        CreateBinary(left, right, MpirNative.Lcm);

    /// <summary>Computes the least common multiple of two MPIR integers.</summary>
    public static MpirInteger Lcm(MpirInteger left, MpirInteger right) => LeastCommonMultiple(left, right);

    /// <summary>Computes the Jacobi symbol <c>(numerator / denominator)</c>.</summary>
    public static int Jacobi(MpirInteger numerator, MpirInteger denominator)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(denominator);
        return MpirNative.Jacobi(numerator.Handle, denominator.Handle);
    }

    /// <summary>Computes the Legendre symbol <c>(numerator / prime)</c>.</summary>
    public static int Legendre(MpirInteger numerator, MpirInteger prime)
    {
        ArgumentNullException.ThrowIfNull(numerator);
        ArgumentNullException.ThrowIfNull(prime);
        return MpirNative.Legendre(numerator.Handle, prime.Handle);
    }

    /// <summary>Runs MPIR's probabilistic primality test for this integer.</summary>
    public MpirPrimality ProbablePrime(int repetitions = 25)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(repetitions);
        return (MpirPrimality)MpirNative.ProbablePrime(Handle, repetitions);
    }

    /// <summary>Returns whether this integer is probably or definitely prime.</summary>
    public bool IsProbablyPrime(int repetitions = 25) => ProbablePrime(repetitions) != MpirPrimality.Composite;

    /// <summary>Returns the next prime greater than <paramref name="value" />.</summary>
    public static MpirInteger NextPrime(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Create(result => MpirNative.NextPrime(result, value.Handle));
    }

    /// <summary>Computes the truncated integer square root of <paramref name="value" />.</summary>
    public static MpirInteger Sqrt(MpirInteger value) => SquareRoot(value);

    /// <summary>Computes the truncated integer square root of <paramref name="value" />.</summary>
    public static MpirInteger SquareRoot(MpirInteger value)
    {
        ThrowIfNegative(value, nameof(value));
        return Create(result => MpirNative.Sqrt(result, value.Handle));
    }

    /// <summary>Computes the truncated square root and remainder of <paramref name="value" />.</summary>
    public static (MpirInteger Root, MpirInteger Remainder) SqrtRemainder(MpirInteger value) => SquareRootRemainder(value);

    /// <summary>Computes the truncated square root and remainder of <paramref name="value" />.</summary>
    public static (MpirInteger Root, MpirInteger Remainder) SquareRootRemainder(MpirInteger value)
    {
        ThrowIfNegative(value, nameof(value));
        return CreatePair((root, remainder) => MpirNative.SqrtRemainder(root, remainder, value.Handle));
    }

    /// <summary>Computes the truncated integer <paramref name="degree" />th root of <paramref name="value" />.</summary>
    public static MpirInteger Root(MpirInteger value, ulong degree)
    {
        ValidateRoot(value, degree);
        return Create(result => _ = MpirNative.Root(result, value.Handle, degree));
    }

    /// <summary>Computes the truncated integer root and remainder of <paramref name="value" />.</summary>
    public static (MpirInteger Root, MpirInteger Remainder) RootRemainder(MpirInteger value, ulong degree)
    {
        ValidateRoot(value, degree);
        return CreatePair((root, remainder) => MpirNative.RootRemainder(root, remainder, value.Handle, degree));
    }

    /// <summary>Returns whether <paramref name="value" /> is a perfect power.</summary>
    public static bool IsPerfectPower(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpirNative.PerfectPower(value.Handle);
    }

    /// <summary>Returns whether <paramref name="value" /> is a perfect square.</summary>
    public static bool IsPerfectSquare(MpirInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return MpirNative.PerfectSquare(value.Handle);
    }

    /// <summary>Tries to compute the multiplicative inverse of <paramref name="value" /> modulo <paramref name="modulus" />.</summary>
    public static bool TryModularInverse(MpirInteger value, MpirInteger modulus, [NotNullWhen(true)] out MpirInteger? inverse)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfZero(modulus);
        inverse = new MpirInteger();
        if (MpirNative.Invert(inverse.Handle, value.Handle, modulus.Handle))
        {
            return true;
        }

        inverse.Dispose();
        inverse = null;
        return false;
    }

    /// <summary>Computes the multiplicative inverse of <paramref name="value" /> modulo <paramref name="modulus" />.</summary>
    public static MpirInteger ModularInverse(MpirInteger value, MpirInteger modulus)
    {
        if (TryModularInverse(value, modulus, out var inverse))
        {
            return inverse;
        }

        throw new InvalidOperationException("The value has no multiplicative inverse modulo the supplied modulus.");
    }

    /// <summary>Computes <paramref name="value" /> factorial.</summary>
    public static MpirInteger Factorial(ulong value) => Create(result => MpirNative.Factorial(result, value));

    /// <summary>Computes the binomial coefficient <c>n choose k</c>.</summary>
    public static MpirInteger Binomial(MpirInteger n, ulong k)
    {
        ArgumentNullException.ThrowIfNull(n);
        return Create(result => MpirNative.Binomial(result, n.Handle, k));
    }

    private static (MpirInteger Root, MpirInteger Remainder) CreatePair(Action<MpirIntegerHandle, MpirIntegerHandle> operation)
    {
        var root = new MpirInteger();
        var remainder = new MpirInteger();
        try
        {
            operation(root.Handle, remainder.Handle);
            return (root, remainder);
        }
        catch
        {
            root.Dispose();
            remainder.Dispose();
            throw;
        }
    }

    private static void ValidateRoot(MpirInteger value, ulong degree)
    {
        ThrowIfNegative(value, nameof(value));
        ArgumentOutOfRangeException.ThrowIfZero(degree);
    }

    private static void ThrowIfNegative(MpirInteger value, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (MpirNative.Sign(value.Handle) < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "Root operations are undefined for negative integers.");
        }
    }
}