using System;

namespace Feralnex.Sharp.Collections
{
    public class Values<TTarget> : Selection<TTarget>
        where TTarget : struct
    {
        public Values() : base() { }

        public Values(TTarget target) : base(target) { }

        public Values(TTarget[] targets) : base(targets) { }

        public static implicit operator Values<TTarget>(TTarget target)
            => new Values<TTarget>(target);

        public static implicit operator Values<TTarget>(TTarget[] targets)
            => new Values<TTarget>(targets);

        protected override bool Validate(TTarget target)
            => true;

        protected override bool TryGetFirstTargetIndex(Span<TTarget> targets, int length, out int firstTargetIndex)
        {
            firstTargetIndex = 0;

            return true;
        }

        protected override int CountTargets(Span<TTarget> targets, int startIndex, int length)
            => length - startIndex;

        protected override void FillTargets(Span<TTarget> source, int startIndex, Span<TTarget> destination, int destinationIndex, int length)
        {
            Span<TTarget> sourceSpan = source.Slice(startIndex, length - startIndex);
            Span<TTarget> destinationSpan = destination.Slice(destinationIndex, destination.Length - destinationIndex);

            for (int index = 0; index < sourceSpan.Length; index++)
                destinationSpan[index] = sourceSpan[index];
        }
    }
}
