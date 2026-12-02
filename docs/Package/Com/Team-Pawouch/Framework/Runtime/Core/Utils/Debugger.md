# `Debugger`

**Namespace** `TPF.Core.Utils`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/Utils/Debugger.cs`  
**Kind** `public static class`

## 0.1

`2026/12/03`

Static logging front-end for the framework. Every message is prefixed with a UTC timestamp and a colored level tag, then forwarded as a single string to `UnityEngine.Debug.unityLogger`.

### Declaration

```csharp
public static class Debugger
```

### Methods

#### `static void Log(LogType type, object message)`

Core entry point. Composes `<timestamp> <level> <message>` and logs it with the supplied `LogType`.

| Parameter | Type | Description |
| --- | --- | --- |
| `type` | `UnityEngine.LogType` | Severity passed through to the Unity logger. |
| `message` | `object` | Invoked through `ToString()` during string interpolation. |

- Timestamp format: `HH:mm:ss.fff`, UTC.
- Body is compiled only when `UNITY_EDITOR`, `UNITY_STANDALONE` or `UNITY_6000_5_OR_NEWER` is defined; in other player builds the method is an empty call that produces no output.

#### `static void LogInfo(object message)`

Forwards to `Log(LogType.Log, message)`.

#### `static void LogWarning(object message)`

Forwards to `Log(LogType.Warning, message)`.

#### `static void LogError(object message)`

Forwards to `Log(LogType.Error, message)`.

#### `static void LogException(Exception exception)`

Forwards to `Log(LogType.Exception, exception)`; the exception renders through its `ToString()`.

#### `static void LogAssert(bool condition, object message)`

Logs with `LogType.Assert` only when `condition` is `false`.

### Level tags

| `LogType` | Tag | Color name |
| --- | --- | --- |
| `Log` | `[INFO]` | `Color.softBlue` |
| `Warning` | `[WARN]` | `Color.softYellow` |
| `Error` | `[ERROR]` | `Color.crimson` |
| `Assert` | `[ASSERT]` | `Color.softRed` |
| `Exception` | `[EXCEPTION]` | `Color.deepPink` |
| any other | `[UNKNOWN]` | `Color.gray6` |

The timestamp uses `Color.gray4`. Each fragment is wrapped as `<color=#RRGGBBAA>...</color>` through `ColorUtility.ToHtmlStringRGBA`, so the output depends on Unity rich-text rendering in the console.

### Attributes

Every public method is decorated with `[HideInCallstack]`, which removes the wrapper frames from the stack trace that the console displays.

### Remarks

- All members are static; each call allocates through string interpolation, so avoid `Debugger` in per-frame paths that must stay allocation-free.
- `Log` is a no-op unless one of the three defines is present: editor and standalone players always log, other player targets require Unity 6000.5 or newer.
- The file references extended color names (`gray4`, `crimson`, `softRed`, `softYellow`, `softBlue`, `deepPink`, `gray6`). Stock `UnityEngine.Color` exposes only the basic palette (`red`, `green`, `blue`, `gray`, `white`, …), so these names must resolve to color values in the compilation context for the file to build.
- `LogAssert` does not throw and does not call `Debug.Assert`; it only emits an assert-level entry.
