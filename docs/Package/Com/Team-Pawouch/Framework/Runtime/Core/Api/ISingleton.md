# `ISingleton`

**Namespace** `TPF.Core.Api`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/ISingleton.cs`  
**Kind** `public interface`

## 0.1

`2026/12/04`

Contract for framework objects that participate in the singleton lifecycle. It extends [`IClass`](./IClass.md) with a single tick entry point and is used as the type constraint of `Singleton<TSingleton>`.

### Declaration

```csharp
public interface ISingleton : IClass {
    void Tick(TimeSnapshot time);
}
```

### Members

| Member | Signature | Description |
| --- | --- | --- |
| `Tick` | `void Tick(TimeSnapshot time)` | Advances the singleton by one simulation step. |

Inherited from [`IClass`](./IClass.md):

| Member | Declared by | Description |
| --- | --- | --- |
| `void Construct(params object[] args)` | `IConstructable` | Initializes the instance. |
| `void Deconstruct()` | `IConstructable` | Releases the instance. |
| `Guid GUID { get; }` | `IIdentifier` | Globally unique identity. |
| `int Serial { get; }` | `IIdentifier` | Sequence number assigned to the instance. |

### Remarks

- `TimeSnapshot` resolves from the enclosing `TPF.Core` namespace, so the file needs no `using TPF.Core;`.
- [`Singleton<TSingleton>.Simulate`](../Singleton.md) forwards its own `TimeSnapshot` to this method once per call, and does nothing when no instance exists.
- The contract adds no lifecycle of its own: construction, replacement and disposal are orchestrated by [`Singleton<TSingleton>`](../Singleton.md).
- No implementation exists in this repository.

### See also

- [`IClass`](./IClass.md)
- [`Singleton`](../Singleton.md)
- [`TimeSnapshot`](../TimeSnapshot.md)
