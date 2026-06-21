using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Collections
{
    public partial class Accumulator
    {
        private class Queue : Queue<byte>
        {
            public Queue() : base() { }

            public Queue(int segmentSize) : base(segmentSize) { }

            public void Enqueue(ReadOnlySpan<byte> source)
            {
                int count = Count;
                Segment head = Unsafe.As<Segment>(Enqueues.Head);
                ReadOnlySpan<byte> span = source;
                int writeCount = span.Length;
                int savedCount = default;

                while (savedCount < writeCount)
                {
                    if (head.TryWrite(span, out int currentSaveCount))
                    {
                        span = span[currentSaveCount..];
                        savedCount += currentSaveCount;
                    }
                    else
                    {
                        MoveToNextEnqueue();

                        head = Unsafe.As<Segment>(Enqueues.Head);
                    }
                }

                Count = count + savedCount;
            }

            public void Dequeue(Span<byte> destination)
            {
                if (!TryDequeue(destination))
                    throw new InvalidOperationException();
            }

            public bool TryDequeue(Span<byte> destination)
            {
                int count = Count;
                int readCount = destination.Length;
                if (readCount > count)
                    return false;

                Segment head = Unsafe.As<Segment>(Dequeues.Head);
                Span<byte> span = destination;
                int index = default;
                bool dequeued;

                do
                {
                    dequeued = head.TryRead(span, index, out int currentReadCount);
                    if (!dequeued && TryMoveToNextDequeue())
                        dequeued = head.TryRead(span, index, out currentReadCount);

                    if (dequeued)
                        index += currentReadCount;
                }
                while (dequeued && index < readCount);

                Count = count - readCount;

                return true;
            }

            public void Peek(Span<byte> destination)
            {
                if (!TryPeek(destination))
                    throw new InvalidOperationException();
            }

            public bool TryPeek(Span<byte> destination)
            {
                int count = Count;
                int readCount = destination.Length;
                if (readCount > count)
                    return false;

                Segment head = Unsafe.As<Segment>(Dequeues.Head);
                Span<byte> span = destination;
                int index = default;
                bool peeked;

                do
                {
                    peeked = head.TryRead(span, index, out int currentReadCount, moveHead: false);
                    if (!peeked && head.NextTail is not null)
                    {
                        head = Unsafe.As<Segment>(head.NextTail);
                        peeked = head.TryRead(span, index, out currentReadCount, moveHead: false);
                    }

                    if (peeked)
                        index += currentReadCount;
                }
                while (peeked && index < readCount);

                return true;
            }

            public void Skip(int count)
            {
                if (!TrySkip(count))
                    throw new InvalidOperationException();
            }

            public bool TrySkip(int skipCount)
            {
                int count = Count;
                if (skipCount > count)
                    return false;

                Segment head = Unsafe.As<Segment>(Dequeues.Head);
                int currentCount = skipCount;
                bool skipped;

                do
                {
                    skipped = head.TrySkip(currentCount, out int currentSkipCount);
                    if (!skipped && TryMoveToNextDequeue())
                        skipped = head.TrySkip(currentCount, out currentSkipCount);

                    if (skipped)
                        currentCount -= currentSkipCount;
                }
                while (skipped && currentCount > 0);

                Count = count - skipCount;

                return true;
            }

            protected override ISegment<byte> InitializeRoot(int segmentSize)
                => new Segment(segmentSize);
        }
    }
}