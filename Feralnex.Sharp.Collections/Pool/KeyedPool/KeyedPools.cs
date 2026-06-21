using CommunityToolkit.HighPerformance;
using Feralnex.Sharp.Collections.Extensions;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public static class KeyedPools
    {
        public delegate bool TrySelector<TKey, TElement>(ReadOnlySpan<IKeyedPool<TKey, TElement>> span, out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class;

        private static readonly ConcurrentLazy<Dictionary<Handle, List<IKeyedPool>>> _pools;
        private static readonly ReaderWriterLockSlim _lockSlim;

        // Composite key for dictionary
        public sealed record Handle(Type KeyType, Type ElementType);

        static KeyedPools()
        {
            _pools = new ConcurrentLazy<Dictionary<Handle, List<IKeyedPool>>>(Create);
            _lockSlim = new ReaderWriterLockSlim();
        }

        private static Dictionary<Handle, List<IKeyedPool>> Create()
            => new Dictionary<Handle, List<IKeyedPool>>();

        private static Handle GetHandle<TKey, TElement>()
            where TKey : notnull
            where TElement : class
            => new Handle(typeof(TKey), typeof(TElement));

        public static void Add<TKey, TElement>(IKeyedPool<TKey, TElement> pool)
            where TKey : notnull
            where TElement : class
        {
            Handle handle = new Handle(typeof(TKey), typeof(TElement));
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                if (!Contains(pools, pool))
                    pools.Add(pool);
            }
            else
            {
                pools = new List<IKeyedPool>() { pool };

                _pools.Value.Add(handle, pools);
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();
        }

        public static bool TryAdd<TKey, TElement>(IKeyedPool<TKey, TElement> pool)
            where TKey : notnull
            where TElement : class
        {
            bool added = false;
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                if (!Contains(pools, pool))
                {
                    pools.Add(pool);

                    added = true;
                }
            }
            else
            {
                pools = new List<IKeyedPool>() { pool };

                _pools.Value.Add(handle, pools);

                added = true;
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();

            return added;
        }

        public static bool Remove<TKey, TElement>(IKeyedPool<TKey, TElement> pool)
            where TKey : notnull
            where TElement : class
        {
            bool removed = false;
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                removed = pools.Remove(pool);

                if (pools.Count == 0)
                    _pools.Value.Remove(handle);
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();

            return removed;
        }

        public static int RemoveAll<TKey, TElement>()
            where TKey : notnull
            where TElement : class
        {
            int removedCount = 0;
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                removedCount = pools.Count;

                pools.Clear();
                _pools.Value.Remove(handle);
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();

            return removedCount;
        }

        public static int RemoveAll<TKey, TElement>(Predicate<IKeyedPool<TKey, TElement>> match)
            where TKey : notnull
            where TElement : class
        {
            int removedCount = 0;
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                ref IKeyedPool<TKey, TElement> reference = ref Unsafe.As<IKeyedPool, IKeyedPool<TKey, TElement>>(ref pools.GetItems().DangerousGetReferenceAt(0));
                ReadOnlySpan<IKeyedPool<TKey, TElement>> span = MemoryMarshal.CreateSpan(ref reference, pools.Count);

                for (int index = 0; index < pools.Count; index++)
                {
                    IKeyedPool<TKey, TElement> pool = span.DangerousGetReferenceAt(index);

                    if (match(pool))
                    {
                        pools.Remove(pool);

                        removedCount++;
                    }
                }

                if (pools.Count == 0)
                    _pools.Value.Remove(handle);
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();

            return removedCount;
        }

        public static int RemoveAll(Predicate<Handle> typeMatch, Predicate<IKeyedPool> poolMatch)
        {
            int removedCount = 0;
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;

            if (isReadLockHeld)
                _lockSlim.ExitReadLock();
            if (!isWriteLockHeld)
                _lockSlim.EnterWriteLock();

            int count = _pools.Value.GetCount();
            DictionaryExtensions.Entry<Handle, List<IKeyedPool>>[]? entries = _pools.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Handle, List<IKeyedPool>> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Handle? handle = entry.key;

                    if (typeMatch(handle!))
                    {
                        List<IKeyedPool> pools = entry.value;

                        removedCount += pools.RemoveAll(poolMatch);

                        if (pools.Count == 0)
                            _pools.Value.Remove(entry.key);
                    }
                }
            }

            if (!isWriteLockHeld)
                _lockSlim.ExitWriteLock();
            if (isReadLockHeld)
                _lockSlim.EnterReadLock();

            return removedCount;
        }

        public static bool Contains<TKey, TElement>(IKeyedPool<TKey, TElement> pool)
            where TKey : notnull
            where TElement : class
        {
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            bool result = _pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools)
                && pools.Contains(pool);

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return result;
        }

        private static bool Contains<TKey, TElement>(List<IKeyedPool> pools, IKeyedPool<TKey, TElement> pool)
            where TKey : notnull
            where TElement : class
        {
            ReadOnlySpan<IntPtr> pointers = pools.GetItems().AsPointers();
            IntPtr pointer = Unsafe.As<IKeyedPool<TKey, TElement>, IntPtr>(ref pool);
            int index = pointers.IndexOf(pointer);

            return index > -1;
        }

        public static bool Any<TKey, TElement>()
            where TKey : notnull
            where TElement : class
        {
            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            bool result = _pools.Value.ContainsKey(handle);

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return result;
        }

        public static bool Any(Predicate<Handle> match)
        {
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            int count = _pools.Value.GetCount();
            DictionaryExtensions.Entry<Handle, List<IKeyedPool>>[]? entries = _pools.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Handle, List<IKeyedPool>> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Handle? handle = entry.key;

                    if (match(handle!))
                    {
                        if (shouldLock)
                            _lockSlim.ExitReadLock();

                        return true;
                    }
                }
            }

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return false;
        }

        public static IKeyedPool<TKey, TElement> GetOrAdd<TKey, TElement>(Func<IKeyedPool<TKey, TElement>> onPoolMissing)
            where TKey : notnull
            where TElement : class
        {
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLockRead = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLockRead)
                _lockSlim.EnterReadLock();

            if (UnsafeTryGet(out IKeyedPool<TKey, TElement>? pool))
            {
                if (shouldLockRead)
                    _lockSlim.ExitReadLock();
            }
            else
            {
                if (shouldLockRead || !isWriteLockHeld)
                {
                    _lockSlim.ExitReadLock();
                    _lockSlim.EnterWriteLock();
                }

                if (!UnsafeTryGet(out pool))
                {
                    Handle handle = GetHandle<TKey, TElement>();
                    List<IKeyedPool> pools = _pools.Value.GetOrAdd(handle);
                    pool = onPoolMissing();

                    if (pool == null)
                    {
                        if (!isWriteLockHeld)
                            _lockSlim.ExitWriteLock();

                        throw new ArgumentNullException(nameof(pool));
                    }

                    pools.Add(pool);
                }

                if (!isWriteLockHeld)
                    _lockSlim.ExitWriteLock();
                if (isReadLockHeld)
                    _lockSlim.EnterReadLock();
            }

            return pool!;
        }

        public static IKeyedPool<TKey, TElement> GetOrAdd<TKey, TElement>(TrySelector<TKey, TElement> poolSelector, Func<IKeyedPool<TKey, TElement>> onPoolMissing)
            where TKey : notnull
            where TElement : class
        {
            Handle handle = GetHandle<TKey, TElement>();
            IKeyedPool<TKey, TElement>? pool = default;
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLockRead = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLockRead)
                _lockSlim.EnterReadLock();

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                bool selected = UnsafeTryGet(pools, poolSelector, out pool);

                if (selected)
                {
                    if (shouldLockRead)
                    {
                        _lockSlim.ExitReadLock();
                    }
                }
                else
                {
                    if (shouldLockRead || !isWriteLockHeld)
                    {
                        _lockSlim.ExitReadLock();
                        _lockSlim.EnterWriteLock();
                    }

                    if (!_pools.Value.TryGetValue(handle, out pools))
                    {
                        pools = new List<IKeyedPool>();

                        _pools.Value.Add(handle, pools);
                    }
                    else
                    {
                        selected = UnsafeTryGet(pools, poolSelector, out pool);
                    }

                    if (!selected)
                    {
                        pool = onPoolMissing();

                        if (pool == null)
                        {
                            if (!isWriteLockHeld)
                                _lockSlim.ExitWriteLock();

                            throw new ArgumentNullException(nameof(pool));
                        }

                        pools.Add(pool);
                    }

                    if (!isWriteLockHeld)
                        _lockSlim.ExitWriteLock();
                    if (isReadLockHeld)
                        _lockSlim.EnterReadLock();
                }
            }
            else
            {
                if (shouldLockRead || !isWriteLockHeld)
                {
                    _lockSlim.ExitReadLock();
                    _lockSlim.EnterWriteLock();
                }

                if (_pools.Value.TryGetValue(handle, out pools))
                {
                    bool selected = UnsafeTryGet(pools, poolSelector, out pool);

                    if (!selected)
                    {
                        pool = onPoolMissing();

                        if (pool == null)
                        {
                            if (!isWriteLockHeld)
                                _lockSlim.ExitWriteLock();

                            throw new ArgumentNullException(nameof(pool));
                        }

                        pools.Add(pool);
                    }
                }
                else
                {
                    pools = new List<IKeyedPool>();
                    pool = onPoolMissing();

                    if (pool == null)
                    {
                        if (!isWriteLockHeld)
                            _lockSlim.ExitWriteLock();

                        throw new ArgumentNullException(nameof(pool));
                    }

                    pools.Add(pool);
                    _pools.Value.Add(handle, pools);
                }

                if (!isWriteLockHeld)
                    _lockSlim.ExitWriteLock();
                if (isReadLockHeld)
                    _lockSlim.EnterReadLock();
            }

            return pool!;
        }

        public static bool TryGet<TKey, TElement>(out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class
        {
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            bool result = UnsafeTryGet(out pool);

            if(shouldLock)
                _lockSlim.ExitReadLock();

            return result;
        }

        public static bool TryGet<TKey, TElement>(TrySelector<TKey, TElement> poolSelector, out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class
        {
            if (poolSelector == null)
            {
                pool = default;

                return false;
            }

            Handle handle = GetHandle<TKey, TElement>();
            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            bool selected = UnsafeTryGet(poolSelector, out pool);

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return selected;
        }

        public static bool TryGet(Predicate<Handle> match, out IKeyedPool? pool)
        {
            pool = default;

            if (match == null)
                return false;

            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            int count = _pools.Value.GetCount();
            DictionaryExtensions.Entry<Handle, List<IKeyedPool>>[]? entries = _pools.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Handle, List<IKeyedPool>> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Handle handle = entry.key;

                    if (match(handle))
                    {
                        pool = entry.value.GetItems().DangerousGetReferenceAt(0);

                        if (shouldLock)
                            _lockSlim.ExitReadLock();

                        return true;
                    }
                }
            }

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return false;
        }

        public static bool TryGet(Predicate<Handle> match, Predicate<IKeyedPool> poolMatch, out IKeyedPool? pool)
        {
            pool = default;

            if (match == null)
                return false;

            bool isReadLockHeld = _lockSlim.IsReadLockHeld;
            bool isWriteLockHeld = _lockSlim.IsWriteLockHeld;
            bool shouldLock = !isReadLockHeld && !isWriteLockHeld;

            if (shouldLock)
                _lockSlim.EnterReadLock();

            int count = _pools.Value.GetCount();
            DictionaryExtensions.Entry<Handle, List<IKeyedPool>>[]? entries = _pools.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Handle, List<IKeyedPool>> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Handle handle = entry.key;

                    if (match(handle))
                    {
                        IKeyedPool[] pools = entry.value.GetItems();

                        for (int poolIndex = 0; poolIndex < entry.value.Count; poolIndex++)
                        {
                            IKeyedPool currentPool = pools.DangerousGetReferenceAt(poolIndex);

                            if (poolMatch(currentPool))
                            {
                                pool = currentPool;

                                if (shouldLock)
                                    _lockSlim.ExitReadLock();

                                return true;
                            }
                        }
                    }
                }
            }

            if (shouldLock)
                _lockSlim.ExitReadLock();

            return false;
        }

        public static bool UnsafeTryGet<TKey, TElement>(out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class
        {
            Handle handle = GetHandle<TKey, TElement>();

            pool = default;

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
            {
                var firstPool = pools.GetItems().DangerousGetReferenceAt(0);

                pool = Unsafe.As<IKeyedPool<TKey, TElement>>(firstPool);

                return true;
            }

            return false;
        }

        public static bool UnsafeTryGet<TKey, TElement>(TrySelector<TKey, TElement> poolSelector, out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class
        {
            pool = default;

            if (poolSelector == null)
                return false;

            Handle handle = GetHandle<TKey, TElement>();
            bool selected = false;

            if (_pools.Value.TryGetValue(handle, out List<IKeyedPool>? pools))
                selected = UnsafeTryGet(pools, poolSelector, out pool);

            return selected;
        }

        public static bool UnsafeTryGet<TKey, TElement>(List<IKeyedPool> pools, TrySelector<TKey, TElement> poolSelector, out IKeyedPool<TKey, TElement>? pool)
            where TKey : notnull
            where TElement : class
        {
            ref IKeyedPool<TKey, TElement> reference = ref Unsafe.As<IKeyedPool, IKeyedPool<TKey, TElement>>(ref pools.GetItems().DangerousGetReferenceAt(0));
            ReadOnlySpan<IKeyedPool<TKey, TElement>> span = MemoryMarshal.CreateSpan(ref reference, pools.Count);

            return poolSelector(span, out pool);
        }
    }
}
