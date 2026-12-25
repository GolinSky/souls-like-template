---
title: Unity Pipeline CLI
type: guide
domains:
  - tooling
  - testing
status: current
authority: required
verified: 2026-12-15
updated: 2026-12-25
context_keys:
  - unity-cli
aliases:
  - unity command
  - Pipeline bridge
tags:
  - agent/context
---
# Unity Pipeline CLI

How agents drive the Unity Editor: the official `unity` CLI talking to the `com.unity.pipeline` package in the open Editor. Policy lives in root `AGENTS.md` → Unity Tooling, Unity Test Safety, Unity Asset Persistence and Unity CLI Argument Rules; this note is the command reference. Test flow: [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]].

Verified live on 2026-12-15 against Unity `6000.4.7f1`, `unity` CLI `1.3.0`, `com.unity.pipeline` `1.1.0`.

## Setup

- Install or upgrade the package: `unity pipeline install --project-path . --force --no-skill`. It edits `Packages/manifest.json`; the open Editor picks it up on its next refresh.
- Wait for the Editor: `unity status --until-ready --project-path .`.
- Always pass `--project-path` (or run from the project root). Without it the CLI scans every running Editor, and with two Editors open it can reach the wrong one.
- MCP: `unity mcp --project-path .` (registered in `.codex/config.toml`, `.mcp.json` and `.agents/mcp_config.json`; see [[Knowledge/Guides/Tooling/MCP Setup]]).

## Command Shape

- Commands are grouped: `unity command <group> <name> [--param value]`. `unity command` lists groups; `unity command <group>` lists commands with every parameter and default.
- Parameters are kebab-case: `--async-tests`, `--filter-type`, `--include-components`.
- Old flat names (`list_open_scenes`, `run_tests`, `test_status`, `eval`, `get_animator_controller`, `save_scene`) are deprecated: the CLI prints the new name and fails.
- Exit `2` = bad arguments, nothing ran; fix the command line. Exit `6` = the command ran and failed, or no Editor was reachable; read the error, do not rewrite the command line.
- Add `--json` for machine-readable output.

## Old to New Names

| Before Pipeline 1.0 | Now |
|---|---|
| `list_open_scenes` | `scene list_open` |
| `save_scene` | `scene save --path <scene>` |
| `open_scene` | `scene open --path <scene>` |
| `save_all` | `editor save_all` |
| `editor_status` | `editor status` |
| `list_tests` | `test list --mode editor` |
| `run_tests` | `test run` |
| `test_status` | `test status` |
| `cancel_tests` | `test cancel` |
| `eval --code` | `script eval --code` |
| `get_animator_controller` | `animation.animator get_controller` |
| `package_search` / `package_add` / `package_status` | `package search` / `package add` / `package status` |
| `--async_tests`, `--filter_type` | `--async-tests`, `--filter-type` |
| `console --level error` | `console get --level error` |

## Project Commands

- `assert_test_ready` (group `global`; both `unity command assert_test_ready` and `unity command global assert_test_ready` work). Defined in `Assets/Scripts/Editor/Automation/AgentTestSafetyCommands.cs`. Returns `TEST_READY`, or fails with `BLOCKED_DIRTY_SCENE: <scenes>` when any loaded scene is dirty.
- `probuilder status | build | inspect | validate`: graybox levels from a JSON spec. Contract: `.agents/skills/soulslike-probuilder/references/command-contract.md`.

## Everyday Commands

```powershell
unity command editor status --project-path .
unity command scene list_open --project-path . --json
unity command assert_test_ready --project-path .
unity command test list --mode editor --project-path . --json
unity command test run --mode editor --filter "<Fixture>" --filter-type TestName --async-tests true --timeout 120 --project-path . --json
unity command test status --detail failures --project-path . --json
unity command test cancel --project-path .
unity command script eval --code 'UnityEditor.AssetDatabase.Refresh();' --project-path .
unity command script recompile --project-path .
unity command script recompile_status --project-path .
unity command console status --project-path .
unity command console get --level error --tail 30 --project-path . --json
unity command animation.animator get_controller --controller '{"path":"Assets/Art/Animation/CharacterBaseAnimator.controller"}' --project-path . --json
```

## Edge Cases

- **`test run --save` writes more than scenes:** it saves open scenes and the open prefab, and in doing so writes the project's other unsaved assets. Never pass it unless the task permits saving scenes.
- **The async test runner ignores `--timeout`.** In `1.1.0`, `PipelineTestRunner` uses the timeout only on its synchronous path. Enforce a wall-clock budget yourself and use `test cancel`.
- **Two Editors on one machine:** Empire at War and this project both default to port `7800`. Before the upgrade, a CLI call for this project reached the other Editor and failed with `401 Unauthorized`. With `--project-path` the CLI reads this Editor's port and token from the project (now `7801`).
- **A long command may be a modal dialog**, not a hang. `editor status` answers even then; `blocked_by_dialog` means stop and tell the user what the dialog says.
- **`console status` and `console get` can disagree:** `groundTruth.consoleErrors` counts the Editor console now, while `console get` returns the captured buffer, which can hold older errors (for example an `AssetImportWorker` crash from an earlier session).

## Files

- `Assets/Scripts/Editor/Automation/AgentTestSafetyCommands.cs` — project CLI commands.
- `Library/PackageCache/com.unity.pipeline@*/Documentation~/` — package docs matching the installed version.
