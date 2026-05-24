# Mpfr.Net Skill Guide

## Overview

`Mpfr.Net` is the high-level managed wrapper for MPFR, the GNU Multiple Precision Floating-Point Reliable Library. Use it when you need arbitrary-precision binary floating-point values with explicit MPFR rounding behavior and access to MPFR's inexact/overflow/underflow style status flags.

The primary type is `MpfrFloat`. It owns a native MPFR value through a safe handle, so dispose values when they are no longer needed:

```csharp
using Mpfr.Net;

using var x = new MpfrFloat("1.25");
using var y = new MpfrFloat(2L);
using var sum = x + y;

Console.WriteLine(sum.ToString()); // 3.25
```

New `MpfrFloat` instances use `MpfrEnvironment.DefaultPrecision`. Operations that do not accept a rounding argument use MPFR round-to-nearest-even (`MpfrRounding.RNDN`). Use the explicit overloads when you need a different rounding mode or the MPFR ternary result.

## R.2 architectural decision

Project decision R.2 deliberately ships three namespace-isolated managed APIs: `Gmp.Net`, `Mpir.Net`, and `Mpfr.Net`. `MpfrFloat` does not share a base class, backend abstraction, or numeric wrapper hierarchy with `GmpInteger` or `MpirInteger`.

That isolation is intentional. MPFR is a floating-point library with precision policy, explicit rounding modes, ternary exactness results, floating-point flags, and transcendental functions; those semantics do not fit cleanly into GMP/MPIR integer-style APIs.

The trade-off is literal fidelity to the native MPFR surface over a shared abstraction. Examples in this file should name `MpfrFloat`, `MpfrRounding`, and `MpfrEnvironment` directly rather than smoothing them into a lowest-common-denominator big-number API.

For the sibling APIs under the same R.2 decision, see `src/Gmp/Gmp.Net/SKILL.md` and `src/Mpir/Mpir.Net/SKILL.md`. Keep cross-library conversion explicit at application boundaries instead of adding project references or shared parent types between the three libraries.

## MpfrRounding semantics

`MpfrRounding` maps directly to MPFR rounding constants. The four most common modes are nearest, toward zero, toward +∞, and toward -∞; the managed enum also exposes MPFR's away-from-zero and faithful modes.

| Mode | MPFR name | Meaning | Typical use |
| --- | --- | --- | --- |
| `RNDN` | `MPFR_RNDN` | Round to nearest representable value; exact halfway cases choose the even significand. | Default behavior and IEEE-style unbiased rounding. |
| `RNDZ` | `MPFR_RNDZ` | Round toward zero. | Truncating interval bounds or reproducible chops. |
| `RNDU` | `MPFR_RNDU` | Round toward positive infinity. | Upper bounds in interval arithmetic. |
| `RNDD` | `MPFR_RNDD` | Round toward negative infinity. | Lower bounds in interval arithmetic. |
| `RNDA` | `MPFR_RNDA` | Round away from zero. | Symmetric outward rounding around zero. |
| `RNDF` | `MPFR_RNDF` | Faithful rounding; MPFR may return either adjacent representable value. | Fast paths where one of the two nearest values is acceptable. |

There is no mutable global rounding setting in `MpfrEnvironment`. The environment controls precision. Rounding is chosen per operation: no-rounding overloads use `RNDN`; explicit overloads such as `MpfrFloat.Divide(left, right, MpfrRounding.RNDU, out var ternary)` override that one operation.

```csharp
using var one = new MpfrFloat(1L);
using var three = new MpfrFloat(3L);

using var lower = MpfrFloat.Divide(one, three, MpfrRounding.RNDD, out var lowerTernary);
using var upper = MpfrFloat.Divide(one, three, MpfrRounding.RNDU, out var upperTernary);

Console.WriteLine(lowerTernary < 0); // stored result is below exact 1/3
Console.WriteLine(upperTernary > 0); // stored result is above exact 1/3
```

## Ternary result convention

Many MPFR routines return a ternary integer that describes exactness and rounding direction. `Mpfr.Net` exposes that value through `out int ternary` on explicit-rounding overloads.

Read the sign, not the magnitude:

- `ternary == 0`: the stored result is exact.
- `ternary < 0`: the stored result is less than the exact mathematical value.
- `ternary > 0`: the stored result is greater than the exact mathematical value.

Examples:

```csharp
using var value = new MpfrFloat("8");
using var exact = value.Cbrt(MpfrRounding.RNDN, out var exactTernary);

using var one = new MpfrFloat(1L);
using var three = new MpfrFloat(3L);
using var roundedUp = MpfrFloat.Divide(one, three, MpfrRounding.RNDU, out var upTernary);

Console.WriteLine(exactTernary == 0); // true: cbrt(8) is exactly 2
Console.WriteLine(upTernary > 0);     // true: RNDU stores a value above exact 1/3
```

