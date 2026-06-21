using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Feralnex.Sharp.Collections
{
    public class References<TTarget> : Selection<TTarget>
        where TTarget : class
    {
        public References() : base() { }

        public References(TTarget target) : base(target) { }

        public References(TTarget[] targets) : base(targets) { }

        public static implicit operator References<TTarget>(TTarget target)
            => new References<TTarget>(target);

        public static implicit operator References<TTarget>(TTarget[] targets)
            => new References<TTarget>(targets);

        protected override bool Validate(TTarget target)
            => Unsafe.As<TTarget, IntPtr>(ref target) != IntPtr.Zero;

        protected override bool TryGetFirstTargetIndex(Span<TTarget> targets, int length, out int firstTargetIndex)
        {
            Span<IntPtr> span = MemoryMarshal.CreateSpan(
                ref Unsafe.As<TTarget, IntPtr>(ref MemoryMarshal.GetReference(targets)),
                targets.Length
            );

            for (firstTargetIndex = 0; firstTargetIndex < span.Length; firstTargetIndex++)
            {
                if (span[firstTargetIndex] != IntPtr.Zero)
                    return true;
            }

            return false;
        }

        protected override int CountTargets(Span<TTarget> targets, int startIndex, int length)
        {
            Span<IntPtr> pointers = MemoryMarshal.CreateSpan(
                ref Unsafe.As<TTarget, IntPtr>(ref MemoryMarshal.GetReference(targets)),
                targets.Length
            );
            Span<IntPtr> currentPointers = pointers.Slice(startIndex, length - startIndex);
            int nullIndex = currentPointers.IndexOf(IntPtr.Zero);
            int count = 0;

            while (nullIndex > -1)
            {
                int lastIndex = length - currentPointers.Length + nullIndex + 1;

                currentPointers = pointers.Slice(lastIndex, length - lastIndex);
                nullIndex = currentPointers.IndexOf(IntPtr.Zero);
                count++;
            }

            return length - startIndex - count;
        }

        protected override void FillTargets(Span<TTarget> source, int startIndex, Span<TTarget> destination, int destinationIndex, int length)
        {
            Span<IntPtr> pointers = MemoryMarshal.CreateSpan(
                ref Unsafe.As<TTarget, IntPtr>(ref MemoryMarshal.GetReference(source)),
                source.Length
            );
            Span<IntPtr> currentPointers = pointers.Slice(startIndex, length - startIndex);
            Span<TTarget> sourceSpan = source.Slice(startIndex, length - startIndex);
            Span<TTarget> destinationSpan = destination.Slice(destinationIndex, destination.Length - destinationIndex);
            int nullIndex = currentPointers.IndexOf(IntPtr.Zero);
            int lastIndex = startIndex;

            destinationIndex = 0;

            while (nullIndex > -1)
            {
                lastIndex = length - currentPointers.Length + nullIndex + 1;

                for (int index = 0; index < nullIndex; index++, destinationIndex++)
                    destinationSpan[destinationIndex] = sourceSpan[index];

                currentPointers = pointers.Slice(lastIndex, length - lastIndex);
                sourceSpan = source.Slice(lastIndex, length - lastIndex);
                nullIndex = currentPointers.IndexOf(IntPtr.Zero);
            }

            sourceSpan = source.Slice(lastIndex, length - lastIndex);

            for (int index = 0; index < sourceSpan.Length; index++, destinationIndex++)
                destinationSpan[destinationIndex] = sourceSpan[index];
        }
    }
}
