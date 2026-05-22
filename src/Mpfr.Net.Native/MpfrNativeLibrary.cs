using System.Reflection;
using System.Runtime.InteropServices;

namespace Mpfr.Net.Native;

internal static class MpfrNativeLibrary
{
    private const string ImportName = "mpfr";
    private static int s_registered;

    internal static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref s_registered, 1) == 0)
        {
            NativeLibrary.SetDllImportResolver(typeof(MpfrNativeLibrary).Assembly, Resolve);
        }
    }

    private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (!string.Equals(libraryName, ImportName, StringComparison.Ordinal))
        {
            return IntPtr.Zero;
        }

        foreach (var candidate in EnumerateCandidatePaths(assembly))
        {
            if (NativeLibrary.TryLoad(candidate, out var handle))
            {
                return handle;
            }
        }

        var platformName = GetPlatformLibraryName();
        return NativeLibrary.TryLoad(platformName, assembly, searchPath, out var fallbackHandle)
            ? fallbackHandle
            : IntPtr.Zero;
    }

    private static IEnumerable<string> EnumerateCandidatePaths(Assembly assembly)
    {
        var rid = GetRuntimeIdentifier();
        var fileName = GetPlatformLibraryName();
        var assemblyDirectory = Path.GetDirectoryName(assembly.Location);

        if (!string.IsNullOrEmpty(assemblyDirectory))
        {
            yield return Path.Combine(assemblyDirectory, "runtimes", rid, "native", fileName);
        }

        yield return Path.Combine(AppContext.BaseDirectory, "runtimes", rid, "native", fileName);

        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            yield return Path.Combine(current.FullName, "runtimes", rid, "native", fileName);
            current = current.Parent;
        }
    }

    private static string GetRuntimeIdentifier()
    {
        var architecture = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.Arm64 => "arm64",
            Architecture.X64 => "x64",
            _ => throw new PlatformNotSupportedException($"Unsupported MPFR architecture '{RuntimeInformation.ProcessArchitecture}'."),
        };

        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return $"osx-{architecture}";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return $"linux-{architecture}";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && architecture == "x64")
        {
            return "win-x64";
        }

        throw new PlatformNotSupportedException("MPFR native assets are only available for osx-arm64, osx-x64, linux-x64, linux-arm64, and win-x64.");
    }

    private static string GetPlatformLibraryName()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return "libmpfr.dylib";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return "libmpfr.so";
        }

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return "libmpfr.dll";
        }

        throw new PlatformNotSupportedException("MPFR native assets are not available for this operating system.");
    }
}