Parsing invalid strings throws `FormatException`; successful string assignment still returns MPFR's conversion ternary when the parsed decimal cannot be represented exactly at the active precision.

## MpfrEnvironment

`MpfrEnvironment` contains process/native-thread policy helpers. The managed names are `MinPrecision` and `MaxPrecision` (the MinPrec/MaxPrec guardrails in task shorthand).

| Member | Behavior |
| --- | --- |
| `DefaultPrecision` | Gets/sets the precision, in bits, used by new `MpfrFloat` values on the current native thread. Existing values keep their initialized precision. |
| `MinPrecision` | The smallest accepted precision: `1` bit. |
| `MaxPrecision` | The largest precision accepted by this managed binding: `int.MaxValue - 256` bits. |
| `FreeCache(kind)` | Clears MPFR local/global caches. `All` is the default; `None` is a no-op. The native layer uses `mpfr_free_cache2` when available and falls back to legacy `mpfr_free_cache`. |
| `UsingScope(scope)` | Temporarily changes `DefaultPrecision` and returns an `IDisposable` that restores the previous value. |

`UsingScope` restores the previous precision through `Dispose`, so normal C# `using` semantics restore the scope even when an exception is thrown:

```csharp
var original = MpfrEnvironment.DefaultPrecision;

try
{
    using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(256));
    using var pi = MpfrFloat.Pi;
    throw new InvalidOperationException("demo");
}
catch (InvalidOperationException)
{
    Console.WriteLine(MpfrEnvironment.DefaultPrecision == original); // true
}
```

Use `FreeCache` after bursts of MPFR work when you want MPFR to release internal caches:

```csharp
MpfrEnvironment.FreeCache(MpfrFreeCacheKind.Local | MpfrFreeCacheKind.Global);
```

## Transcendentals tour

The instance transcendental API is designed for fluent MPFR-style work. Every listed instance method has a no-argument default-rounding form and an explicit `MpfrRounding` + ternary form.

### Trigonometric

- `Sin()` / `Sin(rounding, out ternary)`
- `Cos()` / `Cos(rounding, out ternary)`
- `Tan()` / `Tan(rounding, out ternary)`
- `Asin()` / `Asin(rounding, out ternary)`
- `Acos()` / `Acos(rounding, out ternary)`
- `Atan()` / `Atan(rounding, out ternary)`
- `Atan2(x)` / `Atan2(x, rounding, out ternary)` where the receiver is `y` and the argument is `x`
- `SinCos()` / `SinCos(rounding, out sinTernary, out cosTernary)`

```csharp
using var y = new MpfrFloat(0L);
using var x = new MpfrFloat(1L);
using var angle = y.Atan2(x, MpfrRounding.RNDN, out var angleTernary);
```

### Hyperbolic

- `Sinh()` / `Sinh(rounding, out ternary)`
- `Cosh()` / `Cosh(rounding, out ternary)`
- `Tanh()` / `Tanh(rounding, out ternary)`
- `Asinh()` / `Asinh(rounding, out ternary)`
- `Acosh()` / `Acosh(rounding, out ternary)`
- `Atanh()` / `Atanh(rounding, out ternary)`

```csharp
using var zero = new MpfrFloat(0L);
using var sinhZero = zero.Sinh(MpfrRounding.RNDN, out var sinhTernary);
```

### Exponential and logarithmic

- `Exp()` / `Exp(rounding, out ternary)` computes `e^x`.
- `Exp2()` / `Exp2(rounding, out ternary)` computes `2^x`.
- `Exp10()` / `Exp10(rounding, out ternary)` computes `10^x`.
- `Expm1()` / `Expm1(rounding, out ternary)` computes `exp(x) - 1` accurately near zero.
- `Log()` / `Log(rounding, out ternary)` computes natural log.
- `Log2()` / `Log2(rounding, out ternary)` computes base-2 log.
- `Log10()` / `Log10(rounding, out ternary)` computes base-10 log.
- `Log1p()` / `Log1p(rounding, out ternary)` computes `log(1 + x)` accurately near zero.
- `LogBase(newBase)` / `LogBase(newBase, rounding, out ternary)` computes a logarithm in an arbitrary base.

```csharp
using var small = new MpfrFloat("0.000001");
using var expm1 = small.Expm1(MpfrRounding.RNDN, out var expm1Ternary);
using var log1p = small.Log1p(MpfrRounding.RNDN, out var log1pTernary);
```

### Special helpers in this task scope

- `Hypot(other)` / `Hypot(other, rounding, out ternary)` computes `sqrt(x*x + y*y)` with MPFR's hypotenuse routine.
- `Cbrt()` / `Cbrt(rounding, out ternary)` computes the cube root.

```csharp
using var three = new MpfrFloat(3L);
using var four = new MpfrFloat(4L);
using var eight = new MpfrFloat(8L);

using var hypotenuse = three.Hypot(four, MpfrRounding.RNDN, out var hypotTernary);
using var cubeRoot = eight.Cbrt(MpfrRounding.RNDN, out var cbrtTernary);
```

