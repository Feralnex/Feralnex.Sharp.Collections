using System;
using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public sealed class ConcurrentIdPool
    {
        private readonly int _maxId;
        private readonly ConcurrentQueue<int> _freeIds;

        private int _nextId;

        public ConcurrentIdPool() : this(SegmentSettings.Size) { }

        public ConcurrentIdPool(int maxId = int.MaxValue) : this(SegmentSettings.Size, maxId) { }

        public ConcurrentIdPool(int segmentSize, int maxId = int.MaxValue)
        {
            if (maxId < 0)
                throw new ArgumentOutOfRangeException(nameof(maxId));

            _maxId = maxId;
            _freeIds = new ConcurrentQueue<int>(segmentSize);
            _nextId = 0;
        }

        /// <summary>
        /// Tries to get an ID from the pool.
        /// Returns false if the pool is exhausted.
        /// </summary>
        public bool TryRent(out int id)
        {
            // 1. Prefer reusing returned IDs
            if (_freeIds.TryDequeue(out id))
                return true;

            // 2. Otherwise allocate a new one
            int newId = Interlocked.Increment(ref _nextId);
            if (newId > _maxId)
            {
                // roll back if we overshoot (best-effort; may overshoot once)
                Interlocked.Decrement(ref _nextId);
                id = default;

                return false;
            }

            id = newId;
            return true;
        }

        /// <summary>
        /// Returns an ID back to the pool for reuse.
        /// </summary>
        public void Return(int id)
        {
            if (id < 0 || id > _maxId)
                throw new ArgumentOutOfRangeException(nameof(id));

            _freeIds.Enqueue(id);
        }
    }

}
