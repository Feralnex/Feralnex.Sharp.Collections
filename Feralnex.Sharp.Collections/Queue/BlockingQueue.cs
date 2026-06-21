using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public class BlockingQueue<TType> : IQueue<TType>
    {
        private readonly SemaphoreSlim _semaphore;
        private readonly ConcurrentQueue<TType> _queue;

        public bool IsEmpty => _queue.Count == 0;
        public int Count => _queue.Count;

        public BlockingQueue() : this(SegmentSettings.Size) { }

        public BlockingQueue(int segmentSize)
        {
            _semaphore = new SemaphoreSlim(0);
            _queue = new ConcurrentQueue<TType>(segmentSize);
        }

        public BlockingQueue(TType item) : this(item, SegmentSettings.Size) { }

        public BlockingQueue(TType item, int segmentSize) : this(segmentSize)
        {
            Enqueue(item);
        }

        public void Enqueue(TType item)
        {
            _queue.Enqueue(item);

            _semaphore.Release();
        }

        public bool TryEnqueue(TType item)
        {
            if (!_queue.TryEnqueue(item))
                return false;

            _semaphore.Release();

            return true;
        }

        public TType Dequeue()
        {
            _semaphore.Wait();

            return _queue.Dequeue();
        }

        public bool TryDequeue(out TType? value)
        {
            _semaphore.Wait();

            return _queue.TryDequeue(out value);
        }

        public TType Peek()
            => _queue.Peek();

        public bool TryPeek(out TType? item)
            => _queue.TryPeek(out item);

        public void Release()
        {
            _semaphore.Release();
        }
    }
}
