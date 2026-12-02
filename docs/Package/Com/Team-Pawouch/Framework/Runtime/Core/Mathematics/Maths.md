# `Maths`

**Namespace** `TPF.Core.Mathematics`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Maths.cs`  
**Kind** `public class`

## 0.1

`2026/12/03`

Numeric constants shared by the framework's math types. The type currently exposes a single tolerance value used when comparing floating-point quantities against zero.

### Declaration

```csharp
public class Maths {
    public const float MINIMUM_QUANTITY = 1E-4F;
}
```

### Fields

#### `public const float MINIMUM_QUANTITY`

| Value | Literal | Equivalent |
| --- | --- | --- |
| `0.0001` | `1E-4F` | one ten-thousandth |

Smallest quantity the framework treats as non-zero when comparing lengths, speeds or other scalar quantities.

### Remarks

- `const` values are inlined into consuming assemblies at compile time. Changing `MINIMUM_QUANTITY` requires recompiling every dependent assembly to take effect; it is not a runtime-tunable setting.
- The type exposes no instance state and declares no methods.
