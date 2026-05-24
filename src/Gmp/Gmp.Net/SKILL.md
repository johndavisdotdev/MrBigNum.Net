# Gmp.Net Skill

## Overview

GMP, the GNU Multiple Precision Arithmetic Library, provides native arbitrary-precision integer and rational arithmetic. `Gmp.Net` is the managed .NET 9 wrapper layer for the GMP integer (`mpz_t`), rational (`mpq_t`), and random-state (`gmp_randstate_t`) surfaces used by MrBigNum.Net.

Use this project when you need idiomatic C# access to GMP-backed values:

- `GmpInteger` owns an initialized GMP integer handle and exposes operators, parsing, formatting, generic-math conformance, byte import/export, and number-theoretic helpers.
- `GmpRational` owns a GMP rational handle, canonicalizes numerator/denominator pairs, and exposes rational arithmetic, formatting, and conversion to `double`.
- `GmpRandom` owns a GMP random state and produces `GmpInteger` values by bit count or by an exclusive upper bound.

The managed objects own unmanaged GMP storage. Dispose values created in long-running or allocation-heavy code paths; examples below use `using var` for returned `GmpInteger`, `GmpRational`, and `GmpRandom` objects.

## R.2 architectural decision: Gmp.Net is isolated from Mpir.Net

R.2 deliberately chose separate managed APIs for GMP, MPIR, and MPFR. `Gmp.Net` therefore uses the `Gmp.Net` namespace and the `GmpInteger`, `GmpRational`, and `GmpRandom` type hierarchy without a shared base class or shared backend abstraction with `Mpir.Net`.

This is intentional:

- It preserves literal fidelity to the original epics: each native library is represented as a first-class wrapper rather than hidden behind a compatibility layer.
- It keeps native lifecycle, ABI, and platform behavior local to the library that owns it.
- It avoids a lowest-common-denominator abstraction that would obscure GMP-specific naming, argument widths, return semantics, and license implications.
- It lets GMP and MPIR diverge where their implemented managed surfaces already differ, while still documenting those differences for users.

Do not add references from `Gmp.Net` to `Mpir.Net`, do not introduce shared `BigIntegerBase`-style parents, and do not document MPIR methods as if they were available on GMP types.

## Public surface tour

### Arithmetic and generic math

`GmpInteger` is a sealed disposable owner for a GMP `mpz_t`. It supports construction from `long`, `ulong`, finite `double`, base-10 strings, signed two's-complement byte spans, and other `GmpInteger` instances.

The core arithmetic surface includes:

- Static methods: `Add`, `Subtract`, `Multiply`, `Divide`, `Remainder`, `Plus`, `Negate`.
- Operators: `+`, `-`, `*`, `/`, `%`, unary `+`, unary `-`, comparisons, equality, shifts, bitwise `&`, `|`, `^`, `~`, and unsigned right shift `>>>`.
- Generic math members: `Zero`, `One`, `NegativeOne`, `Abs`, `Clamp`, `Min`, `Max`, `Sign`, `IsZero`, `IsEvenInteger`, `IsOddInteger`, `IsPow2`, `Log2`, `Log10`, `PopCount`, `LeadingZeroCount`, `TrailingZeroCount`, `RotateLeft`, `RotateRight`, and `CreateChecked`/`CreateSaturating`/`CreateTruncating`.

### Conversion and formatting

`GmpInteger.Parse` and `GmpInteger.TryParse` accept bases 2, 10, and 16, including the expected binary and hexadecimal prefixes. `ToString`, `TryFormat`, and UTF-8 `TryFormat` support decimal (`D`), hexadecimal (`X`), and binary (`B`) output.

`GmpInteger.ToByteArray` exports a signed two's-complement representation, and the `GmpInteger(ReadOnlySpan<byte>, bool isBigEndian = false)` constructor imports that representation. This differs from MPIR's magnitude-plus-sign export shape; see the divergence section below.

### Number theory

`GmpInteger.NumberTheory` adds GMP-backed helpers:

- GCD/LCM: instance `GreatestCommonDivisor`, `LeastCommonMultiple`; static `GreatestCommonDivisor`, `Gcd`, `LeastCommonMultiple`, `Lcm`.
- Symbols and primality: `Jacobi`, `Legendre`, `TestPrimality`, `NextPrime`.
- Roots: instance `Sqrt`, `SqrtRem`, `Root(uint nthRoot, out bool isExact)`, and `RootRem(uint nthRoot)`.
- Modular inverse: instance and static `ModularInverse`; static `TryModularInverse`.
- Combinatorics: static `Factorial(uint)` and `Binomial(GmpInteger n, uint k)`.

