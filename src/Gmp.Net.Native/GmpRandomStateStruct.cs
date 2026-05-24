using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

#pragma warning disable CA1051, CA1707
/// <summary>
/// Blittable mirror of GMP's <c>__gmp_randstate_struct</c> layout.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct __gmp_randstate_struct
{
    /// <summary>Seed and generator state storage.</summary>
    public __mpz_struct _mp_seed;

    /// <summary>Random algorithm identifier.</summary>
    public int _mp_alg;

    /// <summary>Algorithm-specific data pointer.</summary>
    public IntPtr _mp_algdata;
}
#pragma warning restore CA1051, CA1707