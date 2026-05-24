namespace Gmp.Net.Tests;

public sealed class GmpIntegerNumberTheoryTests
{
    [Test]
    public async Task GcdOfZeroAndValueReturnsAbsoluteValue()
    {
        using var zero = new GmpInteger(0);
        using var value = new GmpInteger(-42);
        using var gcd = GmpInteger.Gcd(zero, value);

        await Assert.That(gcd.ToString()).IsEqualTo("42");
    }

    [Test]
    public async Task PrimeTestClassifiesSmallKnownValues()
    {
        using var two = new GmpInteger(2);
        using var seventeen = new GmpInteger(17);
        using var composite = new GmpInteger(21);

        await Assert.That((int)two.TestPrimality()).IsGreaterThan(0);
        await Assert.That((int)seventeen.TestPrimality()).IsGreaterThan(0);
        await Assert.That(composite.TestPrimality()).IsEqualTo(GmpPrimality.Composite);
    }

    [Test]
    public async Task SqrtRemRoundTripsValue()
    {
        using var value = new GmpInteger(12345);
        var (root, remainder) = value.SqrtRem();
        using (root)
        using (remainder)
        {
            using var square = root * root;
            using var roundTrip = square + remainder;

            await Assert.That(root.ToString()).IsEqualTo("111");
            await Assert.That(remainder.ToString()).IsEqualTo("24");
            await Assert.That(roundTrip).IsEqualTo(value);
        }
    }

    [Test]
    public async Task JacobiOfTwoAndFifteenIsOne()
    {
        using var numerator = new GmpInteger(2);
        using var denominator = new GmpInteger(15);

        await Assert.That(GmpInteger.Jacobi(numerator, denominator)).IsEqualTo(1);
    }

    [Test]
    public async Task NextPrimeIsStrictlyGreaterThanInput()
    {
        using var value = new GmpInteger(100);
        using var next = value.NextPrime();

        await Assert.That(next > value).IsTrue();
        await Assert.That(next.ToString()).IsEqualTo("101");
    }

    [Test]
    public async Task ModularInverseMultipliesToOneModuloModulus()
    {
        using var value = new GmpInteger(17);
        using var modulus = new GmpInteger(3120);
        using var inverse = value.ModularInverse(modulus);
        using var product = value * inverse;
        using var residue = product % modulus;

        await Assert.That(inverse.ToString()).IsEqualTo("2753");
        await Assert.That(residue.ToString()).IsEqualTo("1");
    }

    [Test]
    public async Task FactorialBinomialLcmLegendreAndRootProduceKnownValues()
    {
        using var n = new GmpInteger(52);
        using var left = new GmpInteger(21);
        using var right = new GmpInteger(6);
        using var residue = new GmpInteger(4);
        using var prime = new GmpInteger(7);
        using var cube = new GmpInteger(1000);
        using var factorial = GmpInteger.Factorial(10);
        using var binomial = GmpInteger.Binomial(n, 5);
        using var lcm = GmpInteger.Lcm(left, right);
        using var root = cube.Root(3, out var isExact);

        await Assert.That(factorial.ToString()).IsEqualTo("3628800");
        await Assert.That(binomial.ToString()).IsEqualTo("2598960");
        await Assert.That(lcm.ToString()).IsEqualTo("42");
        await Assert.That(GmpInteger.Legendre(residue, prime)).IsEqualTo(1);
        await Assert.That(root.ToString()).IsEqualTo("10");
        await Assert.That(isExact).IsTrue();
    }
}