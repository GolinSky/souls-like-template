---
title: 2026-12-15 Vault Restructure and Engineering Guidance Migration
type: implementation-record
domains:
  - documentation
  - architecture
  - tooling
status: done
authority: historical
updated: 2026-12-15
aliases: []
tags:
  - history/change
---

# 2026-12-15 Vault Restructure and Engineering Guidance Migration

## Implementation Record Contract

### Outcome

Ported Empire at War's generic engineering guidance and agent setup into this project, adapted to the Souls-like codebase, and wired it into the registry. Plan: [[Work/Plans/Vault Restructure and Engineering Guidance Migration]].

### Why

The vault had architecture and UI guidance but no code rules, runtime-safety rules, performance or test-authoring guidance, no user-acceptance stage, and stale Unity Pipeline command names that no longer resolve in Pipeline 1.1.

### Changed Files and Assets

- Repository: `CLAUDE.md` (new wrapper importing `AGENTS.md`), `.mcp.json` (new Claude mirror), `AGENTS.md` (Pipeline 1.1 commands, routing table, acceptance line), `Packages/manifest.json` (`com.unity.pipeline` 0.7.0-exp.1 → 1.1.0), Graphify MCP pin 0.9.54 → 0.9.125 in `.codex/config.toml`, `.codex/agents/graph-explorer.toml`, `.mcp.json`; `Tools/Tests/Run-EditModeTests.ps1` (new); skill references in `.agents/skills/soulslike-validation` and `soulslike-probuilder`.
- Vault, new: `Knowledge/Rules/` (5 notes + index), `Knowledge/Guides/Performance/` (3), `Knowledge/Guides/Testing/Test Guidelines`, `Knowledge/Guides/Tooling/` (4), `Knowledge/Architecture/` (`VContainer Lifecycle`, `Project Overview`, `UI/UI Refactoring Playbook`, `Systems/Ladder System`), `Work/User Acceptance Queue`, `Work/Review/`, [[Work/Review/Clean Architecture Refactor Waves]].
- Vault, changed: `Meta/Vault Guide`, `Meta/Agent Context Registry` (13 rows added), `Work/Work Queue` + `.base`, `Home`, `Architecture Index`, `Vault Status Index`, `Project Organization` (rewritten), `Unity Test Framework Test Flow`.
- Moved: four root notes → `History/Superseded/Root Docs/`; `Documentation/Ladders.md` → `Knowledge/Architecture/Systems/Ladder System.md`.

### Decisions and Tradeoffs

- Kept this vault's `Research → Work → History` lifecycle; added only the missing acceptance stage instead of Empire at War's `TODOs → Review → Done`.
- `setup-mcp.*` not ported: it depends on Empire at War's `Tools/McpVault` and `Tools/Penpot`, and installs runtimes already present.
- Diagrams (PlantUML) and Popup System not ported (defaults of open questions 3 and 4).
- Findings were recorded with `flag/issue` / `flag/revisit` in the owning notes, not fixed; behaviour fixes are W8 of the refactor plan.

### Validation Evidence

- Unity Pipeline 1.1.0: Editor ready on port 7801, compile clean, console 0 errors on screen; every documented command resolved live; old flat names fail.
- `Run-EditModeTests.ps1 -TestName CombatDefenseModelTests`: 10/10 passed, exit 0; no-filter call exit 2.
- Graphify MCP 0.9.125 stdio session answered `graph_stats`, `query_graph`, `get_node`.
- Registry: 38 rows, every registered heading exists verbatim, no duplicate keys; all wikilinks in changed notes resolve; class and field names cited in new notes exist in source.
- Not verified: Obsidian rendering of the new Bases view and query blocks; any Play Mode behaviour.

### Documentation Updated

[[Knowledge/Rules/Rules Index]], [[Knowledge/Guides/Tooling/Tooling Index]], [[Knowledge/Architecture/Architecture Index]], [[Meta/Vault Guide]], [[Meta/Agent Context Registry]].

### Follow-Up

- [[Work/Review/Clean Architecture Refactor Waves]] (draft; open questions 1–4).
- Obsidian bearer token tracked in `.codex/config.toml` — needs an explicit user request ([[Knowledge/Guides/Tooling/MCP Setup]]).
