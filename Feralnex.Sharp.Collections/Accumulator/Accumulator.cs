using Feralnex.Sharp.Extensions;
using System;
using System.Runtime.CompilerServices;

namespace Feralnex.Sharp.Collections
{
    public partial class Accumulator
    {
        private Queue _queue;
        private bool _inBigEndian;

        public bool InBigEndian => _inBigEndian;
        public int UnreadCount => _queue.Count;

        public Accumulator() : this(SegmentSettings.Size, ByteOrderSettings.InBigEndian) { }

        public Accumulator(int segmentSize) : this(segmentSize, ByteOrderSettings.InBigEndian) { }

        public Accumulator(bool inBigEndian) : this(SegmentSettings.Size, inBigEndian) { }

        public Accumulator(int segmentSize, bool inBigEndian)
        {
            _queue = new Queue(segmentSize);
            _inBigEndian = inBigEndian;
        }

        public Accumulator(Span<byte> bytes, int segmentSize) : this(segmentSize)
        {
            Add(bytes);
        }

        public Accumulator(Span<byte> bytes, bool inBigEndian) : this(inBigEndian)
        {
            Add(bytes);
        }

        public Accumulator(Span<byte> bytes, int segmentSize, bool inBigEndian) : this(segmentSize, inBigEndian)
        {
            Add(bytes);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGetDataLength(out int length)
        {
            int lengthSize = sizeof(int);
            if (_queue.Count < lengthSize)
            {
                length = default;

                return false;
            }

            Span<byte> encodedLength = stackalloc byte[lengthSize];
            _queue.Peek(encodedLength);

            length = encodedLength.ToValue<int>(0, _inBigEndian);

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsCompleteData()
        {
            int lengthSize = sizeof(int);
            if (_queue.Count < lengthSize)
                return false;

            Span<byte> encodedLength = stackalloc byte[lengthSize];
            _queue.Peek(encodedLength);

            int length = encodedLength.ToValue<int>(0, _inBigEndian);
            int queueCount = _queue.Count - lengthSize;

            return length <= queueCount;
        }

        public bool TryExtractData(Span<byte> destination)
        {
            int lengthSize = sizeof(int);

            if (_queue.Count < lengthSize)
                return false;

            Span<byte> lengthSpan = stackalloc byte[lengthSize];

            _queue.Peek(lengthSpan);

            int destinationSize = destination.Length;
            int length = lengthSpan.ToValue<int>(0, _inBigEndian);
            int queueCount = _queue.Count - lengthSize;

            if (length <= queueCount && destinationSize >= length)
            {
                _queue.Skip(lengthSize);
                _queue.Dequeue(destination);

                return true;
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Add(ReadOnlySpan<byte> values)
        {
            _queue.Enqueue(values);

            return values.Length;
        }
    }
}
