using System;

namespace Feralnex.Sharp.Collections
{
    public class ConcurrentPool<TElement> : Pool<TElement>
        where TElement : class
    {
        public override bool IsThreadSafe => true;

        public ConcurrentPool() : this(SegmentSettings.Size) { }

        public ConcurrentPool(int segmentSize) : base(segmentSize) { }

        public ConcurrentPool(Func<TElement> onCreateNew) : this(onCreateNew, SegmentSettings.Size) { }

        public ConcurrentPool(Func<TElement> onCreateNew, int segmentSize) : base(onCreateNew, segmentSize) { }

        protected override IQueue<TElement> InitializeQueue()
            => new ConcurrentQueue<TElement>();

        protected override IQueue<TElement> InitializeQueue(int segmentSize)
            => new ConcurrentQueue<TElement>(segmentSize);
    }
}
