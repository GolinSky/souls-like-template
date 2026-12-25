---
title: Rules Index
type: index
domains:
  - architecture
  - documentation
status: current
authority: advisory
updated: 2026-12-25
aliases:
  - Agent Instructions Index
tags:
  - vault/index
---
# Rules Index

Navigation only. Root `AGENTS.md` is the policy source; this note copies no rules. A vault note constrains work only through its row in [[Meta/Agent Context Registry]].

## Root `AGENTS.md` Sections

- Authority and Configuration Ownership; Obsidian Configuration Protection; Vault Context Discovery.
- Unity Tooling; Code Navigation: Serena and Graphify; Subagent orchestration and Project skill routing.
- UI Workflow; Animation Workflow.
- Module Map and Rules; Dependency Injection; Code Simplicity; Naming; C# File Organization.
- Test Execution; Unity Test Safety; Unity Asset Persistence; Unity CLI Argument Rules.

## Engineering Rules

| Note | Use it when | Authority |
|---|---|---|
| [[Knowledge/Rules/Code Rules]] | Writing or reviewing any C#: naming roles, strings and loading, entry points, time, errors, design, conventions. | required |
| [[Knowledge/Architecture/Project Organization]] | Adding, placing or moving a file, or referencing another module (R1–R7). | required |
| [[Knowledge/Rules/Clean Architecture Checklist]] | Designing a change or reviewing structure. | required |
| [[Knowledge/Rules/Clean Architecture Rules]] | Looking up a rule ID cited by the checklist or a review. | advisory |
| [[Knowledge/Rules/Runtime State Safety]] | Adding state next to a reference, or writing a per-frame batch. | required |
| [[Knowledge/Rules/Enemy AI Change Rules]] | Tuning or extending enemy behaviour. | required |

## Related Guides

- Vault conventions, acceptance stage and note flags: [[Meta/Vault Guide]].
- Testing: [[Knowledge/Guides/Testing/Unity Test Framework Test Flow]].
- UI code: [[Knowledge/Guides/UI/UI Code Build Guide]].
- Animation: [[Knowledge/Guides/Animation/Animator Sub-State Machine Guide]].
- Entity communication: [[Knowledge/Architecture/Systems/Entity Locator System]].
