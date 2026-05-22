using System.Runtime.InteropServices;

namespace Mpfr.Net.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct __mpfr_struct
{
    internal CLong _mpfr_prec;
    internal int _mpfr_sign;
    internal CLong _mpfr_exp;
    internal IntPtr _mpfr_d;
}