There is no dedicated public `ModPow` method in the current `Gmp.Net` surface. Use the arithmetic operators to implement repeated-squaring modular exponentiation locally when needed.

### Rational values

`GmpRational` is a sealed disposable owner for a GMP `mpq_t`. It can be constructed from zero, `long` numerator/denominator pairs, finite `double`, a parse string plus base, `GmpInteger` numerator/denominator copies, or another `GmpRational`.

Rationals expose `Numerator`, `Denominator`, `Canonicalize`, `ToDouble`, `ToString`, `TryFormat`, arithmetic methods, arithmetic operators, and comparison/equality operators. Constructors and arithmetic canonicalize values so strings like `6/-8` become `-3/4`.

### Random values

`GmpRandom` wraps GMP random state. Choose `GmpRandomAlgorithm.Default` or `GmpRandomAlgorithm.MersenneTwister`, seed with `Seed(ulong)`, and generate integers with:

- `NextBits(int bits)` for a non-negative integer below `2^bits`.
- `NextBelow(GmpInteger bound)` for a non-negative integer strictly below a positive bound.

## Cookbook

### 1. Parse and format large integers

```csharp
using System.Globalization;
using Gmp.Net;

using var decimalValue = GmpInteger.Parse("123456789012345678901234567890", 10, CultureInfo.InvariantCulture);
using var hexValue = GmpInteger.Parse("0xDEADBEEF", 16, CultureInfo.InvariantCulture);
using var binaryValue = GmpInteger.Parse("-0b101010", 2, CultureInfo.InvariantCulture);

Console.WriteLine(decimalValue.ToString("D", CultureInfo.InvariantCulture));
Console.WriteLine(hexValue.ToString("X", CultureInfo.InvariantCulture));
Console.WriteLine(binaryValue.ToString("B", CultureInfo.InvariantCulture));
```

### 2. Round-trip signed two's-complement bytes

```csharp
using System.Globalization;
using Gmp.Net;

using var value = GmpInteger.Parse("-0x80FF112233445566778899", 16, CultureInfo.InvariantCulture);
byte[] bytes = value.ToByteArray(isBigEndian: true);

using var roundTrip = new GmpInteger(bytes, isBigEndian: true);
Console.WriteLine(roundTrip == value);
```

### 3. Arithmetic, comparisons, and bit operations

```csharp
using Gmp.Net;

using var left = new GmpInteger(144);
using var right = new GmpInteger(89);
using var sum = left + right;
using var product = left * right;
using var shifted = product << 3;
using var mask = new GmpInteger(0xFFFFUL);
using var masked = shifted & mask;

Console.WriteLine($"sum={sum}, product={product}, masked={masked}, left>right={left > right}");
```

### 4. Modular exponentiation with only public APIs

`Gmp.Net` currently exposes modular inverse but not a dedicated `ModPow` wrapper. This helper uses the public operators and `%` remainder surface.

```csharp
using Gmp.Net;

using var baseValue = new GmpInteger(5);
using var modulus = new GmpInteger(97);
using var power = ModPow(baseValue, 117UL, modulus);
Console.WriteLine(power);

static GmpInteger ModPow(GmpInteger baseValue, ulong exponent, GmpInteger modulus)
{
    using var zero = new GmpInteger(0);
    if (modulus <= zero)
    {
        throw new ArgumentOutOfRangeException(nameof(modulus));
    }

    var result = new GmpInteger(1);
    var factor = baseValue % modulus;
    try
    {
        while (exponent > 0)
        {
            if ((exponent & 1UL) == 1UL)
            {
                using var product = result * factor;
                var reduced = product % modulus;
                result.Dispose();
                result = reduced;
            }

            exponent >>= 1;
            if (exponent > 0)
            {
                using var square = factor * factor;
                var reducedFactor = square % modulus;
                factor.Dispose();
                factor = reducedFactor;
            }
        }

        return result;
    }
    catch
    {
        result.Dispose();
        throw;
    }
    finally
    {
        factor.Dispose();
    }
}
```

### 5. GCD, LCM, primality, and next prime

