---
title: Architecture Lifecycle Remediation and Local Validation
type: plan
domains: [architecture, character, animation, spawn, scenes, lifecycle]
status: review
acceptance: pending-user
authority: advisory
updated: 2026-12-25
source_commit: 30e5f953d4fe5824f3923c5628b3dc8748e10a1a
aliases: []
tags: [work/plan]
---

# Architecture Lifecycle Remediation and Local Validation

## Plan Contract

### Goal

Fix the remaining fade and scene/spawn ownership issues. The user approved execution on 2026-12-25 as item 1 of W8 in [[Work/Review/Clean Architecture Refactor Waves]].

### Source Research and Decisions

- [[Research/Architecture and Systems Audit 2026-09-08]] is the historical starting point.
- On 2026-09-14 the user completed the roll, missing-notification lifecycle, and animation-correlation issues. They are in [[History/Implementation History]], and are excluded from this plan. Do not add tokens, watchdogs, or new recovery machinery on the basis of the superseded checklist.
- [[History/Records/Character Owned Animation Sequencing and Recovery Phases 2-4]] records configuration repairs and supported callback traces without production correlation changes.
- [[History/Records/Scene Loading Model State and Fail Fast Policy]] establishes concurrent dependencies, destination last, and failure propagation without rollback or automatic retry.
- Remaining issue scope: [[Work/Review/Interrupted Fades Leave Lifecycle Awaiters Unsettled]], [[Work/Review/Rejected Scene Transition Can Overwrite Pending Spawn Intent]], [[Work/Review/Scene And Spawn Failures Have No Recovery Transaction]], and [[Work/Review/Respawn Assumes The Last Grace Is In The Current Scene]].

### Assumptions and Non-Goals

- Recheck the actual checkout and connected Editor before implementation or validation.
- Preserve unrelated work, entity-locator boundaries, scope ownership, and accepted loader semantics.
- Closed issue scenarios are historical limitations, not prerequisites for reopening or completing this plan.
- No changes to scene rollback, automatic retry, or completed animation/roll work are included.

### Success Criteria

- An interrupted/replaced fade settles its originating awaiter under a reviewed ownership contract.
- A rejected scene request cannot overwrite the accepted request's spawn intent.
- Spawn consumption/persistence ordering and cross-scene respawn have a reviewed policy compatible with fail-fast loading.
- Validation evidence distinguishes deterministic checks from native Unity and gameplay behavior.

## Execution Plan

- [x] Recheck the four remaining issues against current source and agree on the exact ownership/commit contracts.
- [x] Assign one bounded writer per overlapping scope after this plan is reviewed and explicitly authorized for execution.
- [x] Implement and validate each accepted slice independently, preserving completed work and current loader policy.
- [x] Record implementation evidence, deferred gameplay checks, and the resulting issue disposition.

### Contracts and Evidence (2026-12-25)

| Issue | Commit | Contract |
|---|---|---|
| Interrupted fades | `aeece797` | `IFadeService` returns a `UniTask`. It succeeds when the fade finishes and is cancelled when the fade is replaced or its view is destroyed. A cancelled respawn stops and clears its flag; it does not continue as if the fade had finished. |
| Rejected scene request | `6eb47b26` | `CharacterSpawnService` rejects every spawn request while `ISceneService.IsLoadingScene` is true, before it changes the pending spawn. |
| Spawn commit order | `27dd8a36` | `TryGetSpawn` only reads the pending spawn. `CommitSpawn` saves the grace checkpoint and uses the spawn up, after `CreateCharacter` returned. |
| Cross-scene respawn | `cb27f011` | If the last grace is in another scene, respawn fades out and loads that scene at the grace. In the same scene the grace position is read before the fade, so a missing grace fails on a visible screen. |

- Tests: `FadeUiTests` (2), `CharacterSpawnServiceTests` (3 new), `CoreGameOrchestratorRespawnTests` (1). The scene loading harness passes 10/10.
- Unchanged by decision: no rollback, no automatic retry, no recovery scene ([[History/Records/Scene Loading Model State and Fail Fast Policy]]).
- Reach today: `GameOrchestrator.Initialize` always loads the menu, a new game starts in Workshop, and travel saves the new grace. Normal play therefore never dies with a last grace in another scene; only an edited or older save does. If direct scene entry returns, a first death there loads Workshop, because fresh save data names its grace.
- Not covered by a test: the cancel on `FadeUi.OnDestroy` (Edit Mode does not call it) and the respawn path inside one scene.
- Guidance extracted: [[Knowledge/Architecture/Systems/Scene Loading System]] (spawn requests) and [[Knowledge/Architecture/UI/Grace Navigation]] (fade contract).

## Risks and Rollback

Replacing a fade can abandon an awaiter; admitting a scene after spawn mutation can mix requests; committing before initialization can leave inconsistent state. A gate confined to SceneService does not fix caller ordering. Rollback here means reverting the bounded code change, not adding runtime scene recovery.

## Validation

Edit Mode evidence is above; the in-game checks are open in [[Work/User Acceptance Queue]]. Any further run must use the registered testing workflow, clean-scene preflight, explicit bounded asynchronous Edit Mode selection, caller-side timeout enforcement, and confirmation that no test remains active. Normal validation excludes Play Mode. Persist any explicitly assigned asset changes through Unity.

## Execution Handoff

Read `plan-workflow`, `issue-workflow`, `work-routing`, and the domain keys required by the selected remaining slice. Each implementation and validation handoff remains bounded to the chosen open issue.
