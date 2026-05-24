# Mpir.Net Skill

## Overview

`Mpir.Net` is the high-level managed wrapper for MPIR, the GMP-compatible arbitrary-precision integer and rational arithmetic library. Use it when you want MPIR-backed integer, rational, and random APIs with idiomatic C# lifetimes, operators, formatting, parsing, and generic-math participation.

The public namespace is `Mpir.Net`. The main types are:

- `MpirInteger` — arbitrary-precision signed integers, arithmetic/bitwise operators, parsing, formatting, import/export, generic math, and number-theoretic helpers.
- `MpirRational` — canonical arbitrary-precision rationals backed by MPIR `mpq` values.
- `MpirRandom` — deterministic MPIR random state with default or Mersenne Twister algorithms.

All three handle native MPIR state and should be disposed when created in long-running code. Prefer `using var` for values that allocate native handles.

## R.2 architectural decision: Mpir.Net is isolated from Gmp.Net

Project decision R.2 deliberately ships three separate managed APIs: `Gmp.Net`, `Mpir.Net`, and `Mpfr.Net`. `MpirInteger` is not a subtype of `GmpInteger`, there is no shared base class, and there is no common backend abstraction.

That isolation is intentional:

- each package can follow its native library's ABI, native build, and licensing details independently;
- examples can name the exact native family they exercise (`MpirInteger`, not a generic wrapper type);
- divergence between GMP and MPIR can be documented instead of hidden behind leaky abstractions.

Do not mix `GmpInteger` and `MpirInteger` in the same expression. Convert through text or bytes when an application must cross the API boundary.

## Public surface tour

### `MpirInteger`: arithmetic, comparison, and bitwise operations

`MpirInteger` supports construction from signed/unsigned 32-bit and 64-bit integers, copy construction, `IDisposable`, equality/comparison, `ToString()`, unary `+`/`-`, binary `+`, `-`, `*`, `/`, `%`, increment/decrement, bitwise `&`, `|`, `^`, `~`, shifts, unsigned right shift `>>>`, and relational operators.

It also participates in .NET generic math through interfaces including `INumber<MpirInteger>`, `IBinaryInteger<MpirInteger>`, and `ISignedNumber<MpirInteger>`. Public helpers include `Zero`, `One`, `NegativeOne`, `Abs`, `Clamp`, `CopySign`, `DivRem`, `Max`, `Min`, `Log2`, `PopCount`, `TrailingZeroCount`, `RotateLeft`, `RotateRight`, and checked/saturating/truncating create/convert methods.

### Conversion, parsing, formatting, and byte import/export

`MpirInteger` parses from strings, character spans, and UTF-8 spans. It formats to strings, `Span<char>`, and `Span<byte>`.

Supported standard format letters are:

- `D` / `d` — decimal
- `X` / `x` — hexadecimal (`X` uppercases alphabetic digits)
- `B` / `b` — binary
- `O` / `o` — octal, an MPIR wrapper extension relative to current `Gmp.Net`

Use `ToString(int numberBase)` for bases 2 through 62. Parsing supports base `0` for MPIR's native base autodetection, or explicit bases 2 through 62.

`Import` and `Export` move magnitude bytes across the boundary. `Export(out bool isNegative, ...)` returns the absolute magnitude and reports sign separately; this differs from `GmpInteger`'s two's-complement byte-array advisory in the coordination spec.

### Number theory

`MpirInteger` exposes static helpers for common number-theoretic operations:

- `GreatestCommonDivisor` / `Gcd`
- `LeastCommonMultiple` / `Lcm`
- `Jacobi` and `Legendre`
- `ProbablePrime` / `IsProbablyPrime` and `MpirPrimality`
- `NextPrime`
- `Sqrt` / `SquareRoot`
- `SqrtRemainder` / `SquareRootRemainder`
- `Root(value, ulong degree)` and `RootRemainder(value, ulong degree)`
- `TryModularInverse` / `ModularInverse`
- `Factorial(ulong)` and `Binomial(MpirInteger, ulong)`

