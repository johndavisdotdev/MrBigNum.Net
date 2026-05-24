using System.Diagnostics.CodeAnalysis;
using System.Text;
using Mpir.Net.Native;

namespace Mpir.Net;

public sealed partial class MpirInteger
{
    private const int MinRadix = 2;
    private const int MaxRadix = 62;

    /// <summary>Initializes a new MPIR integer by parsing a string in the supplied radix.</summary>
    public MpirInteger(string value, int numberBase = 10)
        : this()
    {
        ArgumentNullException.ThrowIfNull(value);
        SetStringOrThrow(value, numberBase);
    }

    /// <inheritdoc />
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        _ = formatProvider;
        var (numberBase, uppercase) = ParseFormat(format.AsSpan());
        var formatted = ToString(numberBase);
        return uppercase ? formatted.ToUpperInvariant() : formatted;
    }

    /// <summary>Formats this integer in the requested radix.</summary>
    public string ToString(int numberBase)
    {
        ValidateFormatBase(numberBase);
        return MpirNative.ToString(Handle, numberBase);
    }

    /// <inheritdoc />
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var formatted = ToString(format.Length == 0 ? null : new string(format), provider);
        if (formatted.Length > destination.Length)
        {
            charsWritten = 0;
            return false;
        }

        formatted.AsSpan().CopyTo(destination);
        charsWritten = formatted.Length;
        return true;
    }

    /// <inheritdoc />
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var formatted = ToString(format.Length == 0 ? null : new string(format), provider);
        if (formatted.Length > utf8Destination.Length)
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = Encoding.ASCII.GetBytes(formatted.AsSpan(), utf8Destination);
        return true;
    }

    /// <summary>Parses a base-10 MPIR integer.</summary>
    public static MpirInteger Parse(string s, IFormatProvider? provider)
    {
        _ = provider;
        return Parse(s, 10);
    }

    /// <summary>Parses an MPIR integer in the supplied radix.</summary>
    public static MpirInteger Parse(string value, int numberBase = 10)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new MpirInteger();
        try
        {
            result.SetStringOrThrow(value, numberBase);
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Parses a base-10 MPIR integer from a character span.</summary>
    public static MpirInteger Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        _ = provider;
        return Parse(s, 10);
    }

    /// <summary>Parses an MPIR integer from a character span in the supplied radix.</summary>
    public static MpirInteger Parse(ReadOnlySpan<char> value, int numberBase)
    {
        return Parse(new string(value), numberBase);
    }

    /// <summary>Parses a base-10 MPIR integer from a UTF-8 span.</summary>
    public static MpirInteger Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider)
    {
        _ = provider;
        return Parse(utf8Text, 10);
    }

    /// <summary>Parses an MPIR integer from a UTF-8 span in the supplied radix.</summary>
    public static MpirInteger Parse(ReadOnlySpan<byte> utf8Text, int numberBase)
    {
        if (TryParse(utf8Text, numberBase, out var result))
        {
            return result;
        }

        throw new FormatException("The value is not a valid MPIR integer for the supplied base.");
    }

    /// <summary>Tries to parse a base-10 MPIR integer.</summary>
    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        _ = provider;
        return TryParse(s, 10, out result);
    }

    /// <summary>Tries to parse an MPIR integer in the supplied radix.</summary>
    public static bool TryParse([NotNullWhen(true)] string? value, int numberBase, [NotNullWhen(true)] out MpirInteger? result)
    {
        if (value is null)
        {
            result = null;
            return false;
        }

        return TryParse(value.AsSpan(), numberBase, out result);
    }

    /// <summary>Tries to parse a base-10 MPIR integer from a character span.</summary>
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        _ = provider;
        return TryParse(s, 10, out result);
    }

    /// <summary>Tries to parse an MPIR integer from a character span in the supplied radix.</summary>
    public static bool TryParse(ReadOnlySpan<char> value, int numberBase, [NotNullWhen(true)] out MpirInteger? result)
    {
        ValidateParseBase(numberBase);
        result = new MpirInteger();
        if (MpirNative.SetString(result.Handle, new string(value), numberBase) == 0)
        {
            return true;
        }

        result.Dispose();
        result = null;
        return false;
    }

    /// <summary>Tries to parse a base-10 MPIR integer from a UTF-8 span.</summary>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, [NotNullWhen(true)] out MpirInteger? result)
    {
        _ = provider;
        return TryParse(utf8Text, 10, out result);
    }

    /// <summary>Tries to parse an MPIR integer from a UTF-8 span in the supplied radix.</summary>
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, int numberBase, [NotNullWhen(true)] out MpirInteger? result)
    {
        ValidateParseBase(numberBase);
        if (utf8Text.IndexOf((byte)0) >= 0)
        {
            result = null;
            return false;
        }

        result = new MpirInteger();
        if (MpirNative.SetStringUtf8(result.Handle, utf8Text, numberBase) == 0)
        {
            return true;
        }

        result.Dispose();
        result = null;
        return false;
    }

    /// <summary>Imports a signed MPIR integer magnitude from bytes.</summary>
    public static MpirInteger Import(
        ReadOnlySpan<byte> source,
        bool isNegative = false,
        MpirIntegerByteOrder order = MpirIntegerByteOrder.MostSignificantFirst,
        MpirIntegerWordEndianness endian = MpirIntegerWordEndianness.MostSignificantByteFirst)
    {
        var result = new MpirInteger();
        try
        {
            MpirNative.Import(result.Handle, source, (int)order, (int)endian);
            if (isNegative && MpirNative.Sign(result.Handle) != 0)
            {
                MpirNative.Negate(result.Handle, result.Handle);
            }

            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    /// <summary>Exports the absolute magnitude of this integer as bytes.</summary>
    public byte[] Export(
        MpirIntegerByteOrder order = MpirIntegerByteOrder.MostSignificantFirst,
        MpirIntegerWordEndianness endian = MpirIntegerWordEndianness.MostSignificantByteFirst)
    {
        return Export(out _, order, endian);
    }

    /// <summary>Exports the absolute magnitude of this integer as bytes and reports the sign separately.</summary>
    public byte[] Export(
        out bool isNegative,
        MpirIntegerByteOrder order = MpirIntegerByteOrder.MostSignificantFirst,
        MpirIntegerWordEndianness endian = MpirIntegerWordEndianness.MostSignificantByteFirst)
    {
        var sign = MpirNative.Sign(Handle);
        isNegative = sign < 0;
        return MpirNative.Export(Handle, (int)order, (int)endian);
    }

    /// <summary>Converts this value to an unsigned 64-bit integer.</summary>
    public ulong ToUInt64()
    {
        using var max = new MpirInteger(ulong.MaxValue);
        if (MpirNative.Sign(Handle) < 0 || CompareTo(max) > 0)
        {
            throw new OverflowException("The value is outside the range of UInt64.");
        }

        return MpirNative.GetUnsigned(Handle);
    }

    /// <summary>Converts this value to a signed 64-bit integer.</summary>
    public long ToInt64()
    {
        using var min = new MpirInteger(long.MinValue);
        using var max = new MpirInteger(long.MaxValue);
        if (CompareTo(min) < 0 || CompareTo(max) > 0)
        {
            throw new OverflowException("The value is outside the range of Int64.");
        }

        return MpirNative.GetSigned(Handle);
    }

    /// <summary>Converts this value to a double-precision floating-point value.</summary>
    public double ToDouble() => MpirNative.GetDouble(Handle);

    private void SetStringOrThrow(string value, int numberBase)
    {
        if (MpirNative.SetString(Handle, value, numberBase) != 0)
        {
            throw new FormatException("The value is not a valid MPIR integer for the supplied base.");
        }
    }

    private static (int NumberBase, bool Uppercase) ParseFormat(ReadOnlySpan<char> format)
    {
        if (format.Length == 0)
        {
            return (10, false);
        }

        if (format.Length != 1)
        {
            throw new FormatException("MPIR integer format must be one of D, X, B, or O.");
        }

        return format[0] switch
        {
            'D' or 'd' => (10, false),
            'X' => (16, true),
            'x' => (16, false),
            'B' or 'b' => (2, false),
            'O' or 'o' => (8, false),
            _ => throw new FormatException("MPIR integer format must be one of D, X, B, or O."),
        };
    }

    private static void ValidateFormatBase(int numberBase)
    {
        if (numberBase is < MinRadix or > MaxRadix)
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Base must be in the range 2 through 62.");
        }
    }

    private static void ValidateParseBase(int numberBase)
    {
        if (numberBase != 0 && numberBase is < MinRadix or > MaxRadix)
        {
            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Base must be 0 or in the range 2 through 62.");
        }
    }
}