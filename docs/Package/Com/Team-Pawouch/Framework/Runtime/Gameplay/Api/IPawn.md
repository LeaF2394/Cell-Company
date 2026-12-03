# `IPawn`

**Namespace** `TPF.Gameplay`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Gameplay`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Gameplay/Api/IPawn.cs`  
**Kind** `public interface`

## 0.1

`2026/12/03`

Contract for a tick-driven two-dimensional pawn. A pawn is bound to a [`Transform`](../../Core/Transform.md) and a [`Physics`](../../Core/Physics.md), exposes its motion state as immutable vectors and advances once per simulation step.

### Declaration

```csharp
public interface IPawn : IIdentifier {
    Transform? Transform { get; }
    Physics?   Physics   { get; }

    Vector2D Position     { get; }
    Vector2D Direction    { get; }
    Vector2D Velocity     { get; }
    Vector2D Acceleration { get; }
    Vector2D Gravity      { get; }

    void Tick(TimeSnapshot   tick);
    void Accelerate(Vector2D wish_direction, float wish_speed);
    void Decelerate();

    void AttachGameObject(Transform transform, Physics physics);
}
```

### Properties

| Property | Type | Description |
| --- | --- | --- |
| `Transform` | `TPF.Core.Transform?` | Bound transform, or `null` before `AttachGameObject`. |
| `Physics` | `TPF.Core.Physics?` | Bound physics façade, or `null` before `AttachGameObject`. |
| `Position` | `Vector2D` | Current world position. |
| `Direction` | `Vector2D` | Current facing direction. |
| `Velocity` | `Vector2D` | Current linear velocity. |
| `Acceleration` | `Vector2D` | Current acceleration. |
| `Gravity` | `Vector2D` | Current gravity contribution. |

### Methods

#### `void Tick(TimeSnapshot tick)`

Advances the pawn by one simulation step. `tick` carries the fixed interval, the tick index and the interpolation alpha; see [`TimeSnapshot`](../../Core/TimeSnapshot.md).

#### `void Accelerate(Vector2D wish_direction, float wish_speed)`

Requests acceleration toward `wish_direction` up to `wish_speed`.

| Parameter | Type | Description |
| --- | --- | --- |
| `wish_direction` | `Vector2D` | Desired movement direction. |
| `wish_speed` | `float` | Target speed associated with the request. |

The contract defines no units beyond "per second"; implementations are expected to interpret them consistently with `Velocity`.

#### `void Decelerate()`

Requests a reduction of the current velocity toward rest.

#### `void AttachGameObject(Transform transform, Physics physics)`

Binds the runtime components. Expected to be called once during setup, before the first `Tick`.

| Parameter | Type | Description |
| --- | --- | --- |
| `transform` | `TPF.Core.Transform` | Framework transform façade to drive. |
| `physics` | `TPF.Core.Physics` | Framework physics façade to read and write. |

### Remarks

- The interface is a contract only: this repository contains no implementation of `IPawn`.
- `Transform` as a property name shadows the type `TPF.Core.Transform` inside the interface body. Implementations that also import `UnityEngine` should qualify the type explicitly.
- The nullable annotations on `Transform` and `Physics` mark the pre-attachment state; consumers should null-check before reading motion values that depend on the bound components.
- `Tick` is expected to run from a fixed-step loop; `TimeSnapshot.Alpha` is supplied so a renderer can interpolate between ticks.
- `IIdentifier` contributes `GUID` and `Serial`; every pawn is identifiable even before its components are attached.

### See also

- [`Transform`](../../Core/Transform.md)
- [`Physics`](../../Core/Physics.md)
- [`TimeSnapshot`](../../Core/TimeSnapshot.md)
- [`Vector2D`](../../Core/Mathematics/Vector2D.md)
- [`IIdentifier`](../../Core/Api/IIdentifier.md)

---

## 0.2

`2026/12/04`

Base contract changed from `IIdentifier` to `IClass`. `IPawn` now inherits the full framework-object lifecycle in addition to identity.

### Changes

- `IPawn` extends [`IClass`](../../Core/Api/IClass.md) instead of [`IIdentifier`](../../Core/Api/IIdentifier.md).
- Implementations must now also provide `void Construct(params object[] args)` and `void Deconstruct()`; both arrive through `IClass` → `IConstructable`.
- `GUID` and `Serial` are unchanged and still available; they now arrive transitively through `IClass` → `IIdentifier`.
- Every other member keeps its signature: `Transform`, `Physics`, the five motion properties, `Tick`, `Accelerate`, `Decelerate` and `AttachGameObject`.

### Impact

- Source-breaking for existing implementers: a class that implemented `IPawn` under 0.1 no longer compiles until the two lifecycle methods are added.
- `AttachGameObject` remains the binding step; `Construct` is expected to run before it, mirroring the `Class<TClass>.Construct` flow used by the registry.
- A class implementing `IPawn` now also satisfies the `class, IClass` constraint of [`Class<TClass>`](../../Core/Class.md), although no pawn implementation exists in this repository.
