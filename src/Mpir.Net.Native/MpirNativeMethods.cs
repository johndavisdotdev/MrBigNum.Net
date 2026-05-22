using System.Runtime.InteropServices;

namespace Mpir.Net.Native;

internal static partial class MpirNativeMethods
{
    private const string LibraryName = "mpir";

    static MpirNativeMethods()
    {
        MpirNativeLibrary.EnsureRegistered();
    }

    internal static void Init(ref __mpz_struct value) => __gmpz_init(ref value);

    internal static void Clear(ref __mpz_struct value) => __gmpz_clear(ref value);

    internal static void Set(ref __mpz_struct destination, ref __mpz_struct source) => __gmpz_set(ref destination, ref source);

    internal static void SetUnsigned(ref __mpz_struct destination, ulong value) => __gmpz_set_ui(ref destination, value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_init")]
    private static partial void __gmpz_init(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_clear")]
    private static partial void __gmpz_clear(ref __mpz_struct value);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set")]
    private static partial void __gmpz_set(ref __mpz_struct destination, ref __mpz_struct source);

    [LibraryImport(LibraryName, EntryPoint = "__gmpz_set_ui")]
    private static partial void __gmpz_set_ui(ref __mpz_struct destination, ulong value);
}