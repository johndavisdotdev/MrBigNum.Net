using Mpir.Net.Native;
using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;

namespace Mpir.Net.Native.Tests;

public sealed class MpirIntegerHandleTests
{
    [Test]
    public async Task SetUnsignedUsesEightByteManagedMpirUiBinding()
    {
        var parameter = typeof(MpirIntegerHandle).GetMethod(nameof(MpirIntegerHandle.SetUnsigned))!.GetParameters()[0];
        var managedSize = parameter.ParameterType == typeof(ulong) ? sizeof(ulong) : 0;

        await Assert.That(parameter.ParameterType).IsEqualTo(typeof(ulong));
        await Assert.That(managedSize).IsEqualTo(8);
    }

    [Test]
    public async Task CanInitializeSetUnsignedAndDispose()
    {
        using var value = new MpirIntegerHandle();

        value.SetUnsigned(42UL);
        var snapshot = value.DangerousGetSnapshot();

        await Assert.That(snapshot._mp_alloc > 0).IsTrue();
        await Assert.That(snapshot._mp_size).IsEqualTo(1);
        await Assert.That(snapshot._mp_d == IntPtr.Zero).IsFalse();
    }

    [Test]
    public async Task CanCopyBetweenInitializedIntegers()
    {
        using var source = new MpirIntegerHandle();
        using var destination = new MpirIntegerHandle();

        source.SetUnsigned(7UL);
        destination.Set(source);
        var snapshot = destination.DangerousGetSnapshot();

        await Assert.That(snapshot._mp_size).IsEqualTo(1);
        await Assert.That(snapshot._mp_d == IntPtr.Zero).IsFalse();
    }

    [Test]
    public async Task InitClearStressDoesNotGrowManagedHeapUnexpectedly()
    {
        using (var warmup = new MpirIntegerHandle())
        {
            warmup.SetUnsigned(1UL);
        }

        var beforeBytes = GC.GetTotalMemory(forceFullCollection: true);

        for (var index = 0; index < 10_000; index++)
        {
            using var value = new MpirIntegerHandle();
            value.SetUnsigned((ulong)index);
        }

        var afterBytes = GC.GetTotalMemory(forceFullCollection: true);

        await Assert.That(afterBytes <= beforeBytes + (4L * 1024L * 1024L)).IsTrue();
    }
}