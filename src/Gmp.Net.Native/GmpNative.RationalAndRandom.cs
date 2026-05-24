using System.Buffers;
using System.Runtime.InteropServices;

namespace Gmp.Net.Native;

public static partial class GmpNative
{
    /// <summary>Initializes an allocated <c>mpq_t</c> value.</summary>
    public static void Initialize(GmpRationalHandle value) => WithHandle(value, __gmpq_init);

    /// <summary>Copies one initialized rational value into another.</summary>
    public static void Set(GmpRationalHandle destination, GmpRationalHandle source) =>
        WithTwoHandles(destination, source, __gmpq_set);

    /// <summary>Parses a rational string in the supplied base.</summary>
    public static int SetString(GmpRationalHandle destination, string value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidBase(numberBase);

        return WithHandle(destination, ptr => __gmpq_set_str(ptr, value, numberBase));
    }

    /// <summary>Formats a rational value in the supplied base.</summary>
    public static string ToString(GmpRationalHandle value, int numberBase)
    {
        ArgumentNullException.ThrowIfNull(value);
        ThrowIfInvalidBase(numberBase);

        using var numerator = new GmpIntegerHandle();
        using var denominator = new GmpIntegerHandle();
        GetNumerator(numerator, value);
        GetDenominator(denominator, value);
        var bufferLength = checked(ToString(numerator, numberBase).Length + ToString(denominator, numberBase).Length + 2);
        var buffer = ArrayPool<byte>.Shared.Rent(bufferLength);

        try
        {
            return WithHandle(value, ptr =>
            {
                unsafe
                {
                    fixed (byte* bufferPointer = buffer)
                    {
                        var result = __gmpq_get_str(bufferPointer, numberBase, ptr);
                        return Marshal.PtrToStringUTF8((IntPtr)result) ?? string.Empty;
                    }
                }
            });
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>Assigns a finite double to an initialized rational value.</summary>
    public static void SetDouble(GmpRationalHandle destination, double value)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Value must be finite.");
        }

        WithHandle(destination, ptr => __gmpq_set_d(ptr, value));
    }

    /// <summary>Converts an initialized rational value to a double.</summary>
    public static double GetDouble(GmpRationalHandle value) => WithHandle(value, __gmpq_get_d);

    /// <summary>Copies a numerator into an initialized rational value.</summary>
    public static void SetNumerator(GmpRationalHandle destination, GmpIntegerHandle numerator) =>
        WithRationalAndInteger(destination, numerator, __gmpq_set_num);

    /// <summary>Copies a denominator into an initialized rational value.</summary>
    public static void SetDenominator(GmpRationalHandle destination, GmpIntegerHandle denominator) =>
        WithRationalAndInteger(destination, denominator, __gmpq_set_den);

    /// <summary>Copies the numerator out of an initialized rational value.</summary>
    public static void GetNumerator(GmpIntegerHandle destination, GmpRationalHandle source) =>
        WithIntegerAndRational(destination, source, __gmpq_get_num);

    /// <summary>Copies the denominator out of an initialized rational value.</summary>
    public static void GetDenominator(GmpIntegerHandle destination, GmpRationalHandle source) =>
        WithIntegerAndRational(destination, source, __gmpq_get_den);

    /// <summary>Canonicalizes an initialized rational value.</summary>
    public static void Canonicalize(GmpRationalHandle value) => WithHandle(value, __gmpq_canonicalize);

    /// <summary>Adds two initialized rational values.</summary>
    public static void Add(GmpRationalHandle destination, GmpRationalHandle left, GmpRationalHandle right) =>
        WithThreeHandles(destination, left, right, __gmpq_add);

    /// <summary>Subtracts two initialized rational values.</summary>
    public static void Subtract(GmpRationalHandle destination, GmpRationalHandle left, GmpRationalHandle right) =>
        WithThreeHandles(destination, left, right, __gmpq_sub);

    /// <summary>Multiplies two initialized rational values.</summary>
    public static void Multiply(GmpRationalHandle destination, GmpRationalHandle left, GmpRationalHandle right) =>
        WithThreeHandles(destination, left, right, __gmpq_mul);

