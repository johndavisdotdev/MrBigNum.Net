using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct __mpz_struct
{
    internal int _mp_alloc;
    internal int _mp_size;
    internal IntPtr _mp_d;
}