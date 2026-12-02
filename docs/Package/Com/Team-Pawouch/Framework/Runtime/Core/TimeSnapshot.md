# `TimeSnapshot`

**Namespace** `TPF.Core`  
**Assembly** `Package.Com.Team-Pawouch.Framework.Runtime.Core`  
**Source** `Assets/Package/Com/Team-Pawouch/Framework/Runtime/Core/TimeSnapshot.cs`  
**Kind** `public readonly record struct`

## 0.1

`2026/12/03`

Immutable description of one fixed-step simulation sample. It groups the tick counters, the fixed interval and the interpolation factor that a tick-driven system needs in order to advance the simulation and to render between steps.

### Declaration

```csharp
public readonly record struct TimeSnapshot(int Snapshots, int Tick, float Interval, float ElapsedTime, float Alpha)
```

### Members

| Member | Type | Description |
| --- | --- | --- |
| `Snapshots` | `int` | Number of simulation snapshots (fixed steps) represented by the current state. |
| `Tick` | `int` | Index of the current simulation tick. |
| `Interval` | `float` | Duration of one fixed step, in seconds. |
| `ElapsedTime` | `float` | Accumulated simulation time, in seconds. |
| `Alpha` | `float` | Interpolation factor between the previous and the current tick, normally in `[0, 1]`. |

### Remarks

- The type performs no validation and enforces no range; producers are responsible for consistent values.
- The value is passed to [`IPawn.Tick`](../Gameplay/Api/IPawn.md), the only consumer in this repository.
- As a `readonly record struct` it supports value equality, `ToString` and `with` expressions, and it allocates nothing when passed by value.

### See also

- [`IPawn`](../Gameplay/Api/IPawn.md)
