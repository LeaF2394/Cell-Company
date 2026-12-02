# `IConstructable`

**Namespace** `TPF.Core.Api`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IConstructable.cs`  
**Kind** `public interface`

## 0.1

`2026/12/03`

Lifecycle contract for objects that are initialized and released explicitly instead of through their constructors. Allocation, initialization and teardown are three separate moments.

### Declaration

```csharp
public interface IConstructable {
    void Construct(params object[] args);
    void Deconstruct();
}
```

### Members

#### `void Construct(params object[] args)`

Initializes the instance.

| Parameter | Type | Description |
| --- | --- | --- |
| `args` | `object[]` | Implementation-defined initialization payload. Pass an empty array when no payload is required. |

- Expected to run once, after creation and before any other member is used.
- Implementations decide how to interpret `args`; the contract performs no validation.

#### `void Deconstruct()`

Releases the references and runtime resources held by the instance.

- Expected to run once, when the instance leaves the simulation.
- For the built-in types, `Deconstruct` only drops the attached Unity object reference; it does not destroy the `Rigidbody2D` or `Transform` component itself.

### Remarks

- `Construct` is not a constructor. The built-in types use private constructors plus a static factory (`Physics.Construction()`, `Transform.Construction()`), and the factory delegate receives the identity values.
- `Deconstruct` is parameterless and therefore is not the C# deconstruction pattern (`Deconstruct(out ...)`); it is a lifecycle callback.
- Both built-in implementations currently provide an empty `Construct` body, because their state arrives through dedicated attach methods (`AttachRigidbody2D`, `AttachTransform`).

### See also

- [`IClass`](./IClass.md)
- [`IIdentifier`](./IIdentifier.md)
