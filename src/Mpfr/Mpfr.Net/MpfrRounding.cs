namespace Mpfr.Net;

/// <summary>Specifies the MPFR rounding mode used by result-producing operations.</summary>
public enum MpfrRounding
{
    /// <summary>Round to nearest, with halfway cases rounded to the even significand (<c>MPFR_RNDN</c>).</summary>
    RNDN = 0,

    /// <summary>Round toward zero (<c>MPFR_RNDZ</c>).</summary>
    RNDZ = 1,

    /// <summary>Round toward positive infinity (<c>MPFR_RNDU</c>).</summary>
    RNDU = 2,

    /// <summary>Round toward negative infinity (<c>MPFR_RNDD</c>).</summary>
    RNDD = 3,

    /// <summary>Round away from zero (<c>MPFR_RNDA</c>).</summary>
    RNDA = 4,

    /// <summary>Faithful rounding; the result is one of the two nearest representable values (<c>MPFR_RNDF</c>).</summary>
    RNDF = 5,
}