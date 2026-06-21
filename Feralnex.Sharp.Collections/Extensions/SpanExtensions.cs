using CommunityToolkit.HighPerformance;
using Feralnex.Sharp.Extensions;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Feralnex.Sharp.Collections.Extensions
{
    public static class SpanExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAnyNumberExcept<TValue>(this Span<TValue> span, TValue value)
            where TValue : struct, INumber<TValue>
        {
            ref TValue searchSpace = ref MemoryMarshal.GetReference(span);
            int length = span.Length;

            return searchSpace.DangerousIndexOfAnyNumberExcept(value, 0, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAnyNumberExcept<TValue>(this Span<TValue> span, TValue value, int index, int length)
            where TValue : struct, INumber<TValue>
        {
            ref TValue searchSpace = ref MemoryMarshal.GetReference(span);

            return searchSpace.DangerousIndexOfAnyNumberExcept(value, index, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAnyNumberExcept<TValue>(this Span<TValue> span, TValue value, int offset)
            where TValue : struct, INumber<TValue>
        {
            ref TValue searchSpace = ref MemoryMarshal.GetReference(span);
            int index = offset - 1;
            int length = span.Length - offset;

            return searchSpace.DangerousIndexOfAnyNumberExcept(value, index, length, offset);
        }

        public static unsafe void CopyTo(this ReadOnlySpan<char> source, sbyte* destination)
        {
            for (int index = 0; index < source.Length; index++)
            {
                char character = source[index];
                destination[index] = (sbyte)(character <= 0x7F ? character : 0x3F);
            }

            destination[source.Length] = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TrySwap(this Span<byte> source, int sourceIndex, Span<byte> destination, int destinationIndex, int length)
        {
            // Check if the indices and length are within bounds for both arrays
            if (sourceIndex < 0 || destinationIndex < 0 || length < 0
                || sourceIndex + length > source.Length
                || destinationIndex + length > destination.Length)
            {
                return false; // Invalid parameters, out of bounds
            }

            source.DangerousSwap(sourceIndex, destination, destinationIndex, length);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DangerousSwap(this Span<byte> source, int sourceIndex, Span<byte> destination, int destinationIndex, int length)
        {
            if (Vector512.IsHardwareAccelerated && length >= Vector512<byte>.Count)
            {
                do
                {
                    ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                    ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                    Vector512<byte> sourceValue = Unsafe.ReadUnaligned<Vector512<byte>>(ref sourceReference);
                    Vector512<byte> destinationValue = Unsafe.ReadUnaligned<Vector512<byte>>(ref destinationReference);
                    Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                    Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                    sourceIndex += Vector512<byte>.Count;
                    destinationIndex += Vector512<byte>.Count;
                    length -= Vector512<byte>.Count;
                }
                while (length >= Vector512<byte>.Count);
            }
            if (Vector256.IsHardwareAccelerated && length >= Vector256<byte>.Count)
            {
                if (Vector512.IsHardwareAccelerated)
                {
                    ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                    ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                    Vector256<byte> sourceValue = Unsafe.ReadUnaligned<Vector256<byte>>(ref sourceReference);
                    Vector256<byte> destinationValue = Unsafe.ReadUnaligned<Vector256<byte>>(ref destinationReference);
                    Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                    Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                    sourceIndex += Vector256<byte>.Count;
                    destinationIndex += Vector256<byte>.Count;
                    length -= Vector256<byte>.Count;
                }
                else
                {
                    do
                    {
                        ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                        ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                        Vector256<byte> sourceValue = Unsafe.ReadUnaligned<Vector256<byte>>(ref sourceReference);
                        Vector256<byte> destinationValue = Unsafe.ReadUnaligned<Vector256<byte>>(ref destinationReference);
                        Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                        Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                        sourceIndex += Vector256<byte>.Count;
                        destinationIndex += Vector256<byte>.Count;
                        length -= Vector256<byte>.Count;
                    }
                    while (length >= Vector256<byte>.Count);
                }
            }
            if (Vector128.IsHardwareAccelerated && length >= Vector128<byte>.Count)
            {
                if (Vector256.IsHardwareAccelerated)
                {
                    ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                    ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                    Vector128<byte> sourceValue = Unsafe.ReadUnaligned<Vector128<byte>>(ref sourceReference);
                    Vector128<byte> destinationValue = Unsafe.ReadUnaligned<Vector128<byte>>(ref destinationReference);
                    Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                    Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                    sourceIndex += Vector128<byte>.Count;
                    destinationIndex += Vector128<byte>.Count;
                    length -= Vector128<byte>.Count;
                }
                else
                {
                    do
                    {
                        ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                        ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                        Vector128<byte> sourceValue = Unsafe.ReadUnaligned<Vector128<byte>>(ref sourceReference);
                        Vector128<byte> destinationValue = Unsafe.ReadUnaligned<Vector128<byte>>(ref destinationReference);
                        Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                        Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                        sourceIndex += Vector128<byte>.Count;
                        destinationIndex += Vector128<byte>.Count;
                        length -= Vector128<byte>.Count;
                    }
                    while (length >= Vector128<byte>.Count);
                }
            }
            if (length >= sizeof(ulong))
            {
                if (Vector128.IsHardwareAccelerated)
                {
                    ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                    ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                    ulong sourceValue = Unsafe.ReadUnaligned<ulong>(ref sourceReference);
                    ulong destinationValue = Unsafe.ReadUnaligned<ulong>(ref destinationReference);
                    Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                    Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                    sourceIndex += sizeof(ulong);
                    destinationIndex += sizeof(ulong);
                    length -= sizeof(ulong);
                }
                else
                {
                    do
                    {
                        ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                        ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                        ulong sourceValue = Unsafe.ReadUnaligned<ulong>(ref sourceReference);
                        ulong destinationValue = Unsafe.ReadUnaligned<ulong>(ref destinationReference);
                        Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                        Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                        sourceIndex += sizeof(ulong);
                        destinationIndex += sizeof(ulong);
                        length -= sizeof(ulong);
                    }
                    while (length >= sizeof(ulong));
                }
            }
            if (length >= sizeof(uint))
            {
                ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                uint sourceValue = Unsafe.ReadUnaligned<uint>(ref sourceReference);
                uint destinationValue = Unsafe.ReadUnaligned<uint>(ref destinationReference);
                Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                sourceIndex += sizeof(uint);
                destinationIndex += sizeof(uint);
                length -= sizeof(uint);
            }
            if (length >= sizeof(ushort))
            {
                ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                ushort sourceValue = Unsafe.ReadUnaligned<ushort>(ref sourceReference);
                ushort destinationValue = Unsafe.ReadUnaligned<ushort>(ref destinationReference);
                Unsafe.WriteUnaligned(ref sourceReference, destinationValue);
                Unsafe.WriteUnaligned(ref destinationReference, sourceValue);

                sourceIndex += sizeof(ushort);
                destinationIndex += sizeof(ushort);
                length -= sizeof(ushort);
            }
            if (length > 0)
            {
                ref byte sourceReference = ref source.DangerousGetReferenceAt(sourceIndex);
                ref byte destinationReference = ref destination.DangerousGetReferenceAt(destinationIndex);

                byte sourceValue = sourceReference;
                Unsafe.WriteUnaligned(ref sourceReference, destinationReference);
                Unsafe.WriteUnaligned(ref destinationReference, sourceValue);
            }
        }
    }
}
