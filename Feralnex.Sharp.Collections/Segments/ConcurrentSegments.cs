using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public class ConcurrentSegments<TItem> : Segments<TItem>
    {
        private  ISegment<TItem> _tail;

        public override ISegment<TItem> Tail
        {
            get => _tail;
            set => _tail = value;
        }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ConcurrentSegments(ISegment<TItem> root) : base(root) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

        public override void AddToHead(ISegment<TItem> segment)
        {
            SpinWait spinner = default;

            while (true)
            {
                ISegment<TItem> oldTail = Tail;

                if (Interlocked.CompareExchange(ref _tail, segment, oldTail) == oldTail)
                {
                    oldTail.NextHead = segment;

                    return;
                }

                spinner.SpinOnce(sleep1Threshold: 1);
            }
        }
    }
}