MPIR-only additions in this wrapper are `IsPerfectPower` and `IsPerfectSquare`.

### Kronecker omission

There is intentionally no `MpirInteger.Kronecker` API. The bundled MPIR native dylib did not export `__gmpz_kronecker`, so the managed wrapper does not bind or document a callable Kronecker method. Use `Jacobi` or `Legendre` only when their mathematical preconditions fit your modulus; do not assume a hidden Kronecker fallback exists.

### `MpirRational`

`MpirRational` represents canonical MPIR rational values. It supports:

- constructors for zero, `long` numerator/denominator, string plus radix, `MpirInteger` numerator/denominator, and copy construction;
- `Numerator` and `Denominator` copy properties;
- equality/comparison and `ToString()`;
- `ToString(int numberBase)`, `IFormattable`, `ISpanFormattable`, and a public UTF-8 `TryFormat(Span<byte>, ...)` method;
- unary `+` and unary `-`;
- binary `+`, `-`, `*`, `/`; and
- relational operators.

Rationals are canonicalized after construction and arithmetic, so `new MpirRational(6, 8).ToString()` produces the normalized value.

### `MpirRandom`

`MpirRandom` wraps MPIR random state. Construct it with `MpirRandomAlgorithm.Default` or `MpirRandomAlgorithm.MersenneTwister`, call `Seed(ulong)` for deterministic streams, then use `NextBits(int)` or `NextBelow(MpirInteger)`.

## Cookbook

### 1. Parse, calculate, and format in multiple radices

```csharp
using Mpir.Net;

using var left = MpirInteger.Parse("ff", 16);
using var right = new MpirInteger(42);
using var product = left * right;
using var offset = new MpirInteger(7);
using var result = product + offset;

string decimalText = result.ToString();
string hexText = result.ToString("X", null);
string octalText = result.ToString("O", null);
```

### 2. Use UTF-8 formatting without an intermediate string

```csharp
using System.Text;
using Mpir.Net;

using var value = MpirInteger.Parse("755", 8);
Span<byte> buffer = stackalloc byte[64];

if (!value.TryFormat(buffer, out int bytesWritten, "O", null))
{
    throw new InvalidOperationException("Buffer was too small.");
}

string octal = Encoding.UTF8.GetString(buffer[..bytesWritten]);
```

### 3. Round-trip magnitude bytes and sign

```csharp
using Mpir.Net;

byte[] magnitude = [0x01, 0x00, 0x00];
using var imported = MpirInteger.Import(
    magnitude,
    isNegative: true,
    order: MpirIntegerByteOrder.MostSignificantFirst,
    endian: MpirIntegerWordEndianness.MostSignificantByteFirst);

byte[] exported = imported.Export(out bool isNegative);
```

### 4. Compute roots and test MPIR-only perfect powers

```csharp
using Mpir.Net;

using var value = MpirInteger.Parse("1048576");
using var squareRoot = MpirInteger.Sqrt(value);
var cube = MpirInteger.RootRemainder(value, 3UL);
using var cubeRoot = cube.Root;
using var cubeRemainder = cube.Remainder;

bool isPerfectPower = MpirInteger.IsPerfectPower(value);
bool isPerfectSquare = MpirInteger.IsPerfectSquare(value);
```

### 5. Work with modular inverses and primes

```csharp
using Mpir.Net;

using var value = new MpirInteger(17);
using var modulus = new MpirInteger(3120);

if (MpirInteger.TryModularInverse(value, modulus, out var inverse))
{
    using var inverseValue = inverse;
    using var start = new MpirInteger(100);
    using var next = MpirInteger.NextPrime(start);
    bool primeLike = next.IsProbablyPrime();
}
```

### 6. Build and format canonical rationals

```csharp
using Mpir.Net;

using var rational = new MpirRational(6, 8);
using var numerator = rational.Numerator;
using var denominator = rational.Denominator;

string decimalText = rational.ToString();
string binaryText = rational.ToString("B", null);
string octalText = rational.ToString("O", null);
```

