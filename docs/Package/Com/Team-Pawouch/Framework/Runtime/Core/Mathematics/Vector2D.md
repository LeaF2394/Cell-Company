# `Vector2D`

**Namespace** `TPF.Core.Mathematics`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Vector2D.cs`  
**Kind** `public readonly record struct`

## 0.1

`2026/12/03`

Engine-independent two-dimensional vector value type. Components are stored as two `float` values in `(X, Y)` order, and every operation returns a new value instead of mutating the receiver.

### Declaration

```csharp
[Serializable]
public readonly record struct Vector2D(float X, float Y)
```

### Constructors

#### `Vector2D(float X, float Y)`

Primary constructor generated from the positional record declaration. Both components are required.

### Properties

| Property | Type | Access | Description |
| --- | --- | --- | --- |
| `X` | `float` | get, init | First component. |
| `Y` | `float` | get, init | Second component. |
| `Length` | `float` | get | Euclidean norm `MathF.Sqrt(X * X + Y * Y)`. |
| `Zero` | `Vector2D` | static get | `(0, 0)`. |

### Methods

#### `bool IsZero()`

Returns `true` when the value equals `Zero`, using the generated value equality of the record struct.

#### `static float LengthOf(Vector2D vector)`

Static form of `Length`; returns `vector.Length`.

#### `static Vector2D Normalize(Vector2D vector)`

Returns a unit-length copy of `vector`. Returns `Zero` unchanged when `vector.IsZero()` is `true`. Individual components that are exactly `0` are copied as `0` instead of being divided.

### Operators

| Operator | Operands | Result | Description |
| --- | --- | --- | --- |
| `+` | `Vector2D`, `Vector2D` | `Vector2D` | Component-wise addition. |
| `-` | `Vector2D`, `Vector2D` | `Vector2D` | Component-wise subtraction. |
| `*` | `Vector2D`, `float` | `Vector2D` | Scales both components. |
| `*` | `Vector2D`, `Vector2D` | `float` | Dot product: `X₁X₂ + Y₁Y₂`. |
| `/` | `Vector2D`, `float` | `Vector2D` | Divides both components by the scalar. |

> **Note** — as with [`Quaternion`](./Quaternion.md), `*` between two vectors returns the dot product as `float`; scaling uses `vector * scalar`.

### Remarks

- The type is a `readonly record struct`: value semantics, generated `==`/`!=`, `Equals`, `GetHashCode`, `ToString`, and support for `with` expressions.
- `Normalize` is not a mutating operation and performs no clamp on extremely small magnitudes beyond the exact-zero check.
- Used for positions, velocities, forces and directions across `TPF.Core` and `TPF.Gameplay`; conversions to `UnityEngine.Vector2` / `Vector3` happen at the boundary in [`Physics`](../Physics.md) and [`Transform`](../Transform.md).
- `[Serializable]` is present, but the components are auto-properties backed by compiler-generated fields; Unity's serializer persists declared fields only, so the attribute alone does not make the struct inspectable in the Unity inspector.

### See also

- [`Quaternion`](./Quaternion.md)
- [`Physics`](../Physics.md)
- [`Transform`](../Transform.md)
- [`IPawn`](../../Gameplay/Api/IPawn.md)
