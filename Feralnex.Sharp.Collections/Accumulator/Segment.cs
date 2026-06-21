using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Collections
{
    public partial class Accumulator
    {
        private class Segment : Segment<byte>
        {
            public Segment(int size) : base(size) { }

            [MethodImpl]
            public bool TryWrite(ReadOnlySpan<byte> source, out int saveCount, bool moveTail = true)
            {
                int head = Head;
                int tail = Tail;
                int size = Size;

                if ((tail - size) == head)
                {
                    saveCount = default;

                    return false;
                }

                int tailIndex = tail % size;
                int freeCount = head + size - tail;

                saveCount = source.Length;
                if (saveCount > freeCount)
                    saveCount = freeCount;

                int firstRange = Math.Min(saveCount, size - tailIndex);
                source[..firstRange].CopyTo(new Span<byte>(Items, tailIndex, firstRange));

                int secondRange = saveCount - firstRange;
                if (secondRange > 0)
                    source[firstRange..].CopyTo(new Span<byte>(Items, 0, secondRange));

                if (moveTail)
                    Tail = tail + saveCount;

                return true;
            }

            public bool TryRead(Span<byte> destination, int startIndex, out int readCount, bool moveHead = true)
            {
                int head = Head;
                int tail = Tail;
                int size = Size;

                if (head == tail)
                {
                    readCount = default;

                    return false;
                }

                int headIndex = head % size;
                int available = tail - head;

                destination = destination[startIndex..];
                readCount = destination.Length;
                if (readCount > available)
                    readCount = available;

                int firstRange = Math.Min(readCount, size - headIndex);
                new ReadOnlySpan<byte>(Items, headIndex, firstRange).CopyTo(destination[..firstRange]);

                int secondRange = readCount - firstRange;
                if (secondRange > 0)
                    new ReadOnlySpan<byte>(Items, 0, secondRange).CopyTo(destination[firstRange..]);

                if (moveHead)
                    Head = head + readCount;

                return true;
            }


            public bool TrySkip(int count, out int skipCount)
            {
                int head = Head;
                int tail = Tail;

                if (head == tail)
                {
                    skipCount = default;

                    return false;
                }

                int available = tail - head;

                skipCount = count;
                if (skipCount > available)
                    skipCount = available;

                Head = head + skipCount;

                return true;
            }
        }
    }
}
