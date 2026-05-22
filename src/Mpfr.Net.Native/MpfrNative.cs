using System.Runtime.InteropServices;

namespace Mpfr.Net.Native;

/// <summary>Source-generated native bindings for the MPFR lifecycle surface.</summary>
public static partial class MpfrNative
{
    private const string LibraryName = "mpfr";

    static MpfrNative()
    {
        MpfrNativeLibrary.EnsureRegistered();
    }

    /// <summary>Sets MPFR's process-wide default precision for subsequent initializations.</summary>
    /// <param name="precisionBits">Precision in bits.</param>
    public static void SetDefaultPrecision(int precisionBits)
    {
        mpfr_set_default_prec(new CLong(precisionBits));
    }

    internal static void Init2(ref __mpfr_struct value, CLong precisionBits) => mpfr_init2(ref value, precisionBits);

    internal static void Clear(ref __mpfr_struct value) => mpfr_clear(ref value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_init2")]
    private static partial void mpfr_init2(ref __mpfr_struct value, CLong precisionBits);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_clear")]
    private static partial void mpfr_clear(ref __mpfr_struct value);

    [LibraryImport(LibraryName, EntryPoint = "mpfr_set_default_prec")]
    private static partial void mpfr_set_default_prec(CLong precisionBits);
}