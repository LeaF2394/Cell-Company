# API Documentation Changelog

Changelog for the API reference stored under `docs/`. Each API document carries its own version number; this file records releases of the documentation set.

## 0.1

`2026/12/03`

First publication of the API reference for **Cell Company**, generated from commit `ae14f86` (`Initial Commit.`, 2026-12-03). Scope: every `.cs` file under `Assets/`, which at this commit is the Team Pawouch Framework package.

### Added

- `API_FINDER.md` — index of all API documents with their current versions.
- `CHANGELOG.md` — this file.
- 12 API documents, one per source file, mirroring the `Assets/` tree under `docs/`:
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IClass.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IConstructable.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Api/IIdentifier.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Assembly/IsExternalInit.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Maths.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Quaternion.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Mathematics/Vector2D.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Utils/Debugger.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Physics.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/TimeSnapshot.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Core/Transform.md`
  - `Package/Com/Team-Pawouch/Framework/Runtime/Gameplay/Api/IPawn.md`

### Coverage

| Item | Count |
| --- | --- |
| Source files documented | 12 |
| Lines of C# covered | 340 |
| Assemblies covered | 2 (`Package.Com.Team-Pawouch.Framework.Runtime.Core`, `Package.Com.Team-Pawouch.Framework.Runtime.Gameplay`) |
| Documents at version 0.1 | 12 of 12 |

### Notes

- Every document starts at version `0.1`.
- Documents are append-only: an update adds a `---` separator followed by a new `## X.Y` section; earlier sections are never rewritten or removed.
- The reference describes the public surface at commit `ae14f86`; no compilation or runtime verification was performed.
