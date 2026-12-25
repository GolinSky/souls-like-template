---
title: Tooling Index
type: index
domains:
  - tooling
status: current
authority: advisory
updated: 2026-12-15
aliases:
  - 00_Tooling
tags:
  - vault/index
---
# Tooling Index

Agent and developer tools for this checkout. Operational detail for a repository tool stays in its own `README` next to the scripts; these notes explain how agents use it.

| Tool | Use it for | Note |
|---|---|---|
| Unity CLI + Pipeline bridge | Editor automation, tests, assets, scenes | [[Knowledge/Guides/Tooling/Unity Pipeline CLI]] |
| Edit Mode test runner | Running a bounded test selection safely | `Tools/Tests/Run-EditModeTests.ps1` (below) |
| MCP servers | Which server does what, and which client file lists it | [[Knowledge/Guides/Tooling/MCP Setup]] |
| Serena | C# symbols, references, renames | [[Knowledge/Guides/Tooling/Serena MCP Setup - Windows and macOS]], `Tools/Serena/README.md` |
| Graphify | Architecture orientation and impact | [[Knowledge/Guides/Tooling/Graphify Guide]] |
| Unity Test Framework | Test flow and safety | [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]], [[Knowledge/Guides/Testing/Test Guidelines]] |

## Edit Mode Test Runner

`Tools/Tests/Run-EditModeTests.ps1` applies root `AGENTS.md` → Test Execution and Unity Test Safety in one call. It waits for a ready Editor, refuses dirty scenes and an active run, starts the run asynchronously, enforces its own wall-clock timeout (the Pipeline async runner ignores `--timeout`), prints failures, and restores the Editor's auto-tick state. It requires a selection and never runs the full suite or Play Mode tests.

```powershell
pwsh -File Tools/Tests/Run-EditModeTests.ps1 -TestName CombatDefenseModelTests
pwsh -File Tools/Tests/Run-EditModeTests.ps1 -Assembly SoulsLike.Enemy.Runtime.Tests
```

Exit codes: `0` all passed, `1` test failures, `2` Editor or infrastructure problem (nothing trustworthy ran). Ported from Empire at War on 2026-12-15; verified with `CombatDefenseModelTests` (10 passed).
