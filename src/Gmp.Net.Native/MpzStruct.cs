using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

#pragma warning disable CA1051, CA1707
/// <summary>
/// Blittable mirror of GMP's <c>__mpz_struct</c> layout.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct __mpz_struct
{
    /// <summary>Allocated limb count.</summary>
    public int _mp_alloc;

    /// <summary>Signed limb count; sign encodes integer sign.</summary>
    public int _mp_size;

    /// <summary>Pointer to the allocated limb buffer.</summary>
    public IntPtr _mp_d;
}
#pragma warning restore CA1051, CA1707