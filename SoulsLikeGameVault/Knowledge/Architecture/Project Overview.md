---
title: Project Overview
type: architecture
domains:
  - project-structure
status: current
authority: advisory
verified: 2026-12-15
updated: 2026-12-25
aliases:
  - Project_Overview
tags: []
---
# Project Overview

## Goal

- A third-person Souls-like template: a player character with lock-on melee combat, defense and critical hits, enemies with perception and goals, items and equipment, interactions (ladders, elevators, graces), and menu UI.
- Intended gameplay: [[Knowledge/Game Design/Game Design Document]]. System ownership: [[Knowledge/Architecture/Architecture Index]]. Current work: [[Work/Work Queue]].

## Important Values

Read from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` on 2026-12-15; render pipeline row updated on 2026-12-25 ([[Work/Review/HDRP to URP Migration]]).

| Dependency | Version |
|---|---|
| Unity Editor | `6000.4.7f1` |
| Universal Render Pipeline | `17.4.0` |
| Visual Effect Graph | `17.4.0` |
| VContainer | `1.19.0` (git tag) |
| UniTask | git, no tag; locked to commit `ceac8d69` in `packages-lock.json` |
| Addressables | `2.9.1` |
| Input System | `1.19.0` |
| Cinemachine | `3.1.3` |
| AI Navigation | `2.0.12` |
| ProBuilder | `6.1.2` |
| Test Framework | `1.6.0` |
| Unity Pipeline (agent bridge) | `1.1.0` |

## Rules

- Re-check the table after any package upgrade; it is a snapshot, not a lock.
- Dependency injection: VContainer only; scope rules in [[Knowledge/Architecture/VContainer Lifecycle]].
- Scripts are feature-first with one-way module rules: [[Knowledge/Architecture/Project Organization]].
- UI follows the presenter / view / controller split in [[Knowledge/Guides/UI/UI Code Build Guide]].
- Entities talk to each other through [[Knowledge/Architecture/Systems/Entity Locator System]].
- Agent Unity automation uses the official `unity` CLI and the `com.unity.pipeline` bridge (root `AGENTS.md` → Unity Tooling).
- Engineering rules: [[Knowledge/Rules/Rules Index]].

## Edge Cases

- UniTask's manifest URL has no tag, so only `packages-lock.json` holds its version. Deleting the lock file or forcing a package update moves it to the latest default-branch commit. Pin a tag before relying on a specific UniTask API.

## Files

- `README.md`, `AGENTS.md`, `CLAUDE.md`, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`.
- [[Knowledge/Architecture/Project Organization]].
