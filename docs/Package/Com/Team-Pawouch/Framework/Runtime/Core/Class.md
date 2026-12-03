# `Class`

**Namespace** `TPF.Core`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Class.cs`  
**Kind** `public static class` (`Class`, `Class<TClass>`)

## 0.1

`2026/12/04`

Two static classes that form the framework's object registry. The non-generic `Class` owns the initialization flag and the global serial counter; the generic `Class<TClass>` owns a per-type registry that maps GUIDs and serial numbers to live instances and drives their `Construct` / `Deconstruct` lifecycle.

### `Class`

#### Declaration

```csharp
public static class Class
```

#### Methods

##### `static void Initialize()`

Starts a registry session: sets the serial counter to `0` and marks the registry as initialized.

| Exception | Condition |
| --- | --- |
| `InvalidOperationException` | The registry is already initialized. |

##### `static void Dispose()`

Ends the session: resets the serial counter to `0` and clears the initialization flag.

| Exception | Condition |
| --- | --- |
| `InvalidOperationException` | The registry has not been initialized. |

##### `internal static int IncrementClassSerialCounterInternal()`

Reserves the next serial number and advances the counter. Internal to the assembly; called by `Class<TClass>.Construct`.

- Returns the value of the counter before the increment, so the first serial handed out after `Initialize()` is `0`.
- Throws `InvalidOperationException` when the registry has not been initialized.

#### Remarks

- `Class.Dispose()` does not touch the per-type registries held by `Class<TClass>`; instances registered there stay reachable and their keys stay allocated in those dictionaries.
- Because `Dispose()` resets the counter, a later `Initialize()` restarts serials at `0` while entries from the previous session may still exist. Callers are responsible for deconstructing instances before restarting a session.
- The class is not thread-safe; initialization, disposal and serial allocation are expected on one thread.

### `Class<TClass>`

#### Declaration

```csharp
public static class Class<TClass> where TClass : class, IClass
```

#### Members

| Member | Signature | Description |
| --- | --- | --- |
| `SetConstructor` | `static void SetConstructor(Func<Guid, int, TClass> constructor)` | Registers the factory used by `Construct`; the last registration wins. |
| `Construct` | `static TClass Construct(params object[] args)` | Creates, initializes and registers an instance. |
| `Deconstruct` | `static void Deconstruct(Guid guid)` | Deconstructs and unregisters the instance with the given GUID. |
| `Deconstruct` | `static void Deconstruct(int serial)` | Resolves the serial to a GUID and delegates. |
| `FindByClassGUID` | `static TClass FindByClassGUID(Guid guid)` | Returns the registered instance for a GUID. |
| `FindByClassSerial` | `static TClass FindByClassSerial(int serial)` | Returns the registered instance for a serial number. |

#### `Construct(params object[] args)`

1. Requires a constructor registered through `SetConstructor`; otherwise throws `InvalidOperationException`.
2. Allocates a new `Guid` through `Guid.NewGuid()` and a serial through `Class.IncrementClassSerialCounterInternal()`.
3. Invokes the factory; a `null` result throws `InvalidOperationException`.
4. Calls the instance's `Construct(args)`.
5. Adds the instance to both lookup dictionaries and returns it.

`args` is forwarded unchanged to `IConstructable.Construct`; the registry does not inspect it.

#### `Deconstruct(Guid guid)` / `Deconstruct(int serial)`

Calls the instance's `Deconstruct()` and removes both the GUID entry and the serial entry. A missing key surfaces as `KeyNotFoundException`.

#### `FindByClassGUID` / `FindByClassSerial`

Dictionary lookups; a missing key surfaces as `KeyNotFoundException`.

#### Exceptions

| Member | Condition | Exception |
| --- | --- | --- |
| `Construct` | `Class.Initialize()` was not called | `InvalidOperationException` |
| `Construct` | No constructor registered | `InvalidOperationException` |
| `Construct` | Factory returned `null` | `InvalidOperationException` |
| `Construct` | Duplicate GUID or serial key | `ArgumentException` |
| `Deconstruct(Guid)` | Unknown GUID | `KeyNotFoundException` |
| `Deconstruct(int)` | Unknown serial | `KeyNotFoundException` |
| `FindByClassGUID` | Unknown GUID | `KeyNotFoundException` |
| `FindByClassSerial` | Unknown serial | `KeyNotFoundException` |

#### Remarks

- The registry is static per closed generic type: `Class<Transform>` and `Class<Physics>` keep separate dictionaries and separate constructor delegates.
- `SetConstructor` performs no validation; passing `null` is possible at runtime and turns the next `Construct` into the "no constructor" failure.
- Instances stay reachable from static dictionaries until `Deconstruct` is called; the registry has no eviction, timeout or weak-reference behavior.
- Registration uses `Dictionary.Add`, so a GUID or serial collision fails the call after the instance has already been constructed and initialized.
- Not thread-safe: the dictionaries and the serial counter have no synchronization.
- `TClass` is constrained to `class, IClass`, so every registered instance carries `GUID`, `Serial`, `Construct` and `Deconstruct`.

### Example

```csharp
Class.Initialize();

Class<Physics>.SetConstructor(Physics.Construction());
Physics physics = Class<Physics>.Construct();
physics.AttachRigidbody2D(body);

Physics found = Class<Physics>.FindByClassSerial(physics.Serial);
Guid id = found.GUID;

Class<Physics>.Deconstruct(id);
Class.Dispose();
```

### See also

- [`IClass`](./Api/IClass.md)
- [`IConstructable`](./Api/IConstructable.md)
- [`IIdentifier`](./Api/IIdentifier.md)
- [`Singleton`](./Singleton.md)
- [`Physics`](./Physics.md)
- [`Transform`](./Transform.md)
