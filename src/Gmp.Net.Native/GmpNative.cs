using System.Buffers;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

/// <summary>
/// Source-generated native bindings for the GMP integer lifecycle surface.
/// </summary>
public static partial class GmpNative
{
    private const string LogicalLibraryName = "gmp";

    static GmpNative()
    {
        NativeLibrary.SetDllImportResolver(typeof(GmpNative).Assembly, ResolveLibrary);
    }

    /// <summary>
    /// Verifies that the GMP native library can be resolved and loaded.
    /// </summary>
    /// <param name="resolvedPath">The resolved native library path when loading succeeds.</param>
    /// <returns><see langword="true" /> when the current RID's native library can be loaded.</returns>
    public static bool TryLoad(out string? resolvedPath)
    {
        if (!TryResolveLibraryPath(out resolvedPath))
        {
            return false;
        }

        if (!NativeLibrary.TryLoad(resolvedPath, out var handle))
        {
            return false;
        }

        NativeLibrary.Free(handle);
        return true;
    }

    /// <summary>
    /// Initializes an allocated <c>mpz_t</c> value with GMP's default precision.
    /// </summary>
    public static void Initialize(GmpIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);
        WithHandle(value, __gmpz_init);
    }

    /// <summary>
    /// Initializes an allocated <c>mpz_t</c> value with at least <paramref name="bitCount" /> bits.
    /// </summary>
    public static void Initialize(GmpIntegerHandle value, ulong bitCount)
    {
        ArgumentNullException.ThrowIfNull(value);

        WithHandle(value, ptr =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_init2_win(ptr, checked((uint)bitCount));
            }
            else
            {
                __gmpz_init2_unix(ptr, checked((nuint)bitCount));
            }
        });
    }

    /// <summary>
    /// Copies the value from <paramref name="source" /> into <paramref name="destination" />.
    /// </summary>
    public static void Set(GmpIntegerHandle destination, GmpIntegerHandle source)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);

        WithTwoHandles(destination, source, __gmpz_set);
    }

    /// <summary>
    /// Assigns <paramref name="value" /> to <paramref name="destination" />.
    /// </summary>
    public static void SetDouble(GmpIntegerHandle destination, double value)
    {
        ArgumentNullException.ThrowIfNull(destination);

        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be finite.");
        }

        WithHandle(destination, ptr => __gmpz_set_d(ptr, value));
    }

    /// <summary>
    /// Parses <paramref name="value" /> into <paramref name="destination" /> using the supplied base.
    /// </summary>
    public static int SetString(GmpIntegerHandle destination, string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidBase(numberBase);

        return WithHandle(destination, ptr => __gmpz_set_str(ptr, value, numberBase));
    }

    /// <summary>
    /// Formats <paramref name="value" /> as a string in the supplied base.
    /// </summary>
    public static string ToString(GmpIntegerHandle value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidBase(numberBase);

        return WithHandle(value, ptr =>
        {
            var digitCount = __gmpz_sizeinbase(ptr, numberBase);
            var bufferLength = checked((int)digitCount + 2);
            var buffer = ArrayPool<byte>.Shared.Rent(bufferLength);

            try
            {
                unsafe
                {
                    fixed (byte* bufferPointer = buffer)
                    {
                        var result = __gmpz_get_str(bufferPointer, numberBase, ptr);
                        return Marshal.PtrToStringUTF8((IntPtr)result) ?? string.Empty;
                    }
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        });
    }

    /// <summary>
    /// Formats <paramref name="value" /> as a base-10 string.
    /// </summary>
    public static string ToDecimalString(GmpIntegerHandle value) => ToString(value, 10);

    /// <summary>
    /// Imports a magnitude from bytes into <paramref name="destination" />.
    /// </summary>
    public static void ImportBytes(GmpIntegerHandle destination, ReadOnlySpan<byte> source, bool isBigEndian)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ObjectDisposedException.ThrowIf(destination.IsClosed, destination);

        var added = false;
        try
        {
            destination.DangerousAddRef(ref added);
            unsafe
            {
                fixed (byte* sourcePointer = source)
                {
                    __gmpz_import(
                        destination.DangerousGetHandle(),
                        checked((nuint)source.Length),
                        isBigEndian ? 1 : -1,
                        1,
                        0,
                        0,
                        sourcePointer);
                }
            }
        }
        finally
        {
            if (added)
            {
                destination.DangerousRelease();
            }
        }
    }

    /// <summary>
    /// Exports the magnitude of <paramref name="source" /> to bytes.
    /// </summary>
    public static byte[] ExportBytes(GmpIntegerHandle source, bool isBigEndian)
    {
        ArgumentNullException.ThrowIfNull(source);

        return WithHandle(source, sourcePointer =>
        {
            var bitCount = __gmpz_sizeinbase(sourcePointer, 2);
            var bufferLength = checked((int)((bitCount + 7) / 8));
            if (bufferLength == 0)
            {
                return [];
            }

            var buffer = new byte[bufferLength];
            unsafe
            {
                fixed (byte* bufferPointer = buffer)
                {
                    nuint written;
                    __gmpz_export(
                        bufferPointer,
                        &written,
                        isBigEndian ? 1 : -1,
                        1,
                        0,
                        0,
                        sourcePointer);

                    if (written < (nuint)buffer.Length)
                    {
                        Array.Resize(ref buffer, checked((int)written));
                    }
                }
            }

            return buffer;
        });
    }

    /// <summary>
    /// Compares two initialized integers.
    /// </summary>
    public static int Compare(GmpIntegerHandle left, GmpIntegerHandle right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return WithTwoHandles(left, right, __gmpz_cmp);
    }

    /// <summary>
    /// Returns -1, 0, or 1 for the sign of <paramref name="value" />.
    /// </summary>
    public static int Sign(GmpIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return WithHandle(value, static ptr =>
        {
            unsafe
            {
                return Math.Sign(((__mpz_struct*)ptr)->_mp_size);
            }
        });
    }

    /// <summary>Returns the number of digits required to represent <paramref name="value" /> in <paramref name="numberBase" />.</summary>
    public static ulong SizeInBase(GmpIntegerHandle value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidBase(numberBase);

        return checked((ulong)WithHandle(value, ptr => __gmpz_sizeinbase(ptr, numberBase)));
    }

    /// <summary>Returns the population count for a non-negative integer.</summary>
    public static ulong PopCount(GmpIntegerHandle value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return WithHandle(value, ptr => OperatingSystem.IsWindows()
            ? __gmpz_popcount_win(ptr)
            : checked((ulong)__gmpz_popcount_unix(ptr)));
    }

    /// <summary>Scans for the first one bit at or after <paramref name="startingBit" />.</summary>
    public static ulong Scan1(GmpIntegerHandle value, ulong startingBit)
    {
        ArgumentNullException.ThrowIfNull(value);

        return WithHandle(value, ptr => OperatingSystem.IsWindows()
            ? __gmpz_scan1_win(ptr, checked((uint)startingBit))
            : checked((ulong)__gmpz_scan1_unix(ptr, checked((nuint)startingBit))));
    }

    /// <summary>Adds two initialized integers.</summary>
    public static void Add(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_add);

    /// <summary>Subtracts two initialized integers.</summary>
    public static void Subtract(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_sub);

    /// <summary>Multiplies two initialized integers.</summary>
    public static void Multiply(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_mul);

    /// <summary>Divides two initialized integers using truncation toward zero.</summary>
    public static void Divide(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_tdiv_q);

    /// <summary>Computes the truncated remainder of two initialized integers.</summary>
    public static void Remainder(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_tdiv_r);

    /// <summary>Negates an initialized integer.</summary>
    public static void Negate(GmpIntegerHandle destination, GmpIntegerHandle value) =>
        WithTwoHandles(destination, value, __gmpz_neg);

    /// <summary>Computes a bitwise and over two initialized integers.</summary>
    public static void BitwiseAnd(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_and);

    /// <summary>Computes a bitwise inclusive-or over two initialized integers.</summary>
    public static void BitwiseOr(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_ior);

    /// <summary>Computes a bitwise exclusive-or over two initialized integers.</summary>
    public static void ExclusiveOr(GmpIntegerHandle destination, GmpIntegerHandle left, GmpIntegerHandle right) =>
        WithThreeHandles(destination, left, right, __gmpz_xor);

    /// <summary>Computes a bitwise complement of an initialized integer.</summary>
    public static void OnesComplement(GmpIntegerHandle destination, GmpIntegerHandle value) =>
        WithTwoHandles(destination, value, __gmpz_com);

    /// <summary>Shifts an initialized integer left by <paramref name="bitCount" /> bits.</summary>
    public static void ShiftLeft(GmpIntegerHandle destination, GmpIntegerHandle value, int bitCount)
    {
        ValidateShiftCount(bitCount);
        WithTwoHandles(destination, value, (destinationPointer, valuePointer) =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_mul_2exp_win(destinationPointer, valuePointer, checked((uint)bitCount));
            }
            else
            {
                __gmpz_mul_2exp_unix(destinationPointer, valuePointer, checked((nuint)bitCount));
            }
        });
    }

    /// <summary>Shifts an initialized integer right by <paramref name="bitCount" /> bits.</summary>
    public static void ShiftRight(GmpIntegerHandle destination, GmpIntegerHandle value, int bitCount)
    {
        ValidateShiftCount(bitCount);
        WithTwoHandles(destination, value, (destinationPointer, valuePointer) =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_fdiv_q_2exp_win(destinationPointer, valuePointer, checked((uint)bitCount));
            }
            else
            {
                __gmpz_fdiv_q_2exp_unix(destinationPointer, valuePointer, checked((nuint)bitCount));
            }
        });
    }

    internal static void Clear(GmpIntegerHandle value)
    {
        WithHandle(value, __gmpz_clear);
    }

    internal static void ClearUnchecked(IntPtr value)
    {
        __gmpz_clear(value);
    }

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_init")]
    internal static partial void __gmpz_init(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_init2")]
    internal static partial void __gmpz_init2_unix(IntPtr value, nuint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_init2")]
    internal static partial void __gmpz_init2_win(IntPtr value, uint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_clear")]
    internal static partial void __gmpz_clear(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_set")]
    internal static partial void __gmpz_set(IntPtr destination, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_set_d")]
    internal static partial void __gmpz_set_d(IntPtr destination, double value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_set_str", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int __gmpz_set_str(IntPtr destination, string value, int numberBase);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_get_str")]
    private static unsafe partial byte* __gmpz_get_str(byte* destination, int numberBase, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_sizeinbase")]
    internal static partial nuint __gmpz_sizeinbase(IntPtr source, int numberBase);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_import")]
    private static unsafe partial void __gmpz_import(
        IntPtr destination,
        nuint count,
        int order,
        nuint size,
        int endian,
        nuint nails,
        byte* source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_export")]
    private static unsafe partial byte* __gmpz_export(
        byte* destination,
        nuint* count,
        int order,
        nuint size,
        int endian,
        nuint nails,
        IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_cmp")]
    internal static partial int __gmpz_cmp(IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_popcount")]
    internal static partial nuint __gmpz_popcount_unix(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_popcount")]
    internal static partial uint __gmpz_popcount_win(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_scan1")]
    internal static partial nuint __gmpz_scan1_unix(IntPtr value, nuint startingBit);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_scan1")]
    internal static partial uint __gmpz_scan1_win(IntPtr value, uint startingBit);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_add")]
    internal static partial void __gmpz_add(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_sub")]
    internal static partial void __gmpz_sub(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_mul")]
    internal static partial void __gmpz_mul(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_tdiv_q")]
    internal static partial void __gmpz_tdiv_q(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_tdiv_r")]
    internal static partial void __gmpz_tdiv_r(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_neg")]
    internal static partial void __gmpz_neg(IntPtr destination, IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_and")]
    internal static partial void __gmpz_and(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_ior")]
    internal static partial void __gmpz_ior(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_xor")]
    internal static partial void __gmpz_xor(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_com")]
    internal static partial void __gmpz_com(IntPtr destination, IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_mul_2exp")]
    internal static partial void __gmpz_mul_2exp_unix(IntPtr destination, IntPtr value, nuint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_mul_2exp")]
    internal static partial void __gmpz_mul_2exp_win(IntPtr destination, IntPtr value, uint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_fdiv_q_2exp")]
    internal static partial void __gmpz_fdiv_q_2exp_unix(IntPtr destination, IntPtr value, nuint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_fdiv_q_2exp")]
    internal static partial void __gmpz_fdiv_q_2exp_win(IntPtr destination, IntPtr value, uint bitCount);

    private static IntPtr ResolveLibrary(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (!string.Equals(libraryName, LogicalLibraryName, StringComparison.Ordinal))
        {
            return IntPtr.Zero;
        }

        return TryResolveLibraryPath(out var path) && NativeLibrary.TryLoad(path, out var handle)
            ? handle
            : IntPtr.Zero;
    }

    private static bool TryResolveLibraryPath([NotNullWhen(true)] out string? resolvedPath)
    {
        var libraryFileName = GetLibraryFileName();
        var rid = RuntimeInformation.RuntimeIdentifier;

        foreach (var baseDirectory in EnumerateProbeDirectories(AppContext.BaseDirectory))
        {
            var candidate = Path.Combine(baseDirectory, "runtimes", rid, "native", libraryFileName);
            if (File.Exists(candidate))
            {
                resolvedPath = candidate;
                return true;
            }

            candidate = Path.Combine(baseDirectory, libraryFileName);
            if (File.Exists(candidate))
            {
                resolvedPath = candidate;
                return true;
            }
        }

        resolvedPath = null;
        return false;
    }

    private static IEnumerable<string> EnumerateProbeDirectories(string startDirectory)
    {
        var current = new DirectoryInfo(startDirectory);
        while (current is not null)
        {
            yield return current.FullName;
            current = current.Parent;
        }
    }

    private static string GetLibraryFileName()
    {
        if (OperatingSystem.IsWindows())
        {
            return "libgmp.dll";
        }

        return OperatingSystem.IsMacOS() ? "libgmp.dylib" : "libgmp.so";
    }

    private static void WithHandle(GmpIntegerHandle value, Action<IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(value.IsClosed, value);

        var added = false;
        try
        {
            value.DangerousAddRef(ref added);
            action(value.DangerousGetHandle());
        }
        finally
        {
            if (added)
            {
                value.DangerousRelease();
            }
        }
    }

    private static TResult WithHandle<TResult>(GmpIntegerHandle value, Func<IntPtr, TResult> action)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(value.IsClosed, value);

        var added = false;
        try
        {
            value.DangerousAddRef(ref added);
            return action(value.DangerousGetHandle());
        }
        finally
        {
            if (added)
            {
                value.DangerousRelease();
            }
        }
    }

    private static void WithTwoHandles(GmpIntegerHandle destination, GmpIntegerHandle source, Action<IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(source);
        ObjectDisposedException.ThrowIf(destination.IsClosed, destination);
        ObjectDisposedException.ThrowIf(source.IsClosed, source);

        var destinationAdded = false;
        var sourceAdded = false;
        try
        {
            destination.DangerousAddRef(ref destinationAdded);
            source.DangerousAddRef(ref sourceAdded);
            action(destination.DangerousGetHandle(), source.DangerousGetHandle());
        }
        finally
        {
            if (sourceAdded)
            {
                source.DangerousRelease();
            }

            if (destinationAdded)
            {
                destination.DangerousRelease();
            }
        }
    }

    private static TResult WithTwoHandles<TResult>(GmpIntegerHandle left, GmpIntegerHandle right, Func<IntPtr, IntPtr, TResult> action)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ObjectDisposedException.ThrowIf(left.IsClosed, left);
        ObjectDisposedException.ThrowIf(right.IsClosed, right);

        var leftAdded = false;
        var rightAdded = false;
        try
        {
            left.DangerousAddRef(ref leftAdded);
            right.DangerousAddRef(ref rightAdded);
            return action(left.DangerousGetHandle(), right.DangerousGetHandle());
        }
        finally
        {
            if (rightAdded)
            {
                right.DangerousRelease();
            }

            if (leftAdded)
            {
                left.DangerousRelease();
            }
        }
    }

    private static void WithThreeHandles(
        GmpIntegerHandle destination,
        GmpIntegerHandle left,
        GmpIntegerHandle right,
        Action<IntPtr, IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ObjectDisposedException.ThrowIf(destination.IsClosed, destination);
        ObjectDisposedException.ThrowIf(left.IsClosed, left);
        ObjectDisposedException.ThrowIf(right.IsClosed, right);

        var destinationAdded = false;
        var leftAdded = false;
        var rightAdded = false;
        try
        {
            destination.DangerousAddRef(ref destinationAdded);
            left.DangerousAddRef(ref leftAdded);
            right.DangerousAddRef(ref rightAdded);
            action(destination.DangerousGetHandle(), left.DangerousGetHandle(), right.DangerousGetHandle());
        }
        finally
        {
            if (rightAdded)
            {
                right.DangerousRelease();
            }

            if (leftAdded)
            {
                left.DangerousRelease();
            }

            if (destinationAdded)
            {
                destination.DangerousRelease();
            }
        }
    }

    private static void ThrowIfInvalidBase(int numberBase)
    {
        if (numberBase != 0 && (numberBase < 2 || numberBase > 62))
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Base must be 0 or in the range 2 through 62.");
        }
    }

    private static void ValidateShiftCount(int bitCount)
    {
        if (bitCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bitCount), bitCount, "Shift count must be non-negative.");
        }
    }
}