```csharp
using Gmp.Net;

using var zero = new GmpInteger(0);
using var negative = new GmpInteger(-42);
using var gcd = GmpInteger.Gcd(zero, negative);

using var left = new GmpInteger(21);
using var right = new GmpInteger(6);
using var lcm = GmpInteger.Lcm(left, right);

using var candidate = new GmpInteger(100);
using var nextPrime = candidate.NextPrime();

Console.WriteLine($"gcd={gcd}, lcm={lcm}, next={nextPrime}, primality={nextPrime.TestPrimality()}");
```

### 6. Square roots and nth roots

```csharp
using Gmp.Net;

using var value = new GmpInteger(12345);
var (root, remainder) = value.SqrtRem();
using (root)
using (remainder)
{
    using var square = root * root;
    using var roundTrip = square + remainder;
    Console.WriteLine($"sqrt={root}, rem={remainder}, roundTrip={roundTrip}");
}

using var cube = new GmpInteger(1000);
using var cubeRoot = cube.Root(3U, out bool isExact);
Console.WriteLine($"cubeRoot={cubeRoot}, exact={isExact}");
```

### 7. Deterministic random integers

```csharp
using Gmp.Net;

using var random = new GmpRandom(GmpRandomAlgorithm.MersenneTwister);
random.Seed(123456UL);

using var nonce = random.NextBits(256);
using var bound = new GmpInteger(97);
using var bounded = random.NextBelow(bound);

Console.WriteLine($"nonce={nonce.ToString("X")}");
Console.WriteLine($"bounded={bounded}");
```

### 8. Rational parsing, arithmetic, and round-trip

```csharp
using Gmp.Net;

using var parsed = new GmpRational("2A/10", 16);
using var third = new GmpRational(1, 3);
using var sixth = new GmpRational(1, 6);
using var sum = third + sixth;

string text = parsed.ToString();
using var roundTrip = new GmpRational(text);
using var numerator = roundTrip.Numerator;
using var denominator = roundTrip.Denominator;

Console.WriteLine($"parsed={parsed}, roundTrip={roundTrip}, numerator={numerator}, denominator={denominator}, sum={sum}");
```

## GMP vs MPIR divergence

GMP and MPIR are intentionally not hidden behind a shared managed surface. Current user-visible differences include:

- **Instance/static split:** `GmpInteger` exposes several number-theory operations as instance methods with selected static aliases. For example, `value.Sqrt()`, `value.SqrtRem()`, `value.Root(3U, out var exact)`, `value.RootRem(3U)`, `value.ModularInverse(modulus)`, and `value.NextPrime()` are valid GMP calls. MPIR's corresponding surface leans more heavily on static methods such as `MpirInteger.Sqrt(value)`, `MpirInteger.SqrtRemainder(value)`, and `MpirInteger.Root(value, degree)`.
- **Square-root remainder naming:** GMP uses `SqrtRem`; MPIR uses `SqrtRemainder` / `SquareRootRemainder`. Do not rename one to match the other unless a future explicit compatibility task changes the public API.
- **Root degree width:** GMP root operations accept `uint nthRoot`; MPIR root operations accept `ulong degree`. This mirrors the currently implemented public APIs and should be documented in examples rather than smoothed over by a fake shared abstraction.
- **Byte conversion shape:** `GmpInteger.ToByteArray` round-trips a signed two's-complement byte representation. MPIR's conversion surface uses a magnitude export plus an `isNegative` flag. Both are valid under R.2, but examples should use the project-local shape.
- **Rational parity:** `GmpRational` includes a finite `double` constructor. Do not assume every rational constructor or formatting helper has an MPIR twin.

## Legal note

I AM NOT A LAWYER / THIS IS NOT LEGAL ADVICE, but take notice:

GMP is distributed under the GNU LGPLv3-or-later. The C# wrapper project can have its own license, but shipping it with GMP native binaries means your distribution must respect GMP's LGPLv3 terms.

For the intended NuGet/runtime layout, dynamic linking is the least surprising path: bundle or load GMP as a separate native shared library (`.dylib`, `.so`, or `.dll`) and preserve the user's practical ability to replace that LGPL-covered library with a compatible build. Include the GMP license notices and make clear that GMP itself is LGPLv3-or-later.

Static linking has stronger obligations. If you statically link GMP into another binary, LGPLv3 generally requires you to provide the corresponding source for the LGPL-covered parts and the information or relinkable object files needed for recipients to modify or replace the LGPL library portion. Treat static native bundling as a legal-review item before release, especially for commercial or closed-source consumers.