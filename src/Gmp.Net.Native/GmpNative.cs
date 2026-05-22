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

    private static void WithTwoHandles(GmpIntegerHandle destination, GmpIntegerHandle source, Action<IntPtr, IntPtr> action)
    {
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
}