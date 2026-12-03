# `Physics`

**Namespace** `TPF.Core`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Physics.cs`  
**Kind** `public sealed class`

## 0.1

`2026/12/03`

Framework-side façade over a Unity `Rigidbody2D`. The class runs no simulation of its own: it forwards velocity, gravity, forces and impulses to the attached body and guards every access with an explicit attachment check. It implements [`IClass`](./Api/IClass.md), so it carries a GUID, a serial number and the `Construct` / `Deconstruct` lifecycle.

### Declaration

```csharp
public sealed class Physics : IClass
```

### Construction

Instances are created through a static factory rather than through `new`:

```csharp
public static Func<Guid, int, Physics> Construction()
```

The returned delegate has the shape `(Guid guid, int serial) => new Physics(guid, serial)`; the constructor itself is private.

### Properties

#### `Guid GUID { get; }`

Identity member required by [`IIdentifier`](./Api/IIdentifier.md); assigned once by the constructor.

#### `int Serial { get; }`

Identity member required by [`IIdentifier`](./Api/IIdentifier.md); assigned once by the constructor.

#### `Vector2D Velocity { get; set; }`

| Access | Behavior |
| --- | --- |
| get | Returns the body's linear velocity as [`Vector2D`](./Mathematics/Vector2D.md); returns `Vector2D.Zero` when no body is attached. |
| set | Writes `Rigidbody2D.linearVelocity`; throws `InvalidOperationException` when no body is attached. |

#### `float Gravity { get; set; }`

| Access | Behavior |
| --- | --- |
| get | Returns `gravityScale * 9.81f`, i.e. gravity expressed in m/s²; returns `0` when no body is attached. |
| set | Writes `gravityScale = value / 9.81f`; throws `InvalidOperationException` when no body is attached. |

### Methods

#### `void Construct(params object[] args)`

No-op. Provided to satisfy [`IConstructable`](./Api/IConstructable.md); the body is supplied separately through `AttachRigidbody2D`.

#### `void Deconstruct()`

Sets the internal body reference to `null`. The Unity `Rigidbody2D` component itself is not destroyed or disabled.

#### `void AttachRigidbody2D(Rigidbody2D rigidbody)`

Binds the Unity body that receives all subsequent calls.

| Exception | Condition |
| --- | --- |
| `InvalidOperationException` | A body is already attached. |
| `ArgumentNullException` | `rigidbody` is `null`. |

#### `void AddForce(Vector2D force)`

Applies `new Vector2(force.X, force.Y)` through `Rigidbody2D.AddForce(Vector2)` with the default force mode. Throws `InvalidOperationException` when no body is attached.

#### `void AddImpulse(Vector2D force)`

Applies the same vector through `Rigidbody2D.AddForce(Vector2, ForceMode2D.Impulse)`. Throws `InvalidOperationException` when no body is attached.

### Exceptions

| Member | Condition | Exception |
| --- | --- | --- |
| `Velocity` set | No body attached | `InvalidOperationException` |
| `Gravity` set | No body attached | `InvalidOperationException` |
| `AttachRigidbody2D` | Body already attached | `InvalidOperationException` |
| `AttachRigidbody2D` | `null` argument | `ArgumentNullException` |
| `AddForce` | No body attached | `InvalidOperationException` |
| `AddImpulse` | No body attached | `InvalidOperationException` |

### Remarks

- Unity objects have thread affinity: every member that touches `Rigidbody2D` must be called from the main thread.
- The class is `sealed`; it is a leaf implementation of `IClass`.
- `Gravity` is exposed in m/s² while Unity stores a multiplier relative to `9.81`. Round-tripping a value introduces the usual float division and multiplication error.
- A missing body is handled asymmetrically: read-only getters degrade to zero values, while setters and commands throw, so silent state loss cannot hide a wiring mistake.
- `Gravity` is derived from the body's `gravityScale` multiplier and a fixed `9.81` constant; it is not read from `UnityEngine.Physics2D.gravity`.

### Example

```csharp
var create = Physics.Construction();
Physics physics = create(Guid.NewGuid(), 1);

physics.Construct();
physics.AttachRigidbody2D(body);
physics.Velocity = new Vector2D(2.0f, 0.0f);
physics.Gravity = 9.81f;
physics.AddImpulse(new Vector2D(0.0f, 5.0f));
physics.Deconstruct();
```

### See also

- [`IClass`](./Api/IClass.md)
- [`IConstructable`](./Api/IConstructable.md)
- [`IIdentifier`](./Api/IIdentifier.md)
- [`Transform`](./Transform.md)
- [`Vector2D`](./Mathematics/Vector2D.md)

---

## 0.2

`2026/12/04`

No public API change. The null guard in `AttachRigidbody2D` was rewritten from the null-coalescing throw to the conditional form; behavior and exception type are unchanged.

### Changes

- `AttachRigidbody2D` implementation detail only: `rigidbody ?? throw new ArgumentNullException()` became `rigidbody ? rigidbody : throw new ArgumentNullException()`.
- A `null` argument still throws `ArgumentNullException`, and an already attached body still throws `InvalidOperationException`.
- No member was added, removed or re-signatured; every signature and documented exception from 0.1 still applies.
