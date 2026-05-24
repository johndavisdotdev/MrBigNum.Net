namespace Mpir.Net;

/// <summary>Controls byte ordering inside each imported or exported MPIR word.</summary>
public enum MpirIntegerWordEndianness
{
    /// <summary>Use the native endianness of the current process.</summary>
    Native = 0,

    /// <summary>Most-significant byte first within each word.</summary>
    MostSignificantByteFirst = 1,

    /// <summary>Least-significant byte first within each word.</summary>
    LeastSignificantByteFirst = -1,
}