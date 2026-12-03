# `Singleton`

**Namespace** `TPF.Core`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Singleton.cs`  
**Kind** `public static class` (`Singleton`, `Singleton<TSingleton>`)

## 0.1

`2026/12/04`

Two static classes that add a single-instance layer on top of the `Class<TClass>` registry. The non-generic `Singleton` exposes internal process hooks; the generic `Singleton<TSingleton>` holds the current instance, ticks it, replaces it and publishes lifecycle events.

### `Singleton`

#### Declaration

```csharp
public static class Singleton
```

#### Members

| Member | Signature | Description |
| --- | --- | --- |
| `Initialize` | `internal static void Initialize()` | Reserved process-wide hook; currently empty. |
| `Dispose` | `internal static void Dispose()` | Reserved process-wide hook; currently empty. |

Both members are internal, carry no behavior in this version and are not part of the public API surface.

### `Singleton<TSingleton>`

#### Declaration

```csharp
public static class Singleton<TSingleton> where TSingleton : class, ISingleton
```

#### Nested types

| Type | Declaration | Description |
| --- | --- | --- |
| `SingletonReplaceContext` | `public record SingletonReplaceContext(Guid Older, Guid Newer)` | Replacement history entry holding the previous and the new instance GUIDs. |

#### Properties

| Property | Type | Access | Description |
| --- | --- | --- | --- |
| `ClassInstance` | `TSingleton?` | get, private set | Current instance, or `null` before `Initialize` and after `Dispose`. |

#### Events

| Event | Type | Raised by |
| --- | --- | --- |
| `SingletonInitialized` | `Action<TSingleton>` | `Initialize` |
| `SingletonReplaced` | `Action<TSingleton>` | `ReplaceClassInstance` (both overloads) |
| `SingletonDisposed` | `Action` | `Dispose` |

#### Methods

##### `static void Initialize(Func<Guid, int, TSingleton> singleton_constructor, params object[] args)`

1. Throws `InvalidOperationException` when `ClassInstance` is not `null`.
2. Clears the replacement history.
3. Registers `singleton_constructor` with `Class<TSingleton>`.
4. Constructs the instance through `Class<TSingleton>.Construct(args)`.
5. Raises `SingletonInitialized`.

##### `static void Simulate(TimeSnapshot time_snapshot)`

Calls `ClassInstance?.Tick(time_snapshot)`. Safe before initialization and after disposal: the call is a no-op when no instance exists.

##### `static void Dispose()`

1. Throws `InvalidOperationException` when `ClassInstance` is `null`.
2. Calls the instance's `Deconstruct()`.
3. Sets `ClassInstance` to `null`.
4. Raises `SingletonDisposed`.

##### `static void ReplaceConstructor(Func<Guid, int, TSingleton> new_singleton_constructor)`

Replaces the factory registered with `Class<TSingleton>` without touching the current instance; the next construction or replacement uses the new factory.

##### `static void ReplaceClassInstance(Func<Guid, int, TSingleton> new_singleton_constructor, params object[] args)`

Registers the new factory, then replaces the instance:

1. Captures the current GUID, or `Guid.Empty` when no instance exists.
2. Calls `Deconstruct()` on the current instance, if any.
3. Constructs a new instance through `Class<TSingleton>`.
4. Appends a `SingletonReplaceContext(old, new)` to the replacement history.
5. Raises `SingletonReplaced`.

##### `static void ReplaceClassInstance(params object[] args)`

Same as the overload above but keeps the currently registered factory.

#### Exceptions

| Member | Condition | Exception |
| --- | --- | --- |
| `Initialize` | Instance already exists | `InvalidOperationException` |
| `Initialize` | `Class.Initialize()` not called, or no constructor registered | `InvalidOperationException` (from `Class<TSingleton>.Construct`) |
| `Dispose` | No instance exists | `InvalidOperationException` |
| `ReplaceClassInstance` | `Class.Initialize()` not called, no constructor registered, or factory returned `null` | `InvalidOperationException` (from `Class<TSingleton>.Construct`) |

#### Remarks

- Replacement history is a `Dictionary<int, SingletonReplaceContext>` keyed by entry count; it grows with every replacement and is cleared only by `Initialize`.
- `Dispose` and `ReplaceClassInstance` call the instance's `Deconstruct` but never `Class<TSingleton>.Deconstruct(guid)`, so registry entries created by `Class<TClass>.Construct` accumulate until they are removed explicitly.
- Events are static per closed generic type. They are never cleared by `Dispose`; subscribers must unsubscribe themselves.
- `ReplaceClassInstance` does not require an existing instance: with no current instance the recorded `Older` GUID is `Guid.Empty`, and only `SingletonReplaced` fires, never `SingletonInitialized`.
- `Initialize` clears the replacement history but does not clear stale `Class<TSingleton>` registry entries from an earlier session.
- Not thread-safe; all members are expected on the main thread.

### Example

```csharp
Class.Initialize();

Singleton<GameLoop>.Initialize(GameLoop.Construction);
Singleton<GameLoop>.Simulate(new TimeSnapshot(0, 0, 0.02f, 0.0f, 0.0f));

Singleton<GameLoop>.ReplaceClassInstance();
Singleton<GameLoop>.Dispose();

Class.Dispose();
```

### See also

- [`ISingleton`](./Api/ISingleton.md)
- [`Class`](./Class.md)
- [`IClass`](./Api/IClass.md)
- [`TimeSnapshot`](./TimeSnapshot.md)
