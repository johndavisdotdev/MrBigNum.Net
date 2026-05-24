using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>Transcendental and special-function helpers for <see cref="MpfrFloat" />.</summary>
public sealed partial class MpfrFloat
{
    /// <summary>Computes the arc cosine of this value.</summary>
    public MpfrFloat Acos() => Acos(DefaultRounding, out _);

    /// <summary>Computes the arc cosine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Acos(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Acos, out ternary);

    /// <summary>Computes the inverse hyperbolic cosine of this value.</summary>
    public MpfrFloat Acosh() => Acosh(DefaultRounding, out _);

    /// <summary>Computes the inverse hyperbolic cosine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Acosh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Acosh, out ternary);

    /// <summary>Computes the arc sine of this value.</summary>
    public MpfrFloat Asin() => Asin(DefaultRounding, out _);

    /// <summary>Computes the arc sine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Asin(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Asin, out ternary);

    /// <summary>Computes the inverse hyperbolic sine of this value.</summary>
    public MpfrFloat Asinh() => Asinh(DefaultRounding, out _);

    /// <summary>Computes the inverse hyperbolic sine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Asinh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Asinh, out ternary);

    /// <summary>Computes the arc tangent of this value.</summary>
    public MpfrFloat Atan() => Atan(DefaultRounding, out _);

    /// <summary>Computes the arc tangent of this value using an explicit rounding mode.</summary>
    public MpfrFloat Atan(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Atan, out ternary);

    /// <summary>Computes the two-argument arc tangent where this value is y and <paramref name="x" /> is x.</summary>
    public MpfrFloat Atan2(MpfrFloat x) => Atan2(x, DefaultRounding, out _);

    /// <summary>Computes the two-argument arc tangent using an explicit rounding mode.</summary>
    public MpfrFloat Atan2(MpfrFloat x, MpfrRounding rounding, out int ternary) => CreateBinaryResult(this, x, rounding, MpfrNative.Atan2, out ternary);

    /// <summary>Computes the inverse hyperbolic tangent of this value.</summary>
    public MpfrFloat Atanh() => Atanh(DefaultRounding, out _);

