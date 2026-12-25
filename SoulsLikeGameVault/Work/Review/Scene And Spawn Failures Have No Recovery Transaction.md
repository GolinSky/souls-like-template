---
title: Scene And Spawn Failures Have No Recovery Transaction
type: issue
domains: [scenes, spawn, lifecycle]
status: review
acceptance: pending-user
authority: evidence
priority: medium
updated: 2026-12-25
source_commit: 30e5f953d4fe5824f3923c5628b3dc8748e10a1a
verification: static source; runtime not reproduced
aliases: []
tags: [work/issue, audit/architecture]
---

# Scene And Spawn Failures Have No Recovery Transaction

> **Fixed 2026-12-25 in `27dd8a36`, waiting for the user's in-game check.** The pending spawn is used up and the grace checkpoint saved only after the character is created. Rollback, retry and a recovery scene stay out of scope, as decided earlier. Contract and tests: [[Work/Review/Architecture Lifecycle Remediation and Local Validation]]. The text below describes the state before the fix.

## Current Scope — 2026-09-14

The remaining review concerns pending-spawn consumption and persistence before character initialization succeeds. Service-level rollback, automatic retry, and a recovery destination were deliberately excluded by [[History/Records/Scene Loading Model State and Fail Fast Policy]]. Earlier recovery proposals below are historical options, not approved requirements. Review spawn commit/consumption ordering while preserving the accepted fail-fast policy. This issue remains open; no new failure injection was performed.

## Issue Contract

### Observed Behavior

SceneService loads Loading in Single mode before target lookup/load and has no failure recovery branch. Spawn intent is a separate mutable singleton: grace resolution saves the destination before character startup succeeds, and TryConsumeSpawn clears the pending request before CharacterFactory returns.

### Expected Behavior

One accepted transition owns destination intent, loading, initialization, outcome, and cleanup. Failure leaves a deliberate recoverable scene and coherent save/pending-spawn state. A later request cannot consume or overwrite another operation's intent.

### Reproduction

Unexecuted local fault injection: fail destination lookup/load after Loading succeeds; then separately fail CharacterFactory initialization after grace resolution. Capture active scene, pending spawn, persisted checkpoint, and subsequent retry. Add a second request during loading to cover the existing concurrency issue.

### Impact and Priority

MEDIUM — lifecycle correctness/availability. Evidence is static; failure-injection and gameplay outcomes remain untested.

### Evidence

- `Assets/Scripts/Platform/Scenes/SceneService.cs:45–48,69–122` — destructive loading precedes target validation; success path only.
- `Assets/Scripts/Gameplay/World/Travel/TravelService.cs:20–21` — prepare and load are separate operations.
- `Assets/Scripts/Gameplay/World/Spawn/CharacterSpawnService.cs:59–63,78–113` — mutable pending data, early persistence and consume.
- `Assets/Scripts/Gameplay/World/Grace/GraceSystem.cs:64–67` — resolution in construction.
- `Assets/Scripts/Flow/Core/CoreGameOrchestrator.cs:55–64,149–179` — consume before creation; separate same-scene respawn/failure cleanup.

### Hypotheses

Ordering and absent failure ownership are source-confirmed. Actual load/DI failure outcomes, leaked handles, and retry behavior require local tests. This extends failure handling rather than duplicating [[Work/Review/Rejected Scene Transition Can Overwrite Pending Spawn Intent]] or [[Work/Review/Respawn Assumes The Last Grace Is In The Current Scene]].

### Open Questions

Review admission policy (proposed reject while busy), safe recovery destination, checkpoint commit point, and cross-scene respawn. Admission must occur before mutating pending spawn data.

## Resolution Handoff

### Approved Fix Scope

Proposed local implementation: one transition owner using existing scene/spawn boundaries, explicit terminal outcome, cleanup of only operation-owned resources, and save commit after successful domain initialization. Preserve prior issue scopes and deliberate additive residency.

### Acceptance Criteria

Injected destination/initialization failure reaches a recoverable state; no pending intent is silently reused by an unrelated request; last-good save is preserved according to the persistence contract; retry and cross-scene respawn pass; ordinary successful travel remains correct.

### Validation

Source trace and existing-test inspection completed in the worktree. No Unity tests, compilation, asset mutation, or runtime reproduction performed: the only connected Editor targets the main checkout. Use [[Work/Review/Architecture Lifecycle Remediation and Local Validation]] for preflight, bounded Edit Mode fixtures, and the separate gameplay follow-up.

Audit: [[Research/Architecture and Systems Audit 2026-09-08]]. When resolved, mark done and link an implementation record and updated architecture guidance.

