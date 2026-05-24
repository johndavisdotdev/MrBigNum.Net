using Mpfr.Net.Native;

namespace Mpfr.Net;

/// <summary>Exposes MPFR's process-wide floating-point exception flags.</summary>
public static class MpfrFlags
{
    /// <summary>Gets whether MPFR's inexact flag is set.</summary>
    public static bool Inexact => MpfrNative.GetInexactFlag();

    /// <summary>Gets whether MPFR's overflow flag is set.</summary>
    public static bool Overflow => MpfrNative.GetOverflowFlag();

    /// <summary>Gets whether MPFR's underflow flag is set.</summary>
    public static bool Underflow => MpfrNative.GetUnderflowFlag();

    /// <summary>Gets whether MPFR's divide-by-zero flag is set.</summary>
    public static bool DivByZero => MpfrNative.GetDivByZeroFlag();

    /// <summary>Gets whether MPFR's NaN flag is set.</summary>
    public static bool NaN => MpfrNative.GetNaNFlag();

    /// <summary>Gets whether MPFR's range-error flag is set.</summary>
    public static bool ERange => MpfrNative.GetERangeFlag();

    /// <summary>Clears all MPFR floating-point exception flags.</summary>
    public static void ClearAll() => MpfrNative.ClearFlags();

    /// <summary>Captures the current MPFR floating-point exception flags.</summary>
    /// <returns>A value containing each flag's current state.</returns>
    public static MpfrFlagsSnapshot Snapshot()
    {
        return new MpfrFlagsSnapshot(Inexact, Overflow, Underflow, DivByZero, NaN, ERange);
    }
}

/// <summary>Immutable snapshot of MPFR's process-wide floating-point exception flags.</summary>
/// <param name="Inexact">Whether the inexact flag was set.</param>
/// <param name="Overflow">Whether the overflow flag was set.</param>
/// <param name="Underflow">Whether the underflow flag was set.</param>
/// <param name="DivByZero">Whether the divide-by-zero flag was set.</param>
/// <param name="NaN">Whether the NaN flag was set.</param>
/// <param name="ERange">Whether the range-error flag was set.</param>
public readonly record struct MpfrFlagsSnapshot(
    bool Inexact,
    bool Overflow,
    bool Underflow,
    bool DivByZero,
    bool NaN,
    bool ERange);