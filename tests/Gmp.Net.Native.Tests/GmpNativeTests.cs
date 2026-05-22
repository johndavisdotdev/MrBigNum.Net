using Gmp.Net.Native;

namespace Gmp.Net.Native.Tests;

public sealed class GmpNativeTests
{
    [Test]
    public async Task LibraryLoadsOnCurrentRuntime()
    {
        var loaded = GmpNative.TryLoad(out var resolvedPath);

        await Assert.That(loaded).IsTrue();
        await Assert.That(resolvedPath).IsNotNull();
    }

    [Test]
    public async Task TenThousandInitClearCyclesStayWithinManagedMemoryBound()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var before = GC.GetTotalMemory(forceFullCollection: true);

        for (var i = 0; i < 10_000; i++)
        {
            using var value = new GmpIntegerHandle();
            await Assert.That(value.IsInvalid).IsFalse();
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var after = GC.GetTotalMemory(forceFullCollection: true);

        await Assert.That(after - before).IsLessThan(4 * 1024 * 1024);
    }

    [Test]
    public async Task SetCopiesBetweenInitializedIntegers()
    {
        using var source = new GmpIntegerHandle(bitCount: 128);
        using var destination = new GmpIntegerHandle();

        GmpNative.Set(destination, source);

        await Assert.That(destination.IsInvalid).IsFalse();
    }
}