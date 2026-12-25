---
title: Clean Architecture Checklist
type: guide
domains:
  - architecture
status: current
authority: required
updated: 2026-12-25
context_keys:
  - clean-architecture
aliases:
  - CLEAN_ARCHITECTURE_AGENT_CHECKLIST
tags:
  - agent/context
  - vault/rules
---
# Clean Architecture Checklist

The imperative form of [[Knowledge/Rules/Clean Architecture Rules]], for agents designing or reviewing C# changes. Rule IDs in brackets point into that note. Root `AGENTS.md` and [[Knowledge/Rules/Code Rules]] win on every conflict.

## Layers in This Project

Translate the book's layers before applying the checklist:

| Book layer | In this project |
|---|---|
| Entity (critical rules) | Pure rules a designer would state without Unity: damage and defense math, stamina and poise costs, critical eligibility, move legality. |
| Use case | One gameplay flow: an action's lifecycle, a hit resolution, an enemy goal change, a menu route. |
| Adapter | MonoBehaviour components, UI views and presenters, animator bridges, input translation. |
| Detail | Unity engine APIs, VContainer, Addressables, Animator assets, physics queries, save storage. |

Folders, the allowed direction between them, and the test that checks it: [[Knowledge/Architecture/Project Organization]].

## Before Writing Code

1. Name the use case being changed and the actor who asked for it. (A1, P9)
2. Classify every piece of code you will touch as entity, use case, adapter or detail. If unsure, ask which is further from I/O. (P1)
3. Check that the change stays on one axis. If it serves two actors or two use cases, split it. (A1, A2, S1)

## While Writing Code

4. Entities and use cases import nothing from adapters, frameworks or engine code: no `UnityEngine` types where a plain value works, no VContainer attributes, no third-party SDK types. (D1, X1–X3)
5. When a use case needs something from outside, declare an interface next to the use case and implement it in the outer layer. (D2, P3, S5)
6. Pass only plain data across a boundary. Do not return components or `MonoBehaviour` references from a use case, and do not accept engine callback objects into one. (D3, D4)
7. Keep components, presenters and gateways thin: they convert data and delegate. Views hold no rules. (D8)
8. Construct concrete implementations only in a composition root (`LifetimeScope` / installer). (X5, S5)
9. Do not merge code that merely looks alike across use cases, actors or layers. Merge only when every change to one must also be made to the other. (A4, A5)
10. Do not add a special case on a concrete type in a caller. Fix the implementation so it honours the interface. (S3)
11. Do not introduce a dependency cycle between features, folders or assemblies. (C4)
12. Do not make stable, widely used code depend on code that changes often. (C5, P5)

## When Adding Structure

13. Add a boundary only where a detail may plausibly change or an axis of change is visible. Otherwise add nothing, or a partial boundary, and say which. (B4, B8)
14. Choose the weakest boundary form that works: folder and namespace before an assembly definition, an assembly before a package. (B6)
15. Do not split into separate assemblies or packages just to get decoupling. (B7)
16. Keep entities minimal: only rules the game would apply without software. Put frame and engine flow in the use case. (P6)

## Before Finishing

17. Confirm the rules touched can be tested in Edit Mode with no scene, Play Mode, UI or Addressables load. (D7)
18. Confirm tests go through a stable public API, not through UI and not mirroring class structure. (B10, X6, X7)
19. List every rule ID knowingly broken, with the reason. A justified exception is acceptable; a silent one is not. (B8)
