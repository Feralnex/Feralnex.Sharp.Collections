using CommunityToolkit.HighPerformance;
using Feralnex.Sharp.Collections.Extensions;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Feralnex.Sharp.Collections
{
    public static partial class Singletons
    {
        private static Lazy<Dictionary<Type, object>> _singletons;
        private static ReaderWriterLockSlim _lockSlim;

        static Singletons()
        {
            _singletons = new Lazy<Dictionary<Type, object>>(Create);
            _lockSlim = new ReaderWriterLockSlim();
            _gate = Gate.Closed;

            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
        }

        private static Dictionary<Type, object> Create()
            => new Dictionary<Type, object>();

        public static void Add<TType>(TType instance)
            where TType : class
        {
            ArgumentNullException.ThrowIfNull(instance);

            Type handle = typeof(TType);

            _lockSlim.EnterWriteLock();

            if (_singletons.Value.ContainsKey(handle))
            {
                _lockSlim.ExitWriteLock();

                throw new InvalidOperationException();
            }

            _singletons.Value[handle] = instance;

            _lockSlim.ExitWriteLock();
        }

        public static bool TryAdd<TType>(TType instance)
            where TType : class
        {
            Type handle = typeof(TType);

            _lockSlim.EnterWriteLock();

            bool added = _singletons.Value.TryAdd(handle, instance);

            _lockSlim.ExitWriteLock();

            return added;
        }

        public static bool Remove<TType>()
            where TType : class
        {
            Type handle = typeof(TType);

            _lockSlim.EnterWriteLock();

            bool removed = _singletons.Value.Remove(handle);

            _lockSlim.ExitWriteLock();

            return removed;
        }

        public static int RemoveAll(Predicate<Type> match)
        {
            if (match == null)
                return 0;

            int removedCount = 0;

            _lockSlim.EnterWriteLock();

            int count = _singletons.Value.GetCount();
            DictionaryExtensions.Entry<Type, object>[]? entries = _singletons.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Type, object> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Type type = entry.key;

                    if (match(type))
                    {
                        _singletons.Value.Remove(type);

                        removedCount++;
                    }
                }
            }

            _lockSlim.ExitWriteLock();

            return removedCount;
        }

        public static bool Contains<TType>()
            where TType : class
        {
            Type handle = typeof(TType);

            _lockSlim.EnterReadLock();

            bool exists = _singletons.Value.ContainsKey(handle);

            _lockSlim.ExitReadLock();

            return exists;
        }

        public static bool Any(Predicate<Type> match)
        {
            if (match == null)
                return false;

            _lockSlim.EnterReadLock();

            int count = _singletons.Value.GetCount();
            DictionaryExtensions.Entry<Type, object>[]? entries = _singletons.Value.GetEntries();

            for (int index = 0; index < count; index++)
            {
                ref DictionaryExtensions.Entry<Type, object> entry = ref entries!.DangerousGetReferenceAt(index);

                if (entry.next >= -1)
                {
                    Type type = entry.key;

                    if (match(type))
                    {
                        _lockSlim.ExitReadLock();

                        return true;
                    }
                }
            }

            _lockSlim.ExitReadLock();

            return false;
        }

        public static bool TryGet<TType>(out TType? singleton)
            where TType : class
        {
            Type handle = typeof(TType);

            _lockSlim.EnterReadLock();

            bool found = _singletons.Value.TryGetValue(handle, out object? storedSingleton);

            _lockSlim.ExitReadLock();

            singleton = found
                ? Unsafe.As<TType>(storedSingleton)
                : default;

            return found;
        }

        public static TType GetOrAdd<TType>(Func<TType> onSingletonMissing)
            where TType : class
        {
            ArgumentNullException.ThrowIfNull(onSingletonMissing);

            Type handle = typeof(TType);

            _lockSlim.EnterReadLock();

            if (_singletons.Value.TryGetValue(handle, out object? singleton))
            {
                _lockSlim.ExitReadLock();

                return (TType)singleton;
            }

            _lockSlim.ExitReadLock();
            _lockSlim.EnterWriteLock();

            if (!_singletons.Value.TryGetValue(handle, out singleton))
            {
                singleton = onSingletonMissing();

                if (singleton == null)
                {
                    _lockSlim.ExitWriteLock();

                    throw new ArgumentNullException(nameof(singleton));
                }

                _singletons.Value[handle] = singleton;
            }

            _lockSlim.ExitWriteLock();

            return Unsafe.As<TType>(singleton);
        }

        public static void Clear()
        {
            _lockSlim.EnterWriteLock();

            _singletons.Value.Clear();

            _lockSlim.ExitWriteLock();
        }

        private static bool TryAdd(ISingleton singleton)
            => _singletons.Value.TryAdd(singleton.Type, singleton.Content);

        private static void OnProcessExit(object? sender, EventArgs eventArgs)
        {
            AppDomain.CurrentDomain.ProcessExit -= OnProcessExit;

            _singletons.Value.Clear();
        }
    }
}
