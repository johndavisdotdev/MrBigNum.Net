using System.Globalization;
using System.Numerics;

namespace Gmp.Net.Tests;

public sealed class GmpIntegerGenericMathTests
{
    [Test]
    public async Task GenericAlgorithmsUseGmpIntegerAsBinaryInteger()
    {
        using var sum = Sum(new GmpInteger(10), new GmpInteger(20), new GmpInteger(30));
        using var product = MultiplyAdd(new GmpInteger(6), new GmpInteger(7), new GmpInteger(8));

        await Assert.That(sum.ToString()).IsEqualTo("60");
        await Assert.That(product.ToString()).IsEqualTo("50");
        await Assert.That(GmpInteger.IsEvenInteger(sum)).IsTrue();
        await Assert.That(GmpInteger.PopCount(new GmpInteger(0b101101)).ToString()).IsEqualTo("4");
        await Assert.That(GmpInteger.TrailingZeroCount(new GmpInteger(0b101000)).ToString()).IsEqualTo("3");
    }

    [Test]
    public async Task CreateCheckedSupportsPrimitiveInputsAndPrimitiveCheckedOverflow()
    {
        using var value = GmpInteger.CreateChecked(ulong.MaxValue);
        var converted = ulong.CreateChecked(value);
        var overflowed = false;
        try
        {
            using var unused = GmpInteger.CreateChecked(double.PositiveInfinity);
        }
        catch (OverflowException)
        {
            overflowed = true;
        }

        await Assert.That(value.ToString()).IsEqualTo(ulong.MaxValue.ToString(CultureInfo.InvariantCulture));
        await Assert.That(converted).IsEqualTo(ulong.MaxValue);
        await Assert.That(overflowed).IsTrue();
    }

    [Test]
    public async Task EndianWritersMatchExistingByteArrayExport()
    {
        using var positive = GmpInteger.Parse("0x80FF112233445566778899", 16, CultureInfo.InvariantCulture);
        using var negative = GmpInteger.Parse("-0x80FF112233445566778899", 16, CultureInfo.InvariantCulture);

        await AssertWriterParityAsync(positive, isBigEndian: false);
        await AssertWriterParityAsync(positive, isBigEndian: true);
        await AssertWriterParityAsync(negative, isBigEndian: false);
        await AssertWriterParityAsync(negative, isBigEndian: true);
    }

    [Test]
    public async Task NumberParsingAndUtf8FormattingRoundTripThroughInterfaces()
    {
        using var parsed = GmpInteger.Parse("12345678901234567890", NumberStyles.Integer, CultureInfo.InvariantCulture);
        var utf8 = new byte[64];

        var formatted = parsed.TryFormat(utf8, out var written, "D", CultureInfo.InvariantCulture);
        var reparsed = GmpInteger.Parse(utf8.AsSpan(0, written), NumberStyles.Integer, CultureInfo.InvariantCulture);

        await Assert.That(formatted).IsTrue();
        await Assert.That(reparsed).IsEqualTo(parsed);
        reparsed.Dispose();
    }

    private static T Sum<T>(params T[] values)
        where T : INumber<T>
    {
        var sum = T.Zero;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum;
    }

    private static T MultiplyAdd<T>(T left, T right, T addend)
        where T : INumber<T> => T.MultiplyAddEstimate(left, right, addend);

    private static async Task AssertWriterParityAsync(GmpInteger value, bool isBigEndian)
    {
        var expected = value.ToByteArray(isBigEndian);
        var destination = new byte[expected.Length];
        var wrote = isBigEndian
            ? value.TryWriteBigEndian(destination, out var written)
            : value.TryWriteLittleEndian(destination, out written);

        using var roundTrip = isBigEndian
            ? GmpInteger.ReadBigEndian(destination, isUnsigned: false)
            : GmpInteger.ReadLittleEndian(destination, isUnsigned: false);

        await Assert.That(wrote).IsTrue();
        await Assert.That(written).IsEqualTo(expected.Length);
        await Assert.That(destination.SequenceEqual(expected)).IsTrue();
        await Assert.That(roundTrip).IsEqualTo(value);
        await Assert.That(value.GetByteCount()).IsEqualTo(expected.Length);
    }
}