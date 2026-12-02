# `IsExternalInit`

**Namespace** `System.Runtime.CompilerServices`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Assembly/IsExternalInit.cs`  
**Kind** `public class`

## 0.1

`2026/12/03`

Compiler-recognized marker type that enables `init` accessors and `record` / `record struct` declarations on target frameworks that do not ship `System.Runtime.CompilerServices.IsExternalInit`.

### Declaration

```csharp
namespace System.Runtime.CompilerServices {
    public class IsExternalInit { }
}
```

### Remarks

- The type has no members and is never instantiated by user code. The C# compiler looks it up by name and namespace when it compiles an `init` accessor; when the type is missing, the compiler reports CS0518 (predefined type is not defined or imported).
- It must stay in the `System.Runtime.CompilerServices` namespace, otherwise the compiler will not find it.
- Define it at most once per assembly. A duplicate definition produces CS0101 (the namespace already contains a definition).
- The shim is present because the package compiles `record` types such as [`Vector2D`](../Mathematics/Vector2D.md), [`Quaternion`](../Mathematics/Quaternion.md) and [`TimeSnapshot`](../TimeSnapshot.md) from the same source tree, while Unity's scripting profiles do not include the type.
- The type is an implementation detail; it is not part of the framework's functional API surface.
