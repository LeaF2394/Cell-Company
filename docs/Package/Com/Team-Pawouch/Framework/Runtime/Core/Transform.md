# `Transform`

**Namespace** `TPF.Core`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Transform.cs`  
**Kind** `public class`

## 0.1

`2026/12/03`

Framework-side façade over a Unity `Transform`. It exposes a two-dimensional position, a quaternion rotation and a two-dimensional scale, converting to and from Unity types on every access. It implements [`IClass`](./Api/IClass.md), so it carries a GUID, a serial number and the `Construct` / `Deconstruct` lifecycle.

### Declaration

```csharp
public class Transform : IClass
```

### Construction

```csharp
public static Func<Guid, int, Transform> Construction()
```

Returns `(guid, serial) => new Transform(guid, serial)`; the constructor itself is private.

### Properties

#### `Guid GUID { get; }`

Identity member required by [`IIdentifier`](./Api/IIdentifier.md); assigned once by the constructor.

#### `int Serial { get; }`

Identity member required by [`IIdentifier`](./Api/IIdentifier.md); assigned once by the constructor.

#### `Vector2D Position { get; set; }`

| Access | Behavior |
| --- | --- |
| get | Returns the world position projected to XY; returns `Vector2D.Zero` when nothing is attached. |
| set | Writes world position as `Vector3(value.X, value.Y, 0.00f)`; throws `InvalidOperationException` when nothing is attached. |

#### `Quaternion Rotation { get; set; }`

| Access | Behavior |
| --- | --- |
| get | Re-packs `UnityEngine.Quaternion` components into a [`TPF.Core.Mathematics.Quaternion`](./Mathematics/Quaternion.md); returns `Quaternion.Identity` when nothing is attached. |
| set | Writes `new UnityEngine.Quaternion(value.X, value.Y, value.Z, value.W)`; throws `InvalidOperationException` when nothing is attached. |

#### `Vector2D Scale { get; set; }`

| Access | Behavior |
| --- | --- |
| get | Returns `localScale` projected to XY; returns `Vector2D.Zero` when nothing is attached. |
| set | Writes local scale as `Vector3(value.X, value.Y, 0.00f)`; throws `InvalidOperationException` when nothing is attached. |

### Methods

#### `void Construct(params object[] args)`

No-op. Provided to satisfy [`IConstructable`](./Api/IConstructable.md); the refresh source is supplied separately through `AttachTransform`.

#### `void Deconstruct()`

Drops the `UnityEngine.Transform` reference. The component itself is not destroyed or disabled.

#### `void AttachTransform(UnityEngine.Transform transform)`

Binds the Unity transform that backs every subsequent access.

| Exception | Condition |
| --- | --- |
| `InvalidOperationException` | A transform is already attached. |
| `ArgumentNullException` | `transform` is `null`. |

### Remarks

- Space is mixed by design: `Position` reads and writes world space (`Transform.position`), `Rotation` uses world space (`Transform.rotation`), and `Scale` uses local space (`Transform.localScale`).
- Z is not exposed: position and scale writes always set `z = 0.00f`. A scale write therefore collapses the Z axis, which suits 2D sprites but not 3D objects.
- The class name collides with `UnityEngine.Transform`. Inside the source file the Unity type is fully qualified and `Quaternion` is aliased to the framework type; consumer files that import both namespaces need the same treatment.
- Not thread-safe; Unity transforms must be touched on the main thread.
- A missing transform is handled asymmetrically: getters degrade to `Zero` / `Identity`, while setters throw, so a broken attachment cannot silently discard writes.

### Example

```csharp
var create = Transform.Construction();
Transform transform = create(Guid.NewGuid(), 1);

transform.AttachTransform(gameObject.transform);
transform.Position = new Vector2D(1.0f, 2.0f);
transform.Rotation = Quaternion.Identity;
transform.Scale = new Vector2D(1.0f, 1.0f);
transform.Deconstruct();
```

### See also

- [`IClass`](./Api/IClass.md)
- [`IConstructable`](./Api/IConstructable.md)
- [`IIdentifier`](./Api/IIdentifier.md)
- [`Physics`](./Physics.md)
- [`Vector2D`](./Mathematics/Vector2D.md)
- [`Quaternion`](./Mathematics/Quaternion.md)
