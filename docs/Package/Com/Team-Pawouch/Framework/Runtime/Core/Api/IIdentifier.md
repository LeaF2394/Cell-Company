# `IIdentifier`

**Namespace** `TPF.Core.Api`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IIdentifier.cs`  
**Kind** `public interface`

## 0.1

`2026/12/03`

Identity contract for framework objects. It exposes a globally unique identifier plus a lightweight serial number that can be used for ordering, pooling or diagnostics.

### Declaration

```csharp
public interface IIdentifier {
    Guid GUID   { get; }
    int  Serial { get; }
}
```

### Members

| Member | Type | Access | Description |
| --- | --- | --- | --- |
| `GUID` | `System.Guid` | get | Globally unique identity. |
| `Serial` | `int` | get | Sequence number assigned to the instance. |

### Remarks

- `GUID` is the primary identity. The built-in implementations format it with the `"B"` specifier inside exception messages.
- `Serial` is a secondary, allocation-free identity. The interface does not define its scope; in the built-in types it is supplied together with the GUID by the construction delegate `Func<Guid, int, T>`.
- Neither member is validated by the interface; implementations are responsible for assigning stable values.

### See also

- [`IClass`](./IClass.md)
- [`IConstructable`](./IConstructable.md)
