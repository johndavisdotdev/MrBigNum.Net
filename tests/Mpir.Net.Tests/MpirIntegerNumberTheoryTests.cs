namespace Mpir.Net.Tests;

public sealed class MpirIntegerNumberTheoryTests
{
    [Test]
    public async Task GcdAndLcmReturnCanonicalNonNegativeValues()
    {
        using var zero = new MpirInteger();
        using var value = new MpirInteger(-54);
        using var other = new MpirInteger(24);
        using var gcdWithZero = MpirInteger.Gcd(zero, value);
        using var gcd = MpirInteger.GreatestCommonDivisor(value, other);
        using var lcm = MpirInteger.LeastCommonMultiple(value, other);

        await Assert.That(gcdWithZero.ToString()).IsEqualTo("54");
        await Assert.That(gcd.ToString()).IsEqualTo("6");
        await Assert.That(lcm.ToString()).IsEqualTo("216");
    }

    [Test]
    public async Task SymbolFunctionsReturnKnownValues()
    {
        using var two = new MpirInteger(2);
        using var fifteen = new MpirInteger(15);
        using var seven = new MpirInteger(7);

        await Assert.That(MpirInteger.Jacobi(two, fifteen)).IsEqualTo(1);
        await Assert.That(MpirInteger.Legendre(two, seven)).IsEqualTo(1);
    }

    [Test]
    public async Task PrimalityAndNextPrimeUseMpirResults()
    {
        using var two = new MpirInteger(2);
        using var composite = new MpirInteger(221);
        using var start = new MpirInteger(100);
        using var next = MpirInteger.NextPrime(start);

        await Assert.That(two.ProbablePrime()).IsEqualTo(MpirPrimality.DefinitelyPrime);
        await Assert.That(composite.ProbablePrime()).IsEqualTo(MpirPrimality.Composite);
        await Assert.That(next.ToString()).IsEqualTo("101");
        await Assert.That(next > start).IsTrue();
    }

    [Test]
    public async Task SquareRootAndRootReturnRemainders()
    {
        using var squareInput = new MpirInteger(200);
        var square = MpirInteger.SqrtRemainder(squareInput);
        using var squareRoot = square.Root;
        using var squareRemainder = square.Remainder;
        using var cubeInput = new MpirInteger(1001);
        using var exactCubeInput = new MpirInteger(1000);
        var cube = MpirInteger.RootRemainder(cubeInput, 3);
        using var cubeRoot = cube.Root;
        using var cubeRemainder = cube.Remainder;
        using var exactCubeRoot = MpirInteger.Root(exactCubeInput, 3);

        await Assert.That(squareRoot.ToString()).IsEqualTo("14");
        await Assert.That(squareRemainder.ToString()).IsEqualTo("4");
        await Assert.That(cubeRoot.ToString()).IsEqualTo("10");
        await Assert.That(cubeRemainder.ToString()).IsEqualTo("1");
        await Assert.That(exactCubeRoot.ToString()).IsEqualTo("10");
    }

    [Test]
    public async Task ModularInverseReportsSuccessAndFailure()
    {
        using var value = new MpirInteger(17);
        using var modulus = new MpirInteger(3120);
        using var inverse = MpirInteger.ModularInverse(value, modulus);
        using var product = (value * inverse) % modulus;
        using var nonInvertible = new MpirInteger(6);
        using var nonInvertibleModulus = new MpirInteger(9);

        var hasInverse = MpirInteger.TryModularInverse(nonInvertible, nonInvertibleModulus, out var missingInverse);

        await Assert.That(inverse.ToString()).IsEqualTo("2753");
        await Assert.That(product.ToString()).IsEqualTo("1");
        await Assert.That(hasInverse).IsFalse();
        await Assert.That(missingInverse).IsNull();
    }

    [Test]
    public async Task FactorialBinomialAndPerfectPredicatesReturnExpectedValues()
    {
        using var factorial = MpirInteger.Factorial(10);
        using var n = new MpirInteger(52);
        using var binomial = MpirInteger.Binomial(n, 5);
        using var eightyOne = new MpirInteger(81);
        using var eightyTwo = new MpirInteger(82);

        await Assert.That(factorial.ToString()).IsEqualTo("3628800");
        await Assert.That(binomial.ToString()).IsEqualTo("2598960");
        await Assert.That(MpirInteger.IsPerfectPower(eightyOne)).IsTrue();
        await Assert.That(MpirInteger.IsPerfectSquare(eightyOne)).IsTrue();
        await Assert.That(MpirInteger.IsPerfectPower(eightyTwo)).IsFalse();
        await Assert.That(MpirInteger.IsPerfectSquare(eightyTwo)).IsFalse();
    }
}