### 7. Use `MpirRational` unary operators and UTF-8 formatting

```csharp
using System.Text;
using Mpir.Net;

using var value = new MpirRational("-11/4", 10);
using var copy = +value;
using var negated = -value;

Span<byte> buffer = stackalloc byte[64];
if (negated.TryFormat(buffer, out int bytesWritten, "X", null))
{
    string utf8Text = Encoding.UTF8.GetString(buffer[..bytesWritten]);
}
```

### 8. Generate deterministic MPIR random values

```csharp
using Mpir.Net;

using var random = new MpirRandom(MpirRandomAlgorithm.MersenneTwister);
random.Seed(1234UL);

using var bits = random.NextBits(128);
using var bound = new MpirInteger(10_000);
using var belowBound = random.NextBelow(bound);
```

### 9. Use `MpirInteger` in generic math code

```csharp
using System.Numerics;
using Mpir.Net;

static T Twice<T>(T value) where T : INumber<T> => value + value;

using var input = new MpirInteger(21);
using var answer = Twice(input);
```

## MPIR-only extensions in this wrapper

Relative to the current `Gmp.Net` wrapper, `Mpir.Net` documents and exposes these extra conveniences:

- `MpirInteger.IsPerfectPower(value)`
- `MpirInteger.IsPerfectSquare(value)`
- UTF-8 `TryFormat` on `MpirInteger`
- UTF-8 `TryFormat` on `MpirRational`
- octal formatting/parsing via `O` / `o` and explicit radix `8`
- unary `+` and unary `-` on `MpirRational`

These are wrapper-surface differences, not claims that MPIR and GMP differ mathematically.

## GMP vs MPIR divergence

- **Namespace/type isolation:** use `Mpir.Net.MpirInteger` and `Mpir.Net.MpirRational`; do not substitute `Gmp.Net` types.
- **Root API shape:** MPIR uses static forms like `MpirInteger.Sqrt(value)`, `MpirInteger.SqrtRemainder(value)`, `MpirInteger.Root(value, ulong degree)`, and `MpirInteger.RootRemainder(value, ulong degree)`. The current GMP wrapper uses instance root forms and a `uint` root degree.
- **Square-root remainder naming:** MPIR exposes `SqrtRemainder` / `SquareRootRemainder`; the current GMP wrapper exposes `SqrtRem`.
- **Byte export shape:** MPIR `Export` returns magnitude bytes and can report `isNegative` separately. Do not treat it as a two's-complement byte array.
- **Kronecker:** the MPIR native library in this repo does not expose `__gmpz_kronecker`; this wrapper omits Kronecker instead of providing an untested binding.

## `MpirRational` extras vs `GmpRational`

The current `MpirRational` surface has extras that `GmpRational` does not mirror exactly:

- UTF-8 formatting via `TryFormat(Span<byte>, out int, ReadOnlySpan<char>, IFormatProvider?)`;
- octal formatting/parsing with `O` / `o` and radix `8`;
- unary `+` copy and unary `-` negation operators.

The reverse difference also matters: the current `GmpRational` has a finite `double` constructor and `ToDouble()`. `MpirRational` does not expose those members; construct from integers or strings instead.

## Legal note

I AM NOT A LAWYER / THIS IS NOT LEGAL ADVICE, but take notice:

The managed wrapper is intended to be packaged under the project's chosen wrapper license, while the native MPIR dependency carries LGPLv3 obligations. Dynamically loading an unmodified LGPLv3 MPIR shared library is generally the packaging model this repository is aiming for. If you modify MPIR, distribute a statically linked build, prevent users from replacing the LGPL component, or ship native binaries in a product, you may trigger source, relinking, notice, and license-distribution obligations. Include the LGPLv3 text and native-library notices with distributed packages, preserve any MPIR copyright notices, and consult qualified legal counsel for your exact distribution model.