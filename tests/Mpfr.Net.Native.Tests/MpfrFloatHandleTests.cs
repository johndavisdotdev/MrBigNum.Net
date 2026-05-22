using System.Reflection;
using System.Runtime.InteropServices;
using Mpfr.Net.Native;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpfr.Net.Native.Tests;

public sealed class MpfrFloatHandleTests
{
    [Test]
    public async Task MpfrPrecisionAndExponentUseNativeCLong()
    {
        var precisionField = typeof(__mpfr_struct).GetField("_mpfr_prec", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var exponentField = typeof(__mpfr_struct).GetField("_mpfr_exp", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var initPrecisionParameter = typeof(MpfrNative).GetMethod("Init2", BindingFlags.Static | BindingFlags.NonPublic)!.GetParameters()[1];

        await Assert.That(precisionField.FieldType).IsEqualTo(typeof(CLong));
        await Assert.That(exponentField.FieldType).IsEqualTo(typeof(CLong));
        await Assert.That(initPrecisionParameter.ParameterType).IsEqualTo(typeof(CLong));
    }

    [Test]
    public async Task CLongSizeMatchesCurrentRuntimeAbi()
    {
        var expectedBytes = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? 4 : 8;

        await Assert.That(Marshal.SizeOf<CLong>()).IsEqualTo(expectedBytes);
    }

    [Test]
    public async Task CanInitializeAndDispose()
    {
        using var value = new MpfrFloatHandle(128);
        var snapshot = value.DangerousGetSnapshot();

        await Assert.That(snapshot._mpfr_d == IntPtr.Zero).IsFalse();
        await Assert.That(Marshal.SizeOf<CLong>()).IsGreaterThan(0);
    }

    [Test]
    public async Task InitClearStressDoesNotGrowManagedHeapUnexpectedly()
    {
        using (var warmup = new MpfrFloatHandle())
        {
            _ = warmup.DangerousGetSnapshot();
        }

        var beforeBytes = GC.GetTotalMemory(forceFullCollection: true);

        for (var index = 0; index < 10_000; index++)
        {
            using var value = new MpfrFloatHandle();
            _ = value.DangerousGetSnapshot();
        }

        var afterBytes = GC.GetTotalMemory(forceFullCollection: true);

        await Assert.That(afterBytes <= beforeBytes + (4L * 1024L * 1024L)).IsTrue();
    }
}