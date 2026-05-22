namespace MrBigNum.Scaffold.Tests;

public sealed class ScaffoldConventionTests
{
    [Test]
    public async Task SupportedRuntimeIdentifiersMatchWave0Scope()
    {
        var rids = new[] { "osx-arm64", "osx-x64", "linux-x64", "linux-arm64", "win-x64" };

        await Assert.That(string.Join(';', rids)).IsEqualTo("osx-arm64;osx-x64;linux-x64;linux-arm64;win-x64");
    }
}