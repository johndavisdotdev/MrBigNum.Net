using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct __gmp_randstate_struct
{
    internal __mpz_struct _mp_seed;
    internal int _mp_alg;
    internal IntPtr _mp_algdata;
}