Static counterparts such as `MpfrFloat.Sin(x)`, `MpfrFloat.Exp(x)`, `MpfrFloat.Log(x)`, `MpfrFloat.Hypot(x, y)`, and `MpfrFloat.Cbrt(x)` support `IFloatingPointIeee754<MpfrFloat>` conformance and generic math usage. The explicit rounding + ternary overloads are instance-oriented for the transcendental tour and static for core arithmetic (`Add`, `Subtract`, `Multiply`, `Divide`, `Sqrt`, `Abs`, `Negate`).

## Constants

`MpfrFloat` implements .NET generic math constants:

- `MpfrFloat.Pi`
- `MpfrFloat.E`
- `MpfrFloat.Tau`
- plus standard values such as `Zero`, `One`, `NaN`, `PositiveInfinity`, and `NegativeInfinity`

`Pi`, `E`, and `Tau` honor `MpfrEnvironment.DefaultPrecision` because each property creates a new `MpfrFloat` using the current default precision.

Important MPFR naming note: `mpfr_const_euler` is Euler-Mascheroni constant `γ`, not Euler's number `e`. `MpfrFloat.E` intentionally computes `exp(1)` rather than binding `mpfr_const_euler`.

```csharp
using var scope = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(256));
using var pi = MpfrFloat.Pi;
using var e = MpfrFloat.E;
using var tau = MpfrFloat.Tau;

Console.WriteLine(pi.GetSignificandBitLength()); // 256
```

## Cookbook

### Pi to N decimal digits

Choose enough binary precision for the requested decimal digits. The helper below adds guard digits, creates `Pi` inside a precision scope, and trims the display string to the requested number of fractional digits.

```csharp
static string PiToDecimalDigits(int decimalDigits)
{
    var bits = (int)Math.Ceiling((decimalDigits + 4) * Math.Log2(10));
    using var scope = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(bits));
    using var pi = MpfrFloat.Pi;

    var text = pi.ToString(MpfrRounding.RNDN);
    var dot = text.IndexOf('.');
    return dot < 0 ? text : text[..Math.Min(text.Length, dot + 1 + decimalDigits)];
}

Console.WriteLine(PiToDecimalDigits(50));
```

### Verify identities at a chosen precision

Use a scope to make precision explicit, then keep each intermediate disposable value under control.

```csharp
using var scope = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(256));
using var four = new MpfrFloat(4L);
using var pi = MpfrFloat.Pi;
using var quarterPi = MpfrFloat.Divide(pi, four);

using var sine = quarterPi.Sin();
using var cosine = quarterPi.Cos();
using var sineSquared = sine * sine;
using var cosineSquared = cosine * cosine;
using var identity = sineSquared + cosineSquared;

Console.WriteLine(identity.ToDouble()); // close to 1
```

### IFloatingPointIeee754 conformance demo

`MpfrFloat` implements `IFloatingPointIeee754<MpfrFloat>`, so it can flow through generic math algorithms. For long-running or tight loops, still prefer explicit `using` ownership around `MpfrFloat` values because the type owns native memory.

```csharp
using System.Numerics;

static T Hypotenuse<T>(T x, T y)
    where T : IFloatingPointIeee754<T>
{
    return T.Sqrt((x * x) + (y * y));
}

using var three = new MpfrFloat(3L);
using var four = new MpfrFloat(4L);
using var five = Hypotenuse(three, four);
```

### Scope management pattern

Prefer a small helper when temporarily changing precision so restoration is automatic and exception-safe.

```csharp
static TResult WithPrecision<TResult>(int precisionBits, Func<TResult> action)
{
    using var _ = MpfrEnvironment.UsingScope(new MpfrPrecisionScope(precisionBits));
    return action();
}

using var pi256 = WithPrecision(256, () => MpfrFloat.Pi);
```

### Clear flags and caches after a calculation burst

```csharp
try
{
    MpfrFlags.ClearAll();
    using var one = new MpfrFloat(1L);
    using var three = new MpfrFloat(3L);
    using var quotient = MpfrFloat.Divide(one, three, MpfrRounding.RNDN, out var ternary);

    var flags = MpfrFlags.Snapshot();
    Console.WriteLine(flags.Inexact && ternary != 0);
}
finally
{
    MpfrFlags.ClearAll();
    MpfrEnvironment.FreeCache();
}
```

## Legal note

I AM NOT A LAWYER / THIS IS NOT LEGAL ADVICE, but take notice: MPFR is distributed under the GNU Lesser General Public License version 3 or later (LGPLv3+). The managed wrapper can have its own license, but applications that bundle or redistribute native MPFR binaries need to satisfy MPFR's license terms, including preservation of notices, access to corresponding license text, and the LGPL requirements that apply to the native library. Review the MPFR license and consult qualified counsel before shipping redistributed binaries.