---
title: Architecture Index
type: index
domains:
  - architecture
status: current
authority: advisory
verified: 2026-09-07
updated: 2026-12-25
tags:
  - vault/index
---

# Architecture Index

Architecture notes describe the implementation that exists now. Their frontmatter shows whether they were verified against live code and assets.

## Systems

- [[Knowledge/Architecture/Systems/Character System|Character System]] — partial verification.
- [[Knowledge/Architecture/Systems/Elevator System|Elevator System]] — current.
- [[Knowledge/Architecture/Systems/Enemy System|Enemy System]] — current; verified 2026-09-17.
- [[Knowledge/Architecture/Systems/Entity Locator System|Entity Locator System]] — verified required boundary for cross-entity gameplay communication.
- [[Knowledge/Architecture/Systems/Hitbox System|Hitbox System]] — mostly verified.
- [[Knowledge/Architecture/Systems/Jump and Roll System|Jump and Roll System]] — current locomotion implementation candidate.
- [[Knowledge/Architecture/Systems/Ladder System|Ladder System]] — needs review; moved from `Documentation/Ladders.md` on 2026-12-15.
- [[Knowledge/Architecture/Systems/Layer Service|Layer Service]] — mostly verified; serialized values still need Unity inspection.
- [[Knowledge/Architecture/Systems/Scene Loading System|Scene Loading System]] — current.
- [[Knowledge/Architecture/Systems/Settings System|Settings System]] — needs review; its overview reflects the live coordinator, but later sections retain older future-state material.

## UI

- [[Knowledge/Architecture/UI/UI Route Navigation|UI Route Navigation]] — partial verification.
- [[Knowledge/Architecture/UI/Pause Navigation|Pause Navigation]] — mostly verified.
- [[Knowledge/Architecture/UI/Grace Navigation|Grace Navigation]] — needs review.
- [[Knowledge/Architecture/UI/UI Refactoring Playbook|UI Refactoring Playbook]] — how to migrate an old screen; verified 2026-12-15.

## Composition and Lifecycle

- [[Knowledge/Architecture/VContainer Lifecycle|VContainer Lifecycle]] — scope hierarchy and lifecycle rules; verified 2026-12-15; open leak findings.

## Project Structure

- [[Knowledge/Architecture/Project Overview]] — package versions and entry points; verified 2026-12-15.

- [[Knowledge/Architecture/Project Organization]] — module map, rules R1–R7, script and asset placement; verified 2026-12-25; required (`module-rules`).
- [[Knowledge/Architecture/Codebase Statistics]] — code metrics; snapshot of 2026-09-08, before the feature-first move.

Engineering rules live in [[Knowledge/Rules/Rules Index]]. Interaction and enemy encounter documents currently live in [[Research/Research Index|Research]] because they are audits or proposed migrations, not verified current architecture.
