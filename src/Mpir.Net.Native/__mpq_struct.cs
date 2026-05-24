using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

[StructLayout(LayoutKind.Sequential)]
internal struct __mpq_struct
{
    internal __mpz_struct _mp_num;
    internal __mpz_struct _mp_den;
}