    /// <summary>Computes the inverse hyperbolic tangent of this value using an explicit rounding mode.</summary>
    public MpfrFloat Atanh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Atanh, out ternary);

    /// <summary>Computes the cube root of this value.</summary>
    public MpfrFloat Cbrt() => Cbrt(DefaultRounding, out _);

    /// <summary>Computes the cube root of this value using an explicit rounding mode.</summary>
    public MpfrFloat Cbrt(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Cbrt, out ternary);

    /// <summary>Computes the cosine of this value.</summary>
    public MpfrFloat Cos() => Cos(DefaultRounding, out _);

    /// <summary>Computes the cosine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Cos(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Cos, out ternary);

    /// <summary>Computes the hyperbolic cosine of this value.</summary>
    public MpfrFloat Cosh() => Cosh(DefaultRounding, out _);

    /// <summary>Computes the hyperbolic cosine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Cosh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Cosh, out ternary);

    /// <summary>Computes e raised to this value.</summary>
    public MpfrFloat Exp() => Exp(DefaultRounding, out _);

    /// <summary>Computes e raised to this value using an explicit rounding mode.</summary>
    public MpfrFloat Exp(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Exp, out ternary);

    /// <summary>Computes 2 raised to this value.</summary>
    public MpfrFloat Exp2() => Exp2(DefaultRounding, out _);

    /// <summary>Computes 2 raised to this value using an explicit rounding mode.</summary>
    public MpfrFloat Exp2(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Exp2, out ternary);

    /// <summary>Computes 10 raised to this value.</summary>
    public MpfrFloat Exp10() => Exp10(DefaultRounding, out _);

    /// <summary>Computes 10 raised to this value using an explicit rounding mode.</summary>
    public MpfrFloat Exp10(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Exp10, out ternary);

    /// <summary>Computes exp(x)-1 for this value.</summary>
    public MpfrFloat Expm1() => Expm1(DefaultRounding, out _);

    /// <summary>Computes exp(x)-1 for this value using an explicit rounding mode.</summary>
    public MpfrFloat Expm1(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Expm1, out ternary);

    /// <summary>Computes the hypotenuse of this value and <paramref name="other" />.</summary>
    public MpfrFloat Hypot(MpfrFloat other) => Hypot(other, DefaultRounding, out _);

    /// <summary>Computes the hypotenuse of this value and <paramref name="other" /> using an explicit rounding mode.</summary>
    public MpfrFloat Hypot(MpfrFloat other, MpfrRounding rounding, out int ternary) => CreateBinaryResult(this, other, rounding, MpfrNative.Hypot, out ternary);

    /// <summary>Computes the natural logarithm of this value.</summary>
    public MpfrFloat Log() => Log(DefaultRounding, out _);

    /// <summary>Computes the natural logarithm of this value using an explicit rounding mode.</summary>
    public MpfrFloat Log(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Log, out ternary);

    /// <summary>Computes the logarithm of this value in the requested base.</summary>
    public MpfrFloat LogBase(MpfrFloat newBase) => LogBase(newBase, DefaultRounding, out _);

    /// <summary>Computes the logarithm of this value in the requested base using an explicit rounding mode.</summary>
    public MpfrFloat LogBase(MpfrFloat newBase, MpfrRounding rounding, out int ternary)
    {
        using var numerator = Log(rounding, out _);
        using var denominator = newBase.Log(rounding, out _);
        return Divide(numerator, denominator, rounding, out ternary);
    }

    /// <summary>Computes the base-2 logarithm of this value.</summary>
    public MpfrFloat Log2() => Log2(DefaultRounding, out _);

    /// <summary>Computes the base-2 logarithm of this value using an explicit rounding mode.</summary>
    public MpfrFloat Log2(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Log2, out ternary);

    /// <summary>Computes the base-10 logarithm of this value.</summary>
    public MpfrFloat Log10() => Log10(DefaultRounding, out _);

    /// <summary>Computes the base-10 logarithm of this value using an explicit rounding mode.</summary>
    public MpfrFloat Log10(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Log10, out ternary);

    /// <summary>Computes log(1+x) for this value.</summary>
    public MpfrFloat Log1p() => Log1p(DefaultRounding, out _);

    /// <summary>Computes log(1+x) for this value using an explicit rounding mode.</summary>
    public MpfrFloat Log1p(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Log1p, out ternary);

    /// <summary>Computes the sine of this value.</summary>
    public MpfrFloat Sin() => Sin(DefaultRounding, out _);

    /// <summary>Computes the sine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Sin(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Sin, out ternary);

    /// <summary>Computes the sine and cosine of this value.</summary>
    public (MpfrFloat Sin, MpfrFloat Cos) SinCos() => SinCos(DefaultRounding, out _, out _);

    /// <summary>Computes the sine and cosine of this value using an explicit rounding mode.</summary>
    public (MpfrFloat Sin, MpfrFloat Cos) SinCos(MpfrRounding rounding, out int sinTernary, out int cosTernary) =>
        (Sin(rounding, out sinTernary), Cos(rounding, out cosTernary));

    /// <summary>Computes the hyperbolic sine of this value.</summary>
    public MpfrFloat Sinh() => Sinh(DefaultRounding, out _);

    /// <summary>Computes the hyperbolic sine of this value using an explicit rounding mode.</summary>
    public MpfrFloat Sinh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Sinh, out ternary);

    /// <summary>Computes the tangent of this value.</summary>
    public MpfrFloat Tan() => Tan(DefaultRounding, out _);

    /// <summary>Computes the tangent of this value using an explicit rounding mode.</summary>
    public MpfrFloat Tan(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Tan, out ternary);

    /// <summary>Computes the hyperbolic tangent of this value.</summary>
    public MpfrFloat Tanh() => Tanh(DefaultRounding, out _);

    /// <summary>Computes the hyperbolic tangent of this value using an explicit rounding mode.</summary>
    public MpfrFloat Tanh(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Tanh, out ternary);

    /// <summary>Computes the gamma function of this value.</summary>
    public MpfrFloat Gamma() => Gamma(DefaultRounding, out _);

    /// <summary>Computes the gamma function of this value using an explicit rounding mode.</summary>
    public MpfrFloat Gamma(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Gamma, out ternary);

    /// <summary>Computes the logarithm of the absolute gamma function of this value.</summary>
    public MpfrFloat LogGamma(out int sign) => LogGamma(DefaultRounding, out sign, out _);

    /// <summary>Computes the logarithm of the absolute gamma function of this value using an explicit rounding mode.</summary>
    public MpfrFloat LogGamma(MpfrRounding rounding, out int sign, out int ternary)
    {
        ArgumentNullException.ThrowIfNull(this);
        var result = new MpfrFloat();
        ternary = MpfrNative.LogGamma(result._handle, _handle, ToNativeRounding(rounding), out sign);
        return result;
    }

    /// <summary>Computes the digamma function of this value.</summary>
    public MpfrFloat Digamma() => Digamma(DefaultRounding, out _);

    /// <summary>Computes the digamma function of this value using an explicit rounding mode.</summary>
    public MpfrFloat Digamma(MpfrRounding rounding, out int ternary) => CreateUnaryResult(this, rounding, MpfrNative.Digamma, out ternary);
}