# `IClass`

**Namespace** `TPF.Core.Api`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IClass.cs`  
**Kind** `public interface`

## 0.1

`2026/12/03`

Composite contract for framework-managed objects. `IClass` declares no members of its own; it merges the lifecycle contract `IConstructable` with the identity contract `IIdentifier`, so a single type reference covers construction, release and identification.

### Declaration

```csharp
public interface IClass : IConstructable, IIdentifier { }
```

### Inherited members

| Member | Declared by | Description |
| --- | --- | --- |
| `void Construct(params object[] args)` | `IConstructable` | Initializes the instance with an implementation-defined argument list. |
| `void Deconstruct()` | `IConstructable` | Releases the references and runtime resources held by the instance. |
| `Guid GUID { get; }` | `IIdentifier` | Globally unique identity of the instance. |
| `int Serial { get; }` | `IIdentifier` | Sequence number assigned to the instance. |

### Remarks

- The two framework runtime types in this repository, [`Transform`](../Transform.md) and [`Physics`](../Physics.md), implement `IClass`.
- `GUID` and `Serial` are read-only on the interface and are expected to be assigned once, at creation time. The built-in implementations receive both values through private constructors exposed via static factories.
- The interface is pure composition: it is the intended single constraint for code that needs "a framework object" without depending on a concrete type.
- No member is declared directly on `IClass`; adding one would break every implementer, so new capabilities are expected to arrive as additional interfaces.

### Example

```csharp
void Release(IClass item) {
    Debugger.LogInfo($"{item.GUID:B} / {item.Serial}");
    item.Deconstruct();
}
```

### See also

- [`IConstructable`](./IConstructable.md)
- [`IIdentifier`](./IIdentifier.md)
- [`Physics`](../Physics.md)
- [`Transform`](../Transform.md)