    /// <summary>Divides two initialized rational values.</summary>
    public static void Divide(GmpRationalHandle destination, GmpRationalHandle left, GmpRationalHandle right) =>
        WithThreeHandles(destination, left, right, __gmpq_div);

    /// <summary>Compares two initialized rational values.</summary>
    public static int Compare(GmpRationalHandle left, GmpRationalHandle right) =>
        WithTwoHandles(left, right, __gmpq_cmp);

    /// <summary>Tests two initialized rational values for equality.</summary>
    public static bool Equal(GmpRationalHandle left, GmpRationalHandle right) =>
        WithTwoHandles(left, right, __gmpq_equal) != 0;

    /// <summary>Initializes an allocated random state with GMP's default algorithm.</summary>
    public static void InitializeDefault(GmpRandomStateHandle state) => WithHandle(state, __gmp_randinit_default);

    /// <summary>Initializes an allocated random state with GMP's Mersenne Twister algorithm.</summary>
    public static void InitializeMersenneTwister(GmpRandomStateHandle state) => WithHandle(state, __gmp_randinit_mt);

    /// <summary>Seeds an initialized random state from an unsigned integer.</summary>
    public static void Seed(GmpRandomStateHandle state, ulong seed)
    {
        WithHandle(state, ptr =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmp_randseed_ui_win(ptr, checked((uint)seed));
            }
            else
            {
                __gmp_randseed_ui_unix(ptr, checked((nuint)seed));
            }
        });
    }

    /// <summary>Fills an integer with a uniformly distributed non-negative value below 2^bits.</summary>
    public static void RandomBits(GmpIntegerHandle destination, GmpRandomStateHandle state, int bitCount)
    {
        if (bitCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bitCount), bitCount, "Bit count must be non-negative.");
        }

        WithIntegerAndRandomState(destination, state, (destinationPointer, statePointer) =>
        {
            if (OperatingSystem.IsWindows())
            {
                __gmpz_urandomb_win(destinationPointer, statePointer, checked((uint)bitCount));
            }
            else
            {
                __gmpz_urandomb_unix(destinationPointer, statePointer, checked((nuint)bitCount));
            }
        });
    }

    /// <summary>Fills an integer with a uniformly distributed non-negative value below <paramref name="bound" />.</summary>
    public static void RandomBelow(GmpIntegerHandle destination, GmpRandomStateHandle state, GmpIntegerHandle bound) =>
        WithIntegerRandomStateAndInteger(destination, state, bound, __gmpz_urandomm);

    internal static void Clear(GmpRationalHandle value) => WithHandle(value, __gmpq_clear);

    internal static void ClearRationalUnchecked(IntPtr value) => __gmpq_clear(value);

    internal static void ClearRandomState(GmpRandomStateHandle state) => WithHandle(state, __gmp_randclear);

    internal static void ClearRandomStateUnchecked(IntPtr state) => __gmp_randclear(state);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_init")]
    internal static partial void __gmpq_init(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_clear")]
    internal static partial void __gmpq_clear(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_set")]
    internal static partial void __gmpq_set(IntPtr destination, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_set_str", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int __gmpq_set_str(IntPtr destination, string value, int numberBase);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_get_str")]
    private static unsafe partial byte* __gmpq_get_str(byte* destination, int numberBase, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_set_num")]
    internal static partial void __gmpq_set_num(IntPtr destination, IntPtr numerator);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_set_den")]
    internal static partial void __gmpq_set_den(IntPtr destination, IntPtr denominator);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_get_num")]
    internal static partial void __gmpq_get_num(IntPtr destination, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_get_den")]
    internal static partial void __gmpq_get_den(IntPtr destination, IntPtr source);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_canonicalize")]
    internal static partial void __gmpq_canonicalize(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_add")]
    internal static partial void __gmpq_add(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_sub")]
    internal static partial void __gmpq_sub(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_mul")]
    internal static partial void __gmpq_mul(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_div")]
    internal static partial void __gmpq_div(IntPtr destination, IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_cmp")]
    internal static partial int __gmpq_cmp(IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_equal")]
    internal static partial int __gmpq_equal(IntPtr left, IntPtr right);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_get_d")]
    internal static partial double __gmpq_get_d(IntPtr value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpq_set_d")]
    internal static partial void __gmpq_set_d(IntPtr destination, double value);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmp_randinit_default")]
    internal static partial void __gmp_randinit_default(IntPtr state);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmp_randinit_mt")]
    internal static partial void __gmp_randinit_mt(IntPtr state);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmp_randclear")]
    internal static partial void __gmp_randclear(IntPtr state);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmp_randseed_ui")]
    internal static partial void __gmp_randseed_ui_unix(IntPtr state, nuint seed);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmp_randseed_ui")]
    internal static partial void __gmp_randseed_ui_win(IntPtr state, uint seed);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_urandomb")]
    internal static partial void __gmpz_urandomb_unix(IntPtr destination, IntPtr state, nuint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_urandomb")]
    internal static partial void __gmpz_urandomb_win(IntPtr destination, IntPtr state, uint bitCount);

    [LibraryImport(LogicalLibraryName, EntryPoint = "__gmpz_urandomm")]
    internal static partial void __gmpz_urandomm(IntPtr destination, IntPtr state, IntPtr bound);

    private static void WithHandle(GmpRationalHandle value, Action<IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(value.IsClosed, value);

        var added = false;
        try
        {
            value.DangerousAddRef(ref added);
            action(value.DangerousGetHandle());
        }
        finally
        {
            if (added)
            {
                value.DangerousRelease();
            }
        }
    }

    private static TResult WithHandle<TResult>(GmpRationalHandle value, Func<IntPtr, TResult> action)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(value.IsClosed, value);

        var added = false;
        try
        {
            value.DangerousAddRef(ref added);
            return action(value.DangerousGetHandle());
        }
        finally
        {
            if (added)
            {
                value.DangerousRelease();
            }
        }
    }

    private static void WithHandle(GmpRandomStateHandle value, Action<IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(value.IsClosed, value);

        var added = false;
        try
        {
            value.DangerousAddRef(ref added);
            action(value.DangerousGetHandle());
        }
        finally
        {
            if (added)
            {
                value.DangerousRelease();
            }
        }
    }

    private static void WithTwoHandles(GmpRationalHandle left, GmpRationalHandle right, Action<IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ObjectDisposedException.ThrowIf(left.IsClosed, left);
        ObjectDisposedException.ThrowIf(right.IsClosed, right);

        var leftAdded = false;
        var rightAdded = false;
        try
        {
            left.DangerousAddRef(ref leftAdded);
            right.DangerousAddRef(ref rightAdded);
            action(left.DangerousGetHandle(), right.DangerousGetHandle());
        }
        finally
        {
            if (rightAdded)
            {
                right.DangerousRelease();
            }

            if (leftAdded)
            {
                left.DangerousRelease();
            }
        }
    }

    private static TResult WithTwoHandles<TResult>(GmpRationalHandle left, GmpRationalHandle right, Func<IntPtr, IntPtr, TResult> action)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ObjectDisposedException.ThrowIf(left.IsClosed, left);
        ObjectDisposedException.ThrowIf(right.IsClosed, right);

        var leftAdded = false;
        var rightAdded = false;
        try
        {
            left.DangerousAddRef(ref leftAdded);
            right.DangerousAddRef(ref rightAdded);
            return action(left.DangerousGetHandle(), right.DangerousGetHandle());
        }
        finally
        {
            if (rightAdded)
            {
                right.DangerousRelease();
            }

            if (leftAdded)
            {
                left.DangerousRelease();
            }
        }
    }

    private static void WithThreeHandles(
        GmpRationalHandle destination,
        GmpRationalHandle left,
        GmpRationalHandle right,
        Action<IntPtr, IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        ObjectDisposedException.ThrowIf(destination.IsClosed, destination);
        ObjectDisposedException.ThrowIf(left.IsClosed, left);
        ObjectDisposedException.ThrowIf(right.IsClosed, right);

        var destinationAdded = false;
        var leftAdded = false;
        var rightAdded = false;
        try
        {
            destination.DangerousAddRef(ref destinationAdded);
            left.DangerousAddRef(ref leftAdded);
            right.DangerousAddRef(ref rightAdded);
            action(destination.DangerousGetHandle(), left.DangerousGetHandle(), right.DangerousGetHandle());
        }
        finally
        {
            if (rightAdded)
            {
                right.DangerousRelease();
            }

            if (leftAdded)
            {
                left.DangerousRelease();
            }

            if (destinationAdded)
            {
                destination.DangerousRelease();
            }
        }
    }

    private static void WithRationalAndInteger(GmpRationalHandle rational, GmpIntegerHandle integer, Action<IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(rational);
        ArgumentNullException.ThrowIfNull(integer);
        ObjectDisposedException.ThrowIf(rational.IsClosed, rational);
        ObjectDisposedException.ThrowIf(integer.IsClosed, integer);

        var rationalAdded = false;
        var integerAdded = false;
        try
        {
            rational.DangerousAddRef(ref rationalAdded);
            integer.DangerousAddRef(ref integerAdded);
            action(rational.DangerousGetHandle(), integer.DangerousGetHandle());
        }
        finally
        {
            if (integerAdded)
            {
                integer.DangerousRelease();
            }

            if (rationalAdded)
            {
                rational.DangerousRelease();
            }
        }
    }

    private static void WithIntegerAndRational(GmpIntegerHandle integer, GmpRationalHandle rational, Action<IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(integer);
        ArgumentNullException.ThrowIfNull(rational);
        ObjectDisposedException.ThrowIf(integer.IsClosed, integer);
        ObjectDisposedException.ThrowIf(rational.IsClosed, rational);

        var integerAdded = false;
        var rationalAdded = false;
        try
        {
            integer.DangerousAddRef(ref integerAdded);
            rational.DangerousAddRef(ref rationalAdded);
            action(integer.DangerousGetHandle(), rational.DangerousGetHandle());
        }
        finally
        {
            if (rationalAdded)
            {
                rational.DangerousRelease();
            }

            if (integerAdded)
            {
                integer.DangerousRelease();
            }
        }
    }

    private static void WithIntegerAndRandomState(GmpIntegerHandle integer, GmpRandomStateHandle state, Action<IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(integer);
        ArgumentNullException.ThrowIfNull(state);
        ObjectDisposedException.ThrowIf(integer.IsClosed, integer);
        ObjectDisposedException.ThrowIf(state.IsClosed, state);

        var integerAdded = false;
        var stateAdded = false;
        try
        {
            integer.DangerousAddRef(ref integerAdded);
            state.DangerousAddRef(ref stateAdded);
            action(integer.DangerousGetHandle(), state.DangerousGetHandle());
        }
        finally
        {
            if (stateAdded)
            {
                state.DangerousRelease();
            }

            if (integerAdded)
            {
                integer.DangerousRelease();
            }
        }
    }

    private static void WithIntegerRandomStateAndInteger(
        GmpIntegerHandle destination,
        GmpRandomStateHandle state,
        GmpIntegerHandle bound,
        Action<IntPtr, IntPtr, IntPtr> action)
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(bound);
        ObjectDisposedException.ThrowIf(destination.IsClosed, destination);
        ObjectDisposedException.ThrowIf(state.IsClosed, state);
        ObjectDisposedException.ThrowIf(bound.IsClosed, bound);

        var destinationAdded = false;
        var stateAdded = false;
        var boundAdded = false;
        try
        {
            destination.DangerousAddRef(ref destinationAdded);
            state.DangerousAddRef(ref stateAdded);
            bound.DangerousAddRef(ref boundAdded);
            action(destination.DangerousGetHandle(), state.DangerousGetHandle(), bound.DangerousGetHandle());
        }
        finally
        {
            if (boundAdded)
            {
                bound.DangerousRelease();
            }

            if (stateAdded)
            {
                state.DangerousRelease();
            }

            if (destinationAdded)
            {
                destination.DangerousRelease();
            }
        }
    }
}