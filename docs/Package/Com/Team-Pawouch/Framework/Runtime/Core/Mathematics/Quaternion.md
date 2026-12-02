# `Quaternion`

**Namespace** `TPF.Core.Mathematics`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Quaternion.cs`  
**Kind** `public readonly record struct`

## 0.1

`2026/12/03`

Engine-independent quaternion value type used by the framework runtime. Components are stored as four `float` values in `(X, Y, Z, W)` order, with `W` as the scalar part. Every operation returns a new value.

### Declaration

```csharp
[Serializable]
public readonly record struct Quaternion(float X, float Y, float Z, float W)
```

### Constructors

#### `Quaternion(float X, float Y, float Z, float W)`

Primary constructor generated from the positional record declaration. All four components are required.

### Properties

| Property | Type | Access | Description |
| --- | --- | --- | --- |
| `X` | `float` | get, init | First vector component. |
| `Y` | `float` | get, init | Second vector component. |
| `Z` | `float` | get, init | Third vector component. |
| `W` | `float` | get, init | Scalar component. |
| `Length` | `float` | get | Euclidean norm `MathF.Sqrt(X * X + Y * Y + Z * Z + W * W)`. |
| `Zero` | `Quaternion` | static get | `(0, 0, 0, 0)`. |
| `Identity` | `Quaternion` | static get | `(0, 0, 0, 1)`. |

### Methods

#### `bool IsZero()`

Returns `true` when the value equals `Zero`, using the generated value equality of the record struct.

#### `static float LengthOf(Quaternion quaternion)`

Static form of `Length`; returns `quaternion.Length`.

#### `static Quaternion Normalize(Quaternion quaternion)`

Returns a unit-length copy. Returns `Zero` unchanged when `quaternion.IsZero()` is `true`. Individual components that are exactly `0` are copied as `0` instead of being divided.

#### `static Quaternion Conjugate(Quaternion quaternion)`

Returns the conjugate: `X`, `Y` and `Z` negated, `W` unchanged.

#### `static Quaternion Multiply(Quaternion left, Quaternion right)`

Returns the Hamilton product of `left` and `right`. Unlike the `*` operator between two quaternions, this method returns a quaternion.

### Operators

| Operator | Operands | Result | Description |
| --- | --- | --- | --- |
| `+` | `Quaternion`, `Quaternion` | `Quaternion` | Component-wise addition. |
| `-` | `Quaternion`, `Quaternion` | `Quaternion` | Component-wise subtraction. |
| `*` | `Quaternion`, `float` | `Quaternion` | Scales all four components, including `W`. |
| `*` | `Quaternion`, `Quaternion` | `float` | Dot product: `X₁X₂ + Y₁Y₂ + Z₁Z₂ + W₁W₂`. |
| `/` | `Quaternion`, `float` | `Quaternion` | Divides all four components by the scalar. |

> **Note** — `Quaternion * Quaternion` returns the dot product as `float`, while `Multiply(left, right)` returns the Hamilton product. Use `Multiply` when a composed rotation is required.

### Remarks

- The type is a `readonly record struct`: value semantics, generated `==`/`!=`, `Equals`, `GetHashCode`, `ToString`, and support for `with` expressions.
- `Normalize` is not a mutating operation; it allocates a new value and performs no clamp beyond the exact-zero check.
- `[Serializable]` is present, but the components are auto-properties backed by compiler-generated fields; Unity's serializer persists declared fields only, so the attribute alone does not make the struct inspectable in the Unity inspector.
- [`Transform.Rotation`](../Transform.md) converts between this type and `UnityEngine.Quaternion` component by component, with a compatible `(X, Y, Z, W)` order.

### See also

- [`Vector2D`](./Vector2D.md)
- [`Transform`](../Transform.md)
