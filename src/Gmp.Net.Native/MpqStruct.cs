using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

#pragma warning disable CA1051, CA1707
/// <summary>
/// Blittable mirror of GMP's <c>__mpq_struct</c> layout.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct __mpq_struct
{
    /// <summary>Numerator integer.</summary>
    public __mpz_struct _mp_num;

    /// <summary>Denominator integer.</summary>
    public __mpz_struct _mp_den;
}
#pragma warning restore CA1051, CA1707