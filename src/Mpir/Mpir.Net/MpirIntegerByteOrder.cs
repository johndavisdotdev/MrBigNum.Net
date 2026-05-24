namespace Mpir.Net;

/// <summary>Controls byte or word ordering for MPIR integer import and export operations.</summary>
public enum MpirIntegerByteOrder
{
    /// <summary>Most-significant byte or word first.</summary>
    MostSignificantFirst = 1,

    /// <summary>Least-significant byte or word first.</summary>
    LeastSignificantFirst = -1,
}