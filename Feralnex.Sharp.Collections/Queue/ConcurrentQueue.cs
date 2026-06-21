using System.Runtime.CompilerServices;
using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public class ConcurrentQueue<TItem> : Queue<TItem>
    {
        private volatile int _head;
        private volatile int _tail;
        private volatile int _count;

        public override int Count
        {
            get => _count;
            protected set => _count = value;
        }

        public ConcurrentQueue() : base(SegmentSettings.Size) { }

        public ConcurrentQueue(int segmentSize) : base(segmentSize) { }

        public override bool TryEnqueue(TItem item)
        {
            if (item is null)
                return false;

            SpinWait spinner = default;

            while (true)
            {
                ConcurrentSegment<TItem> currentSegment = Unsafe.As<ConcurrentSegment<TItem>>(Enqueues.Head);
                int currentTail = _tail;
                int sequence = currentSegment.Sequence;
                int diff = sequence - currentTail;

                if (diff == 0)
                {
                    if (!currentSegment.TryWrite(item))
                    {
                        MoveToNextEnqueue(spinner, currentSegment, currentTail);
                    }
                    else
                    {
                        Interlocked.Increment(ref _count);

                        return true;
                    }
                }
                else if (diff < 0)
                {
                    spinner.SpinOnce(sleep1Threshold: 5);
                }
            }
        }

        public override bool TryDequeue(out TItem? item)
        {
            SpinWait spinner = default;

            while (true)
            {
                ConcurrentSegment<TItem> currentSegment = Unsafe.As<ConcurrentSegment<TItem>>(Dequeues.Head);
                int currentHead = _head;
                int sequence = currentSegment.Sequence;
                int diff = sequence - currentHead;

                if (diff == 0)
                {
                    if (!currentSegment.TryRead(out item))
                    {
                        if (!TryMoveToNextDequeue(spinner, currentSegment, currentHead))
                            return false;
                    }
                    else
                    {
                        Interlocked.Decrement(ref _count);

                        return true;
                    }
                }
                else if (diff < 0)
                {
                    spinner.SpinOnce(sleep1Threshold: 5);
                }
            }
        }

        public override bool TryPeek(out TItem? item)
        {
            SpinWait spinner = default;

            while (true)
            {
                ConcurrentSegment<TItem> currentSegment = Unsafe.As<ConcurrentSegment<TItem>>(Dequeues.Head);
                int currentHead = _head;
                int sequence = currentSegment.Sequence;
                int diff = sequence - currentHead;

                if (diff == 0)
                {
                    if (!currentSegment.TryRead(out item, false))
                    {
                        if (!TryMoveToNextDequeue(spinner, currentSegment, currentHead))
                            return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (diff < 0)
                {
                    spinner.SpinOnce(sleep1Threshold: 5);
                }
            }
        }

        protected override ISegment<TItem> InitializeRoot(int segmentSize)
            => new ConcurrentSegment<TItem>(segmentSize);

        protected override ISegments<TItem> InitializeEnqueues(ISegment<TItem> root)
            => new ConcurrentSegments<TItem>(root);

        protected override ISegments<TItem> InitializeDequeues(ISegment<TItem> root)
            => new ConcurrentSegments<TItem>(root);

        private void MoveToNextEnqueue(SpinWait spinner, ConcurrentSegment<TItem> currentSegment, int currentTail)
        {
            int nextSequence = currentTail + 1;

            if (Interlocked.CompareExchange(ref _tail, nextSequence, currentTail) == currentTail)
            {
                ConcurrentSegment<TItem>? nextHead = Unsafe.As<ConcurrentSegment<TItem>>(currentSegment.NextHead);

                currentSegment.FreezeForEnqueue();

                if (nextHead is null)
                {
                    nextHead = new ConcurrentSegment<TItem>(Enqueues.Tail.Size, currentTail);
                    nextHead.FreezeForEnqueue();

                    Enqueues.AddToHead(nextHead);
                }

                // Get next head again as TryMoveToNextDequeue could already give us new next head via AddToHead before us
                nextHead = Unsafe.As<ConcurrentSegment<TItem>>(currentSegment.NextHead);

                nextHead!.UnfreezeForEnqueue(nextSequence);
                Enqueues.MoveToNextHead();
                Dequeues.AddToTail(nextHead);
            }
            else
            {
                spinner.SpinOnce(sleep1Threshold: 5);
            }
        }

        private bool TryMoveToNextDequeue(SpinWait spinner, ConcurrentSegment<TItem> currentSegment, int currentHead)
        {
            int nextSequence = currentHead + 1;

            if (Interlocked.CompareExchange(ref _head, nextSequence, currentHead) == currentHead)
            {
                ConcurrentSegment<TItem>? nextTail = Unsafe.As<ConcurrentSegment<TItem>>(currentSegment.NextTail);

                if (nextTail is null)
                {
                    Interlocked.Decrement(ref _head);

                    return false;
                }

                Dequeues.MoveToNextTail();
                Enqueues.AddToHead(currentSegment);                
            }
            else
            {
                spinner.SpinOnce(sleep1Threshold: 5);
            }

            return true;
        }
    }
}