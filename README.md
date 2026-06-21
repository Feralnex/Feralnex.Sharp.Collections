# About

A .NET 10.0 library of custom high-performance collection types — buffers, queues, pools, segments, native memory lists, unsafe BCL extensions, and supporting infrastructure. Built on [Feralnex.Sharp](https://github.com/Feralnex/Feralnex.Sharp) low-level utilities. All types live in `namespace Feralnex.Sharp.Collections`. Extension methods are in `namespace Feralnex.Sharp.Collections.Extensions`.

---

## Buffer\<TItem\> : IBuffer\<TItem\>

A simple fixed-size collection that writes elements at the Tail position and reads elements at the Head position.

```csharp
public interface IBuffer<TItem>
{
    int Head { get; }
    int Tail { get; }
    int Count { get; }
    int Size { get; }

    void Write(TItem item, bool moveTail = true);
    bool TryWrite(TItem item, bool moveTail = true);
    TItem Read(bool moveHead = true);
    bool TryRead(out TItem? item, bool moveHead = true);
}
```

```csharp
public class Buffer<TItem> : IBuffer<TItem>
{
    public Buffer(int size);
    // All IBuffer<TItem> members — virtual.
}
```

---

## Segment\<TItem\> : Buffer\<TItem\>, ISegment\<TItem\>

A buffer extended with NextHead / NextTail links for building linked chains of segments.

```csharp
public interface ISegment<TItem> : IBuffer<TItem>
{
    ISegment<TItem>? NextHead { get; set; }
    ISegment<TItem>? NextTail { get; set; }
}
```

Constructors:
- `Segment()` — size from `SegmentSettings.Size`
- `Segment(int size)`

## ConcurrentSegment\<TItem\> : Segment\<TItem\>

Thread-safe variant. Uses `Volatile` reads on Head/Tail and CAS-based spin-wait for TryWrite/TryRead.

> **Additional members:**  
> `int Sequence { get; }` — current generation sequence used by the queue  
> `void FreezeForEnqueue()` — freeze for enqueue operations  
> `void UnfreezeForEnqueue(int nextSequence)`

Constructors:
- `ConcurrentSegment(int size)`
- `ConcurrentSegment(int size, int sequence)`

---

## Segments\<TItem\> : ISegments\<TItem\>

A collection of two unidirectional branches of stored segments used in the custom queue implementation.

```csharp
public interface ISegments<TItem>
{
    ISegment<TItem> Head { get; }
    ISegment<TItem> Tail { get; }

    void AddToHead(ISegment<TItem> segment);
    void AddToTail(ISegment<TItem> segment);
    void MoveToNextHead();
    void MoveToNextTail();
}
```

---

## Queue\<TItem\> : IQueue\<TItem\>

A queue that reuses allocated memory without deallocating — it only grows and never shrinks. Consists of segments that are reused, or new ones allocated in case of memory shortage.

```csharp
public interface IQueue<TItem>
{
    int Count { get; }

    void Enqueue(TItem item);
    bool TryEnqueue(TItem item);
    TItem Dequeue();
    bool TryDequeue(out TItem? item);
    TItem Peek();
    bool TryPeek(out TItem? item);
}
```

## ConcurrentQueue\<TItem\> : Queue\<TItem\>

Thread-safe variant with `ConcurrentSegment<TItem>` and spin-wait coordination.

---

## Accumulator

A message-framing buffer that accumulates raw bytes and extracts length-prefixed messages. Supports big/little-endian framing.

```csharp
public partial class Accumulator
{
    public bool InBigEndian { get; }
    public int UnreadCount { get; }

    public Accumulator();
    public Accumulator(int segmentSize);
    public Accumulator(bool inBigEndian);
    public Accumulator(int segmentSize, bool inBigEndian);
    public Accumulator(Span<byte> bytes, int segmentSize);
    public Accumulator(Span<byte> bytes, bool inBigEndian);
    public Accumulator(Span<byte> bytes, int segmentSize, bool inBigEndian);

    public bool TryGetDataLength(out int length);
    public bool ContainsCompleteData();
    public bool TryExtractData(Span<byte> destination);
    public int Add(ReadOnlySpan<byte> values);
}
```

---

## NativeList\<TElement\>

Manages unmanaged memory directly via `NativeMemory.AllocZeroed`. Maintains a reverse-lookup cache for safe conversions between `IntPtr` and `NativeList<TElement>`.

```csharp
public class NativeList<TElement> where TElement : unmanaged
{
    public nuint Size { get; }

    public NativeList(nuint size);

    public static implicit operator NativeList<TElement>(IntPtr pointer);
    public static implicit operator IntPtr(NativeList<TElement> nativeList);
}
```

---

## Selection\<TTarget\>, References\<TTarget\>, Values\<TTarget\>

An abstract selection mechanism built on `Maybe<TTarget>` (from Feralnex.Sharp). Supports "some"/"none" branching with functional-style `IfSome`/`IfNone`/`Match`.

- **`References<TTarget>`** — concrete selection for reference types; filters null entries via pointer checks.
- **`Values<TTarget>`** — concrete selection for value types; includes all values without filtering.

```csharp
public abstract class Selection<TTarget>
{
    public bool HasSome { get; }
    public int Count { get; }

    public bool TryGet(out TTarget target);
    public bool TryGetAt(int index, out TTarget target);
    public ReadOnlySpan<TTarget> GetAll();
    public void Clear();

    public void IfSome(Action action);
    public void IfNone(Action action);
    public TRet Match<TRet>(Func<TRet> onNone, Func<Selection<TTarget>, TRet> onSome);
}
```

---

## Pooling System

### IPool / IPool\<TElement\>

```csharp
public interface IPool
{
    bool IsThreadSafe { get; }
    int Count { get; }
    object? Acquire();
    object Acquire(Func<object> createNewOverride);
    bool TryAcquire(out object? element);
    bool TryAcquire(out object? element, Func<object> createNewOverride);
    void Release(object element);
    bool TryRelease(object element);
}

public interface IPool<TElement> : IPool where TElement : class
{
    new TElement? Acquire();
    new TElement Acquire(Func<TElement> createNewOverride);
    bool TryAcquire(out TElement? element);
    bool TryAcquire(out TElement? element, Func<TElement> createNewOverride);
    void Release(TElement element);
    bool TryRelease(TElement element);
}
```

- **`Pool<TElement>`** — basic pool using a queue; `IsThreadSafe` = `false`.
- **`ConcurrentPool<TElement>`** — thread-safe variant using `ConcurrentQueue`.

**Static registry:** `Pools` — global pool management by element type (`Add`, `TryAdd`, `GetOrAdd`, `Remove`, selectors).

---

### IKeyedPool / IKeyedPool\<TKey, TElement\>

```csharp
public interface IKeyedPool
{
    bool IsThreadSafe { get; }
    int Count(object key);
    object Acquire(object key);
    object Acquire(object key, Func<object, object> createNewOverride);
    // ...
}

public interface IKeyedPool<TKey, TElement> : IKeyedPool
    where TKey : notnull
    where TElement : class
{
    int Count(TKey key);
    TElement Acquire(TKey key);
    // ...
}
```

- **`KeyedPool<TKey, TElement>`** — key-to-queue bucket mapping; `IsThreadSafe` = `false`.
- **`ConcurrentKeyedPool<TKey, TElement>`** — thread-safe using `ConcurrentDictionary` / `ConcurrentQueue`.

**Static registry:** `KeyedPools` — global keyed-pool management by composite key-type/element-type handles.

---

## Settings

### Settings (static)

A lightweight settings registry. Consumers register POCO option objects at startup; library modules retrieve them via `TryGet` or `DangerousTryGet` (unsafe cast fast-path).

```csharp
public static partial class Settings
{
    public static bool TryAdd<TSettings>(TSettings settings) where TSettings : class;
    public static bool TryRemove<TSettings>() where TSettings : class;
    public static bool Contains<TSettings>();
    public static bool TryGet<TSettings>(out TSettings? settings) where TSettings : class;
    public static bool DangerousTryGet<TSettings>(out TSettings? settings) where TSettings : class;
    public static void Clear();
}
```

**DI integration:** `ConfigureSettings<TSettings>(this IServiceCollection, IConfigurationSection)` — registers `IOptions<TSettings>` and an `ISettings` hosted service that captures options at startup.

### SegmentOptions / SegmentSettings

```csharp
public class SegmentOptions
{
    public int Size { get; init; }
}

public static partial class SegmentSettings
{
    public static int Size { get; }
}
```

`SegmentSettings.Size` reads from `Settings.DangerousTryGet<SegmentOptions>()` if registered; falls back to `IntPtr.Size * Constants.ByteSizeInBits`.

### ByteOrderOptions / ByteOrderSettings

```csharp
public class ByteOrderOptions
{
    public bool InBigEndian { get; init; }
}

public static partial class ByteOrderSettings
{
    public static bool InBigEndian { get; }
}
```

`ByteOrderSettings.InBigEndian` reads from `Settings.DangerousTryGet<ByteOrderOptions>()` if registered; defaults to `false`.

---

## Extensions (`Feralnex.Sharp.Collections.Extensions`)

### DictionaryExtensions

Unsafe extension methods that interact with the internal fields of `Dictionary<TKey, TValue>` via pointer casting. Dependent on process architecture (x64 vs x86).

```csharp
public struct Entry<TKey, TValue> where TKey : notnull
{
    public uint hashCode;
    public int next;
    public TKey key;
    public TValue value;
}
```

| Method | Description |
|---|---|
| `GetOrAdd(key)` | Get value or add default `TValue` |
| `GetOrAdd(key, onMissingKey)` | Get value or add via delegate |
| `GetBuckets / SetBuckets` | Access / replace internal bucket array |
| `GetEntries / SetEntries` | Access / replace internal entries array |
| `TryGetFastModMultiplier / TrySetFastModMultiplier` | Fast modulus multiplier (x64 only) |
| `GetCount / SetCount` | Internal count field |
| `GetFreeCount / SetFreeCount` | Internal free count |
| `GetFreeList / SetFreeList` | Internal free list index |
| `GetVersion / SetVersion` | Internal version (enumerator validation) |
| `GetComparer / SetComparer` | Equality comparer |
| `GetKeys / SetKeys` | Key collection |
| `GetValues / SetValues` | Value collection |

### ListExtensions

Unsafe extensions that access the internal array, count, and version fields of `List<T>`.

| Method | Description |
|---|---|
| `GetItems<TTarget>(list)` | Internal `_items` array |
| `SetItems<TTarget>(list, value)` | Replace internal array |
| `GetCount<TTarget>(list)` | Internal `_size` field |
| `SetCount<TTarget>(list, value)` | Set internal `_size` |
| `GetVersion<TTarget>(list)` | Internal `_version` (enumerator validation) |
| `SetVersion<TTarget>(list, value)` | Set internal `_version` |
| `GetWithTheLeastCountOrAdd<TCollection>(list, maxSize, onCollectionsFull)` | Find least-loaded collection or create new |

### ArrayExtensions

SIMD-accelerated byte swapping and pointer-level array casting.

| Method | Description |
|---|---|
| `AsPointers<TType>(array)` | Cast `TType[]` → `IntPtr[]` (reference types only) |
| `TrySwap(source, sourceIndex, destination, destinationIndex, length)` | Bounds-checked byte swap |
| `DangerousSwap(source, sourceIndex, destination, destinationIndex, length)` | Unchecked swap using Vector512 / Vector256 / Vector128 intrinsics, with fallback to `ulong`/`uint`/`ushort`/`byte` |

### SpanExtensions

Numeric search and unsafe character copy.

| Method | Description |
|---|---|
| `IndexOfAnyNumberExcept<TValue>(span, value)` | First index ≠ value (`INumber<TValue>`) |
| `IndexOfAnyNumberExcept<TValue>(span, value, offset)` | Same, starting at offset |
| `CopyTo(ReadOnlySpan<char> source, sbyte* destination)` | ASCII-encode span into unmanaged buffer (non-ASCII → `'?'`, null-terminated) |
